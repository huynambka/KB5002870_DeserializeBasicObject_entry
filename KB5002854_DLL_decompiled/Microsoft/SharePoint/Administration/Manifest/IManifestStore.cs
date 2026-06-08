using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Manifest;

public interface IManifestStore
{
	IDictionary<string, ProjectManifestInfo> GetProjectManifests();

	bool SaveProjectManifests(IDictionary<string, ProjectManifestInfo> projectManifestInfo);

	bool SaveProjectManifestRollouts(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests, out List<ProjectManifestRolloutInput> newProjectRollouts);

	void AckSaveProjectManifests(List<ProjectManifestRolloutInput> newProjectRollouts);
}
