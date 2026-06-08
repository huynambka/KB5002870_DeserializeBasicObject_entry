using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B4C RID: 2892
	[Guid("6E6CD7A0-736B-437B-A1CA-DCF0EAEA84D0")]
	internal sealed class SPIisWebServiceSettingsJobDefinition : SPAdministrationServiceJobDefinition
	{
		// Token: 0x06007BB3 RID: 31667 RVA: 0x0038D499 File Offset: 0x0038B699
		public SPIisWebServiceSettingsJobDefinition()
		{
		}

		// Token: 0x06007BB4 RID: 31668 RVA: 0x0038D4A1 File Offset: 0x0038B6A1
		private SPIisWebServiceSettingsJobDefinition(string name, SPService parentService, SPIisWebServiceSettings iisWebServiceSettings)
			: base(name, parentService, null, SPJobLockType.None)
		{
			if (null == iisWebServiceSettings)
			{
				throw new ArgumentNullException("iisWebServiceSettings");
			}
			this.m_IisWebServiceSettings = iisWebServiceSettings;
		}

		// Token: 0x170023FB RID: 9211
		// (get) Token: 0x06007BB5 RID: 31669 RVA: 0x0038D4C8 File Offset: 0x0038B6C8
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceSettingsJobTitle", new object[0]);
			}
		}

		// Token: 0x170023FC RID: 9212
		// (get) Token: 0x06007BB6 RID: 31670 RVA: 0x0038D4DA File Offset: 0x0038B6DA
		public override string Description
		{
			get
			{
				return SPResource.GetString("WebSvc_IisWebServiceSettingsJobDescription", new object[0]);
			}
		}

		// Token: 0x06007BB7 RID: 31671 RVA: 0x0038D4EC File Offset: 0x0038B6EC
		public static void ScheduleNowAndWait(SPIisWebServiceSettings iisWebServiceSettings)
		{
			ULS.SendTraceTag(1718039668U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Scheduling iis web service settings provisioning job.");
			SPJobDefinition spjobDefinition = SPIisWebServiceSettingsJobDefinition.ScheduleNow(iisWebServiceSettings);
			if (null != spjobDefinition && !SPManager.PeekIsUpgradeRunning())
			{
				ULS.SendTraceTag(1718039669U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Waiting for iis web service settings provisioning job to complete.");
				spjobDefinition.WaitForCompletion(TimeSpan.FromMinutes(30.0));
				ULS.SendTraceTag(1718039670U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Completed waiting for the iis web service settings provisioning job to complete.");
			}
		}

		// Token: 0x06007BB8 RID: 31672 RVA: 0x0038D568 File Offset: 0x0038B768
		public static SPJobDefinition ScheduleNow(SPIisWebServiceSettings iisWebServiceSettings)
		{
			if (null == iisWebServiceSettings)
			{
				throw new ArgumentNullException("iisWebServiceSettings");
			}
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				return null;
			}
			SPService timerService = local.TimerService;
			if (null == timerService)
			{
				return null;
			}
			string jobName = SPIisWebServiceSettingsJobDefinition.GetJobName(iisWebServiceSettings);
			SPIisWebServiceSettingsJobDefinition spiisWebServiceSettingsJobDefinition = timerService.JobDefinitions.GetValue<SPIisWebServiceSettingsJobDefinition>(jobName);
			if (null != spiisWebServiceSettingsJobDefinition)
			{
				try
				{
					spiisWebServiceSettingsJobDefinition.Delete();
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(1681078113U, ULSCat.msoulscat_WSS_Topology, ex, "Ignoring failure to delete prior IIS Web Service Settings job '{0}'", new object[] { jobName });
				}
			}
			spiisWebServiceSettingsJobDefinition = new SPIisWebServiceSettingsJobDefinition(jobName, timerService, iisWebServiceSettings);
			spiisWebServiceSettingsJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			spiisWebServiceSettingsJobDefinition.Update(true);
			return spiisWebServiceSettingsJobDefinition;
		}

		// Token: 0x06007BB9 RID: 31673 RVA: 0x0038D62C File Offset: 0x0038B82C
		private static string GetJobName(SPIisWebServiceSettings iisWebServiceSettings)
		{
			if (null == iisWebServiceSettings)
			{
				throw new ArgumentNullException("iisWebServiceSettings");
			}
			return iisWebServiceSettings.Id.ToString();
		}

		// Token: 0x06007BBA RID: 31674 RVA: 0x0038D664 File Offset: 0x0038B864
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				SPIisWebServiceSettingsJobDefinition.ExecuteLocal(this.m_IisWebServiceSettings);
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSJobExecutionFailed.Send(this.DisplayName, base.Id.ToString(), ex.Message);
				ULS.SendExceptionTag(1681078116U, ULSCat.msoulscat_WSS_Topology, ex);
				throw;
			}
		}

		// Token: 0x06007BBB RID: 31675 RVA: 0x0038D6CC File Offset: 0x0038B8CC
		internal static void ExecuteLocal(SPIisWebServiceSettings settings)
		{
			ULS.SendTraceTag(1681078114U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Updating local IIS web service site settings");
			lock (SPIisWebServiceSettingsJobDefinition.s_SynchronizationLock)
			{
				settings.UpdateLocal();
			}
		}

		// Token: 0x040045B9 RID: 17849
		[Persisted]
		private SPIisWebServiceSettings m_IisWebServiceSettings;

		// Token: 0x040045BA RID: 17850
		private static readonly object s_SynchronizationLock = new object();
	}
}
