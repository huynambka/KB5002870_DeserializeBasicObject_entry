using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowReentrantObjects : IDisposable
{
	private bool m_disposed;

	private HybridDictionary m_reentrantComponents;

	private object SyncRoot => this;

	internal SPWorkflowReentrantObjects()
	{
	}

	public void AddReentrantObject(string objId, object obj)
	{
		if (obj == null || m_disposed)
		{
			return;
		}
		if (m_reentrantComponents == null)
		{
			m_reentrantComponents = new HybridDictionary();
		}
		lock (m_reentrantComponents.SyncRoot)
		{
			m_reentrantComponents.Add(objId, obj);
		}
	}

	public object GetReentrantObject(string objId)
	{
		object result = null;
		if (m_reentrantComponents != null)
		{
			lock (m_reentrantComponents.SyncRoot)
			{
				result = m_reentrantComponents[objId];
			}
		}
		return result;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (m_disposed)
		{
			return;
		}
		bool flag = false;
		lock (SyncRoot)
		{
			if (!m_disposed)
			{
				flag = !m_disposed;
				m_disposed = true;
			}
		}
		if (!flag)
		{
			return;
		}
		if (m_reentrantComponents != null)
		{
			lock (m_reentrantComponents.SyncRoot)
			{
				foreach (DictionaryEntry reentrantComponent in m_reentrantComponents)
				{
					if (reentrantComponent.Value is IDisposable disposable)
					{
						try
						{
							disposable.Dispose();
						}
						catch
						{
						}
					}
				}
				m_reentrantComponents = null;
			}
		}
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}
}
