namespace EpicWorld.Domain.Enums;

/// <summary>Top-level account type (matches the Angular `UserRole`/account model).</summary>
public enum AccountRole
{
    Customer,
    Agent,
    Admin,
}

/// <summary>Account lifecycle — incl. the admin self sign-up → approval states.</summary>
public enum AccountStatus
{
    Active,
    Inactive,
    Suspended,
    Banned,
    Pending,
    Rejected,
}

/// <summary>Customer loyalty ladder.</summary>
public enum LoyaltyTier
{
    Explorer,
    Silver,
    Gold,
    Platinum,
}

/// <summary>A per-admin permission override relative to the role baseline.</summary>
public enum OverrideEffect
{
    Grant,
    Deny,
}

/// <summary>Grouping for platform settings.</summary>
public enum SettingGroup
{
    Platform,
    Pricing,
    Gateway,
    Flags,
    Messaging,
}
