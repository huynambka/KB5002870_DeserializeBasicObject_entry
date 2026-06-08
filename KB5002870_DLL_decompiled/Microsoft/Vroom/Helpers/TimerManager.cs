using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public sealed class TimerManager<T>
{
	private sealed class TimerItem
	{
		public T Item { get; private set; }

		public DateTimeOffset TriggerTime { get; private set; }

		public TimerItem(T item, DateTimeOffset triggerTime)
		{
			Item = item;
			TriggerTime = triggerTime;
		}
	}

	private readonly ConcurrentQueue<TimerItem> queue = new ConcurrentQueue<TimerItem>();

	private readonly TimeSpan defaultTimeout;

	public TimerManager(Action<T> action, TimeSpan defaultTimeout, TimeSpan resolution, CancellationToken cancellationToken = default(CancellationToken))
	{
		TimerManager<T> timerManager = this;
		this.defaultTimeout = defaultTimeout;
		Func<Task> function = () => LoopAsync(timerManager.queue, action, resolution, cancellationToken);
		Task.Run(function).FireAndForget();
	}

	public void Add(T item, TimeSpan? timeout = null)
	{
		queue.Enqueue(new TimerItem(item, DateTimeOffset.UtcNow.Add(timeout ?? defaultTimeout)));
	}

	private static async Task LoopAsync(ConcurrentQueue<TimerItem> queue, Action<T> action, TimeSpan resolution, CancellationToken cancellationToken)
	{
		while (!cancellationToken.IsCancellationRequested)
		{
			DateTimeOffset now = DateTimeOffset.UtcNow;
			TimerItem queueItem;
			while (queue.TryPeek(out queueItem) && now >= queueItem.TriggerTime && queue.TryDequeue(out queueItem))
			{
				action(queueItem.Item);
			}
			await Task.Delay(resolution).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
