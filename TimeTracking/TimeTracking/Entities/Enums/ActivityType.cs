namespace TimeTracking.Entities.Enums;

[Flags]
public enum ActivityType
{
    None = 0,

    Development = 1,

    Testing = 2,

    Meeting = 4,

    Documentation = 8 
}
