using Gideon.Automation.RestSharp.Model.Domain.Users;

namespace Gideon.Automation.RestSharp.TestData;

public static class UsersDataStorage
{
    private static readonly User[] Expected =
    [
        Create(1, "George", "Bluth"),
        Create(2, "Janet", "Weaver"),
        Create(3, "Emma", "Wong"),
        Create(4, "Eve", "Holt"),
        Create(5, "Charles", "Morris"),
        Create(6, "Tracey", "Ramos"),
        Create(7, "Michael", "Lawson"),
        Create(8, "Lindsay", "Ferguson"),
        Create(9, "Tobias", "Funke"),
        Create(10, "Byron", "Fields"),
        Create(11, "George", "Edwards"),
        Create(12, "Rachel", "Howell"),
    ];

    public static readonly IReadOnlyDictionary<string, UsersResponseModel> UsersPreset =
        new Dictionary<string, UsersResponseModel>
        {
            ["Page1Preset"] = new() { Data = Expected[..6] },
            ["Page2Preset"] = new() { Data = Expected[6..] }
        };

    public static readonly IReadOnlyDictionary<string, User> Users =
        new Dictionary<string, User> { ["ByronFields"] = Expected.Single(u => u.Id == 10) };

    private static User Create(int id, string first, string last) => new()
    {
        Id = id,
        FirstName = first,
        LastName = last,
        Email = $"{first}.{last}@reqres.in".ToLowerInvariant(),
        Avatar = $"https://reqres.in/img/faces/{id}-image.jpg"
    };
}
