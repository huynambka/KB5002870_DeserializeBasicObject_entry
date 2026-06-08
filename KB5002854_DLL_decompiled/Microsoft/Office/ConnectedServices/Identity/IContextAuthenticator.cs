using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.ConnectedServices.Identity;

public interface IContextAuthenticator
{
	BaseUser GetBaseUserFromContext(HttpContext context);
}
