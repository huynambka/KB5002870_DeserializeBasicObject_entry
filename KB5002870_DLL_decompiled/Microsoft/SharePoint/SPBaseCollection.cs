using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
[SubsetCallableType]
public abstract class SPBaseCollection : SPAutoSerializingObject, ICollection, IEnumerable
{
	internal class SPEnumerator : IEnumerator
	{
		private SPBaseCollection m_Base;

		private int m_Index;

		private int m_startingCount;

		object IEnumerator.Current
		{
			get
			{
				if (m_Index < m_Base.Count)
				{
					return m_Base.ItemAtIndex(m_Index);
				}
				return null;
			}
		}

		internal SPEnumerator(SPBaseCollection spBaseCollection)
		{
			m_Base = spBaseCollection;
			m_Index = -1;
			m_Base.PotentialErrorIndex = -1;
			m_Base.AddDelayDirtyUpdate();
			m_startingCount = m_Base.Count;
		}

		public void Dispose()
		{
			m_Base.RemoveDelayDirtyUpdate();
			if (m_Index < m_startingCount)
			{
				m_Base.PotentialErrorIndex = m_Index;
			}
		}

		bool IEnumerator.MoveNext()
		{
			m_Index++;
			if (m_Base.IsDirty)
			{
				throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
			}
			return m_Index < m_Base.Count;
		}

		void IEnumerator.Reset()
		{
			m_Index = -1;
		}
	}

	private class SPEnumerator<T> : SPEnumerator, IEnumerator<T>, IDisposable, IEnumerator where T : class
	{
		T IEnumerator<T>.Current
		{
			get
			{
				T val = ((IEnumerator)this).Current as T;
				while (val == null && ((IEnumerator)this).MoveNext())
				{
					val = ((IEnumerator)this).Current as T;
				}
				return val;
			}
		}

		internal SPEnumerator(SPBaseCollection spBaseCollection)
			: base(spBaseCollection)
		{
		}
	}

	internal delegate void AddDelayDirtyUpdateDelegate();

	internal delegate void RemoveDelayDirtyUpdateDelegate();

	private int m_cDirtyUpdates;

	private int m_potentialErrorIndex;

	internal abstract bool IsDirty { get; }

	public abstract int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get;
	}

	bool ICollection.IsSynchronized
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			return false;
		}
	}

	object ICollection.SyncRoot
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		get
		{
			return this;
		}
	}

	internal virtual bool DelayDirtyUpdate => false;

	internal bool InDelayedUpdate => m_cDirtyUpdates > 0;

	internal int PotentialErrorIndex
	{
		get
		{
			return m_potentialErrorIndex;
		}
		set
		{
			if (value == -1)
			{
				if (!InDelayedUpdate)
				{
					m_potentialErrorIndex = -1;
				}
			}
			else if (m_potentialErrorIndex == -1)
			{
				m_potentialErrorIndex = value;
			}
		}
	}

	internal event AddDelayDirtyUpdateDelegate OnAddDelayDirtyUpdate;

	internal event RemoveDelayDirtyUpdateDelegate OnRemoveDelayDirtyUpdate;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
	protected SPBaseCollection()
	{
	}

	internal abstract object ItemAtIndex(int iIndex);

	internal abstract void Undirty();

	internal virtual void ClearDirtyUpdate()
	{
	}

	internal void AddDelayDirtyUpdate()
	{
		if (DelayDirtyUpdate)
		{
			Interlocked.Increment(ref m_cDirtyUpdates);
			if (this.OnAddDelayDirtyUpdate != null)
			{
				this.OnAddDelayDirtyUpdate();
			}
		}
	}

	internal void RemoveDelayDirtyUpdate()
	{
		if (!DelayDirtyUpdate)
		{
			return;
		}
		bool flag = false;
		lock (((ICollection)this).SyncRoot)
		{
			if (m_cDirtyUpdates > 0 && Interlocked.Decrement(ref m_cDirtyUpdates) == 0 && IsDirty)
			{
				flag = true;
			}
		}
		if (flag)
		{
			ClearDirtyUpdate();
		}
		if (this.OnRemoveDelayDirtyUpdate != null)
		{
			this.OnRemoveDelayDirtyUpdate();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
	void ICollection.CopyTo(Array array, int index)
	{
		if (array.Rank != 1 || Count + index > array.Length)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(ItemAtIndex(i), index + i);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual IEnumerator GetEnumerator()
	{
		if (IsDirty)
		{
			Undirty();
		}
		return new SPEnumerator(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
	public IEnumerator<T> GetTypedEnumerator<T>() where T : class
	{
		if (IsDirty)
		{
			Undirty();
		}
		return new SPEnumerator<T>(this);
	}
}
