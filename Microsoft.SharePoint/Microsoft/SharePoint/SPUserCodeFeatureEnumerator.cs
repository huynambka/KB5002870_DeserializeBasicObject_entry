using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020013D6 RID: 5078
	internal abstract class SPUserCodeFeatureEnumerator : SPFeatureEnumeratorBase, IEnumerator<SPFeature>, IDisposable, IEnumerator
	{
		// Token: 0x0600CAFB RID: 51963
		internal abstract SPFeature GetNextFeatureFromRowset(GetFeaturesState state, SPChunkedDataReader reader);

		// Token: 0x0600CAFC RID: 51964
		internal abstract SPChunkedDataReader GetNextRowset(GetFeaturesState state);

		// Token: 0x0600CAFD RID: 51965 RVA: 0x00515078 File Offset: 0x00513278
		bool IEnumerator.MoveNext()
		{
			if (this.m_reader == null)
			{
				return false;
			}
			this.m_feature = this.GetNextFeatureFromRowset(this.m_state, this.m_reader);
			if (this.m_feature == null)
			{
				this.m_reader.Close();
				this.m_reader = null;
				this.m_feature = null;
				return false;
			}
			return true;
		}

		// Token: 0x17003D5E RID: 15710
		// (get) Token: 0x0600CAFE RID: 51966 RVA: 0x005150CB File Offset: 0x005132CB
		SPFeature IEnumerator<SPFeature>.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x17003D5F RID: 15711
		// (get) Token: 0x0600CAFF RID: 51967 RVA: 0x005150D3 File Offset: 0x005132D3
		object IEnumerator.Current
		{
			get
			{
				return this.m_feature;
			}
		}

		// Token: 0x0600CB00 RID: 51968 RVA: 0x005150DB File Offset: 0x005132DB
		void IEnumerator.Reset()
		{
			this.m_reader = this.GetNextRowset(this.m_state);
		}

		// Token: 0x0600CB01 RID: 51969 RVA: 0x005150EF File Offset: 0x005132EF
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

		// Token: 0x040082E3 RID: 33507
		private SPChunkedDataReader m_reader;
	}
}
