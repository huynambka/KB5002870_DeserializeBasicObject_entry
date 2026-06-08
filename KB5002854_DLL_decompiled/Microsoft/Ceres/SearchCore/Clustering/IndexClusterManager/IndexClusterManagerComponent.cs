using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.AdminService;
using Microsoft.Ceres.CoreServices.Configuration;
using Microsoft.Ceres.CoreServices.InternalServices.Clustering;
using Microsoft.Ceres.CoreServices.InternalServices.SystemManager;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.HealthCheck;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Services.SystemManager.Constellation;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.IndexController;
using Microsoft.Ceres.SearchCore.Services.Schema;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusterManager;

public sealed class IndexClusterManagerComponent : AbstractManageableCoreClient
{
	private sealed class ClusterMonitorService : IClusterMonitor
	{
		private readonly Action primaryChanged;

		public ClusterMonitorService(Action primaryChanged)
		{
			this.primaryChanged = primaryChanged;
		}

		public void OnQuorum()
		{
		}

		public void OnQuorumLost()
		{
		}

		public void OnPrimary(string member)
		{
			primaryChanged();
		}

		public void OnSecondary(string member)
		{
		}
	}

	private static readonly LogContext log = new LogContext(typeof(IndexClusterManagerComponent));

	private readonly IndexClusterManagerService indexClusterManagerService;

	private readonly ClusterStateReplicationStatusStorage replicationStore;

	private IndexClusterManagementAgent managementAgent;

	private ISystemManager systemManager;

	private IBasicAdminService adminService;

	private readonly object clusterMonitorMutex = new object();

	private readonly object adminServiceMutex = new object();

	private bool isEnabled;

	private bool isActive;

	private readonly IClusterMonitor clusterMonitor;

	private readonly DefaultClusteringPolicyConfig clusteringConfig = new DefaultClusteringPolicyConfig();

	public override Type ConfigurationType => typeof(IClusterManagerConfiguration);

	[Injected(Internal = true, Optional = false)]
	public ISystemManager SystemManager
	{
		get
		{
			lock (clusterMonitorMutex)
			{
				return systemManager;
			}
		}
		set
		{
			lock (clusterMonitorMutex)
			{
				LoggingUtils.LogInject(log, (object)value, "SystemManager", (string)null);
				systemManager = value;
			}
		}
	}

	[Injected(Internal = true, Optional = false)]
	public IBasicAdminService AdminService
	{
		get
		{
			lock (adminServiceMutex)
			{
				return adminService;
			}
		}
		set
		{
			lock (adminServiceMutex)
			{
				LoggingUtils.LogInject(log, (object)value, "AdminService", (string)null);
				adminService = value;
			}
		}
	}

	[Injected]
	public IClustering Clustering { get; set; }

	[Injected(Optional = true)]
	public ISchemaCatalog SchemaCatalog
	{
		set
		{
			LoggingUtils.LogInject(log, (object)value, "SchemaCatalog", (string)null);
			clusteringConfig.SchemaCatalog = value;
		}
	}

	public IndexClusterManagerComponent()
	{
		replicationStore = new ClusterStateReplicationStatusStorage(MaybeReconfigureReplicationStatus);
		clusterMonitor = (IClusterMonitor)(object)new ClusterMonitorService(ClusterStateChanged);
		indexClusterManagerService = new IndexClusterManagerService((IClusterReplicationStatusStorage)(object)replicationStore, new DefaultClusterStateWorkerManager(), clusteringConfig);
	}

	public void SetClusterCheckSleepTime(TimeSpan timeout)
	{
		indexClusterManagerService.ClusterCheckSleepTime = timeout;
	}

	internal void SetWorkerTimeOuts(TimeSpan sleepTime, TimeSpan waitForSeedingStarted, TimeSpan waitForSeedingEnded)
	{
		indexClusterManagerService.SetWorkerTimeOuts(sleepTime, waitForSeedingStarted, waitForSeedingEnded);
	}

	public override void Readying()
	{
		indexClusterManagerService.ThreadManager = (IThreadManager)(object)((AbstractContainerManaged)this).Manager;
	}

	public override void Activating()
	{
		ULS.SendTraceTag(2397962u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("ClusterManager activating.", new object[0]));
		lock (clusterMonitorMutex)
		{
			Clustering.Connect("SystemManager", clusterMonitor);
			isActive = true;
			SynchronizeState();
		}
	}

	public override void Deactivating()
	{
		ULS.SendTraceTag(2397963u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("ClusterManager deactivating.", new object[0]));
		lock (clusterMonitorMutex)
		{
			isActive = false;
			SynchronizeState();
		}
	}

	private void ClusterStateChanged()
	{
		lock (clusterMonitorMutex)
		{
			SynchronizeState();
		}
	}

