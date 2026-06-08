using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.ContentEngine.Util.IndexLookup;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

internal class CCALookupService
{
	private IEvaluationService m_queryService;

	private IOperatorDecorator m_decorator;

	private Guid m_hostTenantId;

	private static string componentName = typeof(CCALookupService).Name;

	public CCALookupService(IEvaluationService service, IOperatorDecorator decorator, Guid tenantId)
	{
		m_queryService = service;
		m_decorator = decorator;
		m_hostTenantId = tenantId;
	}

	public bool BuildCoreContainerResource(ref Dictionary<string, Dictionary<long, WordProjectionMapCollection>> coreIndexContainer, out long updateCount, out long stringCount, out string errMessage)
	{
		bool flag = true;
		updateCount = 0L;
		stringCount = 0L;
		errMessage = null;
		if (coreIndexContainer == null)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "BuildCoreContainerResource failed as memory reference passed is null");
			return false;
		}
		CCACoreContainerBuilder cCACoreContainerBuilder = new CCACoreContainerBuilder(m_queryService, m_decorator, coreIndexContainer, m_hostTenantId);
		ULS.SendTraceTag(2457931u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Start building the CoreContainerResource for tenant: {0} by invoking MLO Batch Queries . StartTime: {1}.", new object[2]
		{
			m_hostTenantId.ToString(),
			Utilities.GetCurrentLocalTimeUtc
		});
		flag = ((CTSIndexQueryHelper)cCACoreContainerBuilder).ExecuteBatchQueries();
		ULS.SendTraceTag(2457932u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Completed building the CoreContainerResource for tenant: {0} by invoking MLO Batch Queries . EndTime: {1}.", new object[2]
		{
			m_hostTenantId.ToString(),
			Utilities.GetCurrentLocalTimeUtc
		});
		if (!flag)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "BuildCoreContainerResource has failed for one or more ccametadata terms");
		}
		else
		{
			updateCount = cCACoreContainerBuilder.UpdateCount;
			stringCount = cCACoreContainerBuilder.StringCount;
		}
		return flag;
	}

	public bool BuildAuxilliaryContainerResources(ref HashSet<string> nameMapping, out long updateCount, out long stringCount, out string errMessage)
	{
		bool flag = true;
		updateCount = 0L;
		stringCount = 0L;
		errMessage = null;
		if (nameMapping == null)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "BuildAuxilliaryContainerResources failed as memory reference passed is null");
			return false;
		}
		CCAAuxilliaryContainerBuilder cCAAuxilliaryContainerBuilder = new CCAAuxilliaryContainerBuilder(m_queryService, m_decorator, nameMapping, m_hostTenantId);
		ULS.SendTraceTag(2457933u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Start building the AuxilliaryContainerResources for tenant: {0} by invoking MLO Batch Queries . StartTime: {1}.", new object[2]
		{
			m_hostTenantId.ToString(),
			Utilities.GetCurrentLocalTimeUtc
		});
		flag = ((CTSIndexQueryHelper)cCAAuxilliaryContainerBuilder).ExecuteBatchQueries();
		ULS.SendTraceTag(2457934u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)50, componentName + " : Completed building the AuxilliaryContainerResources for tenant: {0} by invoking MLO Batch Queries . EndTime: {1}.", new object[2]
		{
			m_hostTenantId.ToString(),
			Utilities.GetCurrentLocalTimeUtc
		});
		if (!flag)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "BuildAuxilliaryContainerResources has failed for one or more PreferredName terms");
		}
		else
		{
			updateCount = cCAAuxilliaryContainerBuilder.UpdateCount;
			stringCount = cCAAuxilliaryContainerBuilder.StringCount;
		}
		return flag;
	}

	public bool GetCrawlUpdateCount(string fieldName, out long crawlUpdateCount, out string errMessage)
	{
		bool flag = true;
		errMessage = null;
		crawlUpdateCount = -1L;
		if (string.IsNullOrEmpty(fieldName))
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "GetCrawlUpdateCount failed as input field name is null or empty");
			return false;
		}
		CCAContainerUpdateChecker cCAContainerUpdateChecker = new CCAContainerUpdateChecker(m_queryService, m_decorator, fieldName, m_hostTenantId);
		flag = ((CTSIndexQueryHelper)cCAContainerUpdateChecker).FetchQueryMetadata();
		if (!flag)
		{
			errMessage = string.Format(CultureInfo.InvariantCulture, "GetCrawlUpdateCount has failed to fetch the crawl update count for fieldName: {0}", new object[1] { fieldName });
		}
		else
		{
			crawlUpdateCount = cCAContainerUpdateChecker.CrawlUpdateCount;
		}
		return flag;
	}
}
