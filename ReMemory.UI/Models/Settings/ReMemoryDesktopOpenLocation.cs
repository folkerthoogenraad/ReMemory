namespace ReMemory.UI.Models.Settings;

public enum ReMemoryWindowOpenLocation
{
    Center = 0,
    TopLeft = 1,
    NearCursor = 2,
    
    Default = NearCursor,
}

public enum ReMemoryWindowOpenScreen
{
    Active = 0,
    
    Primary = 1,
    Secondary = 2,
    Tertiary = 3,
    Quaternary = 4,
    
    Default = Active
}