using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.5.0")]
internal class UpgradeDiagnosticsServiceInstances : SPServerAction
{
	private const int WSSv3LogsToKeepDefault = 96;

	private const int s_DaysToKeepLogsMin = 1;

	private const int s_DaysToKeepLogsMax = 366;

	public override string Description => "Upgrade the diagnostics service.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2458452u, "Upgrading SPDiagnosticsService.");
		base.Log.InfoTag(2458453u, "Getting upgraded SPServer object.");
		SPServer sPServer = base.UpgradableObject as SPServer;
		SPFarm farm = sPServer.Farm;
		SPDiagnosticsService value = farm.Services.GetValue<SPDiagnosticsService>();
		if (null == value)
		{
			throw new SPUpgradeException("Can't create upgrade diagnosticsService because SPDiagnosticsService from farm is null.");
		}
		bool flag = false;
		if (value.LogsToKeepInternal != 96)
		{
			int num = (int)Math.Ceiling((double)(value.LogsToKeepInternal * value.LogCutInterval) / 1440.0);
			if (num > 1 && num < 366)
			{
				base.Log.InfoTag(2458454u, "Setting SPDiagnosticsService DaysToKeepLogs to " + num + ".");
				value.DaysToKeepLogs = num;
				flag = true;
			}
			else
			{
				base.Log.InfoTag(2458455u, "Invalid LogsToKeep setting in SPDiagnosticsService is ignored. (" + value.LogsToKeepInternal + ").");
			}
		}
		string text = "\\Web Server Extensions\\" + SPConstant.WSSv3StartBuildVersion.Major.ToString(CultureInfo.InvariantCulture) + "\\LOGS";
		string logLocation = value.LogLocation;
		int num2 = logLocation.IndexOf(text, StringComparison.OrdinalIgnoreCase);
		if (num2 >= 0)
		{
			string text2 = "\\Web Server Extensions\\16\\LOGS";
			string text3 = logLocation.Substring(0, num2) + text2 + logLocation.Substring(num2 + text.Length);
			base.Log.InfoTag(2458456u, "Setting SPDiagnosticsService's LogLocation to " + text3 + ".");
			value.LogLocation = text3;
			flag = true;
		}
		if (value.Properties != null)
		{
			base.Log.InfoTag(2458457u, "Clearing category throttle settings of previous version.");
			value.Properties.Clear();
			flag = true;
		}
		if (flag)
		{
			base.Log.InfoTag(2458458u, "Updating SPDiagnosticsService.");
			value.Update();
		}
		base.Log.InfoTag(2458459u, "Provisioning SPDiagnosticsService.");
		value.Provision();
		base.Log.InfoTag(2458460u, "SPDiagnosticsService has been upgraded.");
	}
}
