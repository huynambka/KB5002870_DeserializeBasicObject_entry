using System;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001044 RID: 4164
	public interface IClientSideThirdPartyComponentProvider
	{
		// Token: 0x0600A8E5 RID: 43237
		void Initialize(SPWeb web);

		// Token: 0x0600A8E6 RID: 43238
		void EnableSolutionComponents(Guid solutionId);

		// Token: 0x0600A8E7 RID: 43239
		void DisableSolutionComponents(Guid solutionId);

		// Token: 0x0600A8E8 RID: 43240
		void RemoveTenantClientComponents(string convertedSolutionId);

		// Token: 0x0600A8E9 RID: 43241
		void DeleteSolutionAssetFolder(SPWeb web, string clientSideSolutionId);

		// Token: 0x0600A8EA RID: 43242
		void WriteComponents(SPListItem listItem);

		// Token: 0x0600A8EB RID: 43243
		SPList GetComponentList(SPWeb web);
	}
}
