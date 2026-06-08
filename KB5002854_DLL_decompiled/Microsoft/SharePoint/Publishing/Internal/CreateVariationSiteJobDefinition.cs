using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[Guid("ca9ff0be-66bc-44da-a721-f8524dd90089")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class CreateVariationSiteJobDefinition : VariationsSpawnJobDefinitionBase
{
	internal static string DefaultTimerJobName => "VariationsCreateSite";

	public override string Description => Resources.GetString("CreateVariationSiteJobDefinitionDescription");

	internal static Guid CreateVariationSiteWorkItemGuid => new Guid("943d4a28-4147-4a73-b4d1-4a9162d4ece2");

	public override string DisplayName => Resources.GetString("TimerCreateVariationSiteJobTitle");

	public override bool EnableBackup => true;

	internal override string JobName => "VariationCreateSites";

	public CreateVariationSiteJobDefinition()
	{
	}

	public CreateVariationSiteJobDefinition(SPWebApplication webApp)
		: base(DefaultTimerJobName, webApp)
	{
	}

	public override Guid WorkItemType()
	{
		return CreateVariationSiteWorkItemGuid;
	}

	protected override void PerformVariationsSpawn(SPWorkItem workItem, SPWeb currentWeb, CachedVariationSettings variationSettings)
	{
		ULS.SendTraceTag(74653u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Create Variation Site job definition is obsolete. Work item will not perform any actions");
	}
}
