using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008EC RID: 2284
	internal class SPFollowableListEnumerator : IEnumerator<SPFollowableList>, IDisposable, IEnumerator
	{
		// Token: 0x06005E5B RID: 24155 RVA: 0x002D0241 File Offset: 0x002CE441
		internal SPFollowableListEnumerator(SPContentDatabase db, DateTime dtLastItemModifiedDateStart, Guid listIdStart)
		{
			this.m_db = db;
			this.m_dtLastItemModifiedDateStart = dtLastItemModifiedDateStart;
			this.m_listIdStart = listIdStart;
			this.m_rgflst = new List<SPFollowableList>();
			this.ResetPosition();
		}

		// Token: 0x06005E5C RID: 24156 RVA: 0x002D026F File Offset: 0x002CE46F
		private bool NeedMore()
		{
			return this.m_iflst >= this.m_rgflst.Count;
		}

		// Token: 0x06005E5D RID: 24157 RVA: 0x002D0288 File Offset: 0x002CE488
		private void FillBuffer(SqlSession session)
		{
			DateTime dateTime;
			Guid guid;
			if (this.m_rgflst.Count == 0)
			{
				dateTime = this.m_dtLastItemModifiedDateStart;
				guid = this.m_listIdStart;
			}
			else
			{
				SPFollowableList spfollowableList = this.m_rgflst[this.m_rgflst.Count - 1];
				dateTime = spfollowableList.LastItemModifiedDate;
				guid = spfollowableList.ListId;
			}
			this.ClearBuffer();
			using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetFollowableLists"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.Parameters.AddWithValue("@LastItemModifiedDate", dateTime);
				sqlCommand.Parameters.AddWithValue("@ListId", guid);
				sqlCommand.Parameters.AddWithValue("@RowLimit", 1000);
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						int fieldCount = sqlDataReader.FieldCount;
						if (fieldCount != 10)
						{
							break;
						}
						Guid empty;
						if (sqlDataReader.IsDBNull(0))
						{
							empty = Guid.Empty;
						}
						else
						{
							byte[] array = new byte[16];
							sqlDataReader.GetBytes(0, 0L, array, 0, 16);
							empty = new Guid(array);
						}
						string text = SPUtility.StoreUrlComponentsToServerUrl(sqlDataReader.GetString(8), sqlDataReader.GetString(9));
						text = text.TrimEnd(new char[] { '/' });
						Uri uri;
						if (!sqlDataReader.IsDBNull(1))
						{
							uint @int = (uint)sqlDataReader.GetInt32(2);
							SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromSiteFlags(@int);
							string schemeString = SPHostHeaderSiteUri.GetSchemeString(sphostHeaderSiteUriScheme);
							string text2 = schemeString + Uri.SchemeDelimiter + sqlDataReader.GetString(1) + text;
							uri = new Uri(text2);
						}
						else
						{
							SPUrlZone spurlZone;
							if (SPContext.Current != null && SPContext.Current.Site != null)
							{
								spurlZone = SPContext.Current.Site.Zone;
							}
							else
							{
								spurlZone = SPUrlZone.Default;
							}
							uri = this.m_db.WebApplication.GetResponseUri(spurlZone, text);
						}
						SPFollowableList spfollowableList2 = new SPFollowableList(empty, sqlDataReader.GetGuid(3), sqlDataReader.GetGuid(4), sqlDataReader.GetGuid(5), sqlDataReader.GetDateTime(6), sqlDataReader.GetDateTime(7), uri);
						this.m_rgflst.Add(spfollowableList2);
					}
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x06005E5E RID: 24158 RVA: 0x002D04EC File Offset: 0x002CE6EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Reset()
		{
			this.ResetPosition();
		}

		// Token: 0x06005E5F RID: 24159 RVA: 0x002D04F4 File Offset: 0x002CE6F4
		private void ClearBuffer()
		{
			this.m_rgflst.Clear();
			this.m_iflst = 0;
		}

		// Token: 0x06005E60 RID: 24160 RVA: 0x002D0508 File Offset: 0x002CE708
		private void ResetPosition()
		{
			this.ClearBuffer();
		}

		// Token: 0x06005E61 RID: 24161 RVA: 0x002D0510 File Offset: 0x002CE710
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool MoveNext()
		{
			this.m_iflst++;
			if (this.NeedMore())
			{
				this.FillBuffer(this.m_db.SqlSession);
			}
			return !this.NeedMore();
		}

		// Token: 0x17001A6E RID: 6766
		// (get) Token: 0x06005E62 RID: 24162 RVA: 0x002D0542 File Offset: 0x002CE742
		public virtual SPFollowableList Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_rgflst[this.m_iflst];
			}
		}

		// Token: 0x17001A6F RID: 6767
		// (get) Token: 0x06005E63 RID: 24163 RVA: 0x002D0555 File Offset: 0x002CE755
		object IEnumerator.Current
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06005E64 RID: 24164 RVA: 0x002D055D File Offset: 0x002CE75D
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x040038EB RID: 14571
		private const int CountLimit = 1000;

		// Token: 0x040038EC RID: 14572
		private SPContentDatabase m_db;

		// Token: 0x040038ED RID: 14573
		private List<SPFollowableList> m_rgflst;

		// Token: 0x040038EE RID: 14574
		private int m_iflst;

		// Token: 0x040038EF RID: 14575
		private DateTime m_dtLastItemModifiedDateStart;

		// Token: 0x040038F0 RID: 14576
		private Guid m_listIdStart;

		// Token: 0x020008ED RID: 2285
		private enum FlstFields
		{
			// Token: 0x040038F2 RID: 14578
			Min,
			// Token: 0x040038F3 RID: 14579
			SiteSubscriptionId = 0,
			// Token: 0x040038F4 RID: 14580
			HostHeader,
			// Token: 0x040038F5 RID: 14581
			SiteFlags,
			// Token: 0x040038F6 RID: 14582
			SiteId,
			// Token: 0x040038F7 RID: 14583
			WebId,
			// Token: 0x040038F8 RID: 14584
			ListId,
			// Token: 0x040038F9 RID: 14585
			LastItemModifiedDate,
			// Token: 0x040038FA RID: 14586
			LastItemDeletedDate,
			// Token: 0x040038FB RID: 14587
			DirName,
			// Token: 0x040038FC RID: 14588
			LeafName,
			// Token: 0x040038FD RID: 14589
			Max
		}
	}
}
