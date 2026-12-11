using Final_Project;
namespace BlazorApp1;

public class DataService
{
    public List<User> Users { get; set; } = new List<User>();

    public DataService()
    {
        Users =  Final_Project.Data.GetUsersWithTripsAndActivities();
    }

    public User GetUserById(int userId)
    {
        return Users.FirstOrDefault(u => u.userId == userId);
    }
    
    public void JoinActivity(int userId, int tripId, PlannedActivity activity)
    {
        User user = GetUserById(userId);

        if (user == null)
            return;

        TripInfo trip = user.trips.FirstOrDefault(t => t.tripId == tripId);

        if (trip == null)
            return;

        // Don't allow users to join their own activities.
        if (activity.creatorOfTheActivity?.userId == userId)
            return;

        // Don't add the same activity twice.
        if (trip.listOfActivitiesParticipatedByUser.Contains(activity))
            return;

        if (!activity.participants.Any(p => p.userId == userId))
        {
            activity.participants.Add(user);
        }

        trip.listOfActivitiesParticipatedByUser.Add(activity);
    }
}