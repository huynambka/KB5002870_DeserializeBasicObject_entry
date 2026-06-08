using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000935 RID: 2357
	internal class SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060061E1 RID: 25057 RVA: 0x002E26FF File Offset: 0x002E08FF
		public SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition()
		{
		}

		// Token: 0x060061E2 RID: 25058 RVA: 0x002E2707 File Offset: 0x002E0907
		public SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x17001BA0 RID: 7072
		// (get) Token: 0x060061E3 RID: 25059 RVA: 0x002E2711 File Offset: 0x002E0911
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("ListAutomaticIndexManagementTimerJobName", new object[0]);
			}
		}

		// Token: 0x17001BA1 RID: 7073
		// (get) Token: 0x060061E4 RID: 25060 RVA: 0x002E2723 File Offset: 0x002E0923
		public override string Description
		{
			get
			{
				return SPResource.GetString("ListAutomaticIndexManagementTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x17001BA2 RID: 7074
		// (get) Token: 0x060061E5 RID: 25061 RVA: 0x002E2735 File Offset: 0x002E0935
		// (set) Token: 0x060061E6 RID: 25062 RVA: 0x002E2758 File Offset: 0x002E0958
		public uint ListSize
		{
			get
			{
				if (this.m_listSize == 0U)
				{
					this.m_listSize = base.WebApplication.MaxItemsPerThrottledOperation / 2U;
				}
				return this.m_listSize;
			}
			set
			{
				if (!base.Farm.CurrentUserIsAdministrator())
				{
					throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
				}
				this.m_listSize = value;
			}
		}

		// Token: 0x060061E7 RID: 25063 RVA: 0x002E2784 File Offset: 0x002E0984
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (jobState.ShouldStop)
			{
				ULS.SendTraceTag(5908489U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting manage auto-indexes early because the timer service signaled the job to stop.", new object[]
				{
					this.Name,
					contentDatabase.ToString()
				});
				return;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			List<Tuple<Guid, Guid, Guid>> largeLists = this.GetLargeLists(contentDatabase);
			if (largeLists != null && largeLists.Count > 0)
			{
				uint maxItemsPerThrottledOperation = base.WebApplication.MaxItemsPerThrottledOperation;
				uint num5 = maxItemsPerThrottledOperation * 4U;
				num5 = Math.Max(maxItemsPerThrottledOperation, num5);
				foreach (Tuple<Guid, Guid, Guid> tuple in largeLists)
				{
					if (jobState.ShouldStop)
					{
						ULS.SendTraceTag(5908490U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting manage auto-indexes early because the timer service signaled the job to stop.", new object[]
						{
							this.Name,
							contentDatabase.ToString()
						});
						break;
					}
					try
					{
						using (SPSite spsite = new SPSite(tuple.Item1))
						{
							using (SPWeb spweb = spsite.OpenWeb(tuple.Item2))
							{
								SPList splist = spweb.Lists[tuple.Item3];
								if ((long)splist.ItemCount <= (long)((ulong)num5))
								{
									Tuple<int, int, int> tuple2 = splist.EnsureManagedIndexes();
									num += splist.Views.Count;
									num2 += tuple2.Item1;
									num3 += tuple2.Item2;
									num4 += tuple2.Item3;
								}
								else
								{
									ULS.SendTraceTag(6095763U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot manage auto-indexes for list: {0}, since it has too many items: {1}", new object[]
									{
										tuple.Item3.ToString(),
										splist.ItemCount.ToString()
									});
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5908491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot manage auto-indexes for list: {0}, and error message: {1}", new object[]
						{
							tuple.Item3.ToString(),
							ex.Message
						});
					}
				}
				ULS.SendTraceTag(5908492U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Large list managed index timer job done with following result: \nTotal number of large lists found = [{0}] \nTotal number of views found = [{1}] \nTotal number of indexable views found = [{2}] \nTotal number of managed-index deleted = [{3}] \nTotal number of managed-index newly added = [{4}] \n", new object[]
				{
					largeLists.Count.ToString(),
					num.ToString(),
					num2.ToString(),
					num3.ToString(),
					num4.ToString()
				});
				return;
			}
			ULS.SendTraceTag(5908493U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot find any lists with item count > {0} and also managed index enabled", new object[] { this.ListSize.ToString() });
		}

		// Token: 0x060061E8 RID: 25064 RVA: 0x002E2AAC File Offset: 0x002E0CAC
		private List<Tuple<Guid, Guid, Guid>> GetLargeLists(SPContentDatabase contentDatabase)
		{
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(5908494U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Content database is null and cannot execute the job further.");
				return null;
			}
			int num = (int)(base.WebApplication.MaxItemsPerThrottledOperation * 2U);
			string text = "\r\n                SELECT TOP (@MaxRowsToReturn)\r\n                    L.tp_SiteId, L.tp_WebId, L.tp_ID\r\n                FROM\r\n                    TVF_Sites_NoLock_ALL() AS S\r\n                CROSS APPLY\r\n                    TVF_AllLists_NoLock_SiteId(S.Id) AS L\r\n                CROSS APPLY\r\n                    TVF_AllListsAux_NoLock_ListId(L.tp_SiteId, L.tp_ID) AS A\r\n                WHERE\r\n                    L.tp_DeleteTransactionId = 0x AND\r\n                    A.ItemCount > @ListSize AND\r\n                    (L.tp_Flags & @DisableAutoIndex = 0)\r\n            ";
			List<Tuple<Guid, Guid, Guid>> list = new List<Tuple<Guid, Guid, Guid>>();
			try
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
				{
					sqlCommand.Parameters.Add("@MaxRowsToReturn", SqlDbType.Int);
					sqlCommand.Parameters["@MaxRowsToReturn"].Value = num;
					sqlCommand.Parameters.Add("@ListSize", SqlDbType.Int);
					sqlCommand.Parameters["@ListSize"].Value = this.ListSize;
					sqlCommand.Parameters.Add("@DisableAutoIndex", SqlDbType.BigInt);
					sqlCommand.Parameters["@DisableAutoIndex"].Value = 4611686018427387904UL;
					using (SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Tuple<Guid, Guid, Guid> tuple = new Tuple<Guid, Guid, Guid>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetGuid(2));
							list.Add(tuple);
						}
					}
				}
				if (list.Count == num)
				{
					ULS.SendTraceTag(5908495U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Too many (>= {0}) large lists with item count > {1} and also managed index enabled in database. We will only process [{2}] large lists of them at this point.", new object[]
					{
						num.ToString(),
						this.ListSize.ToString(),
						num.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(5908496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found [{0}] large lists with item count > {1} and also managed index enabled in database.", new object[]
					{
						list.Count.ToString(),
						this.ListSize.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5908497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get large lists from database {0}: Error message:{1}", new object[]
				{
					contentDatabase.Id.ToString(),
					ex.Message
				});
			}
			return list;
		}

		// Token: 0x04003A71 RID: 14961
		internal const string DefaultName = "job-list-automatic-index-management";

		// Token: 0x04003A72 RID: 14962
		private uint m_listSize;
	}
}
