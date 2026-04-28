#nullable enable
namespace Muslim.Domain.Users;

using Muslim.Helpers;
using Muslim.Inject;
using Lampda = Expression<Func<User, bool>>;

public class UserFilter : Filter<User>
{
    public ICurrentUser _currentUser { get { ICurrentUser c = null!; c = c.Inject(); return c; } }
    public string? Search { get; set; }
    public ApprovalStatus? Status { get; set; }

    public Lampda _Search() => user => user.Name.Contains(Search!.Trim()) || user.Email.Contains(Search.Trim());
    public Lampda _CurrentUser() => user => user.Id != _currentUser.UserId;
    public Lampda _Status() => user => user.Status == Status!.Value;


    protected override void ApplyFilter()
    {
        AddFilter(true, _CurrentUser());

        AddFilter(Status.HasValue, _Status());
        AddFilter(!string.IsNullOrEmpty(Search) && Search.Trim() != "", _Search());

    }
}
