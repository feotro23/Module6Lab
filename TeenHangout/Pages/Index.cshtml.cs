using Microsoft.AspNetCore.Mvc.RazorPages;
using System; 

namespace TeenHangout.Pages;
/// This class handles data retrieval and processing before the page is rendered.
public class IndexModel : PageModel
{
    /// Gets or sets the collection of Users to be displayed on the page.
    public User[] Users { get; set; }

    /// Gets or sets the collection of Posts to be displayed on the page.
    public Post[] Posts { get; set; }

    public int TotalLikes {get; set; }

/// This method initializes the data (Users and Posts) when the page is first loaded.
    public void OnGet()
    {
        // Create array of users with mock data for demonstation
        Users = new User[]
        {
            new User("MusicLover", 15, "Purple"),
            new User("GamerGirl", 16, "Red"),
            new User("BookwormBen", 15, "Yellow"),
            new User("Sk8terRat", 17, "Green"),
            new User("ArtieAnna", 16, "Blue"),
            new User("TechnoWiz", 18, "Black")
        };

        // Create array of posts with mock data, simulating a social feed
        Posts = new Post[]
        {
            new Post("GamerGirl", "Anyone want to play online later?", 30),
            new Post("BookwormBen", "Reading the best book ever!", 15),
            new Post("MusicLover", "Concert next week! So excited!", 22),
            new Post("Sk8terRat", "Just landed a new trick at the park!", 45),
            new Post("ArtieAnna", "Working on a new digital portrait.", 18),
            new Post("TechnoWiz", "Anyone building their own PC this weekend?", 25)
        };
        
        // Calculate Total Likes (Using a Loop)
        TotalLikes = 0;
        foreach (Post post in Posts)
        {
            TotalLikes = TotalLikes + post.Likes;
        }

        // Sort Posts by Likes (Highest First)
        // We compare Post B to Post A to get Descending order (Big -> Small)
        Array.Sort(Posts, (postA, postB) => postB.Likes.CompareTo(postA.Likes));
    }
}