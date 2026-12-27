namespace DesignPipelineSystems.Services;

public static class AppServices
{
    public static IAuthService Auth { get; } = new AuthService();
    public static IUserRepository Users { get; } = new EfUserRepository();
    public static ICimRepository Cims { get; } = new EfCimRepository();
    public static ISystemRepository Systems { get; } = new EfSystemRepository();
    public static IComponentRepository Components { get; } = new EfComponentRepository();
    public static IRuleRepository Rules { get; } = new EfRuleRepository();
    public static IConstraintRepository Constraints { get; } = new EfConstraintRepository();
    public static IDesignRepository Designs { get; } = new EfDesignRepository();

    public static DatFileParser DatParser { get; } = new DatFileParser();
    public static SpecificationBuilder SpecBuilder { get; } = new SpecificationBuilder();
    public static ExcelExporter Excel { get; } = new ExcelExporter();

    public static SpecificationParser SpecParser { get; } = new SpecificationParser();

    public static VerificationCalculatorService Verification { get; } = new VerificationCalculatorService();
}