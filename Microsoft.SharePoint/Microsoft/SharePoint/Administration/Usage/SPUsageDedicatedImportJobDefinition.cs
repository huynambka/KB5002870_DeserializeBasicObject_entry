using System;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000C12 RID: 3090
	internal abstract class SPUsageDedicatedImportJobDefinition : SPJobDefinition
	{
		// Token: 0x170027B4 RID: 10164
		// (get) Token: 0x0600854F RID: 34127
		public abstract string UsageProviderTableName { get; }

		// Token: 0x06008550 RID: 34128 RVA: 0x003B6488 File Offset: 0x003B4688
		protected SPUsageDedicatedImportJobDefinition()
		{
		}

		// Token: 0x06008551 RID: 34129 RVA: 0x003B6490 File Offset: 0x003B4690
		protected SPUsageDedicatedImportJobDefinition(string DefaultJobName, SPUsageService service)
			: base(DefaultJobName, service, null, SPJobLockType.None)
		{
			base.Schedule = new SPMinuteSchedule
			{
				Interval = 1,
				BeginSecond = 37
			};
		}

		// Token: 0x06008552 RID: 34130 RVA: 0x003B64C4 File Offset: 0x003B46C4
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(17319520U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin {0} usage service data import job.", new object[] { this.UsageProviderTableName });
			SPUsageServiceInstance serviceInstance = SPUsageServiceInstance.GetServiceInstance(SPServer.Local);
			if (null == serviceInstance)
			{
				ULS.SendTraceTag(17319521U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping {0} usage log import on server '{1}' because the Usage Service is not provisioned on this server.", new object[]
				{
					this.UsageProviderTableName,
					Environment.MachineName
				});
				ULSEvent.eventWSSUsageWarning_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to find the Usage Service running on {0}. Ensure that this service has been started on this server using the Monitoring->Usage Logging page in the SharePoint Central Administration site.", new object[] { Environment.MachineName }));
				return;
			}
			if (SPUsageImportJobDefinition.ExcludedProviders != null && SPUsageImportJobDefinition.ExcludedProviders.Contains(this.UsageProviderTableName))
			{
				ULS.SendTraceTag(17319522U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Found {0} provider in the ExcludedProviders List in SPUsageImportJobDefinition", new object[] { this.UsageProviderTableName });
				SPUsageManager child = SPFarm.Local.GetChild<SPUsageManager>();
				SPUsageLogImporter spusageLogImporter = new SPUsageLogImporter();
				string text = child.UsageLogDir + "\\" + this.UsageProviderTableName;
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				if (directoryInfo.Exists)
				{
					spusageLogImporter.ImportUsageData(child, directoryInfo);
				}
				else
				{
					ULS.SendTraceTag(17319523U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not find path {0}", new object[] { text });
				}
				ULS.SendTraceTag(17319553U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service log import for {0}", new object[] { this.UsageProviderTableName });
				return;
			}
			ULS.SendTraceTag(17319554U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not find {0} provider in the ExcludedProviders List in SPUsageImportJobDefinition", new object[] { this.UsageProviderTableName });
		}
	}
}
