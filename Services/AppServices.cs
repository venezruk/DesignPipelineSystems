using DesignPipelineSystems.Services;

namespace DesignPipelineSystems.Services;

public static class AppServices
{
    public static IAuthService Auth { get; } = new FakeAuthService();
    public static IUserRepository Users { get; } = new FakeUserRepository();
    public static ICimRepository Cims { get; } = new FakeCimRepository();
    public static ISystemRepository Systems { get; } = new FakeSystemRepository();
    public static IComponentRepository Components { get; } = new FakeComponentRepository();
    public static IRuleRepository Rules { get; } = new FakeRuleRepository();
    public static IConstraintRepository Constraints { get; } = new FakeConstraintRepository();
    public static IDesignRepository Designs { get; } = new FakeDesignRepository();
}