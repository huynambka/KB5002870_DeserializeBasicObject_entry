using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F0 RID: 2544
	internal class SPGroupInfoEnumerator : IEnumerator<SPGroupInfo>, IDisposable, IEnumerator
	{
		// Token: 0x06006A58 RID: 27224 RVA: 0x00321DDE File Offset: 0x0031FFDE
		internal SPGroupInfoEnumerator(SPGroupQuery query)
		{
			this.m_query = query;
			this.m_rggi = new List<SPGroupInfo>();
			this.ResetPosition();
		}

		// Token: 0x06006A59 RID: 27225 RVA: 0x00321E09 File Offset: 0x00320009
		private bool NeedMore()
		{
			return this.m_igi >= this.m_rggi.Count;
		}

		// Token: 0x06006A5A RID: 27226 RVA: 0x00321E24 File Offset: 0x00320024
		private void FillBuffer()
		{
			int num;
			if (this.m_rggi.Count == 0)
			{
				num = this.m_query.GroupIdStart;
			}
			else
			{
				if (this.m_rggi.Count != this.CountLimit)
				{
					return;
				}
				SPGroupInfo spgroupInfo = this.m_rggi[this.m_rggi.Count - 1];
				num = spgroupInfo.Id;
			}
			this.ClearBuffer();
			this.QueryContentDatabase(this.m_query.Site, num);
		}

		// Token: 0x06006A5B RID: 27227 RVA: 0x00321E9C File Offset: 0x0032009C
		private void QueryContentDatabase(SPSite site, int groupIdStart)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetGroupInfo(new Guid?(site.ID), new int?(groupIdStart), new int?(this.CountLimit)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						SPGroupInfo spgroupInfo = new SPGroupInfo();
						spgroupInfo.Id = sqlDataReader.GetInt32(0);
						spgroupInfo.Name = sqlDataReader.GetString(1);
						spgroupInfo.Description = (sqlDataReader.IsDBNull(2) ? string.Empty : sqlDataReader.GetString(2));
						spgroupInfo.OwnerId = sqlDataReader.GetInt32(3);
						spgroupInfo.OwnerIsUser = sqlDataReader.GetBoolean(4);
						this.m_rggi.Add(spgroupInfo);
					}
				}
			}
		}

		// Token: 0x06006A5C RID: 27228 RVA: 0x00321F80 File Offset: 0x00320180
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Reset()
		{
			this.ResetPosition();
		}

		// Token: 0x06006A5D RID: 27229 RVA: 0x00321F88 File Offset: 0x00320188
		private void ClearBuffer()
		{
			this.m_rggi.Clear();
			this.m_igi = 0;
		}

		// Token: 0x06006A5E RID: 27230 RVA: 0x00321F9C File Offset: 0x0032019C
		private void ResetPosition()
		{
			this.ClearBuffer();
		}

		// Token: 0x06006A5F RID: 27231 RVA: 0x00321FA4 File Offset: 0x003201A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool MoveNext()
		{
			this.m_igi++;
			if (this.NeedMore())
			{
				this.FillBuffer();
			}
			return !this.NeedMore();
		}

		// Token: 0x17001E2B RID: 7723
		// (get) Token: 0x06006A60 RID: 27232 RVA: 0x00321FCB File Offset: 0x003201CB
		public virtual SPGroupInfo Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rggi[this.m_igi];
			}
		}

		// Token: 0x17001E2C RID: 7724
		// (get) Token: 0x06006A61 RID: 27233 RVA: 0x00321FDE File Offset: 0x003201DE
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06006A62 RID: 27234 RVA: 0x00321FE6 File Offset: 0x003201E6
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04003EE8 RID: 16104
		private SPGroupQuery m_query;

		// Token: 0x04003EE9 RID: 16105
		private List<SPGroupInfo> m_rggi;

		// Token: 0x04003EEA RID: 16106
		private int m_igi;

		// Token: 0x04003EEB RID: 16107
		private int CountLimit = 5000;

		// Token: 0x020009F1 RID: 2545
		private enum GroupInfoFields
		{
			// Token: 0x04003EED RID: 16109
			Min,
			// Token: 0x04003EEE RID: 16110
			Id = 0,
			// Token: 0x04003EEF RID: 16111
			Title,
			// Token: 0x04003EF0 RID: 16112
			Description,
			// Token: 0x04003EF1 RID: 16113
			Owner,
			// Token: 0x04003EF2 RID: 16114
			OwnerIsUser,
			// Token: 0x04003EF3 RID: 16115
			Max
		}
	}
}
