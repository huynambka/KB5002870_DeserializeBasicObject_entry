using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Manifest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000ABB RID: 2747
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("5CE9BA91-17DD-4E38-AEB3-7E575C8C2CA0")]
	internal sealed class SPGetManifestsJobDefinition : SPJobDefinition
	{
		// Token: 0x170021BB RID: 8635
		// (get) Token: 0x0600747F RID: 29823 RVA: 0x00359B27 File Offset: 0x00357D27
		public override string DisplayName
		{
			get
			{
				return "Manifests List Timer Job";
			}
		}

		// Token: 0x06007480 RID: 29824 RVA: 0x00359B2E File Offset: 0x00357D2E
		public SPGetManifestsJobDefinition()
		{
		}

		// Token: 0x06007481 RID: 29825 RVA: 0x00359B36 File Offset: 0x00357D36
		public SPGetManifestsJobDefinition(string name)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			base.Schedule = SPSchedule.FromString("every 5 minutes between 0 and 59");
		}

		// Token: 0x06007482 RID: 29826 RVA: 0x00359B5C File Offset: 0x00357D5C
		public override void Execute(Guid targetInstanceId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetManifestsJob", TaggingUtilities.ReserveTag(7439178U), TaggingUtilities.ReserveTag(7439179U), TaggingUtilities.ReserveTag(7439180U), SPComponentId.Manifests, SPFeatureId.Manifests_TimerJob, SPOperationId.Manifests_TimerJob_GetManifests, SPLogType.Diagnostic, null))
			{
				string value = SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmId");
				string value2 = SPFarm.Local.InitializationSettings.GetValue<string>("GridFarmLabel");
				if (string.IsNullOrEmpty(value2))
				{
					ULS.SendTraceTag(17846367U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "GridFarmLabel cannot be retrieved on farm [Id={0}]. Fall back to the call without using farm label.", new object[] { SPFarm.Local.Id });
					SPOManifestSynchronizer.RetrieveAndUpdate();
				}
				else
				{
					ULS.SendTraceTag(22053778U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Calling RetrieveAndUpdate for Farm [Id={0}, Label={1}]", new object[] { value, value2 });
					SPOManifestSynchronizer.RetrieveAndUpdate(value, value2);
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0400434B RID: 17227
		internal const string DefaultName = "job-get-manifests";
	}
}
