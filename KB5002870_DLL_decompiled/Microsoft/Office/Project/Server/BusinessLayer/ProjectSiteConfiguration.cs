using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteConfiguration
{
	private readonly string _url;

	private readonly Guid _projectModeFeatureUID;

	public static ProjectSiteConfiguration Default => new ProjectSiteConfiguration(string.Empty);

	public string URL => _url;

	public Guid ProjectModeFeatureUID => _projectModeFeatureUID;

	public ProjectSiteConfiguration(string url)
		: this(url, WSS.PWSManagedFeatureUid)
	{
	}

	public ProjectSiteConfiguration(string url, Guid projectModeFeatureUID)
	{
		if (projectModeFeatureUID != WSS.PWSManagedFeatureUid && projectModeFeatureUID != WSS.PWSVisibilityFeatureUid)
		{
			throw new ArgumentOutOfRangeException("projectModeFeatureUID", projectModeFeatureUID, "Invalid project mode feature UID");
		}
		_url = url ?? string.Empty;
		_projectModeFeatureUID = projectModeFeatureUID;
	}
}
