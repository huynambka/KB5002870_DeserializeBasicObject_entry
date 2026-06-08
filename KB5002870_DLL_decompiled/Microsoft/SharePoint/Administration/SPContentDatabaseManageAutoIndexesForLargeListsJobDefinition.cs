using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

internal class SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string DefaultName = "job-list-automatic-index-management";

	private uint m_listSize;

	public override string DisplayName => SPResource.GetString("ListAutomaticIndexManagementTimerJobName");

	public override string Description => SPResource.GetString("ListAutomaticIndexManagementTimerJobDescription");

	public uint ListSize
	{
		get
		{
			if (m_listSize == 0)
			{
				m_listSize = base.WebApplication.MaxItemsPerThrottledOperation / 2;
			}
			return m_listSize;
		}
		set
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied"));
			}
			m_listSize = value;
		}
	}

	public SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition()
	{
	}

	public SPContentDatabaseManageAutoIndexesForLargeListsJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(5908489u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting manage auto-indexes early because the timer service signaled the job to stop.", Name, contentDatabase.ToString());
			return;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		List<Tuple<Guid, Guid, Guid>> largeLists = GetLargeLists(contentDatabase);
		if (largeLists != null && largeLists.Count > 0)
		{
			uint maxItemsPerThrottledOperation = base.WebApplication.MaxItemsPerThrottledOperation;
			uint val = maxItemsPerThrottledOperation * 4;
			val = Math.Max(maxItemsPerThrottledOperation, val);
			foreach (Tuple<Guid, Guid, Guid> item in largeLists)
			{
				if (jobState.ShouldStop)
				{
					ULS.SendTraceTag(5908490u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0} for [{1}]: Exiting manage auto-indexes early because the timer service signaled the job to stop.", Name, contentDatabase.ToString());
					break;
				}
				try
				{
					using SPSite sPSite = new SPSite(item.Item1);
					using SPWeb sPWeb = sPSite.OpenWeb(item.Item2);
					SPList sPList = sPWeb.Lists[item.Item3];
					if (sPList.ItemCount <= val)
					{
						Tuple<int, int, int> tuple = sPList.EnsureManagedIndexes();
						num += sPList.Views.Count;
						num2 += tuple.Item1;
						num3 += tuple.Item2;
						num4 += tuple.Item3;
					}
					else
					{
						ULS.SendTraceTag(6095763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Cannot manage auto-indexes for list: {0}, since it has too many items: {1}", item.Item3.ToString(), sPList.ItemCount.ToString());
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5908491u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot manage auto-indexes for list: {0}, and error message: {1}", item.Item3.ToString(), ex.Message);
				}
			}
			ULS.SendTraceTag(5908492u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Large list managed index timer job done with following result: \nTotal number of large lists found = [{0}] \nTotal number of views found = [{1}] \nTotal number of indexable views found = [{2}] \nTotal number of managed-index deleted = [{3}] \nTotal number of managed-index newly added = [{4}] \n", largeLists.Count.ToString(), num.ToString(), num2.ToString(), num3.ToString(), num4.ToString());
		}
		else
		{
			ULS.SendTraceTag(5908493u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Cannot find any lists with item count > {0} and also managed index enabled", ListSize.ToString());
		}
	}

	private List<Tuple<Guid, Guid, Guid>> GetLargeLists(SPContentDatabase contentDatabase)
	{
		if (contentDatabase == null)
		{
			ULS.SendTraceTag(5908494u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Content database is null and cannot execute the job further.");
			return null;
		}
		int num = (int)(base.WebApplication.MaxItemsPerThrottledOperation * 2);
		string sqlstrCmd = "\r\n                SELECT TOP (@MaxRowsToReturn)\r\n                    L.tp_SiteId, L.tp_WebId, L.tp_ID\r\n                FROM\r\n                    TVF_Sites_NoLock_ALL() AS S\r\n                CROSS APPLY\r\n                    TVF_AllLists_NoLock_SiteId(S.Id) AS L\r\n                CROSS APPLY\r\n                    TVF_AllListsAux_NoLock_ListId(L.tp_SiteId, L.tp_ID) AS A\r\n                WHERE\r\n                    L.tp_DeleteTransactionId = 0x AND\r\n                    A.ItemCount > @ListSize AND\r\n                    (L.tp_Flags & @DisableAutoIndex = 0)\r\n            ";
		List<Tuple<Guid, Guid, Guid>> list = new List<Tuple<Guid, Guid, Guid>>();
		try
		{
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlstrCmd))
			{
				sqlCommand.Parameters.Add("@MaxRowsToReturn", SqlDbType.Int);
				sqlCommand.Parameters["@MaxRowsToReturn"].Value = num;
				sqlCommand.Parameters.Add("@ListSize", SqlDbType.Int);
				sqlCommand.Parameters["@ListSize"].Value = ListSize;
				sqlCommand.Parameters.Add("@DisableAutoIndex", SqlDbType.BigInt);
				sqlCommand.Parameters["@DisableAutoIndex"].Value = 4611686018427387904uL;
				using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sqlCommand);
				while (sqlDataReader.Read())
				{
					Tuple<Guid, Guid, Guid> item = new Tuple<Guid, Guid, Guid>(sqlDataReader.GetGuid(0), sqlDataReader.GetGuid(1), sqlDataReader.GetGuid(2));
					list.Add(item);
				}
			}
			if (list.Count == num)
			{
				ULS.SendTraceTag(5908495u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Too many (>= {0}) large lists with item count > {1} and also managed index enabled in database. We will only process [{2}] large lists of them at this point.", num.ToString(), ListSize.ToString(), num.ToString());
			}
			else
			{
				ULS.SendTraceTag(5908496u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found [{0}] large lists with item count > {1} and also managed index enabled in database.", list.Count.ToString(), ListSize.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5908497u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Cannot get large lists from database {0}: Error message:{1}", contentDatabase.Id.ToString(), ex.Message);
		}
		return list;
	}
}
