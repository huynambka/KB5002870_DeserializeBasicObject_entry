using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Web;
using System.Web.Caching;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal sealed class ParsedCamlQuery
{
	internal const string XPathAllDescendentAndedClauses = "./*[not(self::And)] | .//*[not(self::And) and parent::And and not(ancestor::Or)]";

	internal const string XmlQueryElementName = "Query";

	internal const string XPathQueryElement = "/View/Query";

	internal const string XmlWhereElementName = "Where";

	internal const string XmlWithIndexElementName = "WithIndex";

	internal const string XmlOrderByElementName = "OrderBy";

	internal const string XPathWhereElement = "/View/Query/Where";

	internal const string XPathWithIndexElement = "/View/Query/WithIndex";

	internal const string XPathOrderByElement = "/View/Query/OrderBy";

	internal const string XmlAttributeNameID = "ID";

	private const string CAMLUnfilteredQueryOrderByIndexFormat = "<Where>\r\n    <IsNotNull><FieldRef Name=\"{0}\"/></IsNotNull>\r\n</Where>\r\n<OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>";

	private const string CAMLIndexedPreFallBackLimitFindingQueryFormat = "<View Scope=\"{0}\">\r\n    <ViewFields><FieldRef Name=\"ID\"/>{1}</ViewFields>\r\n    <Query>\r\n    <OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>\r\n    {2}\r\n    </Query>\r\n    <RowLimit Paged=\"TRUE\">{3}</RowLimit>\r\n    <Aggregations Value=\"Off\" />\r\n</View>";

	private const string CAMLSimplePreFallBackLimitFindingQueryFormat = "<View Scope=\"{0}\">\r\n    <ViewFields><FieldRef Name=\"ID\"/></ViewFields>\r\n    <Query>\r\n    <OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>\r\n    </Query>\r\n    <RowLimit Paged=\"TRUE\">{1}</RowLimit>\r\n    <Aggregations Value=\"Off\" />\r\n</View>";

	private const string CAMLWhereQueryFormat = "<Where>{0}</Where>";

	private const string CAMLWithIndexQueryFormat = "<WithIndex ID=\"{0}\">{1}</WithIndex>";

	private const string CAMLFieldRefFormat = "<FieldRef Name=\"{0}\"/>";

	private const double PreFallbackThresholdPercentage = 0.25;

	private string originalCamlQueryXmlString;

	private XmlDocument parsedCamlQueryDoc;

	private QueryClauseFieldLookupCollection allAndedClausesLookup = new QueryClauseFieldLookupCollection();

	private XmlNode queryElement;

	private XmlNode queryWhereElement;

	private XmlNode queryWithIndexElement;

	private XmlNode queryOrderByElement;

	private string firstOrderByFieldName = string.Empty;

	private Guid withIndexId = Guid.Empty;

	private QueryClauseFieldLookupCollection allAndedWithIndexClauses = new QueryClauseFieldLookupCollection();

	private static int LowerLimitIDCacheTimeoutMinutes = 15;

	public string OriginalCamlQuery => originalCamlQueryXmlString;

	public string FirstOrderByFieldName => firstOrderByFieldName;

	public QueryClauseCollection AllAndedClauses => allAndedClausesLookup.AllClauses;

	public QueryClauseCollection AllAndedWithIndexClauses => allAndedWithIndexClauses.AllClauses;

	public QueryClauseFieldLookupCollection AndedClauseLookup => allAndedClausesLookup;

	public ParsedCamlQuery(string camlQueryXml)
	{
		originalCamlQueryXmlString = camlQueryXml ?? string.Empty;
		InitializeDataFromXmlString(camlQueryXml);
	}

	private void InitializeDataFromXmlString(string newXmlString)
	{
		if (string.IsNullOrEmpty(newXmlString))
		{
			return;
		}
		parsedCamlQueryDoc = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(newXmlString)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			parsedCamlQueryDoc.Load(xmlTextReader);
		}
		queryElement = parsedCamlQueryDoc.SelectSingleNode("/View/Query");
		EnsureQueryElement();
		queryWhereElement = parsedCamlQueryDoc.SelectSingleNode("/View/Query/Where");
		if (queryWhereElement != null)
		{
			XmlNodeList xmlNodeList = queryWhereElement.SelectNodes("./*[not(self::And)] | .//*[not(self::And) and parent::And and not(ancestor::Or)]");
			foreach (XmlNode item in xmlNodeList)
			{
				allAndedClausesLookup.AddClause(new QueryClause(item));
			}
		}
		queryWithIndexElement = parsedCamlQueryDoc.SelectSingleNode("/View/Query/WithIndex");
		if (queryWithIndexElement != null)
		{
			XmlAttribute xmlAttribute = queryWithIndexElement.Attributes["ID"];
			if (xmlAttribute != null)
			{
				withIndexId = StringUtility.ParseGuid(xmlAttribute.Value);
			}
			XmlNodeList xmlNodeList2 = queryWithIndexElement.SelectNodes("./*[not(self::And)] | .//*[not(self::And) and parent::And and not(ancestor::Or)]");
			foreach (XmlNode item2 in xmlNodeList2)
			{
				QueryClause newClause = new QueryClause(item2);
				allAndedWithIndexClauses.AddClause(newClause);
				allAndedClausesLookup.AddClause(newClause);
			}
		}
		queryOrderByElement = parsedCamlQueryDoc.SelectSingleNode("/View/Query/OrderBy");
		if (queryOrderByElement != null)
		{
			QueryClause queryClause = new QueryClause(queryOrderByElement);
			firstOrderByFieldName = queryClause.FieldName;
		}
		RemoveWhereAndWithindex();
	}

	internal QueryClauseCollection AddClause(QueryClause newClause, bool replaceConflicting)
	{
		QueryClause queryClause = newClause;
		if (replaceConflicting && allAndedClausesLookup.Contains(queryClause.FieldName))
		{
			if (newClause.IsRange && newClause.SecondRangeClause == null)
			{
				queryClause = ResolveRangeClause(newClause);
			}
			allAndedClausesLookup.Remove(queryClause.FieldName);
			if (allAndedWithIndexClauses.Contains(queryClause.FieldName))
			{
				allAndedWithIndexClauses.Clear();
			}
		}
		return allAndedClausesLookup.AddClause(queryClause);
	}

	internal QueryClause ResolveRangeClause(QueryClause overrideQueryClause)
	{
		QueryClauseCollection queryClauseCollection = AndedClauseLookup[overrideQueryClause.FieldName];
		QueryClause result = overrideQueryClause;
		foreach (QueryClause item in queryClauseCollection)
		{
			if (item.IsRange && item.SecondRangeClause == null && !item.Operator.Equals(overrideQueryClause.Operator, StringComparison.OrdinalIgnoreCase))
			{
				item.AddSecondRangeClause(overrideQueryClause);
				result = item;
				break;
			}
		}
		return result;
	}

	private void EnsureQueryElement()
	{
		if (queryElement == null)
		{
			XmlElement newChild = parsedCamlQueryDoc.CreateElement("Query");
			queryElement = parsedCamlQueryDoc.DocumentElement.AppendChild(newChild);
		}
	}

	private void EnsureWhereElement()
	{
		if (queryWhereElement == null)
		{
			EnsureQueryElement();
			XmlElement newChild = parsedCamlQueryDoc.CreateElement("Where");
			queryWhereElement = queryElement.AppendChild(newChild);
		}
	}

	private void EnsureWithIndexElement(Guid compoundIndexId)
	{
		if (queryWithIndexElement == null && Guid.Empty != compoundIndexId)
		{
			EnsureQueryElement();
			XmlElement newChild = parsedCamlQueryDoc.CreateElement("WithIndex");
			queryWithIndexElement = queryElement.AppendChild(newChild);
			XmlAttribute xmlAttribute = parsedCamlQueryDoc.CreateAttribute("ID");
			withIndexId = compoundIndexId;
			xmlAttribute.Value = withIndexId.ToString();
			queryWithIndexElement.Attributes.Append(xmlAttribute);
		}
	}

	public string GenerateCamlXml()
	{
		return GenerateCamlXmlFromOrderedClauses(AllAndedClauses, allAndedWithIndexClauses.AllClauses, withIndexId);
	}

	internal string GenerateCamlXmlFromOrderedClauses(QueryClauseCollection orderedWhereClauses, QueryClauseCollection orderedWithIndexClauses, Guid compoundIndexId)
	{
		bool flag = false;
		if (orderedWhereClauses != null && orderedWhereClauses.Count > 0)
		{
			EnsureWhereElement();
			QueryClauseCollection queryClauseCollection = CorrectMultipleLookupIdInClauses(orderedWhereClauses);
			queryWhereElement.InnerXml = queryClauseCollection.GenerateAndedQueryXml();
			flag = true;
		}
		if (orderedWithIndexClauses != null && orderedWithIndexClauses.Count > 0 && Guid.Empty != compoundIndexId)
		{
			EnsureWithIndexElement(compoundIndexId);
			QueryClauseCollection queryClauseCollection2 = CorrectInClausesForWithIndex(orderedWithIndexClauses);
			queryWithIndexElement.InnerXml = queryClauseCollection2.GenerateAndedQueryXml();
			flag = true;
		}
		string outerXml = originalCamlQueryXmlString;
		if (flag)
		{
			outerXml = parsedCamlQueryDoc.OuterXml;
			RemoveWhereAndWithindex();
		}
		return outerXml;
	}

	private static QueryClauseCollection CorrectInClausesForWithIndex(QueryClauseCollection orderedWithIndexClauses)
	{
		QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
		foreach (QueryClause orderedWithIndexClause in orderedWithIndexClauses)
		{
			if (orderedWithIndexClause.IsEqualityForIndexing && orderedWithIndexClause.IsIn && orderedWithIndexClause.IsLookupField)
			{
				QueryClause item = new QueryClause(orderedWithIndexClause.FieldName, orderedWithIndexClause.FieldCamlType, "Eq", orderedWithIndexClause.ValueString, clauseIsLookupId: true);
				queryClauseCollection.Add(item);
			}
			else
			{
				queryClauseCollection.Add(orderedWithIndexClause);
			}
		}
		return queryClauseCollection;
	}

	internal static QueryClauseCollection CorrectMultipleLookupIdInClauses(QueryClauseCollection orderedClauses)
	{
		bool shouldConvertInClauses = true;
		return CorrectMultipleLookupIdInClausesImpl(orderedClauses, ref shouldConvertInClauses);
	}

	internal bool HasMultipleLookupIdInClauses()
	{
		bool shouldConvertInClauses = false;
		CorrectMultipleLookupIdInClausesImpl(AllAndedClauses, ref shouldConvertInClauses);
		return shouldConvertInClauses;
	}

	private static QueryClauseCollection CorrectMultipleLookupIdInClausesImpl(QueryClauseCollection orderedClauses, ref bool shouldConvertInClauses)
	{
		QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
		bool flag = false;
		foreach (QueryClause orderedClause in orderedClauses)
		{
			if (orderedClause.IsIn && orderedClause.IsLookupField && orderedClause.ValueCollection != null)
			{
				if (flag)
				{
					QueryClause queryClause = orderedClause;
					if (!shouldConvertInClauses)
					{
						shouldConvertInClauses = true;
						return orderedClauses;
					}
					queryClause = orderedClause.ConvertInClauseToOrEQClause();
					queryClauseCollection.Add(queryClause);
				}
				else
				{
					flag = true;
					queryClauseCollection.Add(orderedClause);
				}
			}
			else
			{
				queryClauseCollection.Add(orderedClause);
			}
		}
		return queryClauseCollection;
	}

	private void RemoveWhereAndWithindex()
	{
		if (queryElement != null)
		{
			if (queryWhereElement != null)
			{
				queryElement.RemoveChild(queryWhereElement);
				queryWhereElement = null;
			}
			if (queryWithIndexElement != null)
			{
				queryElement.RemoveChild(queryWithIndexElement);
				queryWithIndexElement = null;
				withIndexId = Guid.Empty;
			}
		}
	}

	public string GenerateCamlXmlWithSimpleFallback(SPWeb targetWeb, SPList targetList, SPViewScope queryScope, out int lowerLimitID)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		lowerLimitID = -1;
		CommonUtility.ConfirmNotNull(targetList, "targetWeb");
		CommonUtility.ConfirmNotNull(targetList, "targetList");
		SPQuery preFallBackLimitFindingQuery = ConstructPreFallbackSPQuery(targetWeb, queryScope, string.Empty, string.Empty);
		return ExecutePreFallbackToGetLowerLimitIdCaml(targetList, queryScope, preFallBackLimitFindingQuery, new QueryClauseCollection(), FieldIndexRef.NoIndex, out lowerLimitID);
	}

	public string GenerateCamlXmlWithIndexedFallback(SPWeb targetWeb, SPList targetList, SPViewScope queryScope, QueryClauseCollection usingIndexedClauses, FieldIndexRef indexToUse, out int lowerLimitID)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		lowerLimitID = -1;
		CommonUtility.ConfirmNotNull(targetList, "targetWeb");
		CommonUtility.ConfirmNotNull(targetList, "targetList");
		CommonUtility.ConfirmNotNull(targetList, "usingIndexedClauses");
		CommonUtility.ConfirmNotNull(targetList, "indexToUse");
		if (!indexToUse.SupportsIndexedClauses(usingIndexedClauses, forFallback: true) || usingIndexedClauses.Count == 0)
		{
			return GenerateCamlXmlWithSimpleFallback(targetWeb, targetList, queryScope, out lowerLimitID);
		}
		string indexedQueryCaml = ((!indexToUse.IsCompoundIndex) ? string.Format(CultureInfo.InvariantCulture, "<Where>{0}</Where>", new object[1] { usingIndexedClauses.GenerateAndedQueryXml() }) : string.Format(CultureInfo.InvariantCulture, "<WithIndex ID=\"{0}\">{1}</WithIndex>", new object[2]
		{
			indexToUse.IndexID,
			CorrectInClausesForWithIndex(usingIndexedClauses).GenerateAndedQueryXml()
		}));
		string text = string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\"/>", new object[1] { indexToUse.FieldName });
		if (indexToUse.IsCompoundIndex)
		{
			text += string.Format(CultureInfo.InvariantCulture, "<FieldRef Name=\"{0}\"/>", new object[1] { indexToUse.FieldNameSecondary });
		}
		SPQuery preFallBackLimitFindingQuery = ConstructPreFallbackSPQuery(targetWeb, queryScope, indexedQueryCaml, text);
		return ExecutePreFallbackToGetLowerLimitIdCaml(targetList, queryScope, preFallBackLimitFindingQuery, usingIndexedClauses, indexToUse, out lowerLimitID);
	}

	private string ExecutePreFallbackToGetLowerLimitIdCaml(SPList targetList, SPViewScope queryScope, SPQuery preFallBackLimitFindingQuery, QueryClauseCollection usingIndexedClauses, FieldIndexRef indexToUse, out int lowerLimitID)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		lowerLimitID = -1;
		string value = "Scope[" + (((int)queryScope == 0) ? "{Default current folder only}" : ((object)queryScope).ToString()) + "]Index[" + indexToUse.ToString() + "]" + preFallBackLimitFindingQuery.ViewXml;
		StaticScopeValue staticScopeValue = new StaticScopeValue("ID Lower Limit Query CAML", value, "A special query run to find a lower limit ID that allows us to run a fallback query.");
		Exception ex = null;
		SPMonitoredScope val = new SPMonitoredScope("PreFallback Limit Finding", 200u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[2]
		{
			(ISPScopedPerformanceMonitor)new SPSqlQueryCounter(),
			staticScopeValue
		});
		checked
		{
			try
			{
				int num = 0;
				int? num2 = null;
				string text = string.Empty;
				try
				{
					int num3 = -1;
					HttpContext current = HttpContext.Current;
					if (current != null)
					{
						num2 = SPRequestParameterUtility.TryGetValue<int?>(current.Request, "ForceLimit");
					}
					if (num2.HasValue)
					{
						num3 = num2.Value;
						text = " ForceLimit=" + num3.ToString(CultureInfo.InvariantCulture);
						lowerLimitID = num3;
					}
					else if (current != null && current.Cache != null)
					{
						string key = (targetList.ID.ToString() + usingIndexedClauses.ToString()).GetHashCode().ToString(CultureInfo.InvariantCulture);
						object obj = current.Cache[key];
						if (obj == null)
						{
							SPListItemCollection items = targetList.GetItems(preFallBackLimitFindingQuery);
							num = ((SPBaseCollection)items).Count;
							if (num > 0)
							{
								lowerLimitID = ((SPItem)items[num - 1]).ID;
								current.Cache.Insert(key, lowerLimitID, null, DateTime.UtcNow.AddMinutes(LowerLimitIDCacheTimeoutMinutes), Cache.NoSlidingExpiration);
							}
						}
						else
						{
							lowerLimitID = (int)obj;
						}
					}
					else
					{
						SPListItemCollection items2 = targetList.GetItems(preFallBackLimitFindingQuery);
						num = ((SPBaseCollection)items2).Count;
						if (num > 0)
						{
							lowerLimitID = ((SPItem)items2[num - 1]).ID;
						}
					}
				}
				catch (SPException ex2)
				{
					SPException ex3 = ex2;
					ex = (Exception)(object)ex3;
				}
				catch (COMException ex4)
				{
					ex = ex4;
				}
				staticScopeValue.Value = "Lower Limit ID[" + lowerLimitID.ToString(CultureInfo.InvariantCulture) + "] ItemsReturned[" + num.ToString(CultureInfo.InvariantCulture) + "] From CAML " + staticScopeValue.Value;
				if (ex != null)
				{
					val.Name += " ERROR";
					staticScopeValue.Value = string.Concat(staticScopeValue.Value, " !!Unexpected Exception during prefallback!!: ", ex.ToString());
				}
				else
				{
					val.Name += text;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			staticScopeValue.Dispose();
			if (lowerLimitID > 0)
			{
				QueryClause item = new QueryClause("ID", "Counter", "Geq", lowerLimitID.ToString(CultureInfo.InvariantCulture));
				QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
				foreach (QueryClause usingIndexedClause in usingIndexedClauses)
				{
					queryClauseCollection.Add(usingIndexedClause);
				}
				queryClauseCollection.Add(item);
				return GenerateCamlXmlForIndexedClauses(queryClauseCollection, indexToUse, usingFallbackIDClause: true);
			}
			return string.Empty;
		}
	}

	private static SPQuery ConstructPreFallbackSPQuery(SPWeb targetWeb, SPViewScope queryScope, string indexedQueryCaml, string indexedFieldRef)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SPQuery val = new SPQuery();
		string text = ((object)queryScope).ToString();
		if ((int)queryScope == 0)
		{
			text = string.Empty;
		}
		uint maxItemsPerThrottledOperation = targetWeb.Site.WebApplication.MaxItemsPerThrottledOperation;
		checked
		{
			uint num = (uint)Math.Floor((double)maxItemsPerThrottledOperation * 0.25);
			if (num < 1000)
			{
				num = Math.Min(1000u, maxItemsPerThrottledOperation - 1);
			}
			val.ViewFieldsOnly = true;
			if (string.IsNullOrEmpty(indexedQueryCaml))
			{
				val.ViewXml = string.Format(CultureInfo.InvariantCulture, "<View Scope=\"{0}\">\r\n    <ViewFields><FieldRef Name=\"ID\"/></ViewFields>\r\n    <Query>\r\n    <OrderBy Override=\"TRUE\"><FieldRef Name=\"ID\" Ascending=\"FALSE\" /></OrderBy>\r\n    </Query>\r\n    <RowLimit Paged=\"TRUE\">{1}</RowLimit>\r\n    <Aggregations Value=\"Off\" />\r\n</View>", new object[2]
				{
					text,
					num.ToString(CultureInfo.InvariantCulture)
				});
			}
			else
			{
				val.ViewXml = string.Format(CultureInfo.InvariantCulture, "<View Scope=\"{0}\">\r\n    <ViewFields><FieldRef Name=\"ID\"/>{1}</ViewFields>\r\n    <Query>\r\n    <OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>\r\n    {2}\r\n    </Query>\r\n    <RowLimit Paged=\"TRUE\">{3}</RowLimit>\r\n    <Aggregations Value=\"Off\" />\r\n</View>", text, indexedFieldRef, indexedQueryCaml, num.ToString(CultureInfo.InvariantCulture));
			}
			ULS.SendTraceTag(1647851107u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "ConstructPreFallbackSPQuery CAML Scope[{0}][{1}]", text, val.ViewXml);
			return val;
		}
	}

	public bool CanGenerateCamlXmlForUnfilteredOrderByIndex(FieldIndexRef indexToUse)
	{
		bool flag = indexToUse.IsCompoundIndex || indexToUse.IsMultiValueLookup || indexToUse.IsNoIndex;
		bool flag2 = queryOrderByElement != null && queryElement != null && 1 == queryElement.ChildNodes.Count;
		if (indexToUse != null && !flag && AllAndedClauses.Count == 0 && flag2 && 1 == queryOrderByElement.ChildNodes.Count)
		{
			return 0 == string.Compare(indexToUse.FieldName, FirstOrderByFieldName, ignoreCase: true, CultureInfo.CurrentUICulture);
		}
		return false;
	}

	public string GenerateCamlXmlForUnfilteredOrderByIndex(FieldIndexRef indexToUse)
	{
		if (!CanGenerateCamlXmlForUnfilteredOrderByIndex(indexToUse))
		{
			throw new NotSupportedException();
		}
		queryElement.RemoveChild(queryOrderByElement);
		queryElement.InnerXml = string.Format(CultureInfo.CurrentCulture, "<Where>\r\n    <IsNotNull><FieldRef Name=\"{0}\"/></IsNotNull>\r\n</Where>\r\n<OrderBy UseIndexForOrderBy=\"TRUE\" Override=\"TRUE\"></OrderBy>", new object[1] { SPEncode.HtmlEncode(FirstOrderByFieldName) });
		string outerXml = parsedCamlQueryDoc.OuterXml;
		queryElement.InnerXml = string.Empty;
		queryElement.AppendChild(queryOrderByElement);
		return outerXml;
	}

	public string GenerateCamlXmlForIndexedClauses(QueryClauseCollection usingIndexedClauses, FieldIndexRef indexToUse)
	{
		return GenerateCamlXmlForIndexedClauses(usingIndexedClauses, indexToUse, usingFallbackIDClause: false);
	}

	public string GenerateCamlXmlForIndexedClauses(QueryClauseCollection usingIndexedClauses, FieldIndexRef indexToUse, bool usingFallbackIDClause)
	{
		CommonUtility.ConfirmNotNull(usingIndexedClauses, "usingIndexedClauses");
		CommonUtility.ConfirmNotNull(indexToUse, "indexToUse");
		QueryClause queryClause = null;
		QueryClause queryClause2 = null;
		QueryClauseCollection queryClauseCollection = new QueryClauseCollection();
		QueryClauseCollection queryClauseCollection2 = new QueryClauseCollection();
		Guid compoundIndexId = Guid.Empty;
		bool flag = !indexToUse.IsCompoundIndex && !indexToUse.IsNoIndex && usingIndexedClauses.Count > 0;
		bool flag2 = indexToUse.IsCompoundIndex && Guid.Empty != indexToUse.IndexID && usingIndexedClauses.Count > 1;
		bool flag3 = indexToUse.IsNoIndex && usingFallbackIDClause && usingIndexedClauses.Count == 1;
		bool flag4 = flag && usingFallbackIDClause && usingIndexedClauses.Count == 2;
		bool flag5 = flag2 && usingFallbackIDClause && usingIndexedClauses.Count == 3;
		if (flag || flag3)
		{
			queryClause = usingIndexedClauses[0];
			queryClauseCollection.Add(queryClause);
			if (flag4)
			{
				queryClauseCollection.Add(usingIndexedClauses[1]);
			}
		}
		else
		{
			if (!flag2)
			{
				if (CanGenerateCamlXmlForUnfilteredOrderByIndex(indexToUse))
				{
					return GenerateCamlXmlForUnfilteredOrderByIndex(indexToUse);
				}
				return GenerateCamlXml();
			}
			queryClause = usingIndexedClauses[0];
			queryClause2 = usingIndexedClauses[1];
			queryClauseCollection2.Add(queryClause);
			queryClauseCollection2.Add(queryClause2);
			compoundIndexId = indexToUse.IndexID;
			if (flag5)
			{
				queryClauseCollection.Add(usingIndexedClauses[2]);
			}
		}
		foreach (QueryClause allAndedClause in AllAndedClauses)
		{
			if (!object.Equals(allAndedClause, queryClause) && !object.Equals(allAndedClause, queryClause2))
			{
				queryClauseCollection.Add(allAndedClause);
			}
		}
		return GenerateCamlXmlFromOrderedClauses(queryClauseCollection, queryClauseCollection2, compoundIndexId);
	}

	public override string ToString()
	{
		return AllAndedClauses.ToString();
	}
}
