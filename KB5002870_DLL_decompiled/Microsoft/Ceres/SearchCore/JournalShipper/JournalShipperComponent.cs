using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.JournalShipper.CallbackManager;
using Microsoft.Ceres.SearchCore.Services;
using Microsoft.Ceres.SearchCore.Services.Clustering;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.JournalShipper;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

public sealed class JournalShipperComponent : AbstractManageableCoreClient, IIndexSystemComponent
{
	private LogContext log = new LogContext(typeof(JournalShipperComponent));

	private readonly object mutex = new object();

	private IJournalShipperConfig config;

	private JournalShipper journalShipper;

	private IJournalReader journalReader;

	private IJournal journal;

	private IProgressTracking progressTracking;

	private IFileTransferSender fileTransferSender;

	private IClusterStateView clusterStateView;

	internal JournalShipper JournalShipper => journalShipper;

	public override Type ConfigurationType => typeof(IJournalShipperConfig);

	public string IndexSystem => config.IndexSystem;

	public string IndexCell => config.IndexCell;

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public IJournalReader JournalReader
	{
		get
		{
			return journalReader;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "JournalReader", (string)null);
			journalReader = value;
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public IJournal Journal
	{
		get
		{
			lock (mutex)
			{
				return journal;
			}
		}
		set
		{
			lock (mutex)
			{
				LoggingUtils.LogInject(log, (object)value, "Journal", (string)null);
				journal = value;
			}
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public IProgressTracking ProgressTracking
	{
		get
		{
			lock (mutex)
			{
				return progressTracking;
			}
		}
		set
		{
			lock (mutex)
			{
				LoggingUtils.LogInject(log, (object)value, "ProgressTracking", (string)null);
				progressTracking = value;
			}
		}
	}

	[Injected(Internal = true)]
	public IFileTransferSender FileTransferSender
	{
		get
		{
			lock (mutex)
			{
				return fileTransferSender;
			}
		}
		set
		{
			lock (mutex)
			{
				LoggingUtils.LogInject(log, (object)value, "FileTransferSender", (string)null);
				fileTransferSender = value;
			}
		}
	}

	[Injected(FilterType = typeof(IndexClusteringProperties), FilterCallback = "ActiveFilter")]
	public IClusterStateView ClusterStateView
	{
		get
		{
			lock (mutex)
			{
				return clusterStateView;
			}
		}
		set
		{
			lock (mutex)
			{
				LoggingUtils.LogInject(log, (object)value, "ClusterStateView", (string)null);
				clusterStateView = value;
			}
		}
	}

	public override void Readying()
	{
		ULS.SendTraceTag(2401153u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Readying", new object[0]));
		CreateJournalShipper();
	}

	public override void Activating()
	{
		ULS.SendTraceTag(2401154u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Activating", new object[0]));
	}

	private void CreateJournalShipper()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		Config config = new Config((IClock)new SystemClock(), TimeSpan.FromSeconds(this.config.LeaveBehindTimeoutInSeconds), TimeSpan.FromSeconds(this.config.OptimisticLeaveBehindInSeconds));
		config.GenericLogPrefix = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { IndexSystem, IndexCell });
		Config config2 = config;
		IdToStringCallbackMapper callbackManager = new IdToStringCallbackMapper(new ReceiverRegistry(config2), new CallbackManagerImpl(config2, clusterStateView, (IWorkerMonitor)new DefaultWorkerMonitor()));
		IndexingState indexingState = new IndexingState();
		JournalBufferManager journalBufferManager = new JournalBufferManager(Journal, journalReader, (IIndexSystemComponent)(object)this, indexingState, new GenerationReader((IIndexSystemComponent)(object)this, journalReader, journal, indexingState));
		JournalShipperWorkerFactory workerFactory = new JournalShipperWorkerFactory((IIndexSystemComponent)(object)this, ((IComponentManagerCommon)((AbstractContainerManaged)this).Manager).ComponentMetadata.Name, journalBufferManager, ProgressTracking, FileTransferSender);
		JournalShipperWorkerManager shipperWorkerManager = new JournalShipperWorkerManager(workerFactory, (IThreadManager)(object)((AbstractContainerManaged)this).Manager, ClusterStateView, callbackManager, journalBufferManager.RemoveReceiver, log);
		journalShipper = new JournalShipper(shipperWorkerManager, journalBufferManager, (IIndexSystemComponent)(object)this, ClusterStateView, Journal, JournalReader, callbackManager);
		Journal.AddListener((IJournalListener)(object)journalShipper);
		Journal.AddJournalStreamer((IJournalStreamer)(object)journalShipper);
		ClusterStateView.RegisterClusterViewListener((IClusterStateViewListener)(object)journalShipper);
		journalShipper.ClusterStateViewChanged();
	}

	public override void Deactivating()
	{
		CleanUp("Deactivating", cleanJournalShipper: false);
	}

	public override void Unresolving()
	{
		CleanUp("Unresolving", cleanJournalShipper: true);
	}

	public override void Failing()
	{
		CleanUp("Failing", cleanJournalShipper: true);
	}

	public override void ShuttingDown()
	{
		CleanUp("Shutting down", cleanJournalShipper: true);
	}

	private void CleanUp(string msg, bool cleanJournalShipper)
	{
		ULS.SendTraceTag(2401155u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format(msg, new object[0]));
		if (journalShipper != null && cleanJournalShipper)
		{
			journalShipper.Close();
			journalShipper = null;
		}
	}

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		config = newConfiguration as IJournalShipperConfig;
		log = LoggingUtils.GetLogger(((object)this).GetType(), IndexSystem, IndexCell);
	}

	[Exposed(External = true)]
	public IJournalStreamControl JournalStreamControl(IServiceProperties properties)
	{
		IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
		((IDictionary<string, object>)properties)[Constants.IndexSystemSequence] = clusterStateView.View.GetClusterMemberInfo(clusterStateView.Name).IndexSequence;
		return (IJournalStreamControl)(object)journalShipper;
	}

	public void ClusterStateViewChanged()
	{
		journalShipper.ClusterStateViewChanged();
	}
}
