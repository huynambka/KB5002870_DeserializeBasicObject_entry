using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Services.Management;
using Microsoft.Ceres.CoreServices.Services.Registration;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Seeding.Io;
using Microsoft.Ceres.SearchCore.Seeding.Live;
using Microsoft.Ceres.SearchCore.Services.FileTransfer;
using Microsoft.Ceres.SearchCore.Services.IndexSystem;
using Microsoft.Ceres.SearchCore.Services.Indexes;
using Microsoft.Ceres.SearchCore.Services.Journal;
using Microsoft.Ceres.SearchCore.Services.Seeding;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;
using Microsoft.Ceres.SearchCore.Utils;

namespace Microsoft.Ceres.SearchCore.Seeding;

public sealed class SeedComponent : AbstractManageableCoreClient, IIndexSystemComponent, IInjectionResolved, IDisposable
{
	private sealed class SeedComponentMutex
	{
	}

	private LogContext log = new LogContext(typeof(SeedComponent));

	private ISeedIo seedIo;

	private SeedingService seedingService;

	private SeedSender sender;

	private SeedReceiver receiver;

	private SeedReceiver liveReceiver;

	private BackupWorker backupWorker;

	private SeedingManagementAgent agent;

	private readonly SeedComponentMutex mutex = new SeedComponentMutex();

	private int ulsHandle;

	private bool handleCreated;

	private ISeedSource seedSource;

	private ISeedTarget seedTarget;

	private ISeedTarget liveSeedTarget;

	private IFileTransferInfo fileTransferInfo;

	private IFileTransferSender fileTransferSender;

	public override Type ConfigurationType => typeof(ISeedingConfig);

	public string IndexSystem { get; private set; }

	public string IndexCell { get; private set; }