	private bool ShouldBeEnabled()
	{
		if (isActive)
		{
			return systemManager.Primary;
		}
		return false;
	}

	private void SynchronizeState()
	{
		bool flag = ShouldBeEnabled();
		if (flag && !isEnabled)
		{
			Enable();
		}
		else if (!flag && isEnabled)
		{
			Disable();
		}
	}

	private void Disable()
	{
		ULS.SendTraceTag(2397964u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Disabling cluster manager", new object[0]));
		((AbstractManageableCoreClient)this).UnregisterManagementAgent((IManagementAgent)(object)managementAgent);
		managementAgent = null;
		indexClusterManagerService.Deactivate();
		isEnabled = false;
	}

	private void Enable()
	{
		ULS.SendTraceTag(2397965u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Enabling cluster manager", new object[0]));
		managementAgent = new IndexClusterManagementAgent(indexClusterManagerService);
		((AbstractManageableCoreClient)this).RegisterManagementAgent((IManagementAgent)(object)managementAgent);
		indexClusterManagerService.Activate();
		isEnabled = true;
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		if (newConfiguration is IClusterManagerConfiguration clusterManagerConfiguration)
		{
			replicationStore.Configure(clusterManagerConfiguration.ReplicationStatus);
		}
	}

	private void MaybeReconfigureReplicationStatus(IEnumerable<ClusterReplicationStateConfig> config)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		IBasicAdminService val = AdminService;
		if (val != null)
		{
			try
			{
				if (val.IsPendingReconfiguration)
				{
					ULS.SendTraceTag(2397966u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Not configuring, there is a config pending, please retry.", new object[0]));
				}
				else
				{
					val.SetAppConfiguration("IndexClustering", (IEnumerable<NodeChart>)new List<NodeChart>(), new NodeDeployOptions(), ((ILazyValue)((AbstractNamedChart)((IComponentManagerCommon)((AbstractContainerManaged)this).Manager).ComponentChart).Name).Expression, (object)ConfigProxy.Wrap<IClusterManagerConfiguration>((IDictionary<string, object>)new Dictionary<string, object> { 
					{
						"ReplicationStatus",
						config.Select((ClusterReplicationStateConfig c) => c.Config).ToArray()
					} }, (IDictionary<string, object>)new Dictionary<string, object>()), (IEnumerable<string>)new string[1] { ((ILazyValue)((AbstractNamedChart)((IComponentManagerCommon)((AbstractContainerManaged)this).Manager).ComponentChart).Name).Expression });
					val.UpdateConfiguration();
				}
				return;
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(2397967u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Could not update configuration, please retry.", (Exception)ex));
				return;
			}
		}
		ULS.SendTraceTag(2397968u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Not configuring there is no admin service, please retry.", new object[0]));
	}

	[Injected(Internal = false, Optional = true, Multiple = true, Retracted = "RemoveClusterMember")]
	public void AddClusterMember(IClusterMember managed, IServiceProperties properties)
	{
		Verify.NotNull<IServiceProperties>(properties);
		Verify.NotNull<IClusterMember>(managed);
		string text = ((IDictionary<string, object>)properties)[IndexClusteringProperties.ClusterName] as string;
		string indexSystemName = ((IDictionary<string, object>)properties)[IndexClusteringProperties.IndexSystemName] as string;
		string text2 = ((IDictionary<string, object>)properties)[IndexClusteringProperties.MemberName] as string;
		LoggingUtils.LogInject(log, (object)managed, "ClusterMember", string.Format(CultureInfo.InvariantCulture, "ClusterManager with cluster {0} and member {1}", new object[2] { text, text2 }));
		indexClusterManagerService.JoinCluster(text, indexSystemName, text2, managed);
	}

	public void RemoveClusterMember(IClusterMember managed, IServiceProperties properties)
	{
		Verify.NotNull<IServiceProperties>(properties);
		Verify.NotNull<IClusterMember>(managed);
		string text = ((IDictionary<string, object>)properties)[IndexClusteringProperties.ClusterName] as string;
		string text2 = ((IDictionary<string, object>)properties)[IndexClusteringProperties.MemberName] as string;
		LoggingUtils.LogRetract(log, (object)managed, "ClusterMember", string.Format(CultureInfo.InvariantCulture, "ClusterManager with cluster {0} and member {1}", new object[2] { text, text2 }));
		indexClusterManagerService.LeaveCluster(text, new KeyValuePair<string, IClusterMember>[1]
		{
			new KeyValuePair<string, IClusterMember>(text2, managed)
		});
	}

	[Exposed(External = false)]
	public IIndexClusterManagerService GetClusterManagerService()
	{
		return (IIndexClusterManagerService)(object)indexClusterManagerService;
	}

	[Exposed(External = false)]
	public IComponentHealthService GetComponentHealthService()
	{
		return (IComponentHealthService)(object)indexClusterManagerService;
	}
}
