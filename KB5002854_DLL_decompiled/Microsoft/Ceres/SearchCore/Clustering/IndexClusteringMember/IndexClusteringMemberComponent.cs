using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Configuration;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Admin.Clustering;
using Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember.ProgressTracking;
using Microsoft.Ceres.SearchCore.Seeding.Io;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Indexes;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;
using Microsoft.Ceres.SearchCore.Utils.Storage;

namespace Microsoft.Ceres.SearchCore.Clustering.IndexClusteringMember;

public sealed class IndexClusteringMemberComponent : AbstractManageableCoreClient, IIndexSystemComponent
{
	private sealed class ClusterStateMutex
	{
	}

	private sealed class Mutex
	{
	}

	private sealed class ServicePropertyUpdater : AbstractWorker
	{
		private readonly IComponentManager manager;

		private readonly ClusterState clusterState;

		private readonly string indexSystem;

		private readonly string indexCell;

		public ServicePropertyUpdater(IComponentManager manager, ClusterState clusterState, string indexSystem, string indexCell)
			: base("Property updater", false)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			this.manager = manager;
			this.clusterState = clusterState;
			this.indexSystem = indexSystem;
			this.indexCell = indexCell;
		}

		protected override void DoInitially()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["ClusterState"] = clusterState;
			dictionary["IndexSystem"] = indexSystem;
			dictionary["IndexCell"] = indexCell;
			manager.UpdateServiceProperties("ClusterMemberState", (IDictionary<string, object>)dictionary);
			((AbstractWorker)this).InitiateGentleStop();
		}
	}

	private sealed class DefaultClusteringServiceFactory : IIndexClusteringServiceFactory
	{
		public IIndexClusteringService CreateIndexClusteringService(Action clusterStateUpdated, string name, string clusterName, int physicalIndexPartitionOrdinal, string indexSystemName, IndexSystemType indexSystemType, int indexSystemOrdinal, int indexSequence, int memberCount, ClusterMemberInfo info, IJournal journal, ProgressTracker progressTracker, ISeedingService seedingService, IFileTransferSender fileTransferSender, ISeedIo stream, IFileLookup fileLookup, IIndexClusteringMemberFlighting flighting)
		{
			return new IndexClusteringService(clusterStateUpdated, name, clusterName, physicalIndexPartitionOrdinal, indexSystemName, indexSystemType, indexSystemOrdinal, indexSequence, memberCount, info, journal, progressTracker, seedingService, fileTransferSender, stream, fileLookup, flighting);
		}
	}

	private LogContext log = new LogContext(typeof(IndexClusteringMemberComponent));

	private readonly IIndexClusteringServiceFactory clusteringServiceFactory;

	private IIndexClusteringService service;

	private bool registeredListener;

	private ProgressTracker progressTracker;

	private ClusterState state;

	private ISeedingService seedingService;

	private IFileTransferSender fileTransferSender;

	private int physicalIndexPartitionOrdinal;

	private IndexSystemType indexSystemType;

	private int indexSystemOrdinal;

	private string primary;

	private bool primaryInView;

	private int clusterMemberCount;

	private int indexSequence;

	private readonly ClusterStateMutex clusterStateMutex = new ClusterStateMutex();

	private readonly Mutex mutex = new Mutex();

	private IFileTransferInfo fileTransferInfo;

	private readonly ISet<IIndexPluginState> indexPluginStates = new HashSet<IIndexPluginState>();

	private ServicePropertyUpdater updateWorker;

	private IJournal journal;

	private IJournalWriter journalWriter;

	public override Type ConfigurationType => typeof(IIndexClusteringMemberConfig);

	public string IndexSystem { get; private set; }

	public string IndexCell { get; private set; }

	private string ClusterName { get; set; }

	[Injected]
	public IStorage Storage { get; set; }

	public IndexClusteringMemberComponent()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		clusteringServiceFactory = new DefaultClusteringServiceFactory();
	}

	internal IndexClusteringMemberComponent(IIndexClusteringServiceFactory clusteringServiceFactory)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.clusteringServiceFactory = clusteringServiceFactory;
	}

	private void NotifyClusterStateUpdate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Invalid comparison between Unknown and I4
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		lock (clusterStateMutex)
		{
			ClusterState val = ((IClusterStateView)service).View.State;
			string newPrimary = ((IClusterStateView)service).View.Primary;
			bool flag = ((IClusterStateView)service).View.Members.Any((ClusterMemberInfo m) => m.Name == newPrimary);
			lock (mutex)
			{
				if (journal != null)
				{
					if ((int)val == 1 && !registeredListener)
					{
						journal.AddListener(progressTracker.Listener);
						registeredListener = true;
					}
					else if ((int)val != 1 && registeredListener)
					{
						journal.RemoveListener(progressTracker.Listener);
						registeredListener = false;
					}
				}
				else
				{
					ULS.SendTraceTag(2397841u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)15, log.Format("Cannot register journal listener because no journal is injected", new object[0]));
				}
			}
			if (state != val || primary != newPrimary || (!primaryInView && flag))
			{
				UnsafeAwaitServiceUpdateComplete();
				state = val;
				primary = newPrimary;
				primaryInView = flag;
				updateWorker = new ServicePropertyUpdater((IComponentManager)((AbstractContainerManaged)this).Manager, val, IndexSystem, IndexCell);
				((IThreadManager)((AbstractContainerManaged)this).Manager).StartWorker((IWorker)(object)updateWorker);
			}
			else
			{
				state = val;
				primary = newPrimary;
				primaryInView = flag;
			}
		}
	}

	internal void AwaitServiceUpdateComplete()
	{
		lock (clusterStateMutex)
		{
			UnsafeAwaitServiceUpdateComplete();
		}
	}

	private void UnsafeAwaitServiceUpdateComplete()
	{
		if (updateWorker != null)
		{
			ULS.SendTraceTag(2397842u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Service update worker already running, waiting 1 minute for completion.", new object[0]));
			if (!((AbstractWorker)updateWorker).JoinWorker(60000))
			{
				ULS.SendTraceTag(2397843u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)10, log.Format("Service update worker did not complete within 1 minute. Stopping worker.", new object[0]));
				((AbstractWorker)updateWorker).InitiateStop();
			}
			updateWorker = null;
		}
	}

	public override void Readying()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		string text = iPGlobalProperties.HostName + "." + iPGlobalProperties.DomainName;
		ClusterMemberInfo info = new ClusterMemberInfo(IndexSystem, IndexCell, text, fileTransferInfo.PortNumber, indexSequence, 1);
		lock (mutex)
		{
			service = clusteringServiceFactory.CreateIndexClusteringService(NotifyClusterStateUpdate, IndexCell, ClusterName, physicalIndexPartitionOrdinal, IndexSystem, indexSystemType, indexSystemOrdinal, indexSequence, clusterMemberCount, info, journal, progressTracker, seedingService, fileTransferSender, (ISeedIo)(object)new SeedIoStorageAdaptor(Storage), (IFileLookup)new SystemFileLookup(), new IndexClusteringMemberFlighting());
			foreach (IIndexPluginState indexPluginState in indexPluginStates)
			{
				indexPluginState.RegisterListener((IClusterIndexStateListener)service);
			}
		}
		if (log.IsVerboseEnabled())
		{
			ULS.SendTraceTag(2397844u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)100, log.Format("Joining cluster {0} as member {1}.", new object[2] { ClusterName, IndexCell }));
		}
	}

	private void Shutdown()
	{
		//IL_0072: Expected O, but got Unknown
		//IL_00aa: Expected O, but got Unknown
		//IL_0171: Expected O, but got Unknown
		//IL_01aa: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2397845u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Member {0} is shutting down.", new object[1] { IndexCell }));
		lock (mutex)
		{
			if (service != null)
			{
				if (journal != null)
				{
					try
					{
						journal.RemoveListener((IJournalListener)service);
					}
					catch (JournalException ex)
					{
						JournalException ex2 = ex;
						ULS.SendTraceTag(2397846u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Failed to remove listener from journal: {0}", new object[1] { ((Exception)(object)ex2).Message }));
					}
					catch (ServiceInvocationException ex3)
					{
						ServiceInvocationException ex4 = ex3;
						ULS.SendTraceTag(2397847u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Failed to remove listener from journal: {0}", new object[1] { ((Exception)(object)ex4).Message }));
					}
				}
				foreach (IIndexPluginState indexPluginState in indexPluginStates)
				{
					indexPluginState.UnregisterListener((IClusterIndexStateListener)service);
				}
				service = null;
				state = (ClusterState)0;
				primary = null;
				primaryInView = false;
			}
			if (progressTracker == null)
			{
				return;
			}
			if (journal != null && registeredListener)
			{
				try
				{
					journal.RemoveListener(progressTracker.Listener);
				}
				catch (JournalException ex5)
				{
					JournalException ex6 = ex5;
					ULS.SendTraceTag(2397848u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Failed to remove listener from journal: {0}", new object[1] { ((Exception)(object)ex6).Message }));
				}
				catch (ServiceInvocationException ex7)
				{
					ServiceInvocationException ex8 = ex7;
					ULS.SendTraceTag(2397849u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Failed to remove listener from journal: {0}", new object[1] { ((Exception)(object)ex8).Message }));
				}
			}
			registeredListener = false;
		}
	}

	public override void Unresolving()
	{
		ULS.SendTraceTag(2397850u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Member {0} is unresolving.", new object[1] { IndexCell }));
		((AbstractContainerManaged)this).Unresolving();
		Shutdown();
	}

	public override void Deactivating()
	{
		ULS.SendTraceTag(2397851u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Member {0} is deactivating.", new object[1] { IndexCell }));
		((AbstractContainerManaged)this).Deactivating();
		Shutdown();
	}

	public override void Activating()
	{
		IJournal val;
		lock (mutex)
		{
			val = journal;
		}
		if (val == null)
		{
			ULS.SendTraceTag(2397852u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("The journal was unset while IndexClusterMemberComponent was activating.", new object[0]));
			return;
		}
		try
		{
			val.AddListener((IJournalListener)service);
			ULS.SendTraceTag(2397853u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Activation for member {0} was succesful.", new object[1] { IndexCell }));
		}
		catch (StaleServiceReferenceException)
		{
			ULS.SendTraceTag(2397854u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Stale reference to journal during activation of IndexClusterMemberComponent.", new object[0]));
		}
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		IIndexClusteringMemberConfig indexClusteringMemberConfig = previousConfiguration as IIndexClusteringMemberConfig;
		if (!(newConfiguration is IIndexClusteringMemberConfig indexClusteringMemberConfig2))
		{
			throw new ConfigException("Configuration is null");
		}
		if (string.IsNullOrEmpty(indexClusteringMemberConfig2.IndexSystem))
		{
			throw new ConfigException("IndexSystem is null or empty");
		}
		if (string.IsNullOrEmpty(indexClusteringMemberConfig2.ClusterName))
		{
			throw new ConfigException("ClusterName is null or empty");
		}
		if (string.IsNullOrEmpty(indexClusteringMemberConfig2.IndexCell))
		{
			throw new ConfigException("IndexCell is null or empty");
		}
		if ((int)((IComponentManagerCommon)((AbstractContainerManaged)this).Manager).ComponentState != 1)
		{
			if (!IsHotUpdateable(indexClusteringMemberConfig, indexClusteringMemberConfig2))
			{
				throw new NotHotReconfigurableException("Cluster member may only hot-configure member counts.");
			}
			clusterMemberCount = indexClusteringMemberConfig2.ClusterMemberCount;
			service.UpdateMemberCount(clusterMemberCount);
			ULS.SendTraceTag(2433367u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Member {0} reconfigured with new member count was: {1}, became: {2}.", new object[3] { IndexCell, indexClusteringMemberConfig.ClusterMemberCount, indexClusteringMemberConfig2.ClusterMemberCount }));
		}
		else
		{
			IndexCell = indexClusteringMemberConfig2.IndexCell;
			ClusterName = indexClusteringMemberConfig2.ClusterName;
			physicalIndexPartitionOrdinal = indexClusteringMemberConfig2.PhysicalIndexPartitionOrdinal;
			IndexSystem = indexClusteringMemberConfig2.IndexSystem;
			indexSystemType = indexClusteringMemberConfig2.IndexSystemType;
			indexSystemOrdinal = indexClusteringMemberConfig2.IndexSystemOrdinal;
			indexSequence = indexClusteringMemberConfig2.IndexSequence;
			clusterMemberCount = indexClusteringMemberConfig2.ClusterMemberCount;
			log = LoggingUtils.GetLogger(((object)this).GetType(), IndexSystem, IndexCell);
			clusterMemberCount = indexClusteringMemberConfig2.ClusterMemberCount;
			ULS.SendTraceTag(2397855u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Member {0} configured.", new object[1] { IndexCell }));
			progressTracker = new ProgressTracker(IndexCell, IndexCell, indexClusteringMemberConfig2.IndexSystem);
		}
	}

	private static bool IsHotUpdateable(IIndexClusteringMemberConfig oldConfig, IIndexClusteringMemberConfig newConfig)
	{
		if (oldConfig.ClusterName == newConfig.ClusterName && oldConfig.IndexCell == newConfig.IndexCell && oldConfig.IndexSystem == newConfig.IndexSystem)
		{
			return oldConfig.IndexSequence == newConfig.IndexSequence;
		}
		return false;
	}

	[Injected(Internal = true)]
	public void SetFileTransferInfo(IFileTransferInfo fileTransferInfo)
	{
		LoggingUtils.LogInject(log, (object)fileTransferInfo, "FileTransferInfo", IndexCell);
		lock (mutex)
		{
			this.fileTransferInfo = fileTransferInfo;
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public void SetJournal(IJournal journal)
	{
		LoggingUtils.LogInject(log, (object)journal, "Journal", IndexCell);
		lock (mutex)
		{
			this.journal = journal;
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public void SetJournalWriter(IJournalWriter journalWriter)
	{
		LoggingUtils.LogInject(log, (object)journalWriter, "JournalWriter", IndexCell);
		lock (mutex)
		{
			this.journalWriter = journalWriter;
			if (journalWriter != null)
			{
				progressTracker.JournalWriter = journalWriter;
			}
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter", Multiple = true, Optional = true, Retracted = "RemoveIndexPluginState")]
	public void AddIndexPluginState(IIndexPluginState indexPluginState)
	{
		LoggingUtils.LogInject(log, (object)indexPluginState, "IndexPluginState", IndexCell);
		IIndexClusteringService indexClusteringService;
		lock (mutex)
		{
			indexPluginStates.Add(indexPluginState);
			indexClusteringService = service;
		}
		if (indexClusteringService != null)
		{
			indexPluginState.RegisterListener((IClusterIndexStateListener)service);
		}
	}

	public void RemoveIndexPluginState(IIndexPluginState indexPluginState)
	{
		LoggingUtils.LogRetract(log, (object)indexPluginState, "indexPluginState", IndexCell);
		IIndexClusteringService indexClusteringService = null;
		lock (mutex)
		{
			if (indexPluginStates.Remove(indexPluginState))
			{
				indexClusteringService = service;
			}
		}
		if (indexClusteringService != null)
		{
			indexPluginState.UnregisterListener((IClusterIndexStateListener)service);
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public void SetSeedingService(ISeedingService seedingService)
	{
		LoggingUtils.LogInject(log, (object)seedingService, "SeedingService", IndexCell);
		lock (mutex)
		{
			this.seedingService = seedingService;
			if (service != null)
			{
				service.SeedingService = seedingService;
			}
		}
	}

	[Injected]
	public void SetFileTransferSender(IFileTransferSender fileTransferSender)
	{
		LoggingUtils.LogInject(log, (object)fileTransferSender, "FileTransferSender", IndexCell);
		lock (mutex)
		{
			this.fileTransferSender = fileTransferSender;
			if (service != null)
			{
				service.FileTransferSender = fileTransferSender;
			}
		}
	}

	[Exposed]
	public IClusterStateView GetClusterMemberState(IServiceProperties properties)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		lock (mutex)
		{
			state = (ClusterState)((service != null && ((IClusterStateView)service).View != null) ? ((int)((IClusterStateView)service).View.State) : 0);
			primary = ((service != null && ((IClusterStateView)service).View != null) ? ((IClusterStateView)service).View.Primary : null);
			primaryInView = service != null && ((IClusterStateView)service).View != null && ((IClusterStateView)service).View.Members.Any((ClusterMemberInfo m) => m.Name == primary);
			((IDictionary<string, object>)properties)[Constants.IndexSystem] = IndexSystem;
			((IDictionary<string, object>)properties)[Constants.IndexCell] = IndexCell;
			((IDictionary<string, object>)properties)[Constants.ClusterStateProperty] = state;
			((IDictionary<string, object>)properties)[Constants.ClusteredNodeProperty] = ClusterName != null;
			return (IClusterStateView)service;
		}
	}

	[Exposed]
	public IProgressTracking GetProgressTracking(IServiceProperties properties)
	{
		lock (mutex)
		{
			IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
			return (IProgressTracking)(object)progressTracker;
		}
	}

	[Exposed(/*Could not decode attribute arguments.*/)]
	public IJournalBuilderRegistration GetProgressTrackerRegistration(IServiceProperties properties)
	{
		lock (mutex)
		{
			IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
			return (IJournalBuilderRegistration)(object)progressTracker.Registration;
		}
	}

	[Exposed(External = true)]
	public IClusterMember GetIndexClusterMemberManagedService(IServiceProperties properties)
	{
		lock (mutex)
		{
			((IDictionary<string, object>)properties)[IndexClusteringProperties.MemberName] = ((IClusterStateView)service).Name;
			((IDictionary<string, object>)properties)[IndexClusteringProperties.ClusterName] = ((IClusterStateView)service).Cluster;
			((IDictionary<string, object>)properties)[IndexClusteringProperties.IndexSystemName] = service.IndexSystemName;
			return (IClusterMember)service;
		}
	}
}
