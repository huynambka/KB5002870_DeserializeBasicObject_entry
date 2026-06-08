using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024FE RID: 9470
	internal class SPWorkflowReentrantObjects : IDisposable
	{
		// Token: 0x0601730C RID: 94988 RVA: 0x008D8B75 File Offset: 0x008D6D75
		internal SPWorkflowReentrantObjects()
		{
		}

		// Token: 0x0601730D RID: 94989 RVA: 0x008D8B80 File Offset: 0x008D6D80
		public void AddReentrantObject(string objId, object obj)
		{
			if (obj == null || this.m_disposed)
			{
				return;
			}
			if (this.m_reentrantComponents == null)
			{
				this.m_reentrantComponents = new HybridDictionary();
			}
			lock (this.m_reentrantComponents.SyncRoot)
			{
				this.m_reentrantComponents.Add(objId, obj);
			}
		}

		// Token: 0x0601730E RID: 94990 RVA: 0x008D8BEC File Offset: 0x008D6DEC
		public object GetReentrantObject(string objId)
		{
			object obj = null;
			if (this.m_reentrantComponents != null)
			{
				lock (this.m_reentrantComponents.SyncRoot)
				{
					obj = this.m_reentrantComponents[objId];
				}
			}
			return obj;
		}

		// Token: 0x0601730F RID: 94991 RVA: 0x008D8C44 File Offset: 0x008D6E44
		protected virtual void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				bool flag = false;
				lock (this.SyncRoot)
				{
					if (!this.m_disposed)
					{
						flag = !this.m_disposed;
						this.m_disposed = true;
					}
				}
				if (flag)
				{
					if (this.m_reentrantComponents != null)
					{
						lock (this.m_reentrantComponents.SyncRoot)
						{
							foreach (object obj in this.m_reentrantComponents)
							{
								IDisposable disposable = ((DictionaryEntry)obj).Value as IDisposable;
								if (disposable != null)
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
							this.m_reentrantComponents = null;
						}
					}
					if (disposing)
					{
						GC.SuppressFinalize(this);
					}
				}
			}
		}

		// Token: 0x17006EF1 RID: 28401
		// (get) Token: 0x06017310 RID: 94992 RVA: 0x008D8D68 File Offset: 0x008D6F68
		private object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06017311 RID: 94993 RVA: 0x008D8D6B File Offset: 0x008D6F6B
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x0400F04A RID: 61514
		private bool m_disposed;

		// Token: 0x0400F04B RID: 61515
		private HybridDictionary m_reentrantComponents;
	}
}
