using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F5 RID: 2549
	internal class SPGroupMembershipInfoEnumerator : IEnumerator<SPGroupMembershipInfo>, IDisposable, IEnumerator
	{
		// Token: 0x06006A6D RID: 27245 RVA: 0x0032205B File Offset: 0x0032025B
		internal SPGroupMembershipInfoEnumerator(SPGroupMembershipQuery query)
		{
			this.m_query = query;
			this.m_rggmi = new List<SPGroupMembershipInfo>();
			this.ResetPosition();
		}

		// Token: 0x06006A6E RID: 27246 RVA: 0x00322086 File Offset: 0x00320286
		private bool NeedMore()
		{
			return this.m_igmi >= this.m_rggmi.Count;
		}

		// Token: 0x06006A6F RID: 27247 RVA: 0x003220A0 File Offset: 0x003202A0
		private void FillBuffer()
		{
			int num;
			int num2;
			if (this.m_rggmi.Count == 0)
			{
				num = this.m_query.GroupIdStart;
				num2 = this.m_query.MemberIdStart;
			}
			else
			{
				if (this.m_rggmi.Count != this.CountLimit)
				{
					return;
				}
				SPGroupMembershipInfo spgroupMembershipInfo = this.m_rggmi[this.m_rggmi.Count - 1];
				num = spgroupMembershipInfo.GroupId;
				num2 = spgroupMembershipInfo.Id;
			}
			this.ClearBuffer();
			this.QueryContentDatabase(this.m_query.Site, num, num2);
		}

		// Token: 0x06006A70 RID: 27248 RVA: 0x0032212C File Offset: 0x0032032C
		private void QueryContentDatabase(SPSite site, int groupIdStart, int memberIdStart)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecGetGroupMembershipInfo(new Guid?(site.ID), new int?(groupIdStart), new int?(memberIdStart), new int?(this.CountLimit)))
			{
				using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						SPGroupMembershipInfo spgroupMembershipInfo = new SPGroupMembershipInfo();
						spgroupMembershipInfo.GroupId = sqlDataReader.GetInt32(0);
						spgroupMembershipInfo.Id = sqlDataReader.GetInt32(1);
						spgroupMembershipInfo.Sid = (byte[])sqlDataReader[2];
						spgroupMembershipInfo.Name = sqlDataReader.GetString(3);
						spgroupMembershipInfo.LoginName = sqlDataReader.GetString(4);
						spgroupMembershipInfo.Email = sqlDataReader.GetString(5);
						spgroupMembershipInfo.Notes = sqlDataReader.GetString(6);
						spgroupMembershipInfo.IsSiteAdmin = sqlDataReader.GetBoolean(7);
						spgroupMembershipInfo.IsDomainGroup = sqlDataReader.GetBoolean(8);
						spgroupMembershipInfo.Flags = sqlDataReader.GetInt32(9);
						spgroupMembershipInfo.StrSid = SPUser.GetStringSidFromRawSid(spgroupMembershipInfo.LoginName, spgroupMembershipInfo.Sid);
						this.m_rggmi.Add(spgroupMembershipInfo);
					}
				}
			}
		}

		// Token: 0x06006A71 RID: 27249 RVA: 0x00322268 File Offset: 0x00320468
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Reset()
		{
			this.ResetPosition();
		}

		// Token: 0x06006A72 RID: 27250 RVA: 0x00322270 File Offset: 0x00320470
		private void ClearBuffer()
		{
			this.m_rggmi.Clear();
			this.m_igmi = 0;
		}

		// Token: 0x06006A73 RID: 27251 RVA: 0x00322284 File Offset: 0x00320484
		private void ResetPosition()
		{
			this.ClearBuffer();
		}

		// Token: 0x06006A74 RID: 27252 RVA: 0x0032228C File Offset: 0x0032048C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool MoveNext()
		{
			this.m_igmi++;
			if (this.NeedMore())
			{
				this.FillBuffer();
			}
			return !this.NeedMore();
		}

		// Token: 0x17001E2F RID: 7727
		// (get) Token: 0x06006A75 RID: 27253 RVA: 0x003222B3 File Offset: 0x003204B3
		public virtual SPGroupMembershipInfo Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rggmi[this.m_igmi];
			}
		}

		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x06006A76 RID: 27254 RVA: 0x003222C6 File Offset: 0x003204C6
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06006A77 RID: 27255 RVA: 0x003222CE File Offset: 0x003204CE
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04003F02 RID: 16130
		private SPGroupMembershipQuery m_query;

		// Token: 0x04003F03 RID: 16131
		private List<SPGroupMembershipInfo> m_rggmi;

		// Token: 0x04003F04 RID: 16132
		private int m_igmi;

		// Token: 0x04003F05 RID: 16133
		private int CountLimit = 5000;

		// Token: 0x020009F6 RID: 2550
		private enum GroupMembershipInfoFields
		{
			// Token: 0x04003F07 RID: 16135
			Min,
			// Token: 0x04003F08 RID: 16136
			GroupId = 0,
			// Token: 0x04003F09 RID: 16137
			Id,
			// Token: 0x04003F0A RID: 16138
			SystemId,
			// Token: 0x04003F0B RID: 16139
			Title,
			// Token: 0x04003F0C RID: 16140
			Login,
			// Token: 0x04003F0D RID: 16141
			Email,
			// Token: 0x04003F0E RID: 16142
			Notes,
			// Token: 0x04003F0F RID: 16143
			SiteAdmin,
			// Token: 0x04003F10 RID: 16144
			DomainGroup,
			// Token: 0x04003F11 RID: 16145
			Flags,
			// Token: 0x04003F12 RID: 16146
			Max
		}
	}
}
