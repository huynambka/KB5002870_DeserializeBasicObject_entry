using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectSiteConfigurationInfo
{
	public Guid CurrentWssServerUid { get; set; }

	public string NormalizedSPWebUrl { get; set; }

	public string OwnerUserName { get; set; }

	public bool ShouldAddUserToSubWeb { get; set; }

	public bool SPWebExists { get; set; }

	public string SPWebName { get; set; }

	public int WebTemplateLcid { get; set; }

	public string WebTemplateName { get; set; }

	public string WssWorkspaceUrl { get; set; }
}
