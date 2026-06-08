using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AA5 RID: 2725
	[Guid("A6BEA975-AFE7-493c-968F-220A0C8A0B01")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPRemoteFarmCacheRefreshJobDefinition : SPJobDefinition
	{
		// Token: 0x17002188 RID: 8584
		// (get) Token: 0x060073CF RID: 29647 RVA: 0x00354B6E File Offset: 0x00352D6E
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPRemoteFarmCacheRefreshJobDefinitionJobDescription", new object[0]);
			}
		}

		// Token: 0x17002189 RID: 8585
		// (get) Token: 0x060073D0 RID: 29648 RVA: 0x00354B80 File Offset: 0x00352D80
		public string RemoteFarmConnectionString
		{
			get
			{
				return this.m_RemoteFarmConnectionString;
			}
		}

		// Token: 0x1700218A RID: 8586
		// (get) Token: 0x060073D1 RID: 29649 RVA: 0x00354B88 File Offset: 0x00352D88
		private SPFarm RemoteFarm
		{
			get
			{
				SPFarm spfarm = this.m_CachedRemoteFarm;
				if (spfarm == null)
				{
					try
					{
						spfarm = SPFarm.Open(this.RemoteFarmConnectionString);
						this.m_CachedRemoteFarm = spfarm;
						if (this.m_ConnectionFailureLogged)
						{
							ULSEvent.eventULS7936.Send(SPResource.GetString("RemoteFarmConnectionRestored", new object[] { SqlSession.GetConnectionStringForLogging(this.RemoteFarmConnectionString) }));
						}
					}
					catch (Exception ex)
					{
						spfarm = null;
						if (this.m_ConnectionFailureLogged)
						{
							ULS.SendTraceTag(959734632U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("UnableToOpenRemoteFarm", new object[]
							{
								SqlSession.GetConnectionStringForLogging(this.RemoteFarmConnectionString),
								ex.Message
							}) });
						}
						else
						{
							ULSEvent.eventULS7937.Send(SPResource.GetString("UnableToOpenRemoteFarm", new object[]
							{
								SqlSession.GetConnectionStringForLogging(this.RemoteFarmConnectionString),
								ex.Message
							}));
							this.m_ConnectionFailureLogged = true;
						}
					}
					SPCredentialManager.ClearTemporaryStorage();
				}
				return spfarm;
			}
		}

		// Token: 0x060073D2 RID: 29650 RVA: 0x00354CA4 File Offset: 0x00352EA4
		public SPRemoteFarmCacheRefreshJobDefinition()
		{
		}

		// Token: 0x060073D3 RID: 29651 RVA: 0x00354CAC File Offset: 0x00352EAC
		public SPRemoteFarmCacheRefreshJobDefinition(SPFarm remoteFarm)
			: base(SPRemoteFarmCacheRefreshJobDefinition.GenerateJobName(remoteFarm.Id), SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			base.Schedule = SPSchedule.FromString("every 5 minutes");
			this.m_RemoteFarmConnectionString = remoteFarm.ConfigurationDatabase.DatabaseConnectionString;
		}

		// Token: 0x060073D4 RID: 29652 RVA: 0x00354CEC File Offset: 0x00352EEC
		public static SPRemoteFarmCacheRefreshJobDefinition FindExistingJob(SPFarm remoteFarm)
		{
			if (SPFarm.Local == null)
			{
				return null;
			}
			return SPFarm.Local.TimerService.JobDefinitions.GetValue<SPRemoteFarmCacheRefreshJobDefinition>(SPRemoteFarmCacheRefreshJobDefinition.GenerateJobName(remoteFarm.Id));
		}

		// Token: 0x1700218B RID: 8587
		// (get) Token: 0x060073D5 RID: 29653 RVA: 0x00354D1C File Offset: 0x00352F1C
		public override string DisplayName
		{
			get
			{
				string text2;
				string text = (text2 = string.Empty);
				SPFarm remoteFarm = this.RemoteFarm;
				if (remoteFarm != null)
				{
					SPConfigurationDatabase configurationDatabase = remoteFarm.ConfigurationDatabase;
					if (configurationDatabase != null)
					{
						text2 = configurationDatabase.ConnectionString.InitialCatalog;
						text = configurationDatabase.ConnectionString.DataSource;
					}
				}
				return SPResource.GetString("RemoteFarmCacheRefreshJobTitle", new object[] { text2, text });
			}
		}

		// Token: 0x060073D6 RID: 29654 RVA: 0x00354D88 File Offset: 0x00352F88
		public override void Execute(Guid targetInstanceId)
		{
			try
			{
				if (!(this.RemoteFarm == null))
				{
					SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(this.RemoteFarm.ConfigurationDatabase.CachePath), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
					this.RemoteFarm.ConfigurationDatabase.RefreshCache();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(959734633U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while attempting to refresh the configuration cache for the remote farm, {0}.  {1}", new object[]
				{
					ex.ToString(),
					SqlSession.GetConnectionStringForLogging(this.RemoteFarmConnectionString)
				});
			}
		}

		// Token: 0x060073D7 RID: 29655 RVA: 0x00354E1C File Offset: 0x0035301C
		private static string GenerateJobName(Guid farmId)
		{
			return "job-remote-farm-cache-refresh (" + farmId + ")";
		}

		// Token: 0x040042F8 RID: 17144
		private const string JobName = "job-remote-farm-cache-refresh";

		// Token: 0x040042F9 RID: 17145
		[Persisted]
		private string m_RemoteFarmConnectionString;

		// Token: 0x040042FA RID: 17146
		private SPFarm m_CachedRemoteFarm;

		// Token: 0x040042FB RID: 17147
		private bool m_ConnectionFailureLogged;
	}
}
