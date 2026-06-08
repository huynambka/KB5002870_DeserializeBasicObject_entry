using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001311 RID: 4881
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPContentTypeUsage
	{
		// Token: 0x0600C293 RID: 49811 RVA: 0x004EB5F3 File Offset: 0x004E97F3
		private SPContentTypeUsage()
		{
		}

		// Token: 0x17003A39 RID: 14905
		// (get) Token: 0x0600C294 RID: 49812 RVA: 0x004EB5FB File Offset: 0x004E97FB
		public SPContentTypeId Id
		{
			get
			{
				return this.m_ctid;
			}
		}

		// Token: 0x17003A3A RID: 14906
		// (get) Token: 0x0600C295 RID: 49813 RVA: 0x004EB603 File Offset: 0x004E9803
		public string Url
		{
			get
			{
				return this.m_strUrl;
			}
		}

		// Token: 0x17003A3B RID: 14907
		// (get) Token: 0x0600C296 RID: 49814 RVA: 0x004EB60B File Offset: 0x004E980B
		public bool IsUrlToList
		{
			get
			{
				return this.m_bIsUrlToList;
			}
		}

		// Token: 0x0600C297 RID: 49815 RVA: 0x004EB614 File Offset: 0x004E9814
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.InterfaceType)]
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		public static IList<SPContentTypeUsage> GetUsages(SPContentType contentType)
		{
			SPWeb web = contentType.Web;
			List<SPContentTypeUsage> list = new List<SPContentTypeUsage>();
			SPSite site = web.Site;
			SPContentTypeId id = contentType.Id;
			if (contentType.List != null)
			{
				list.Add(new SPContentTypeUsage
				{
					m_ctid = contentType.Id,
					m_bIsUrlToList = true,
					m_strUrl = contentType.List.RootFolder.ServerRelativeUrl
				});
			}
			else
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("proc_ListContentTypeInUse");
					spsqlCommand.Parameters.AddWithValue("@SiteId", site.ID);
					spsqlCommand.Parameters.AddWithValue("@ContentTypeId", id.ToByteArray());
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(new SPContentTypeUsage
							{
								m_ctid = new SPContentTypeId(sqlDataReader[0] as byte[]),
								m_bIsUrlToList = false,
								m_strUrl = "/" + (sqlDataReader[1] as string)
							});
						}
						if (sqlDataReader.NextResult())
						{
							while (sqlDataReader.Read())
							{
								list.Add(new SPContentTypeUsage
								{
									m_ctid = new SPContentTypeId(sqlDataReader[0] as byte[]),
									m_bIsUrlToList = true,
									m_strUrl = "/" + (sqlDataReader[1] as string)
								});
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x04007257 RID: 29271
		private string m_strUrl;

		// Token: 0x04007258 RID: 29272
		private bool m_bIsUrlToList;

		// Token: 0x04007259 RID: 29273
		private SPContentTypeId m_ctid;
	}
}
