using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal sealed class IndexedQuery
{
	internal const int FallbackIDNotRetrieved = -1;

	private QueryClauseCollection indexedQueryClauses = new QueryClauseCollection();

	private FieldIndexRef fieldIndexToUse;

	private int fallbackLowerLimitID = -1;

	private ParsedCamlQuery parsedQueryShared;

	private bool isUnfilteredOrderByIndex;

	public QueryClauseCollection IndexedQueryClauses => indexedQueryClauses;

	public FieldIndexRef IndexToUse => fieldIndexToUse;

	public int FallbackLowerLimitID => fallbackLowerLimitID;

	public string IndexKey
	{
		get
		{
			if (IndexToUse == null)
			{
				return string.Empty;
			}
			return IndexToUse.FieldIndexKey;
		}
	}

	public ParsedCamlQuery ParsedQuery => parsedQueryShared;

	internal bool SupportsIndexedFallbackQuery
	{
		get
		{
			if (!IsUnfilteredOrderByIndex)
			{
				return IndexToUse.SupportsIndexedClauses(IndexedQueryClauses, forFallback: true);
			}
			return false;
		}
	}

	internal bool IsUnfilteredOrderByIndex => isUnfilteredOrderByIndex;

	public IndexedQuery(ParsedCamlQuery camlQuery, FieldIndexRef usingIndex, QueryClauseCollection indexClauses)
	{
		CommonUtility.ConfirmNotNull(camlQuery, "camlQuery");
		CommonUtility.ConfirmNotNull(usingIndex, "usingIndex");
		CommonUtility.ConfirmNotNull(indexClauses, "indexClauses");
		parsedQueryShared = camlQuery;
		fieldIndexToUse = usingIndex;
		indexedQueryClauses = indexClauses;
	}

	public string GenerateIndexedQueryXml()
	{
		return parsedQueryShared.GenerateCamlXmlForIndexedClauses(IndexedQueryClauses, IndexToUse);
	}

	internal string GenerateIndexedFallbackQueryXml(SPWeb targetWeb, SPList targetList, SPViewScope queryScope)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return parsedQueryShared.GenerateCamlXmlWithIndexedFallback(targetWeb, targetList, queryScope, IndexedQueryClauses, IndexToUse, out fallbackLowerLimitID);
	}

	public static IndexedQueryCollection GetApplicableIndexedQueries(string originalCamlQuery, SPList targetList)
	{
		if (string.IsNullOrEmpty(originalCamlQuery))
		{
			return new IndexedQueryCollection();
		}
		return GetApplicableIndexedQueries(new ParsedCamlQuery(originalCamlQuery), targetList);
	}

	internal static IndexedQueryCollection GetApplicableIndexedQueries(ParsedCamlQuery parsedQuery, SPList targetList)
	{
		CommonUtility.ConfirmNotNull(targetList, "targetList");
		CommonUtility.ConfirmNotNull(parsedQuery, "parsedQuery");
		IndexedQueryCollection indexedQueryCollection = new IndexedQueryCollection();
		FieldIndexDictionary availableIndicesForList = FieldIndexDictionary.GetAvailableIndicesForList(targetList);
		if (availableIndicesForList.Count > 0 && (parsedQuery.AllAndedClauses.Count > 0 || availableIndicesForList.Contains(parsedQuery.FirstOrderByFieldName)))
		{
			foreach (FieldIndexRef item in availableIndicesForList)
			{
				IndexedQuery indexedQuery = TryGetIndexedQuery(parsedQuery, item);
				if (indexedQuery != null)
				{
					indexedQuery.CorrectIndexedCamlClauseTypes();
					indexedQueryCollection.Add(indexedQuery);
					ULS.SendTraceTag(1647851106u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Found Applicable Indexed Query [{0}]: {1}", indexedQuery.ToString(), indexedQuery.GenerateIndexedQueryXml());
				}
			}
		}
		return indexedQueryCollection;
	}

	private void CorrectIndexedCamlClauseTypes()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		foreach (QueryClause indexedQueryClause in IndexedQueryClauses)
		{
			if (indexedQueryClause.FieldName == IndexToUse.FieldName)
			{
				indexedQueryClause.CorrectClauseXmlValueType(IndexToUse.FieldType);
			}
			if (IndexToUse.IsCompoundIndex && indexedQueryClause.FieldName == IndexToUse.FieldNameSecondary)
			{
				indexedQueryClause.CorrectClauseXmlValueType(IndexToUse.FieldTypeSecondary);
			}
		}
	}

	private static IndexedQuery TryGetIndexedQuery(ParsedCamlQuery parsedQuery, FieldIndexRef indexToTry)
	{
		if (indexToTry.IsNoIndex)
		{
			return null;
		}
		IndexedQuery indexedQuery = null;
		if (indexToTry.IsCompoundIndex && parsedQuery.AndedClauseLookup.Contains(indexToTry.FieldName) && parsedQuery.AndedClauseLookup.Contains(indexToTry.FieldNameSecondary))
		{
			QueryClauseCollection fieldQueryClauses = parsedQuery.AndedClauseLookup[indexToTry.FieldName];
			QueryClauseCollection fieldQueryClauses2 = parsedQuery.AndedClauseLookup[indexToTry.FieldNameSecondary];
			QueryClause queryClause = TryGetValidCompoundIndexClause(indexToTry, fieldQueryClauses, isSecondaryField: false);
			QueryClause queryClause2 = TryGetValidCompoundIndexClause(indexToTry, fieldQueryClauses2, isSecondaryField: true);
			if (indexToTry.SupportsCompoundIndexedClauses(queryClause, queryClause2, forFallback: false))
			{
				QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
				queryClauseCollection.Add(queryClause);
				queryClauseCollection.Add(queryClause2);
				indexedQuery = new IndexedQuery(parsedQuery, indexToTry, queryClauseCollection);
			}
		}
		else if (!indexToTry.IsCompoundIndex && parsedQuery.AndedClauseLookup.Contains(indexToTry.FieldName))
		{
			QueryClauseCollection queryClauseCollection2 = parsedQuery.AndedClauseLookup[indexToTry.FieldName];
			if (queryClauseCollection2 != null)
			{
				QueryClause queryClause3 = TryGetValidSingleIndexClause(indexToTry, queryClauseCollection2);
				if (queryClause3 != null)
				{
					QueryClauseCollection queryClauseCollection3 = new QueryClauseCollection();
					queryClauseCollection3.Add(queryClause3);
					indexedQuery = new IndexedQuery(parsedQuery, indexToTry, queryClauseCollection3);
				}
			}
		}
		else if (!indexToTry.IsCompoundIndex && parsedQuery.CanGenerateCamlXmlForUnfilteredOrderByIndex(indexToTry))
		{
			indexedQuery = new IndexedQuery(parsedQuery, indexToTry, new QueryClauseCollection());
			indexedQuery.isUnfilteredOrderByIndex = true;
		}
		return indexedQuery;
	}

	private static QueryClause TryGetValidSingleIndexClause(FieldIndexRef indexToTry, QueryClauseCollection queryClauses)
	{
		foreach (QueryClause queryClause in queryClauses)
		{
			if (indexToTry.SupportsSingleIndexedClause(queryClause, forFallback: false))
			{
				return queryClause;
			}
		}
		return null;
	}

	private static QueryClause TryGetValidCompoundIndexClause(FieldIndexRef indexToTry, QueryClauseCollection fieldQueryClauses, bool isSecondaryField)
	{
		if (!indexToTry.IsCompoundIndex)
		{
			return null;
		}
		QueryClause result = null;
		foreach (QueryClause fieldQueryClause in fieldQueryClauses)
		{
			if (fieldQueryClause.IsEquality && indexToTry.SupportsCompoundIndexedClause(fieldQueryClause, isSecondaryField, forFallback: false))
			{
				result = fieldQueryClause;
				break;
			}
			if (indexToTry.SupportsCompoundIndexedClause(fieldQueryClause, isSecondaryField, forFallback: false))
			{
				result = fieldQueryClause;
			}
		}
		return result;
	}

	public override string ToString()
	{
		if (IndexToUse != null && IndexedQueryClauses != null)
		{
			if (IsUnfilteredOrderByIndex)
			{
				return "UnfilteredOrderByIndex:" + IndexKey;
			}
			return IndexedQueryClauses.ToString() + (IndexToUse.IsCompoundIndex ? ("CompoundIndex:" + IndexToUse.ToString()) : "SingleIndex");
		}
		return base.ToString();
	}
}
