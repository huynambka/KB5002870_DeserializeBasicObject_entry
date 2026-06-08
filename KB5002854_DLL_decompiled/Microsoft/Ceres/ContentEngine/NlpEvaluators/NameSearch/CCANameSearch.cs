using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.Operators.Parsing;
using Microsoft.Ceres.Evaluation.Services;
using Microsoft.Ceres.NlpBase.Phonetic;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators.NameSearch;

public abstract class CCANameSearch : CCANameSearch, ICCASearcher
{
	private IFuzzySearcher m_fuzzyNameSearcher;

	private static string componentName = typeof(CCANameSearch).Name;

	public virtual string ProjectionModelCatalog { get; set; }

	public virtual CCAPostProcessingType CCAPostProcessing => CCAPostProcessingType.None;

	public CCANameSearch(IEvaluationService service, IOperatorDecorator decorator)
	{
		m_fuzzyNameSearcher = CCASearcherFactory.GetFuzzySearcher(service, decorator);
	}

	protected virtual CCAAnalysis GenerateAlternateNames(QueryWord query, out List<MinedTerm> minedResultCollection)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		CCAAnalysis cCAAnalysis = CCAAnalysis.NoAltNames;
		minedResultCollection = null;
		if (string.IsNullOrEmpty(query.QueryString))
		{
			return CCAAnalysis.DirtyQuery;
		}
		if ((int)((CCANameSearch)this).CCANameSearchType == 3 && m_fuzzyNameSearcher == null)
		{
			return CCAAnalysis.NoAltNames;
		}
		try
		{
			return m_fuzzyNameSearcher.ExecuteQuery(query, this, out minedResultCollection);
		}
		catch (Exception)
		{
			return CCAAnalysis.Failed;
		}
	}

	public bool InitializeSearcher(Dictionary<CCAExposedProperties, string> exposedProperties, out string initErrMsg)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		bool flag = true;
		initErrMsg = null;
		if (exposedProperties != null)
		{
			Dictionary<CCAExposedProperties, string>.Enumerator enumerator = exposedProperties.GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<CCAExposedProperties, string> current = enumerator.Current;
				switch (current.Key)
				{
				case CCAExposedProperties.MinedResultsThreshold:
				{
					int result = 0;
					if (int.TryParse(current.Value, out result))
					{
						((CCANameSearch)this).MinedResultsThreshold = result;
					}
					break;
				}
				case CCAExposedProperties.ProjectionModelCatalog:
					ProjectionModelCatalog = current.Value;
					break;
				}
			}
		}
		if ((int)((CCANameSearch)this).CCANameSearchType != 3)
		{
			flag = m_fuzzyNameSearcher.InitializeFuzzySearchSystem(this, out initErrMsg);
			if (!flag)
			{
				ULS.SendTraceTag(2457990u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Failed to initialize the fuzzy search system. Exception encountered: <name>{0}</name>", new object[1] { initErrMsg });
				return flag;
			}
		}
		return flag;
	}

	public bool BootStrapSearcher(Guid tenantId, out string errorMessage)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		bool flag = true;
		errorMessage = null;
		if ((int)((CCANameSearch)this).CCANameSearchType == 3 && m_fuzzyNameSearcher == null)
		{
			errorMessage = string.Format(CultureInfo.InvariantCulture, "Bootstrapping for tenant: {0} is incomplete. The Fuzzy Searcher system has not yet been built. This is expected.", new object[1] { tenantId });
			return false;
		}
		flag = m_fuzzyNameSearcher.BootstrapFuzzySearchSystem(this, tenantId, out errorMessage);
		if (!flag && (int)((CCANameSearch)this).CCANameSearchType == 3)
		{
			ULS.SendTraceTag(2457991u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)100, componentName + " : Bootstrapping of the Fuzzy search system for tenant:{0} incomplete. Message: <name>{1}</name>", new object[2] { tenantId, errorMessage });
		}
		return flag;
	}

	public CCAAnalysis ExecuteSearcher(QueryWord query, out List<MinedTerm> minedResultCollection)
	{
		return GenerateAlternateNames(query, out minedResultCollection);
	}

	public CCANameTriState VerifyIfNameTermExists(Guid tenantId, string queryTerm, double maxOccurrenceThreshold, out double occurrence, out HashSet<int> docIds)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		CCANameTriState result = CCANameTriState.Unknown;
		occurrence = 0.0;
		docIds = null;
		if ((int)((CCANameSearch)this).CCANameSearchType == 3 && m_fuzzyNameSearcher == null)
		{
			return CCANameTriState.Unknown;
		}
		try
		{
			result = m_fuzzyNameSearcher.VerifyIfNameTermExists(tenantId, queryTerm, maxOccurrenceThreshold, out occurrence, out docIds);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2457992u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception:{0} encountered while attempting to verify if name-term exists for query on tenant: {1}. StackTrace: {2}", new object[3]
			{
				ex.GetType(),
				tenantId,
				ex.StackTrace
			});
		}
		return result;
	}

	public Dictionary<Guid, List<string>> FetchAllPeopleNames()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Dictionary<Guid, List<string>> result = null;
		if ((int)((CCANameSearch)this).CCANameSearchType == 3 && m_fuzzyNameSearcher == null)
		{
			return null;
		}
		try
		{
			result = m_fuzzyNameSearcher.FetchAllPeopleNames();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2457993u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CCANameSearch, (ULSTraceLevel)10, componentName + " : Exception:{0} encountered while attempting to fetch names across all tenants. StackTrace: {1}", new object[2]
			{
				ex.GetType(),
				ex.StackTrace
			});
		}
		return result;
	}
}
