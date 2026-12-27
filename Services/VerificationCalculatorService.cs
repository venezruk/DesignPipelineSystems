using System.Diagnostics;
using System.Text;

namespace DesignPipelineSystems.Services;

public sealed class VerificationCalculatorService
{
    public sealed class CalculationInput
    {
        public double MinEff { get; set; }
        public double MaxPower { get; set; }
        public double OperationTimeH { get; set; }
        public double TotalSteps { get; set; }
        public double ProductFlowMlh { get; set; } = 60;
        public double OrganicFlowMlh { get; set; } = 420;
        public List<SpecificationParser.ParsedSpecItem> SpecItems { get; set; } = new();
    }

    public Models.VerificationResult Calculate(CalculationInput input, bool logSteps = false)
    {
        var result = new Models.VerificationResult
        {
            MinEfficiency = input.MinEff,
            MaxPower = input.MaxPower
        };

        var log = new StringBuilder();
        var sw = Stopwatch.StartNew();

        double ro = 1000.0;
        double mu = 0.001;
        double h_m = 0.010;
        double gravityPressurePerStep = ro * 9.81 * h_m;

        var pipes = input.SpecItems.Where(i => i.Type.Equals("Труба", StringComparison.OrdinalIgnoreCase)).ToList();
        var pumps = input.SpecItems.Where(i => i.Type.Equals("Насос", StringComparison.OrdinalIgnoreCase)).ToList();
        var fittings = input.SpecItems.Where(i => !i.Type.Equals("Труба", StringComparison.OrdinalIgnoreCase) && !i.Type.Equals("Насос", StringComparison.OrdinalIgnoreCase)).ToList();

        if (pipes.Count == 0)
        {
            result.Log = "В спецификации отсутствуют трубы.";
            return result;
        }

        double n = Math.Max(1, input.TotalSteps);
        double L = n * 0.1;

        double minWaterFactor = 1.0;
        double minOrgFactor = 1.0;

        log.AppendLine("Поверочный расчёт по спецификации");
        log.AppendLine($"Всего позиций: {input.SpecItems.Count}");
        log.AppendLine($"Трубных: {pipes.Count}, насосных: {pumps.Count}, прочих: {fittings.Count}");
        log.AppendLine($"Расход продукта на входе: {input.ProductFlowMlh:F2} мл/ч");
        log.AppendLine($"Расход экстрагента: {input.OrganicFlowMlh:F2} мл/ч");
        log.AppendLine();

        foreach (var pipe in pipes)
        {
            double d_m = pipe.DiameterMm / 1000.0;
            if (d_m <= 0) continue;

            double q_prod_m3s = input.ProductFlowMlh * 1e-6 / 3600.0;
            double q_org_m3s = input.OrganicFlowMlh * 1e-6 / 3600.0;

            double velocityProd = (4 * q_prod_m3s) / (Math.PI * Math.Pow(d_m, 2));
            double velocityOrg = (4 * q_org_m3s) / (Math.PI * Math.Pow(d_m, 2));

            double reProd = ro * velocityProd * d_m / mu;
            double reOrg = ro * velocityOrg * d_m / mu;

            double lambdaProd = reProd < 2300 ? 64 / Math.Max(reProd, 1e-9) : 0.3164 / Math.Pow(reProd, 0.25);
            double lambdaOrg = reOrg < 2300 ? 64 / Math.Max(reOrg, 1e-9) : 0.3164 / Math.Pow(reOrg, 0.25);

            double ksiProd = lambdaProd * (L / n / d_m) + pipe.LocalResistance;
            double ksiOrg = lambdaOrg * (L / n / d_m) + pipe.LocalResistance;

            double deltaPProdStep = ksiProd * (ro * Math.Pow(velocityProd, 2) / 2);
            double deltaPOrgStep = ksiOrg * (ro * Math.Pow(velocityOrg, 2) / 2);

            double factorProd = deltaPProdStep > gravityPressurePerStep
                ? Math.Sqrt(gravityPressurePerStep / deltaPProdStep)
                : 1.0;

            double factorOrg = deltaPOrgStep > gravityPressurePerStep
                ? Math.Sqrt(gravityPressurePerStep / deltaPOrgStep)
                : 1.0;

            if (factorProd < minWaterFactor) minWaterFactor = factorProd;
            if (factorOrg < minOrgFactor) minOrgFactor = factorOrg;

            if (logSteps)
            {
                log.AppendLine($"--- Труба: {pipe.Name} (D={pipe.DiameterMm} мм, кол-во {pipe.Quantity}, ξ={pipe.LocalResistance}) ---");
                log.AppendLine($"  Продукт: v={velocityProd:E4} м/с, Re={reProd:F2}, dP/ступ={deltaPProdStep:F2} Па, факт. доля={factorProd:F4}, выход={input.ProductFlowMlh * factorProd:F2} мл/ч");
                log.AppendLine($"  Экстрагент: v={velocityOrg:E4} м/с, Re={reOrg:F2}, dP/ступ={deltaPOrgStep:F2} Па, факт. доля={factorOrg:F4}, выход={input.OrganicFlowMlh * factorOrg:F2} мл/ч");
            }
        }

        foreach (var fit in fittings)
        {
            if (logSteps)
            {
                log.AppendLine($"--- Элемент: {fit.Name} (тип {fit.Type}, D={fit.DiameterMm} мм, кол-во {fit.Quantity}, ξ={fit.LocalResistance}) ---");
            }
        }

        double totalPumpPower = 0;
        foreach (var pump in pumps)
        {
            double eta = pump.Efficiency > 0 ? pump.Efficiency : 0.8;
            double power = pump.PowerW > 0 ? pump.PowerW : 10;
            totalPumpPower += pump.Quantity * power;

            if (logSteps)
            {
                log.AppendLine($"--- Насос: {pump.Name} (кол-во {pump.Quantity}, КПД={eta}, мощность={power} Вт) ---");
            }
        }

        double pumpEnergy = totalPumpPower * input.OperationTimeH;
        double actualProductFlow = input.ProductFlowMlh * minWaterFactor;
        double actualOrgFlow = input.OrganicFlowMlh * minOrgFactor;

        result.RequiredEfficiency = actualProductFlow;
        result.RequiredPower = pumpEnergy;
        result.IsEfficiencyOk = actualProductFlow >= input.MinEff;
        result.IsPowerOk = pumpEnergy <= input.MaxPower;

        sw.Stop();

        if (logSteps)
        {
            log.AppendLine();
            log.AppendLine($"Узкое место (доля по продукту): {minWaterFactor:F4}");
            log.AppendLine($"Узкое место (доля по экстрагенту): {minOrgFactor:F4}");
            log.AppendLine($"Фактический выход продукта: {actualProductFlow:F2} мл/ч");
            log.AppendLine($"Фактический расход экстрагента: {actualOrgFlow:F2} мл/ч");
            log.AppendLine($"Суммарная мощность насосов: {totalPumpPower:F2} Вт");
            log.AppendLine($"Время работы: {input.OperationTimeH} ч");
            log.AppendLine($"Энергопотребление: {pumpEnergy:F2} Вт·ч");
            log.AppendLine($"Время расчёта: {sw.Elapsed.TotalMilliseconds:F4} мс");
            result.Log = log.ToString();
        }

        return result;
    }
}