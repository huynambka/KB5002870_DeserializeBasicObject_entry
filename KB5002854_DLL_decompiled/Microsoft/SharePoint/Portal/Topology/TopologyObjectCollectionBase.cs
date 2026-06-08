using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class TopologyObjectCollectionBase : SqlCollectionBase
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ObjectEnumerator : IEnumerator, IDisposable
	{
		private TopologyObjectCollectionBase m_ObjectCollection;

		private IEnumerator m_Enumerator;

		private bool m_IsDisposed;

		public object Current
		{
			get
			{
				if (m_IsDisposed)
				{
					throw new ObjectDisposedException(null);
				}
				return m_ObjectCollection.CreateCollectionItem(m_Enumerator.Current);
			}
		}

		internal ObjectEnumerator(TopologyObjectCollectionBase objectCollection)
		{
			m_ObjectCollection = objectCollection;
			m_Enumerator = objectCollection.InitializeCollection();
		}

		public bool MoveNext()
		{
			if (m_IsDisposed)
			{
				throw new ObjectDisposedException(null);
			}
			if (m_Enumerator.MoveNext())
			{
				return true;
			}
			return false;
		}

		public void Reset()
		{
			if (m_IsDisposed)
			{
				throw new ObjectDisposedException(null);
			}
			m_Enumerator.Reset();
		}

		public void Dispose()
		{
			if (!m_IsDisposed)
			{
				m_IsDisposed = true;
				if (m_Enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
	}

	private TopologyManager m_TopologyManager;

	protected TopologyManager TopologyManager => m_TopologyManager;

	internal SPFarm Farm => m_TopologyManager.Farm;

	public new bool IsEmpty
	{
		get
		{
			using ObjectEnumerator objectEnumerator = new ObjectEnumerator(this);
			return !objectEnumerator.MoveNext();
		}
	}

	protected TopologyObjectCollectionBase(TopologyManager topologyManager)
	{
		if (topologyManager == null)
		{
			throw new ArgumentNullException("topologyManager");
		}
		m_TopologyManager = topologyManager;
	}

	protected virtual IEnumerator InitializeCollection()
	{
		throw new NotImplementedException("Base class needs to provide its own implementation of this method");
	}

	protected virtual object CreateCollectionItem(object obj)
	{
		throw new NotImplementedException("Base class needs to provide its own implementation of this method");
	}

	public override IEnumerator GetEnumerator()
	{
		return new ObjectEnumerator(this);
	}
}
