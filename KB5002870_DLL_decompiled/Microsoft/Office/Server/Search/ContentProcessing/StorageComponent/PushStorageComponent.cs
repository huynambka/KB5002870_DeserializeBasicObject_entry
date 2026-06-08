using System;
using System.Threading;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.Services.ContentPush;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Manager;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.IdMapping;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Queue;
using Microsoft.Ceres.ContentEngine.Services.ContentPush.Storage.Status;
using Microsoft.Ceres.CoreServices.Services.Container;
using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Office.Server.Search.ContentProcessing.StorageComponent.Storage;
using Microsoft.Office.Server.Search.ContentProcessing.Util;

namespace Microsoft.Office.Server.Search.ContentProcessing.StorageComponent;

public class PushStorageComponent : AbstractContainerConfigurable
{
	private const int MaxTryCount = 3;

	private const int MinMinutesInactive = 2;

	private INodeLocal nodeLocal;

	private readonly FacetedDbStorageService storageService;

	private StorageWatchDog watchDog;

	private Timer watchDogTimer;

	private readonly object timerLock = new object();

	private bool isShuttingDown;

	private readonly AzureCredentialsService credentialsService;

	private IContentPushHelper contentPushHelper;

	public override Type ConfigurationType => null;

	[Exposed]
	public IMappingStorage IdMappingStorage => (IMappingStorage)(object)storageService;

	[Exposed]
	public IQueueStorage<ProcessingDocument> QueueStorage => storageService;

	[Exposed]
	public IStatusStorage<Status> StatusStorage => storageService;

	[Exposed]
	public IAzureCredentialsService AzureCredentialsService => (IAzureCredentialsService)(object)credentialsService;

	[Exposed]
	public IContentPushHelper ContentPushHelper => contentPushHelper;

	public PushStorageComponent()
	{
		storageService = new FacetedDbStorageService(TimeSpan.FromMilliseconds(200.0));
		credentialsService = new AzureCredentialsService();
	}

	[Injected]
	public void SetNode(INodeLocal node)
	{
		nodeLocal = node;
		storageService.LocalNode = nodeLocal;
	}

	public override void Readying()
	{
		if (watchDog == null)
		{
			watchDog = new StorageWatchDog(nodeLocal, storageService, 2, 3);
			watchDogTimer = new Timer(RunWatchDog, null, 60000, -1);
		}
		contentPushHelper = new ContentPushHelper(nodeLocal);
	}

	public override void ShuttingDown()
	{
		lock (timerLock)
		{
			isShuttingDown = true;
			if (watchDogTimer != null)
			{
				watchDogTimer.Change(-1, -1);
				WaitHandle waitHandle = new AutoResetEvent(initialState: false);
				watchDogTimer.Dispose(waitHandle);
				waitHandle.WaitOne();
			}
		}
		((AbstractContainerManaged)this).ShuttingDown();
	}

	internal void RunWatchDog(object args)
	{
		lock (timerLock)
		{
			if (isShuttingDown)
			{
				return;
			}
		}
		watchDog.Run();
		lock (timerLock)
		{
			if (!isShuttingDown)
			{
				watchDogTimer.Change(60000, -1);
			}
		}
	}
}
