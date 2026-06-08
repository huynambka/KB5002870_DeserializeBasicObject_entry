using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class IndexSystemRepository : IIndexSystemRepository
{
	private readonly string constellationName;

	private readonly SearchIndexSystemDao indexSystemDao;

	private readonly List<SearchIndexSystemInfo> indexSystems = new List<SearchIndexSystemInfo>();

	private readonly IIndexSystemGenerator indexSystemGenerator;

	internal IndexSystemRepository(ISearchServiceApplicationAccessor ssa, string constellationName)
		: this(ssa, constellationName, null)
	{
	}

	internal IndexSystemRepository(ISearchServiceApplicationAccessor ssa, string constellationName, IIndexSystemGenerator indexSystemGenerator)
	{
		this.constellationName = constellationName;
		indexSystemDao = new SearchIndexSystemDao(ssa, constellationName);
		this.indexSystemGenerator = indexSystemGenerator;
	}

	private IEnumerable<SearchIndexSystemInfo> GenerateDefaults()
	{
		if (indexSystemGenerator == null)
		{
			return indexSystems.ToList();
		}
		return indexSystemGenerator.Generate();
	}

	private IEnumerable<SearchIndexSystemInfo> ReadAllFromDb()
	{
		IEnumerable<SearchIndexSystemInfo> enumerable = indexSystemDao.LoadAll();
		if (!enumerable.Any())
		{
			return GenerateDefaults();
		}
		return enumerable;
	}

	public IEnumerable<SearchIndexSystemInfo> GetAll()
	{
		if (indexSystemDao.TableExists())
		{
			return ReadAllFromDb();
		}
		if (!indexSystems.Any())
		{
			return GenerateDefaults();
		}
		return indexSystems.ToList();
	}

	public IEnumerable<SearchIndexSystemInfo> GetAll(IndexSystemIndexType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return from x in GetAll()
			where x.Type == type
			select x;
	}

	public SearchIndexSystemInfo Get(string indexSystemName)
	{
		return GetAll().FirstOrDefault((SearchIndexSystemInfo info) => info.IndexSystemName.Equals(indexSystemName));
	}

	public SearchIndexSystemInfo Get(int indexSystemOrdinal, IndexSystemIndexType type)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return GetAll().FirstOrDefault((SearchIndexSystemInfo info) => info.Ordinal.Equals(indexSystemOrdinal) && info.Type == type);
	}

	public virtual void Update(SearchIndexSystemInfo newIndexSystemInfo, SearchIndexSystemInfo oldIndexSystemInfo)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		foreach (SearchIndexSystemInfo item in GetAll())
		{
			if (item.Ordinal == oldIndexSystemInfo.Ordinal && item.Type == oldIndexSystemInfo.Type)
			{
				if (!item.Equals(oldIndexSystemInfo))
				{
					throw new OutdatedUpdateException(string.Concat("Existing index system information doesn't match the updated reference: Expected ", item, ", got ", oldIndexSystemInfo));
				}
				break;
			}
		}
		if (indexSystemDao.TableExists())
		{
			indexSystemDao.Update(newIndexSystemInfo, oldIndexSystemInfo);
			return;
		}
		indexSystems.RemoveAll((SearchIndexSystemInfo x) => x.Ordinal == newIndexSystemInfo.Ordinal && x.Type == newIndexSystemInfo.Type);
		indexSystems.Add(newIndexSystemInfo);
	}

	private void VerifyAddition(SearchIndexSystemInfo newIndexSystem)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		foreach (SearchIndexSystemInfo item in GetAll())
		{
			if (item.IndexSystemName.Equals(newIndexSystem.IndexSystemName))
			{
				throw new InvalidOperationException("Another index system is registered with name " + newIndexSystem.IndexSystemName + ": " + item);
			}
			if (item.Ordinal == newIndexSystem.Ordinal && item.Type == newIndexSystem.Type)
			{
				throw new InvalidOperationException(string.Concat("Another index system is registered with ordinal ", newIndexSystem.Ordinal, " for type ", newIndexSystem.Type, " : ", item));
			}
		}
	}

	public virtual void Add(SearchIndexSystemInfo indexSystemInfo)
	{
		ULS.SendTraceTag(18449747u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Attempting to add index system info to MSSIndexSystemData for constellation {0}: {1}", constellationName, indexSystemInfo);
		VerifyAddition(indexSystemInfo);
		if (indexSystemDao.TableExists())
		{
			indexSystemDao.Store(indexSystemInfo);
		}
		else
		{
			indexSystems.Add(indexSystemInfo);
		}
	}

	public void Remove(string indexSystemName)
	{
		ULS.SendTraceTag(18449748u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Attempting to remove index system info from MSSIndexSystemData for constellation {0}: {1}", constellationName, indexSystemName);
		foreach (SearchIndexSystemInfo item in GetAll())
		{
			if (item.IndexSystemName.Equals(indexSystemName))
			{
				if (indexSystemDao.TableExists())
				{
					indexSystemDao.Delete(item);
				}
				else
				{
					indexSystems.Remove(item);
				}
				break;
			}
		}
	}
}
