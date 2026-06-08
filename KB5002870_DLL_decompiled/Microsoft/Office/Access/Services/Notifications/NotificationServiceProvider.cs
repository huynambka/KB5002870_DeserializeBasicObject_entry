using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Notifications;

public static class NotificationServiceProvider
{
	private class DefaultNotificationService : INotificationService
	{
		public void Publish(Notification notification)
		{
		}

		public void Subscribe(Type notificationType, NotificationHandler handler)
		{
		}

		public void Unsubscribe(Type notificationType, NotificationHandler handler)
		{
		}
	}

	private static INotificationService instance = null;

	private static object instanceLock = new object();

	public static INotificationService GetNotificationService()
	{
		if (instance == null)
		{
			lock (instanceLock)
			{
				if (instance == null)
				{
					instance = GetNotificationServiceInstance();
				}
			}
		}
		return instance;
	}

	private static INotificationService GetNotificationServiceInstance()
	{
		INotificationService notificationService = null;
		try
		{
			notificationService = TestLayerHelper.InstantiateTypeFromSupportAssembly("Microsoft.Office.Access.Services.TestSupport.Notifications.NotificationService", nonPublic: true) as INotificationService;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7484291u, ULSCat.msoulscat_ACCSRV_Test, ULSTraceLevel.Medium, "TestLayerHelper.InitializeTestSubsystem: unexpected exception {0}", ex.ToString());
		}
		if (notificationService == null)
		{
			notificationService = new DefaultNotificationService();
		}
		return notificationService;
	}
}
