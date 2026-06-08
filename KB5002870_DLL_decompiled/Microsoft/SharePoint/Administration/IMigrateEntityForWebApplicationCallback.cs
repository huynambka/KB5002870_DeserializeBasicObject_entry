using Microsoft.SharePoint.Administration.Claims;

namespace Microsoft.SharePoint.Administration;

public interface IMigrateEntityForWebApplicationCallback : IMigrateEntityCallback
{
	bool IntializaForWebApplication(SPWebApplication webApp);
}
