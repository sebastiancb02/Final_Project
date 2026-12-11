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

    public TripInfo()
    {
    }
    
    public TripInfo(int tripId, string country,
        string city, DateOnly startDate,
        DateOnly endDate, bool tripAlreadyBooked)
    {
        this.tripId = tripId;
        this.country = country;
        this.city = city;
        this.startDate = startDate;
        this.endDate = endDate;
        this.tripAlreadyBooked = tripAlreadyBooked;
    }    
    
    public override string ToString()
    {
        return $"tripId: {tripId} -> {city} -> Actvities that main user has joined.count: {listOfActivitiesParticipatedByUser?.Count ?? 0} -> Actvities that main user has created.count: {listOfActivitiesPlannedByUser?.Count ?? 0}";
    }
}
