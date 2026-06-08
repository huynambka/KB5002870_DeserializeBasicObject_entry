using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint
{
	// Token: 0x020015EC RID: 5612
	internal sealed class SPObjectHandle
	{
		// Token: 0x0600E4F3 RID: 58611 RVA: 0x0059F5CC File Offset: 0x0059D7CC
		public SPObjectHandle(object objectHandle, GCHandleType handleType, string stackTrace, Guid objectId)
		{
			this.m_HandleType = handleType;
			if (handleType == GCHandleType.Weak)
			{
				this.m_ObjectHandle = new WeakReference(objectHandle, false);
			}
			else
			{
				this.m_ObjectHandle = objectHandle;
			}
			this.m_StackTrace = stackTrace;
			this.m_ObjectId = objectId;
		}

		// Token: 0x0600E4F4 RID: 58612 RVA: 0x0059F61C File Offset: 0x0059D81C
		public SPObjectHandle(object objectHandle, GCHandleType handleType)
		{
			this.m_HandleType = handleType;
			if (handleType == GCHandleType.Weak)
			{
				this.m_ObjectHandle = new WeakReference(objectHandle, false);
			}
			else
			{
				this.m_ObjectHandle = objectHandle;
			}
			this.m_StackTrace = null;
			this.m_ObjectId = Guid.Empty;
		}

		// Token: 0x170045F1 RID: 17905
		// (get) Token: 0x0600E4F5 RID: 58613 RVA: 0x0059F66C File Offset: 0x0059D86C
		public object TrackedObject
		{
			get
			{
				object obj = null;
				if (this.m_ObjectHandle != null)
				{
					WeakReference weakReference = this.m_ObjectHandle as WeakReference;
					if (weakReference != null)
					{
						obj = (weakReference.IsAlive ? weakReference.Target : null);
					}
					else
					{
						obj = this.m_ObjectHandle;
					}
				}
				return obj;
			}
		}

		// Token: 0x170045F2 RID: 17906
		// (get) Token: 0x0600E4F6 RID: 58614 RVA: 0x0059F6AE File Offset: 0x0059D8AE
		public string StackTrace
		{
			get
			{
				return this.m_StackTrace;
			}
		}

		// Token: 0x170045F3 RID: 17907
		// (get) Token: 0x0600E4F7 RID: 58615 RVA: 0x0059F6B6 File Offset: 0x0059D8B6
		public Guid ObjectId
		{
			get
			{
				return this.m_ObjectId;
			}
		}

		// Token: 0x170045F4 RID: 17908
		// (get) Token: 0x0600E4F8 RID: 58616 RVA: 0x0059F6BE File Offset: 0x0059D8BE
		public GCHandleType HandleType
		{
			get
			{
				return this.m_HandleType;
			}
		}

		// Token: 0x0600E4F9 RID: 58617 RVA: 0x0059F6C8 File Offset: 0x0059D8C8
		public void Free()
		{
			if (this.m_ObjectHandle != null)
			{
				WeakReference weakReference = this.m_ObjectHandle as WeakReference;
				if (weakReference != null)
				{
					weakReference.Target = null;
				}
				this.m_ObjectHandle = null;
			}
		}

		// Token: 0x0600E4FA RID: 58618 RVA: 0x0059F6FC File Offset: 0x0059D8FC
		public object GetTrackedObjectAndFree()
		{
			object trackedObject = this.TrackedObject;
			this.Free();
			return trackedObject;
		}

		// Token: 0x04009005 RID: 36869
		private object m_ObjectHandle;

		// Token: 0x04009006 RID: 36870
		private string m_StackTrace;

		// Token: 0x04009007 RID: 36871
		private Guid m_ObjectId = Guid.Empty;

		// Token: 0x04009008 RID: 36872
		private GCHandleType m_HandleType;
	}
}
