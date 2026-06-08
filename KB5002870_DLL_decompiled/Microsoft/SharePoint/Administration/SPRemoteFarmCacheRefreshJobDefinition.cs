using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("A6BEA975-AFE7-493c-968F-220A0C8A0B01")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPRemoteFarmCacheRefreshJobDefinition : SPJobDefinition
{
	private const string JobName = "job-remote-farm-cache-refresh";

	[Persisted]
	private string m_RemoteFarmConnectionString;

	private SPFarm m_CachedRemoteFarm;

	private bool m_ConnectionFailureLogged;

	public override string Description => SPResource.GetString("SPRemoteFarmCacheRefreshJobDefinitionJobDescription");

	public string RemoteFarmConnectionString => m_RemoteFarmConnectionString;

	private SPFarm RemoteFarm
	{
		get
		{
			SPFarm sPFarm = m_CachedRemoteFarm;
			if (sPFarm == null)
			{
				try
				{
					sPFarm = (m_CachedRemoteFarm = SPFarm.Open(RemoteFarmConnectionString));
					if (m_ConnectionFailureLogged)
					{
						ULSEvent.eventULS7936.Send(SPResource.GetString("RemoteFarmConnectionRestored", SqlSession.GetConnectionStringForLogging(RemoteFarmConnectionString)));
					}
				}
				catch (Exception ex)
				{
					sPFarm = null;
					if (m_ConnectionFailureLogged)
					{
						ULS.SendTraceTag(959734632u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "{0}", SPResource.GetString("UnableToOpenRemoteFarm", SqlSession.GetConnectionStringForLogging(RemoteFarmConnectionString), ex.Message));
					}
					else
					{
						ULSEvent.eventULS7937.Send(SPResource.GetString("UnableToOpenRemoteFarm", SqlSession.GetConnectionStringForLogging(RemoteFarmConnectionString), ex.Message));
						m_ConnectionFailureLogged = true;
					}
				}
				SPCredentialManager.ClearTemporaryStorage();
			}
			return sPFarm;
		}
	}

	public override string DisplayName
	{
		get
		{
			string text2;
			string text = (text2 = string.Empty);
			SPFarm remoteFarm = RemoteFarm;
			if (remoteFarm != null)
			{
				SPConfigurationDatabase configurationDatabase = remoteFarm.ConfigurationDatabase;
				if (configurationDatabase != null)
				{
					text = configurationDatabase.ConnectionString.InitialCatalog;
					text2 = configurationDatabase.ConnectionString.DataSource;
				}
			}
			return SPResource.GetString("RemoteFarmCacheRefreshJobTitle", text, text2);
		}
	}

	public SPRemoteFarmCacheRefreshJobDefinition()
	{
	}

	public SPRemoteFarmCacheRefreshJobDefinition(SPFarm remoteFarm)
		: base(GenerateJobName(remoteFarm.Id), SPFarm.Local.TimerService, null, SPJobLockType.Job)
	{
		base.Schedule = SPSchedule.FromString("every 5 minutes");
		m_RemoteFarmConnectionString = remoteFarm.ConfigurationDatabase.DatabaseConnectionString;
	}

	public static SPRemoteFarmCacheRefreshJobDefinition FindExistingJob(SPFarm remoteFarm)
	{
		if (SPFarm.Local == null)
		{
			return null;
		}
		return SPFarm.Local.TimerService.JobDefinitions.GetValue<SPRemoteFarmCacheRefreshJobDefinition>(GenerateJobName(remoteFarm.Id));
	}

	public override void Execute(Guid targetInstanceId)
	{
		try
		{
			if (!(RemoteFarm == null))
			{
				SPProvisioningAssistant.CreateDirectory(new DirectoryInfo(RemoteFarm.ConfigurationDatabase.CachePath), SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				RemoteFarm.ConfigurationDatabase.RefreshCache();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(959734633u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The following error occured while attempting to refresh the configuration cache for the remote farm, {0}.  {1}", ex.ToString(), SqlSession.GetConnectionStringForLogging(RemoteFarmConnectionString));
		}
	}

	private static string GenerateJobName(Guid farmId)
	{
		return string.Concat("job-remote-farm-cache-refresh (", farmId, ")");
	}
}
