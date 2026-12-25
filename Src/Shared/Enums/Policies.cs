using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum CorsPolicies
{
    GymusApiPolicy
}

public enum RateLimiterPolicies
{
    [Display("Auth Rate Limiter")] AuthRateLimiter,
    [Display("Global Rate Limiter")] GlobalRateLimiter
}

public enum AuthorizationPolicies
{
    [Display("Membership Owner")] MembershipsOwner,
    [Display("Store Owner")] StoreOwner
}