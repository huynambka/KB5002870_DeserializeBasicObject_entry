using System;
using System.Messaging;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public class Messaging : IDisposable
{
	private bool disposed;

	private MessageQueue queue;

	public void SendMessage(BpmMessage message)
	{
		try
		{
			if (!AppSettings.GetValueAsBool("MsmQueueEnabled"))
			{
				return;
			}
			using (new RevertToSelfHelper(revert: true))
			{
				if (queue == null && MessageQueue.Exists(AppSettings.GetValue("MsmQueueName")))
				{
					queue = new MessageQueue(AppSettings.GetValue("MsmQueueName"));
					queue.Formatter = new XmlMessageFormatter();
				}
				if (queue != null)
				{
					queue.Send(message, "BpmMessage");
				}
			}
		}
		catch (Exception message2)
		{
			Logger.Error(message2, (ErrorCode)21100);
		}
	}

	public void Dispose()
	{
		Dispose(disposeManagedResources: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposeManagedResources)
	{
		if (!disposed)
		{
			if (disposeManagedResources && queue != null)
			{
				queue.Dispose();
				queue = null;
			}
			disposed = true;
		}
	}
}
