using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C31 RID: 11313
	internal class VirtualDirectoryCollection<T> : IEnumerable<T>, IEnumerable where T : VirtualDirectory, new()
	{
		// Token: 0x0601B451 RID: 111697 RVA: 0x0095EF49 File Offset: 0x0095D149
		internal VirtualDirectoryCollection(ApplicationCollection applications)
		{
			this.m_Applications = applications;
		}

		// Token: 0x17008A77 RID: 35447
		public T this[string path]
		{
			get
			{
				T t = default(T);
				Application application = this.m_Applications[path];
				if (application != null)
				{
					t = new T();
					t.InternalApplication = application;
				}
				return t;
			}
		}

		// Token: 0x0601B453 RID: 111699 RVA: 0x0095F0F0 File Offset: 0x0095D2F0
		public virtual IEnumerator<T> GetEnumerator()
		{
			foreach (Application currentApplication in this.m_Applications)
			{
				T application = new T();
				application.InternalApplication = currentApplication;
				yield return application;
			}
			yield break;
		}

		// Token: 0x0601B454 RID: 111700 RVA: 0x0095F10C File Offset: 0x0095D30C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<T>)this).GetEnumerator();
		}

		// Token: 0x04011F49 RID: 73545
		private ApplicationCollection m_Applications;
	}
}
