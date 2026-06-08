using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Project.Server.Library;

public class ProjectDetailPages
{
	[ClientCallableType(ServerTypeId = "196869D3-DE28-4664-AD62-9699E6B2B3C2", Name = "ProjectDetailPageType")]
	public enum PageType
	{
		None,
		ProjectDefault,
		NewProject,
		WorkflowStatus
	}

	internal enum PDPLinkType
	{
		EPT = 1,
		StageStatus,
		StagePage
	}

	public const string ProjectDetailPagesRootUrl = "Project Detail Pages";

	public static readonly Guid PROJECT_DETAIL_PAGES_FEATURE_UID = new Guid("6B47869C-FE8F-42FA-96D2-97FFCE6D3FDD");

	public static readonly Guid PDP_SESSION_GUID = new Guid("A362C35B-D6EE-4303-97F2-C23F80C60DA3");
}
