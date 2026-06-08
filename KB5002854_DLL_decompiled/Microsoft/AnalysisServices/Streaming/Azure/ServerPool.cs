using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Streaming.Azure.Facade;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;
using Microsoft.AnalysisServices.Streaming.Interop;

namespace Microsoft.AnalysisServices.Streaming.Azure;

internal sealed class ServerPool : IServerPool, IBaseServerPool, IDisposable
{
	private class ServerCollection : ICollection<string>, IEnumerable<string>, IEnumerable
	{
		private ServerPool serverPool;

		public int Count => 1;

		public bool IsReadOnly => false;

		public ServerCollection(ServerPool serverPool)
		{
			this.serverPool = serverPool;
		}

		public void Add(string item)
		{
			throw new InvalidOperationException();
		}

		public void Clear()
		{
			throw new InvalidOperationException();
		}

		public bool Contains(string item)
		{
			return serverPool.managementEndpoint.Equals(item);
		}

		public void CopyTo(string[] array, int arrayIndex)
		{
			array[arrayIndex] = serverPool.managementEndpoint;
		}

		public bool Remove(string item)
		{
			throw new InvalidOperationException();
		}

		public IEnumerator<string> GetEnumerator()
		{
			yield return serverPool.managementEndpoint;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}
	}

	private Guid serviceId;

	private volatile string managementEndpoint;

	private string subscriptionId;

	private string userId;

	private string clientCertThumbprint;

	private ConcurrentSet<Guid> pendingItems;

	private ConcurrentCounter<Guid> activeItems;

	private object objLock;

	private ServerCollection servers;

	private Dictionary<Guid, List<TaskWaitHandler>> waitingTasks;

	string IServerPool.ManagementEndpoint => managementEndpoint;

	public string SubscriptionId => subscriptionId;

	string IServerPool.UserId => userId;

	string IBaseServerPool.ClientCertificateThumbprint
	{
		get
		{
			return clientCertThumbprint;
		}
		set
		{
			Diagnostics.LogInformation("SetClientCertificateThumbprint called, cert = {0}", value);
			clientCertThumbprint = value;
		}
	}

	public static string ClientCertificateThumbprint
	{
		get
		{
			return Microsoft.AnalysisServices.Streaming.ServerPool.ClientCertificateThumbprint;
		}
		set
		{
			Microsoft.AnalysisServices.Streaming.ServerPool.ClientCertificateThumbprint = value;
		}
	}

	public static DiagnosticsModule Diagnostics => Microsoft.AnalysisServices.Streaming.ServerPool.Diagnostics;

	public static ICallbacks Interop => Microsoft.AnalysisServices.Streaming.ServerPool.Interop;

	public static bool IsInitialized => Microsoft.AnalysisServices.Streaming.ServerPool.IsInitialized;

	public static string ManagementEndpoint => Microsoft.AnalysisServices.Streaming.ServerPool.Azure.ManagementEndpoint;

	public static Guid ServiceId => Microsoft.AnalysisServices.Streaming.ServerPool.ServiceId;

	public static string UserId => Microsoft.AnalysisServices.Streaming.ServerPool.Azure.UserId;

	IDatabaseFactory IBaseServerPool.DatabaseFactory => Microsoft.AnalysisServices.Streaming.Azure.Facade.Database.Factory;

	ICollection<string> IBaseServerPool.Servers
	{
		get
		{
			return servers;
		}
		set
		{
			ValidateInputs(value);
			using (IEnumerator<string> enumerator = value.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					managementEndpoint = current;
				}
			}
			Diagnostics.LogInformation("Service ID={0};Management Endpoint={1}", serviceId, managementEndpoint);
		}
	}

	public ServerPool()
	{
		activeItems = new ConcurrentCounter<Guid>();
		clientCertThumbprint = string.Empty;
		servers = new ServerCollection(this);
		managementEndpoint = string.Empty;
		pendingItems = new ConcurrentSet<Guid>();
		pendingItems.ItemRemoved += pendingItems_ItemRemoved;
		objLock = new object();
		subscriptionId = string.Empty;
		userId = null;
		waitingTasks = new Dictionary<Guid, List<TaskWaitHandler>>();
	}

	public void Dispose()
	{
	}

	bool IServerPool.GetItemStatus(Guid imageID, out LoadItemStatus status, out TaskWaitHandler taskWaitHandler)
	{
		lock (objLock)
		{
			taskWaitHandler = null;
			if (IsActiveItemExists(imageID))
			{
				status = LoadItemStatus.Active;
				return true;
			}
			if (IsPendingItemExists(imageID))
			{
				status = LoadItemStatus.AlreadyPending;
				taskWaitHandler = new TaskWaitHandler(imageID);
				if (waitingTasks.TryGetValue(imageID, out var value))
				{
					value.Add(taskWaitHandler);
				}
				else
				{
					value = new List<TaskWaitHandler>();
					value.Add(taskWaitHandler);
					waitingTasks.Add(imageID, value);
				}
				return true;
			}
			status = LoadItemStatus.AddedToPending;
			return pendingItems.TryAdd(imageID);
		}
	}

	bool IServerPool.IsPendingItemExists(Guid imageID)
	{
		return pendingItems.Contains(imageID);
	}

	bool IServerPool.RemovePendingItem(Guid imageID)
	{
		lock (objLock)
		{
			return pendingItems.Remove(imageID);
		}
	}

	bool IServerPool.IncrementActiveItem(Guid imageID)
	{
		lock (objLock)
		{
			return activeItems.IncrementCounter(imageID);
		}
	}

	bool IServerPool.DecrementActiveItem(Guid imageID)
	{
		lock (objLock)
		{
			return activeItems.DecrementCounter(imageID);
		}
	}

	bool IServerPool.IsActiveItemExists(Guid imageID)
	{
		return activeItems.Contains(imageID);
	}

	private static void ValidateInputs(IEnumerable<string> servers)
	{
		if (servers.Count() > 1)
		{
			Diagnostics.LogError("More than one management has been sent");
			throw new ArgumentException("Only one management point is valid");
		}
	}

	private void pendingItems_ItemRemoved(object sender, ItemRemovedEventArgs<Guid> e)
	{
		if (!waitingTasks.TryGetValue(e.Item, out var value))
		{
			return;
		}
		waitingTasks.Remove(e.Item);
		bool flag = IsActiveItemExists(e.Item);
		foreach (TaskWaitHandler item in value)
		{
			if (flag)
			{
				item.SetCompleteSuccess();
			}
			else
			{
				item.SetCompleteFailure();
			}
		}
	}

	public static bool GetItemStatus(Guid imageId, out LoadItemStatus status, out TaskWaitHandler taskWaitHandler)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.GetItemStatus(imageId, out status, out taskWaitHandler);
	}

	public static bool IncrementActiveItem(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.IncrementActiveItem(imageId);
	}

	public static bool IsActiveItemExists(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.IsActiveItemExists(imageId);
	}

	public static bool IsPendingItemExists(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.IsPendingItemExists(imageId);
	}

	public static bool DecrementActiveItem(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.DecrementActiveItem(imageId);
	}

	public static bool RemovePendingItem(Guid imageId)
	{
		return Microsoft.AnalysisServices.Streaming.ServerPool.Azure.RemovePendingItem(imageId);
	}

	void IBaseServerPool.Initialize(Guid serviceId)
	{
		this.serviceId = serviceId;
	}
}
