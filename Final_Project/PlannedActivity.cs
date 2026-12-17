namespace Final_Project;

public class PlannedActivity
{
    public int activityId { get; set; }
    public User creatorOfTheActivity { get; set; }
    public string title { get; set; }
    public string description { get; set; }
    public ActivityType type { get; set; }
    public DateOnly date { get; set; }
    public string location { get; set; }
    public double lat { get; set;}
    public double lng { get; set;}
    public List<User> participants { get; set; } = new List<User>();
    public bool activityIsExpired { get; set; }
    
    public PlannedActivity()
    {
    }
    
    public PlannedActivity(int activityId, User creatorOfTheActivity,
        string title, string description, ActivityType type,
        DateOnly date, string location, double lng, double lat,
        bool activityIsExpired)
    {
        this.activityId = activityId;
        this.creatorOfTheActivity = creatorOfTheActivity;
        this.title = title;
        this.description = description;
        this.type = type;
        this.date = date;
        this.location = location;
        this.lng = lng;
        this.lat = lat;
        this.activityIsExpired = activityIsExpired;
    }
    
    public override string ToString()
    {
        return $"Creator of Activity: {creatorOfTheActivity} -> Act. title: {title} -> Participants.count: {participants?.Count ?? 0}";
    }
}