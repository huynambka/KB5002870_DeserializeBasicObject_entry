using System;

namespace Microsoft.SharePoint.ClientSideComponent;

public interface IClientSideThirdPartyComponentProvider
{
	void Initialize(SPWeb web);

	void EnableSolutionComponents(Guid solutionId);

	void DisableSolutionComponents(Guid solutionId);

	void RemoveTenantClientComponents(string convertedSolutionId);

	void DeleteSolutionAssetFolder(SPWeb web, string clientSideSolutionId);

	void WriteComponents(SPListItem listItem);

	SPList GetComponentList(SPWeb web);
}