	[Injected(Optional = true, FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public ISeedSource SeedSource
	{
		get
		{
			return seedSource;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "SeedSource", (string)null);
			seedSource = value;
		}
	}

	[Injected(Optional = true, FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public ISeedTarget SeedTarget
	{
		get
		{
			return seedTarget;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "SeedTarget", (string)null);
			seedTarget = value;
		}
	}

	[Injected]
	public IFileTransferInfo FileTransferInfo
	{
		get
		{
			return fileTransferInfo;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "FileTransferInfo", (string)null);
			fileTransferInfo = value;
		}
	}

	[Injected]
	public IFileTransferSender FileTransferSender
	{
		get
		{
			return fileTransferSender;
		}
		set
		{
			LoggingUtils.LogInject(log, (object)value, "FileTransferSender", (string)null);
			fileTransferSender = value;
		}
	}

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public IJournalWriter JournalWriter { get; set; }

	[Injected]
	public IStorage Storage { get; set; }

	[Injected(FilterType = typeof(IndexSystemFilter), FilterCallback = "Filter")]
	public IIndexLocation IndexLocation { get; set; }

	protected override void Configured(object previousConfiguration, object newConfiguration)
	{
		if (newConfiguration is ISeedingConfig seedingConfig)
		{
			IndexSystem = seedingConfig.IndexSystem;
			IndexCell = seedingConfig.IndexCell;
			log = LoggingUtils.GetLogger(((object)this).GetType(), IndexSystem, IndexCell);
		}
	}

	public override void Readying()
	{
		((AbstractContainerManaged)this).Readying();
		bool flag = false;
		seedIo = (ISeedIo)(object)new SeedIoStorageAdaptor(Storage);
		if (!handleCreated)
		{
			ulsHandle = ULS.PerfmonInstanceCreate((POIDBase)(object)POID.SearchCounterSet_Seeding, IndexSystem + "." + IndexCell);
			handleCreated = true;
		}
		if (sender == null)
		{
			sender = new SeedSender(((AbstractContainerManaged)this).Manager, SeedSource, new SnapshotSender(IndexSystem, ulsHandle), IndexSystem);
			flag = true;
		}
		if (receiver == null)
		{
			receiver = new SeedReceiver(SeedType.Normal.GetRecipientId(IndexSystem, IndexCell), ((AbstractContainerManaged)this).Manager, SeedTarget, seedIo, IndexSystem);
		}
		if (backupWorker == null)
		{
			backupWorker = new BackupWorker(((AbstractContainerManaged)this).Manager, SeedSource, SeedTarget, new SnapshotSender(IndexSystem, ulsHandle), IndexSystem);
			flag = true;
		}
		if (seedingService == null || flag)
		{
			seedingService = new SeedingService(sender, JournalWriter, SeedSource, SeedTarget, backupWorker, IndexSystem);
		}
		if (liveReceiver == null)
		{
			liveSeedTarget = (ISeedTarget)(object)new LiveSeedTarget(new LiveSeedEnvironment(IndexSystem, seedIo.CreateStoragePath(IndexLocation.BaseStoragePath), seedIo), (ISeedingService)(object)seedingService);
			liveReceiver = new SeedReceiver(SeedType.Live.GetRecipientId(IndexSystem, IndexCell), ((AbstractContainerManaged)this).Manager, liveSeedTarget, seedIo, IndexSystem);
		}
	}

	public override void Activating()
	{
		ULS.SendTraceTag(2401483u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Activating", new object[0]));
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		string host = iPGlobalProperties.HostName + "." + iPGlobalProperties.DomainName;
		agent = new SeedingManagementAgent(seedingService, liveReceiver, FileTransferSender, seedIo, IndexSystem, IndexCell, host, FileTransferInfo.PortNumber);
		((AbstractManageableCoreClient)this).RegisterManagementAgent((IManagementAgent)(object)agent);
	}

	public override void Deactivating()
	{
		//IL_012e: Expected O, but got Unknown
		lock (mutex)
		{
			ULS.SendTraceTag(2401484u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Deactivate Seeding component. For index system {0}", new object[1] { IndexSystem }));
			if (agent != null)
			{
				((AbstractManageableCoreClient)this).UnregisterManagementAgent((IManagementAgent)(object)agent);
				agent = null;
			}
			if (sender != null)
			{
				sender.Abort(TimeSpan.FromSeconds(10.0));
				sender = null;
			}
			if (receiver != null)
			{
				receiver.Abort(TimeSpan.FromSeconds(10.0));
				receiver.Dispose();
				receiver = null;
			}
			if (liveReceiver != null)
			{
				liveReceiver.Abort(TimeSpan.FromSeconds(10.0));
				liveReceiver.Dispose();
				liveReceiver = null;
			}
			if (backupWorker != null)
			{
				backupWorker.Abort(TimeSpan.FromSeconds(10.0));
				backupWorker = null;
			}
			if (seedingService != null)
			{
				try
				{
					seedingService.AbortSeeding();
				}
				catch (ServiceInvocationException ex)
				{
					ServiceInvocationException ex2 = ex;
					ULS.SendTraceTag(2401485u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.FormatE("Got service invocation exception when aborting seeding during deactivation. Ignoring", (Exception)(object)ex2));
				}
				seedingService = null;
			}
		}
	}

	public override void Unresolving()
	{
		((AbstractContainerManaged)this).Deactivating();
	}

	public override void ShuttingDown()
	{
		ULS.SendTraceTag(2401486u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Seeding component Shuttingdown. For index system: {0}", new object[1] { IndexSystem }));
		((AbstractContainerManaged)this).Deactivating();
	}

	public bool IsResolved()
	{
		if (SeedSource == null)
		{
			ULS.SendTraceTag(2401487u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for SeedSource, cannot resolve component", new object[0]));
			return false;
		}
		if (SeedTarget == null)
		{
			ULS.SendTraceTag(2401488u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for SeedTarget, cannot resolve component", new object[0]));
			return false;
		}
		if (IndexLocation == null)
		{
			ULS.SendTraceTag(6050119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for IndexLocation, cannot resolve component", new object[0]));
			return false;
		}
		if (FileTransferInfo == null)
		{
			ULS.SendTraceTag(2401489u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for FileTransferInfo, cannot resolve component", new object[0]));
			return false;
		}
		if (FileTransferSender == null)
		{
			ULS.SendTraceTag(2401490u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for FileTransferSender, cannot resolve component", new object[0]));
			return false;
		}
		if (JournalWriter == null)
		{
			ULS.SendTraceTag(2401491u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Waiting for JournalWriter, cannot resolve component", new object[0]));
			return false;
		}
		return true;
	}

	[Exposed]
	public ISeedingService GetSeedingService(IServiceProperties properties)
	{
		IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
		return (ISeedingService)(object)seedingService;
	}

	[Exposed]
	public IFileTransferReceiver FileTransferReceiver(IServiceProperties properties)
	{
		IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
		return (IFileTransferReceiver)(object)receiver;
	}

	[Exposed]
	public IFileTransferReceiver LiveSeedFileTransferReceiver(IServiceProperties properties)
	{
		IndexSystemFilter.AddProperties((IIndexSystemComponent)(object)this, (IDictionary<string, object>)properties);
		return (IFileTransferReceiver)(object)liveReceiver;
	}

	public void Dispose()
	{
		if (receiver != null)
		{
			receiver.Dispose();
			receiver = null;
		}
	}
}
