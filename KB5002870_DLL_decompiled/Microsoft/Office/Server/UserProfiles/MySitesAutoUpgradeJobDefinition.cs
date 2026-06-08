using System;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.UserProfiles;

internal sealed class MySitesAutoUpgradeJobDefinition : Microsoft.Office.Server.UserProfiles.SiteAutoUpgradeJobDefinition
{
	internal const string DefaultSchedule = "daily between 00:00:00 and 02:00:00";

	internal const string JobName = "MySitesAutoUpgrade";

	internal const int MySitesHostTemplateId = 54;

	internal const int MySitesTemplateId = 21;

	public override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override int ExpectedTemplateId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override ExpFeatureId ExperimentFeatureId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override Guid FeatureId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override int TargetVersion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MySitesAutoUpgradeJobDefinition()
	{
	}

	public MySitesAutoUpgradeJobDefinition(SPWebApplication webApplication)
	{
	}

	protected override bool CustomUpgradeCheck(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
