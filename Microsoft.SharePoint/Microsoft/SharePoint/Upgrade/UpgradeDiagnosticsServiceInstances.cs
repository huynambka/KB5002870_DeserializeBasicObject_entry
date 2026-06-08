using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DB RID: 13019
	[TargetSchemaVersion("4.0.5.0")]
	internal class UpgradeDiagnosticsServiceInstances : SPServerAction
	{
		// Token: 0x17009E74 RID: 40564
		// (get) Token: 0x0601EAB9 RID: 125625 RVA: 0x00A8A022 File Offset: 0x00A88222
		public override string Description
		{
			get
			{
				return "Upgrade the diagnostics service.";
			}
		}

		// Token: 0x0601EABA RID: 125626 RVA: 0x00A8A02C File Offset: 0x00A8822C
		public override void Upgrade()
		{
			base.Log.InfoTag(2458452U, "Upgrading SPDiagnosticsService.");
			base.Log.InfoTag(2458453U, "Getting upgraded SPServer object.");
			SPServer spserver = base.UpgradableObject as SPServer;
			SPFarm farm = spserver.Farm;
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
					base.Log.InfoTag(2458454U, "Setting SPDiagnosticsService DaysToKeepLogs to " + num + ".");
					value.DaysToKeepLogs = num;
					flag = true;
				}
				else
				{
					base.Log.InfoTag(2458455U, "Invalid LogsToKeep setting in SPDiagnosticsService is ignored. (" + value.LogsToKeepInternal + ").");
				}
			}
			string text = "\\Web Server Extensions\\" + SPConstant.WSSv3StartBuildVersion.Major.ToString(CultureInfo.InvariantCulture) + "\\LOGS";
			string logLocation = value.LogLocation;
			int num2 = logLocation.IndexOf(text, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0)
			{
				string text2 = "\\Web Server Extensions\\16\\LOGS";
				string text3 = logLocation.Substring(0, num2) + text2 + logLocation.Substring(num2 + text.Length);
				base.Log.InfoTag(2458456U, "Setting SPDiagnosticsService's LogLocation to " + text3 + ".");
				value.LogLocation = text3;
				flag = true;
			}
			if (value.Properties != null)
			{
				base.Log.InfoTag(2458457U, "Clearing category throttle settings of previous version.");
				value.Properties.Clear();
				flag = true;
			}
			if (flag)
			{
				base.Log.InfoTag(2458458U, "Updating SPDiagnosticsService.");
				value.Update();
			}
			base.Log.InfoTag(2458459U, "Provisioning SPDiagnosticsService.");
			value.Provision();
			base.Log.InfoTag(2458460U, "SPDiagnosticsService has been upgraded.");
		}

		// Token: 0x0401938D RID: 103309
		private const int WSSv3LogsToKeepDefault = 96;

		// Token: 0x0401938E RID: 103310
		private const int s_DaysToKeepLogsMin = 1;

		// Token: 0x0401938F RID: 103311
		private const int s_DaysToKeepLogsMax = 366;
	}
}
