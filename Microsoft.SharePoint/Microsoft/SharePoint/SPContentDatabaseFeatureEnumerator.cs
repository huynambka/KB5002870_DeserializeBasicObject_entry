using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D5 RID: 5077
	internal class SPContentDatabaseFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
	{
		// Token: 0x0600CAF5 RID: 51957 RVA: 0x00514F7C File Offset: 0x0051317C
		internal SPContentDatabaseFeatureEnumerator(GetFeaturesState state, SPContentDatabase contentDB, long pageNumber = -1L)
		{
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			if (null == contentDB)
			{
				throw new ArgumentNullException("contentDB");
			}
			this.m_state = state;
			this.m_contentDB = contentDB;
			this.m_pageNumber = pageNumber;
			((IEnumerator)this).Reset();
		}

		// Token: 0x0600CAF6 RID: 51958 RVA: 0x00514FD0 File Offset: 0x005131D0
		bool IEnumerator.MoveNext()
		{
			if (this.m_reader == null)
			{
				return false;
			}
			this.m_feature = base.GetNextFeatureFromRowset(this.m_state, this.m_reader, null);
			if (this.m_feature == null)
			{
				this.m_reader.Close();
				this.m_reader = null;
				this.m_feature = null;
				return false;
			}
			return true;
		}

		// Token: 0x17003D5C RID: 15708
		// (get) Token: 0x0600CAF7 RID: 51959 RVA: 0x00515024 File Offset: 0x00513224
		SPFeature IEnumerator<SPFeature>.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x17003D5D RID: 15709
		// (get) Token: 0x0600CAF8 RID: 51960 RVA: 0x0051502C File Offset: 0x0051322C
		object IEnumerator.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x0600CAF9 RID: 51961 RVA: 0x00515034 File Offset: 0x00513234
		void IEnumerator.Reset()
		{
			this.m_reader = base.GetNextRowset(this.m_state, this.m_contentDB, null, null, this.m_pageNumber);
		}

		// Token: 0x0600CAFA RID: 51962 RVA: 0x00515056 File Offset: 0x00513256
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			if (this.m_reader != null)
			{
				this.m_reader.Close();
				this.m_reader = null;
			}
			base.Dispose();
		}

		// Token: 0x040082E0 RID: 33504
		private SPContentDatabase m_contentDB;

		// Token: 0x040082E1 RID: 33505
		private SPChunkedDataReader m_reader;

		// Token: 0x040082E2 RID: 33506
		private long m_pageNumber;
	}
}
