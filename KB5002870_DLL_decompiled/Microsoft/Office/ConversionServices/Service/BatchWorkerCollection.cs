using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;

namespace Microsoft.Office.ConversionServices.Service;

internal sealed class BatchWorkerCollection : KeyedCollection<Guid, BatchWorker>
{
	private List<BatchWorker> m_endpoints;

	private List<Guid> m_availableWorkers;

	private int m_currentWorker = -1;

	private bool m_finishedAddingWorkers;

	private ManualResetEvent m_finishedInitWorkersEvent = new ManualResetEvent(initialState: false);

	internal BatchWorkerCollection(IEnumerable<Uri> endpoints, int endpointCount, int maxItemsPerWorker)
	{
		m_endpoints = new List<BatchWorker>(endpointCount);
		m_availableWorkers = new List<Guid>(endpointCount);
		foreach (Uri endpoint in endpoints)
		{
			Log.TraceTag(1832021556u, Log.Category.TimerJob, Log.Level.Verbose, "Contacting worker server instance at endpoint {0}", endpoint);
			BatchWorker item = new BatchWorker(endpoint, maxItemsPerWorker);
			m_endpoints.Add(item);
		}
	}

	internal void OnWorkerInitComplete(BatchWorker worker)
	{
		lock (m_endpoints)
		{
			m_endpoints.Remove(worker);
			if (m_endpoints.Count() == 0)
			{
				m_finishedInitWorkersEvent.Set();
			}
			if (m_finishedAddingWorkers)
			{
				Log.TraceTag(1832021557u, Log.Category.TimerJob, Log.Level.Info, "Ignoring worker that responded too late; id = {0}", worker.Id);
				return;
			}
			Log.TraceTag(1832021558u, Log.Category.TimerJob, Log.Level.Info, "Adding available worker; id = {0}; open positions = {1}", worker.Id, worker.OpenPositions);
			Add(worker);
		}
	}

	internal void InitWorkersAndWait(TimeSpan waitTimeout)
	{
		Log.TraceTag(1832021559u, Log.Category.TimerJob, Log.Level.Info, "Contacting workers; count = {0}", m_endpoints.Count);
		lock (m_endpoints)
		{
			foreach (BatchWorker endpoint in m_endpoints)
			{
				endpoint.Initialize(OnWorkerInitComplete);
			}
		}
		Log.TraceTag(1832021561u, Log.Category.TimerJob, Log.Level.Info, "Waiting up to {0:N} seconds for async responses from worker endpoints", waitTimeout.TotalSeconds);
		if (m_finishedInitWorkersEvent.WaitOne(waitTimeout, exitContext: true))
		{
			Log.TraceTag(1832021601u, Log.Category.TimerJob, Log.Level.Info, "Received timely response from all workers");
		}
		else
		{
			Log.TraceTag(1832021602u, Log.Category.TimerJob, Log.Level.Info, "One or more workers timed out");
		}
		Thread.Sleep(TimeSpan.FromSeconds(1.0));
		lock (m_endpoints)
		{
			m_finishedAddingWorkers = true;
		}
		int num = this.Sum((BatchWorker w) => w.OpenPositions);
		Log.TraceTag(1832021603u, Log.Category.TimerJob, Log.Level.Info, "Finished contacting workers; count = {0}; available = {1}; open positions = {2:N}", base.Count, m_availableWorkers.Count, num);
	}

	protected override Guid GetKeyForItem(BatchWorker item)
	{
		return item.Id;
	}

	protected override void InsertItem(int index, BatchWorker item)
	{
		if (item.OpenPositions > 0)
		{
			m_availableWorkers.Add(item.Id);
		}
		base.InsertItem(index, item);
	}

	protected override void RemoveItem(int index)
	{
		m_availableWorkers.Remove(base[index].Id);
		base.RemoveItem(index);
	}

	protected override void ClearItems()
	{
		m_availableWorkers.Clear();
		base.ClearItems();
	}

	protected override void SetItem(int index, BatchWorker item)
	{
		throw new InvalidOperationException();
	}

	internal BatchWorker GetNextAvailableWorker()
	{
		if (m_currentWorker >= 0 && base[m_currentWorker].OpenPositions <= 0)
		{
			m_availableWorkers.RemoveAt(m_currentWorker);
		}
		else
		{
			m_currentWorker++;
		}
		if (m_availableWorkers.Count == 0)
		{
			return null;
		}
		if (m_currentWorker == m_availableWorkers.Count)
		{
			m_currentWorker = 0;
		}
		return base[m_availableWorkers[m_currentWorker]];
	}
}
