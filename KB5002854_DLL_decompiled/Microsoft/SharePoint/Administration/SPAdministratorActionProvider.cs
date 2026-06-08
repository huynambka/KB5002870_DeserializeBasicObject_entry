using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("0E82641E-4C17-416D-AD88-6C1A37C0F567")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAdministratorActionProvider : SPUsageProvider
{
	private const string name = "AdministrativeActions";

	private readonly Lazy<List<SPColumnDefinition>> columns = new Lazy<List<SPColumnDefinition>>(() => new List<SPColumnDefinition>(1)
	{
		new SPColumnDefinition("Action", SqlDbType.NVarChar, 100),
		new SPColumnDefinition("Target", SqlDbType.NVarChar, 100),
		new SPColumnDefinition("Details", SqlDbType.NVarChar, 512)
	});

	public override string TableName => "AdministrativeActions";

	public override IList<SPColumnDefinition> Columns => columns.Value;

	public override Type UsageEntryType => typeof(SPAdministratorActionEntry);

	public override string Description => SPResource.GetString("SPAdministratorActionProviderDescription");

	public SPAdministratorActionProvider()
	{
	}

	public SPAdministratorActionProvider(SPFarm farm)
		: base(farm)
	{
		UsageDatabaseEnabled = true;
	}

	public override SPUsageEntry ParseLogFileEntry(object[] value)
	{
		return new SPAdministratorActionEntry(value);
	}

	public static void LogAdministratorAction(string action, string target, Dictionary<string, string> details)
	{
		if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPAdministratorActionUsage))
		{
			details?.Clear();
			return;
		}
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				string details2 = "{}";
				if (details != null)
				{
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					details2 = javaScriptSerializer.Serialize(details);
				}
				SPAdministratorActionEntry usageEntry = new SPAdministratorActionEntry(action, target, details2);
				if (!local.LogUsage(usageEntry))
				{
					ULS.SendTraceTag(19141059u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Unable to write Admin Action usage entry.");
				}
			}
			details?.Clear();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19141060u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An exception occurred while writing a SPAdministratorAction usage entry.  Exception details: {0}", ex.ToString());
		}
	}

	public static void LogAdministratorAction(string action, string target)
	{
		LogAdministratorAction(action, target, null);
	}
}
