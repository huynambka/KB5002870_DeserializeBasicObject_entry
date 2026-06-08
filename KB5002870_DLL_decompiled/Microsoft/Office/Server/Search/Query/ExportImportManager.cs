using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query;

public class ExportImportManager : ISearchQueryConfigurationPortabilityHandler
{
	private SearchServiceApplicationProxy _searchProxy;

	private SearchServiceApplication _searchServiceApplication;

	private int _recordCountPerChunk = 100;

	public int RecordCountPerChunk
	{
		get
		{
			return _recordCountPerChunk;
		}
		set
		{
			_recordCountPerChunk = value;
		}
	}

	public ExportImportManager(SearchServiceApplicationProxy searchProxy)
	{
		if ((SPPersistedObject)(object)searchProxy == (SPPersistedObject)null)
		{
			throw new NullReferenceException("SearchServiceApplicationProxy must not be null");
		}
		_searchProxy = searchProxy;
		_searchServiceApplication = null;
	}

	public ExportImportManager(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new NullReferenceException("SearchServiceApplication must not be null");
		}
		_searchProxy = null;
		_searchServiceApplication = searchApplication;
	}

	public void ExportQueryConfiguration(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage)
	{
		ULS.SendTraceTag(1974673u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Starting Export");
		if ((SPPersistedObject)(object)_searchServiceApplication == (SPPersistedObject)null)
		{
			List<SearchQueryConfigurationSettings> list = new List<SearchQueryConfigurationSettings>();
			int num = 0;
			bool flag = true;
			while (flag)
			{
				flag = ExportQueryConfigurationChunk(owningScope, out var outPackage2, num, _recordCountPerChunk);
				num++;
				list.Add(outPackage2);
			}
			outPackage = new SearchQueryConfigurationSettings();
			outPackage.AssembleFrom(list);
		}
		else
		{
			ExportImportOperations exportImportOperations = new ExportImportOperations(_searchServiceApplication);
			exportImportOperations.ExportQueryConfiguration(owningScope, out outPackage);
			LogData(outPackage, "Export");
		}
		ULS.SendTraceTag(1974674u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Completed Export");
	}

	private void LogData(SearchQueryConfigurationSettings data, string operation)
	{
		string output = $"ExportImportManager:  {operation} data: {((data.Sources != null) ? data.Sources.Count : 0)} Sources, {((data.QueryRules != null) ? data.QueryRules.Count : 0)} QueryRules, {((data.QueryRuleGroups != null) ? data.QueryRuleGroups.Count : 0)} QueryRuleGroups, {((data.ResultTypes != null) ? data.ResultTypes.Count : 0)} ResultItemTypes, {((data.BestBets != null) ? data.BestBets.Count : 0)} BestBets, {((data.UserSegments != null) ? data.UserSegments.Count : 0)} UserSegments";
		ULS.SendTraceTag(1974675u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, output);
	}

	public bool ExportQueryConfigurationChunk(SearchObjectOwner owningScope, out SearchQueryConfigurationSettings outPackage, int chunkNo, int chunkSize)
	{
		bool result;
		if ((SPPersistedObject)(object)_searchServiceApplication == (SPPersistedObject)null)
		{
			result = _searchProxy.ExportQueryConfigurationChunk(owningScope, out outPackage, chunkNo, chunkSize);
			ULS.SendTraceTag(2200610u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, $"ExportImportManager: Proxy: ExportQueryConfigurationChunk returned chunk # {chunkNo}");
		}
		else
		{
			ExportImportOperations exportImportOperations = new ExportImportOperations(_searchServiceApplication);
			result = exportImportOperations.ExportQueryConfigurationChunk(owningScope, out outPackage, chunkNo, chunkSize);
			LogData(outPackage, "Export Chunk");
		}
		return result;
	}

	public void ImportQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters)
	{
		ImportQueryConfigurationFull(owningScope, package, queryTemplateParameters, isFullTenantImport: false);
	}

	public void ImportQueryConfigurationFull(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package, Dictionary<string, string> queryTemplateParameters, bool isFullTenantImport)
	{
		ULS.SendTraceTag(1974680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Starting Import");
		if ((SPPersistedObject)(object)_searchServiceApplication == (SPPersistedObject)null)
		{
			List<SearchQueryConfigurationSettings> list = package.Split(_recordCountPerChunk);
			foreach (SearchQueryConfigurationSettings item in list)
			{
				_searchProxy.ImportQueryConfigurationFull(owningScope, item, queryTemplateParameters, isFullTenantImport);
			}
		}
		else
		{
			ExportImportOperations exportImportOperations = new ExportImportOperations(_searchServiceApplication);
			_searchServiceApplication.EnsureSearchObjectOwner(owningScope);
			exportImportOperations.ImportQueryConfigurationFull(owningScope, package, queryTemplateParameters, isFullTenantImport);
			LogData(package, "Imported");
		}
		ULS.SendTraceTag(1974681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Completed Import");
	}

	public void DeleteQueryConfiguration(SearchObjectOwner owningScope, SearchQueryConfigurationSettings package)
	{
		ULS.SendTraceTag(2466592u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Starting Import");
		if ((SPPersistedObject)(object)_searchServiceApplication == (SPPersistedObject)null)
		{
			List<SearchQueryConfigurationSettings> list = package.Split(_recordCountPerChunk);
			foreach (SearchQueryConfigurationSettings item in list)
			{
				_searchProxy.DeleteQueryConfiguration(owningScope, item);
			}
		}
		else
		{
			ExportImportOperations exportImportOperations = new ExportImportOperations(_searchServiceApplication);
			exportImportOperations.DeleteQueryConfiguration(owningScope, package);
			LogData(package, "Deleted");
		}
		ULS.SendTraceTag(2466593u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "ExportImportManager: Completed Deletion");
	}

	public void ImportFromFederatedLocation(SearchObjectOwner owningScope, string uri)
	{
		Source source = CreateNewSource(owningScope);
		source.ImportFromFederatedLocation(uri);
		source.Commit();
	}

	public void ImportFromFederatedLocation(SearchObjectOwner owningScope, Stream stream)
	{
		Source source = CreateNewSource(owningScope);
		source.ImportFromFederatedLocation(stream);
		source.Commit();
	}

	private Source CreateNewSource(SearchObjectOwner owningScope)
	{
		FederationManager federationManager = ((!((SPPersistedObject)(object)_searchServiceApplication != (SPPersistedObject)null)) ? new FederationManager(_searchProxy) : new FederationManager(_searchServiceApplication));
		return federationManager.CreateSource(owningScope);
	}
}
