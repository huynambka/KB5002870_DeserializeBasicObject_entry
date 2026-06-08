using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;

namespace Microsoft.Office.Server.Search.Administration;

public abstract class LinksStoreSettingsBase<T>
{
	private List<Guid> _bucketMap = new List<Guid>();

	protected SearchServiceApplication searchApp { get; set; }

	protected int version { get; set; }

	protected int partitionVersion { get; set; }

	protected int storageVersion { get; set; }

	protected T repartitioning { get; set; }

	protected List<Guid> bucketMap => _bucketMap;

	public SearchServiceApplication SearchServiceApplication => searchApp;

	protected abstract string InitPartitionInfoSprocName { get; }

	protected abstract string GetPartitionsSprocName { get; }

	protected abstract string SetRepartitioningSprocName { get; }

	protected abstract string UpdatePartitionSprocName { get; }

	internal virtual T LinksStoreRepartitioningInProgress
	{
		get
		{
			return repartitioning;
		}
		set
		{
			repartitioning = value;
		}
	}

	protected LinksStoreSettingsBase(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		version = -1;
		partitionVersion = -1;
		storageVersion = -1;
		searchApp = (SearchServiceApplication)((SPPersistedObject)ssa).Clone();
		CopyLinksStoreSettings(ssa, searchApp);
		Refresh();
	}

	protected void ValidateWriteAccess()
	{
		if (!searchApp.CheckAdministrationAccess((SPCentralAdministrationRights)144115188075855872L))
		{
			throw new SecurityException();
		}
	}

	public abstract void Refresh();

	internal virtual void InitPartitions()
	{
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(InitPartitionInfoSprocName);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlSession.ExecuteNonQuery(sqlCommand);
	}

	private void LoadPartitions()
	{
		if (_bucketMap != null && _bucketMap.Count != 0)
		{
			return;
		}
		if (_bucketMap == null)
		{
			_bucketMap = new List<Guid>();
		}
		ULS.SendTraceTag(2230469u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "LinksStoreSettings: Get partitioning info");
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		List<Guid> list = new List<Guid>();
		list.Capacity = 4096;
		using (SqlCommand sqlCommand = new SqlCommand(GetPartitionsSprocName))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand))
			{
				while (sqlDataReader.Read())
				{
					int num = (int)sqlDataReader[0];
					Guid guid = (Guid)sqlDataReader[1];
					if (num >= list.Count)
					{
						list.Insert(num, guid);
					}
					else
					{
						list[num] = guid;
					}
				}
			}
			if (list.Count != 4096)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "LinksStoreSettings: Number of partitions [{0}] doesn't match number of partitions [{1}]", new object[2] { list.Count, 4096 }));
			}
			for (int i = 0; i < list.Count; i++)
			{
				_ = list[i];
				if (list[i] == Guid.Empty)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "LinksStoreSettings: Partitions [{0}] doesn't have linksStores assigned", new object[1] { i }));
				}
			}
		}
		_bucketMap = list;
	}

	protected void SetLinksStoreRepartitioningInProgress(SqlDbType dbType, T value)
	{
		ValidateWriteAccess();
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(SetRepartitioningSprocName);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@repartitioning", dbType).Value = value;
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		if (num == version + 1)
		{
			repartitioning = value;
			version = num;
		}
		else
		{
			Refresh();
		}
	}

	internal virtual void UpdatePartition(short bucketId, Guid newStoreId)
	{
		ULS.SendTraceTag(2230470u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "LinksStoreSettings: Update partition bucket {0}, new store {1}", bucketId, newStoreId);
		SqlSession sqlSession = searchApp.SearchAdminDatabase.SqlSession;
		using SqlCommand sqlCommand = new SqlCommand(UpdatePartitionSprocName);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@bucketId", SqlDbType.Int).Value = bucketId;
		sqlCommand.Parameters.Add("@linksStoreId", SqlDbType.UniqueIdentifier).Value = newStoreId;
		sqlSession.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		if (num == partitionVersion + 1)
		{
			if (bucketMap != null && bucketMap.Count > bucketId)
			{
				bucketMap[bucketId] = newStoreId;
			}
		}
		else
		{
			bucketMap.Clear();
		}
		partitionVersion = num;
	}

	internal virtual Guid GetPartition(int partitionInd)
	{
		lock (bucketMap)
		{
			LoadPartitions();
			return bucketMap[partitionInd];
		}
	}

	protected abstract void CopyLinksStoreSettings(SearchServiceApplication ssaFrom, SearchServiceApplication ssaTo);
}
