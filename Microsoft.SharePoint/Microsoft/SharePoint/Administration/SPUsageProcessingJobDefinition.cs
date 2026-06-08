using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C2D RID: 3117
	[Guid("485337aa-cc0c-4a47-9f89-9caf75a3e99b")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageProcessingJobDefinition : SPJobDefinition
	{
		// Token: 0x170027CE RID: 10190
		// (get) Token: 0x060085E9 RID: 34281 RVA: 0x003BA399 File Offset: 0x003B8599
		public static string DefaultJobName
		{
			get
			{
				return SPUsageProcessingJobDefinition.s_defaultJobName;
			}
		}

		// Token: 0x060085EA RID: 34282 RVA: 0x003BA3A0 File Offset: 0x003B85A0
		public SPUsageProcessingJobDefinition()
		{
		}

		// Token: 0x060085EB RID: 34283 RVA: 0x003BA3A8 File Offset: 0x003B85A8
		public SPUsageProcessingJobDefinition(SPUsageService service)
			: base(SPUsageProcessingJobDefinition.DefaultJobName, service, null, SPJobLockType.Job)
		{
			base.Schedule = SPSchedule.FromString("daily between 01:00:00 and 03:00:00");
		}

		// Token: 0x170027CF RID: 10191
		// (get) Token: 0x060085EC RID: 34284 RVA: 0x003BA3C8 File Offset: 0x003B85C8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPUsageProcessingJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x170027D0 RID: 10192
		// (get) Token: 0x060085ED RID: 34285 RVA: 0x003BA3DA File Offset: 0x003B85DA
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageProcessingJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x060085EE RID: 34286 RVA: 0x003BA3EC File Offset: 0x003B85EC
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(943010659U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service processing job.");
			SPServiceApplicationProxyGroup @default = SPServiceApplicationProxyGroup.Default;
			if (@default == null)
			{
				ULS.SendTraceTag(943010660U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage data processing because there is no usage service proxy provisioned on this farm.");
				return;
			}
			foreach (SPServiceApplicationProxy spserviceApplicationProxy in @default.Proxies)
			{
				SPUsageApplicationProxy spusageApplicationProxy = spserviceApplicationProxy as SPUsageApplicationProxy;
				if (!(spusageApplicationProxy == null))
				{
					spusageApplicationProxy.UsageDataProcessor.ProcessImportData();
					DateTime dateTime = DateTime.MinValue;
					if (spusageApplicationProxy.Properties.ContainsKey("LastTruncationDate"))
					{
						object obj = spusageApplicationProxy.Properties["LastTruncationDate"];
						if (obj is long)
						{
							dateTime = DateTime.FromBinary((long)obj);
						}
					}
					if (DateTime.Today > dateTime)
					{
						ULS.SendTraceTag(943010661U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage data expiration.");
						spusageApplicationProxy.UsageDataProcessor.TruncateUsageData();
						ULS.SendTraceTag(943010662U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Updating last usage data expiration run date to today.");
						spusageApplicationProxy.Properties["LastTruncationDate"] = DateTime.Today.ToBinary();
						spusageApplicationProxy.Update();
						ULS.SendTraceTag(943010663U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Completed usage data expiration.");
					}
				}
			}
			ULS.SendTraceTag(943010664U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service processing job.");
		}

		// Token: 0x04004B61 RID: 19297
		internal const string DefaultJobSchedule = "daily between 01:00:00 and 03:00:00";

		// Token: 0x04004B62 RID: 19298
		private const string LastTruncationDateKey = "LastTruncationDate";

		// Token: 0x04004B63 RID: 19299
		private static string s_defaultJobName = "job-usage-log-file-processing";
	}
}
