using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AE7 RID: 2791
	public interface IManifestStore
	{
		// Token: 0x0600781E RID: 30750
		IDictionary<string, ProjectManifestInfo> GetProjectManifests();

		// Token: 0x0600781F RID: 30751
		bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifestInfo);

		// Token: 0x06007820 RID: 30752
		bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts);

		// Token: 0x06007821 RID: 30753
		void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts);
	}
}
