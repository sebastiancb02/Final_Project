namespace Final_Project;

public class TripInfo
{
    public int tripId { get; set; }
    public string country { get; set; }
    public string city { get; set; }
    public DateOnly startDate { get; set; }
    public DateOnly endDate { get; set; }
    public bool tripAlreadyBooked { get; set; }
    public List<PlannedActivity> listOfActivitiesPlannedByUser { get; set; } = new List<PlannedActivity>();
    public List<PlannedActivity> listOfActivitiesParticipatedByUser { get; set; } = new List<PlannedActivity>();
}
