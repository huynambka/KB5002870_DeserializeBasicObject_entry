using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000243 RID: 579
	[SubsetCallableType]
	[SubsetCallableExcludeInterface(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty, ExcludeInterface = typeof(ICollection))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public abstract class SPBaseCollection : SPAutoSerializingObject, ICollection, IEnumerable
	{
		// Token: 0x06001E43 RID: 7747 RVA: 0x001CF46A File Offset: 0x001CD66A
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedConstructor)]
		protected SPBaseCollection()
		{
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001E44 RID: 7748
		internal abstract bool IsDirty { get; }

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001E45 RID: 7749
		public abstract int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get;
		}

		// Token: 0x06001E46 RID: 7750
		internal abstract object ItemAtIndex(int iIndex);

		// Token: 0x06001E47 RID: 7751
		internal abstract void Undirty();

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001E48 RID: 7752 RVA: 0x001CF472 File Offset: 0x001CD672
		bool ICollection.IsSynchronized
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001E49 RID: 7753 RVA: 0x001CF475 File Offset: 0x001CD675
		object ICollection.SyncRoot
		{
			[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001E4A RID: 7754 RVA: 0x001CF478 File Offset: 0x001CD678
		internal virtual bool DelayDirtyUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06001E4B RID: 7755 RVA: 0x001CF47B File Offset: 0x001CD67B
		internal bool InDelayedUpdate
		{
			get
			{
				return this.m_cDirtyUpdates > 0;
			}
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x001CF486 File Offset: 0x001CD686
		internal virtual void ClearDirtyUpdate()
		{
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x001CF488 File Offset: 0x001CD688
		internal void AddDelayDirtyUpdate()
		{
			if (this.DelayDirtyUpdate)
			{
				Interlocked.Increment(ref this.m_cDirtyUpdates);
				if (this.OnAddDelayDirtyUpdate != null)
				{
					this.OnAddDelayDirtyUpdate();
				}
			}
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x001CF4B4 File Offset: 0x001CD6B4
		internal void RemoveDelayDirtyUpdate()
		{
			if (this.DelayDirtyUpdate)
			{
				bool flag = false;
				lock (((ICollection)this).SyncRoot)
				{
					if (this.m_cDirtyUpdates > 0 && Interlocked.Decrement(ref this.m_cDirtyUpdates) == 0 && this.IsDirty)
					{
						flag = true;
					}
				}
				if (flag)
				{
					this.ClearDirtyUpdate();
				}
				if (this.OnRemoveDelayDirtyUpdate != null)
				{
					this.OnRemoveDelayDirtyUpdate();
				}
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06001E4F RID: 7759 RVA: 0x001CF534 File Offset: 0x001CD734
		// (remove) Token: 0x06001E50 RID: 7760 RVA: 0x001CF56C File Offset: 0x001CD76C
		internal event SPBaseCollection.AddDelayDirtyUpdateDelegate OnAddDelayDirtyUpdate;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06001E51 RID: 7761 RVA: 0x001CF5A4 File Offset: 0x001CD7A4
		// (remove) Token: 0x06001E52 RID: 7762 RVA: 0x001CF5DC File Offset: 0x001CD7DC
		internal event SPBaseCollection.RemoveDelayDirtyUpdateDelegate OnRemoveDelayDirtyUpdate;

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x001CF611 File Offset: 0x001CD811
		// (set) Token: 0x06001E54 RID: 7764 RVA: 0x001CF619 File Offset: 0x001CD819
		internal int PotentialErrorIndex
		{
			get
			{
				return this.m_potentialErrorIndex;
			}
			set
			{
				if (value == -1)
				{
					if (!this.InDelayedUpdate)
					{
						this.m_potentialErrorIndex = -1;
						return;
					}
				}
				else if (this.m_potentialErrorIndex == -1)
				{
					this.m_potentialErrorIndex = value;
				}
			}
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x001CF640 File Offset: 0x001CD840
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ExplicitInterfaceProperty)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ICollection.CopyTo(Array array, int index)
		{
			if (array.Rank != 1 || this.Count + index > array.Length)
			{
				throw new ArgumentException();
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this.ItemAtIndex(i), index + i);
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x001CF68D File Offset: 0x001CD88D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual IEnumerator GetEnumerator()
		{
			if (this.IsDirty)
			{
				this.Undirty();
			}
			return new SPBaseCollection.SPEnumerator(this);
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x001CF6A3 File Offset: 0x001CD8A3
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.GenericMethod)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<T> GetTypedEnumerator<T>() where T : class
		{
			if (this.IsDirty)
			{
				this.Undirty();
			}
			return new SPBaseCollection.SPEnumerator<T>(this);
		}

		// Token: 0x040014FB RID: 5371
		private int m_cDirtyUpdates;

		// Token: 0x040014FE RID: 5374
		private int m_potentialErrorIndex;

		// Token: 0x02000244 RID: 580
		internal class SPEnumerator : IEnumerator
		{
			// Token: 0x06001E58 RID: 7768 RVA: 0x001CF6B9 File Offset: 0x001CD8B9
			internal SPEnumerator(SPBaseCollection spBaseCollection)
			{
				this.m_Base = spBaseCollection;
				this.m_Index = -1;
				this.m_Base.PotentialErrorIndex = -1;
				this.m_Base.AddDelayDirtyUpdate();
				this.m_startingCount = this.m_Base.Count;
			}

			// Token: 0x06001E59 RID: 7769 RVA: 0x001CF6F7 File Offset: 0x001CD8F7
			public void Dispose()
			{
				this.m_Base.RemoveDelayDirtyUpdate();
				if (this.m_Index < this.m_startingCount)
				{
					this.m_Base.PotentialErrorIndex = this.m_Index;
				}
			}

			// Token: 0x1700074E RID: 1870
			// (get) Token: 0x06001E5A RID: 7770 RVA: 0x001CF723 File Offset: 0x001CD923
			object IEnumerator.Current
			{
				get
				{
					if (this.m_Index < this.m_Base.Count)
					{
						return this.m_Base.ItemAtIndex(this.m_Index);
					}
					return null;
				}
			}

			// Token: 0x06001E5B RID: 7771 RVA: 0x001CF74B File Offset: 0x001CD94B
			bool IEnumerator.MoveNext()
			{
				this.m_Index++;
				if (this.m_Base.IsDirty)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				return this.m_Index < this.m_Base.Count;
			}

			// Token: 0x06001E5C RID: 7772 RVA: 0x001CF786 File Offset: 0x001CD986
			void IEnumerator.Reset()
			{
				this.m_Index = -1;
			}

			// Token: 0x040014FF RID: 5375
			private SPBaseCollection m_Base;

			// Token: 0x04001500 RID: 5376
			private int m_Index;

			// Token: 0x04001501 RID: 5377
			private int m_startingCount;
		}

		// Token: 0x02000245 RID: 581
		private class SPEnumerator<T> : SPBaseCollection.SPEnumerator, IEnumerator<T>, IDisposable, IEnumerator where T : class
		{
			// Token: 0x06001E5D RID: 7773 RVA: 0x001CF78F File Offset: 0x001CD98F
			internal SPEnumerator(SPBaseCollection spBaseCollection)
				: base(spBaseCollection)
			{
			}

			// Token: 0x1700074F RID: 1871
			// (get) Token: 0x06001E5E RID: 7774 RVA: 0x001CF798 File Offset: 0x001CD998
			T IEnumerator<T>.Current
			{
				get
				{
					T t = ((IEnumerator)this).Current as T;
					while (t == null && ((IEnumerator)this).MoveNext())
					{
						t = ((IEnumerator)this).Current as T;
					}
					return t;
				}
			}
		}

		// Token: 0x02000246 RID: 582
		// (Invoke) Token: 0x06001E60 RID: 7776
		internal delegate void AddDelayDirtyUpdateDelegate();

		// Token: 0x02000247 RID: 583
		// (Invoke) Token: 0x06001E64 RID: 7780
		internal delegate void RemoveDelayDirtyUpdateDelegate();
	}
}
