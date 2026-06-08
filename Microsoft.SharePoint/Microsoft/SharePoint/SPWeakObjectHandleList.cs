using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015ED RID: 5613
	internal sealed class SPWeakObjectHandleList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IDisposable where T : class
	{
		// Token: 0x0600E4FB RID: 58619 RVA: 0x0059F717 File Offset: 0x0059D917
		private SPObjectHandle CreateHandle(T item)
		{
			return this.CreateHandle(item, null, Guid.NewGuid());
		}

		// Token: 0x0600E4FC RID: 58620 RVA: 0x0059F726 File Offset: 0x0059D926
		private SPObjectHandle CreateHandle(T item, string stackTrace, Guid objectId)
		{
			return new SPObjectHandle(item, GCHandleType.Weak, (string.IsNullOrEmpty(stackTrace) && SPRequest.s_CollectStackTraceOnCreate) ? SPUtility.StackTraceString(0) : stackTrace, objectId);
		}

		// Token: 0x0600E4FD RID: 58621 RVA: 0x0059F74D File Offset: 0x0059D94D
		public SPWeakObjectHandleList()
		{
			this.m_HandleList = new List<SPObjectHandle>();
		}

		// Token: 0x0600E4FE RID: 58622 RVA: 0x0059F760 File Offset: 0x0059D960
		public SPWeakObjectHandleList(SPWeakObjectHandleList<T> list)
		{
			this.m_HandleList = new List<SPObjectHandle>(list.m_HandleList.Count);
			foreach (SPObjectHandle spobjectHandle in list.m_HandleList)
			{
				this.m_HandleList.Add(spobjectHandle);
			}
		}

		// Token: 0x0600E4FF RID: 58623 RVA: 0x0059F7D4 File Offset: 0x0059D9D4
		public SPWeakObjectHandleList(ICollection<T> list)
		{
			this.m_HandleList = new List<SPObjectHandle>();
			foreach (T t in list)
			{
				this.Add(t);
			}
		}

		// Token: 0x0600E500 RID: 58624 RVA: 0x0059F830 File Offset: 0x0059DA30
		public void Dispose()
		{
			this.Clear();
		}

		// Token: 0x0600E501 RID: 58625 RVA: 0x0059F914 File Offset: 0x0059DB14
		public IEnumerator<T> GetEnumerator()
		{
			for (int i = 0; i < this.m_HandleList.Count; i++)
			{
				T item = (T)((object)this.m_HandleList[i].TrackedObject);
				if (item != null)
				{
					yield return item;
				}
			}
			yield break;
		}

		// Token: 0x0600E502 RID: 58626 RVA: 0x0059F930 File Offset: 0x0059DB30
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170045F5 RID: 17909
		// (get) Token: 0x0600E503 RID: 58627 RVA: 0x0059F938 File Offset: 0x0059DB38
		public int Count
		{
			get
			{
				return this.m_HandleList.Count;
			}
		}

		// Token: 0x170045F6 RID: 17910
		// (get) Token: 0x0600E504 RID: 58628 RVA: 0x0059F945 File Offset: 0x0059DB45
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600E505 RID: 58629 RVA: 0x0059F948 File Offset: 0x0059DB48
		public void Add(T item)
		{
			this.m_HandleList.Add(this.CreateHandle(item));
		}

		// Token: 0x0600E506 RID: 58630 RVA: 0x0059F95C File Offset: 0x0059DB5C
		public void Clear()
		{
			foreach (SPObjectHandle spobjectHandle in this.m_HandleList)
			{
				spobjectHandle.Free();
			}
			this.m_HandleList.Clear();
		}

		// Token: 0x0600E507 RID: 58631 RVA: 0x0059F9BC File Offset: 0x0059DBBC
		public bool Contains(T item)
		{
			foreach (T t in this)
			{
				if (object.Equals(t, item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600E508 RID: 58632 RVA: 0x0059FA18 File Offset: 0x0059DC18
		public void CopyTo(T[] array, int arrayIndex)
		{
			for (int i = 0; i < this.m_HandleList.Count; i++)
			{
				array[arrayIndex + i] = this[i];
			}
		}

		// Token: 0x0600E509 RID: 58633 RVA: 0x0059FA4C File Offset: 0x0059DC4C
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num >= 0)
			{
				this.RemoveAt(num);
				return true;
			}
			return false;
		}

		// Token: 0x170045F7 RID: 17911
		public T this[int index]
		{
			get
			{
				return (T)((object)this.m_HandleList[index].TrackedObject);
			}
			set
			{
				this.m_HandleList[index].Free();
				this.m_HandleList[index] = this.CreateHandle(value);
			}
		}

		// Token: 0x0600E50C RID: 58636 RVA: 0x0059FAB0 File Offset: 0x0059DCB0
		public int IndexOf(T item)
		{
			for (int i = 0; i < this.m_HandleList.Count; i++)
			{
				if (object.Equals(item, this.m_HandleList[i].TrackedObject))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600E50D RID: 58637 RVA: 0x0059FAF4 File Offset: 0x0059DCF4
		public void Insert(int index, T item)
		{
			this.m_HandleList.Insert(index, this.CreateHandle(item));
		}

		// Token: 0x0600E50E RID: 58638 RVA: 0x0059FB09 File Offset: 0x0059DD09
		public void RemoveAt(int index)
		{
			this.m_HandleList[index].Free();
			this.m_HandleList.RemoveAt(index);
		}

		// Token: 0x04009009 RID: 36873
		private List<SPObjectHandle> m_HandleList;
	}
}
