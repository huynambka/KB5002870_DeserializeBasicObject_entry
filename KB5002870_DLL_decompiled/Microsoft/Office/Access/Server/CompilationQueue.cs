using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Office.Access.Server;

internal class CompilationQueue
{
	private ICollection m_queue;

	public int Count => m_queue.Count;

	public object SyncRoot => m_queue.SyncRoot;

	public CompilationQueue()
	{
		m_queue = new Queue<CompilationJob>();
	}

	public void Enqueue(CompilationJob job)
	{
		lock (m_queue.SyncRoot)
		{
			((Queue<CompilationJob>)m_queue).Enqueue(job);
			Monitor.Pulse(m_queue.SyncRoot);
		}
	}

	public CompilationJob Dequeue()
	{
		lock (m_queue.SyncRoot)
		{
			while (m_queue.Count == 0)
			{
				Monitor.Wait(m_queue.SyncRoot, -1);
			}
			return ((Queue<CompilationJob>)m_queue).Dequeue();
		}
	}
}
