namespace TeenHangout;
/// Represents a registered member of the TeenHangout community.
public class User
{
    /// Gets or sets the unique display name for the user.
    public string Username { get; set; }
    /// Gets or sets the user's current age in years.
    public int Age { get; set; }
    /// Gets or sets the user's preferred color.
    public string FavoriteColor { get; set; }
    
    /// Initializes a new instance of the User class.
    public User(string username, int age, string favoriteColor)
    {   // Assign incoming parameters to the properties
        Username = username;
        Age = age;
        FavoriteColor = favoriteColor;
    }
}