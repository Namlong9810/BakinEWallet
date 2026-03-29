public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid UserId
    {
        get
        {
            var userId = _httpContextAccessor.HttpContext?.User
                ?.FindFirst("userId")?.Value;

            if (userId == null)
                throw new Exception("Unauthorized");

            return Guid.Parse(userId);
        }
    }
}