using Application.Common.Interfaces;
using Application.Security;
using System.Security.Claims;

namespace Web.Services
{
    public class CurrentUserService : ICurrentUser, ICurrentTenant
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // I was confused before as to where we are implementing the ICurrentUser and ICurrentTenant,
        // below is where we are implementing it.
        public Guid? UserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;

                var value = user?.FindFirstValue(ClaimTypes.NameIdentifier);

                if (Guid.TryParse(value, out var id))
                {
                    return id;
                }

                return null;
            }
        }

        public Guid? InstituteId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                var tenantValue = user?.FindFirstValue(ApplicationClaimTypes.InstituteId);

                if (Guid.TryParse(tenantValue, out var instituteId))
                {
                    return instituteId;
                }

                return null;
            }
        }
    }
}
