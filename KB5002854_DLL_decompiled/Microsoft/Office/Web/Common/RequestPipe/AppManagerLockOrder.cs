namespace Microsoft.Office.Web.Common.RequestPipe;

public class AppManagerLockOrder : ILockOrder
{
	private int _order;

	public static ILockOrder AppManagerLock = new AppManagerLockOrder(0);

	public static ILockOrder AppWorkerLock = new AppManagerLockOrder(10);

	public static ILockOrder ConversionProgressTrackerLock = new AppManagerLockOrder(20);

	public static ILockOrder AppManagerRequestQueueLock = new AppManagerLockOrder(30);

	public static ILockOrder DownloadManagerLock = new AppManagerLockOrder(40);

	public static ILockOrder LocalStoreLock = new AppManagerLockOrder(50);

	public static ILockOrder StoreDocumentInfoLock = new AppManagerLockOrder(60);

	public static ILockOrder FileHandleCacheLock = new AppManagerLockOrder(70);

	public static ILockOrder ItemMonitorLock = new AppManagerLockOrder(1000);

	public static ILockOrder ConversionStatsLock = new AppManagerLockOrder(1000);

	private AppManagerLockOrder(int order)
	{
		_order = order;
	}

	private AppManagerLockOrder()
	{
	}

	public int LockOrder()
	{
		return _order;
	}
}
