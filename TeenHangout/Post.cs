namespace TeenHangout;
/// Represents a message or status update shared by a user on the platform.
public class Post
{
    /// Gets or sets the display name of the author who created the post.
    public string Username { get; set; }
    /// Gets or sets the main text or body of the message.
    public string Content { get; set; }
    /// Gets or sets the current count of likes the post has received.
    public int Likes { get; set; }

    /// Initializes a new instance of the Post class.
    public Post(string username, string content, int likes)
    {
        // Assign incoming parameters to the properties
        Username = username;
        Content = content;
        Likes = likes;
    }
}