namespace FarmSpect.Data;

public static class PhilippineLocations
{
    public static readonly Dictionary<string, List<string>> RegionsAndCities = new()
    {
        ["CAR"] = ["La Trinidad", "Baguio City", "Atok", "Buguias", "Mankayan", "Itogon"],
        ["Region III"] = ["San Jose City", "Cabanatuan City", "Bongabon", "Tarlac City", "San Fernando", "Malolos"],
        ["Region IV-A"] = ["Tagaytay", "Lipa City", "Lucena City", "Calamba", "Tanauan", "Sariaya"],
        ["NCR"] = ["Manila", "Quezon City", "Pasig", "Marikina", "Caloocan", "Pasay"]
    };

    public static IReadOnlyList<string> Regions => RegionsAndCities.Keys.ToList();
}