using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.UserProfiles;

internal sealed class MySiteHostAutoUpgradeJobDefinition : Microsoft.Office.Server.UserProfiles.SiteAutoUpgradeJobDefinition
{
	internal const string DefaultSchedule = "daily between 22:00:00 and 23:59:00";

	internal const string JobName = "MySiteHostAutoUpgrade";

	internal const int MySitesHostTemplateId = 54;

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

	public MySiteHostAutoUpgradeJobDefinition()
	{
	}

	public MySiteHostAutoUpgradeJobDefinition(SPWebApplication webApplication)
	{
	}

	protected override bool CustomUpgradeCheck(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool FileReplaceCheck(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
