using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Usage;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C17 RID: 3095
	[Guid("705be74a-a0a3-4757-b54b-50b6acf9b87a")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPUsageImportJobDefinition : SPJobDefinition
	{
		// Token: 0x170027BA RID: 10170
		// (get) Token: 0x0600856F RID: 34159 RVA: 0x003B723B File Offset: 0x003B543B
		internal static List<string> ExcludedProviders
		{
			get
			{
				if (SPUsageImportJobDefinition.excludedProviders == null)
				{
					SPUsageImportJobDefinition.excludedProviders = new List<string>();
				}
				return SPUsageImportJobDefinition.excludedProviders;
			}
		}

		// Token: 0x170027BB RID: 10171
		// (get) Token: 0x06008570 RID: 34160 RVA: 0x003B7253 File Offset: 0x003B5453
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPUsageImportJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x170027BC RID: 10172
		// (get) Token: 0x06008571 RID: 34161 RVA: 0x003B7265 File Offset: 0x003B5465
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPUsageImportJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x170027BD RID: 10173
		// (get) Token: 0x06008572 RID: 34162 RVA: 0x003B7277 File Offset: 0x003B5477
		public static string DefaultJobName
		{
			get
			{
				return SPUsageImportJobDefinition.s_defaultJobName;
			}
		}

		// Token: 0x06008573 RID: 34163 RVA: 0x003B727E File Offset: 0x003B547E
		public SPUsageImportJobDefinition()
		{
		}

		// Token: 0x06008574 RID: 34164 RVA: 0x003B7288 File Offset: 0x003B5488
		public SPUsageImportJobDefinition(SPUsageService service)
			: base(SPUsageImportJobDefinition.DefaultJobName, service, null, SPJobLockType.None)
		{
			base.Schedule = new SPMinuteSchedule
			{
				Interval = 5,
				BeginSecond = 37
			};
		}

		// Token: 0x06008575 RID: 34165 RVA: 0x003B72C0 File Offset: 0x003B54C0
		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(943010165U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Begin usage service data import job.");
			this.Ensure();
			SPUsageServiceInstance serviceInstance = SPUsageServiceInstance.GetServiceInstance(SPServer.Local);
			if (null == serviceInstance)
			{
				ULS.SendTraceTag(943010166U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Skipping usage log import on server '{0}' because the Usage Service is not provisioned on this server.", new object[] { Environment.MachineName });
				ULSEvent.eventWSSUsageWarning_ss.Send(string.Format(CultureInfo.InvariantCulture, "Unable to find the Usage Service running on {0}. Ensure that this service has been started on this server using the Monitoring->Usage Logging page in the SharePoint Central Administration site.", new object[] { Environment.MachineName }));
				return;
			}
			serviceInstance.UsageLogImporter.ImportUsageData(SPUsageImportJobDefinition.ExcludedProviders);
			ULS.SendTraceTag(943010167U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "End usage service data import job.");
		}

		// Token: 0x06008576 RID: 34166 RVA: 0x003B7374 File Offset: 0x003B5574
		private void SetExcludedProvidersRuntime()
		{
			SPUsageService local = SPUsageService.Local;
			if (local != null)
			{
				SPUsageImportJobDefinition.excludedProviders = new List<string>();
				foreach (SPJobDefinition spjobDefinition in local.JobDefinitions)
				{
					if (spjobDefinition.GetType().IsSubclassOf(typeof(SPUsageDedicatedImportJobDefinition)))
					{
						if (!spjobDefinition.IsDisabled)
						{
							string usageProviderTableName = ((SPUsageDedicatedImportJobDefinition)spjobDefinition).UsageProviderTableName;
							SPUsageImportJobDefinition.excludedProviders.Add(usageProviderTableName);
							ULS.SendTraceTag(17319555U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Added {0} from {1} to excluded providers list from job", new object[] { usageProviderTableName, spjobDefinition.Title });
						}
						else
						{
							ULS.SendTraceTag(17319556U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Found {0} but was not enabled so not adding to excluded providers list", new object[] { spjobDefinition.Title });
						}
					}
				}
				SPUsageImportJobDefinition.excludedProviders.Add("SPSecuredUnifiedAuditEntry");
			}
		}

		// Token: 0x06008577 RID: 34167 RVA: 0x003B747C File Offset: 0x003B567C
		private void Ensure()
		{
			if (!SPUsageImportJobDefinition.s_Initialized)
			{
				this.SetExcludedProvidersRuntime();
				SPUsageImportJobDefinition.s_Initialized = true;
			}
		}

		// Token: 0x04004ACC RID: 19148
		private static string s_defaultJobName = "job-usage-log-file-import";

		// Token: 0x04004ACD RID: 19149
		private static bool s_Initialized = false;

		// Token: 0x04004ACE RID: 19150
		private static List<string> excludedProviders = null;
	}
}
