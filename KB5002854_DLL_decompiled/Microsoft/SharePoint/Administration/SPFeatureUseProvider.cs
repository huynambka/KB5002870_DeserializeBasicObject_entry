using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("250f0316-c7a8-4a24-98c3-bd87365caaf4")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPFeatureUseProvider : SPUsageProvider
{
	private const string name = "FeatureUsed";

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("Feature", SqlDbType.NVarChar, 1000),
		new SPColumnDefinition("UserAgent", SqlDbType.NVarChar, 512)
	});

	public override string TableName => "FeatureUsed";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPFeatureUseEntry);

	public override string Description => SPResource.GetString("SPFeatureUseProviderDescription");

	public SPFeatureUseProvider()
	{
	}

	public SPFeatureUseProvider(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = false;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPFeatureUseEntry(value);
	}

	public static void LogFeatureUse(string featureName)
	{
		string userAgent = null;
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			userAgent = current.Request.UserAgent;
		}
		LogFeatureUse(featureName, userAgent);
	}

	public static void LogFeatureUse(string featureName, string userAgent)
	{
		SPUsageManager local = SPUsageManager.Local;
		if (local != null)
		{
			SPFeatureUseEntry sPFeatureUseEntry = new SPFeatureUseEntry();
			sPFeatureUseEntry.FeatureName = featureName;
			sPFeatureUseEntry.UserAgent = userAgent;
			SPFeatureUseEntry usageEntry = sPFeatureUseEntry;
			local.LogUsage(usageEntry);
		}
	}
}
