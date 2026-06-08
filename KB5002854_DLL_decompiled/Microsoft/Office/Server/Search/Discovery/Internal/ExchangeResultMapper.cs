using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Exchange.WebServices.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal sealed class ExchangeResultMapper
{
	private const string ResultTableName = "ExchangeResults";

	private const string EWSEndpointKey = "EWSEndpoint";

	private Uri ewsUrl;

	internal ExchangeResultMapper(Uri ewsUrl)
	{
		this.ewsUrl = ewsUrl;
	}

	internal ResultTable GetRelevantResultsTable(FindItemsResults<Item> results, Dictionary<string, AlternateId> convertedIdMap = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		DataTable dataTable = new DataTable("ExchangeResults");
		dataTable.Locale = CultureInfo.InvariantCulture;
		if (results == null)
		{
			return new ResultTable(dataTable, (ResultType)1, 0, 0, false, -1);
		}
		if (results.TotalCount == 0)
		{
			return new ResultTable(dataTable, (ResultType)1, dataTable.Rows.Count, results.TotalCount, true, -1);
		}
		if (convertedIdMap != null)
		{
			dataTable.Columns.Add("OwaId");
		}
		foreach (Item result in results)
		{
			ICollection<PropertyDefinitionBase> loadedPropertyDefinitions = result.GetLoadedPropertyDefinitions();
			AddColumns(dataTable, loadedPropertyDefinitions);
			DataRow dataRow = dataTable.NewRow();
			foreach (PropertyDefinitionBase item in loadedPropertyDefinitions)
			{
				object propertyValue = null;
				if (result.TryGetProperty(item, out propertyValue))
				{
					string propertyName = GetPropertyName(item);
					if (string.IsNullOrEmpty(propertyName))
					{
						ULS.SendTraceTag(4023554u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "Could not retrieve the property name from prop: {0}", item);
					}
					else
					{
						Type type = propertyValue.GetType();
						dataRow[propertyName] = (type.IsSerializable ? propertyValue : propertyValue.ToString());
					}
				}
				else
				{
					ULS.SendTraceTag(4023556u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "Could not get loaded property: {0} from exchange result", item);
				}
			}
			if (convertedIdMap != null)
			{
				string text = result.Id.ToString();
				if (!string.IsNullOrEmpty(text))
				{
					if (convertedIdMap.Keys.Contains(text))
					{
						dataRow["OwaId"] = convertedIdMap[result.Id.ToString()].UniqueId.ToString();
					}
					else
					{
						ULS.SendTraceTag(4023557u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "converted id map does not contain an entry for result with id: {0}", text);
					}
				}
				else
				{
					ULS.SendTraceTag(4023558u, ULSCat.msoulscat_SEARCH_ExchangeIntegration, ULSTraceLevel.Unexpected, "the Exchange result did not have an id.");
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		ResultTable val = new ResultTable(dataTable, (ResultType)1, dataTable.Rows.Count, results.TotalCount, true, -1);
		EnsureRelevantResultMetadata(val);
		return val;
	}

	internal static void AddColumns(DataTable dt, ICollection<PropertyDefinitionBase> properties)
	{
		if (dt == null)
		{
			throw new ArgumentNullException("dt");
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		foreach (PropertyDefinitionBase property in properties)
		{
			string propertyName = GetPropertyName(property);
			if (!dt.Columns.Contains(propertyName))
			{
				Type type = (property.Type.IsSerializable ? property.Type : typeof(string));
				dt.Columns.Add(propertyName, type);
			}
		}
	}

	internal static string GetPropertyName(PropertyDefinitionBase prop)
	{
		if (prop == null)
		{
			throw new ArgumentNullException("prop");
		}
		if (prop is PropertyDefinition propertyDefinition)
		{
			return propertyDefinition.Name;
		}
		ExtendedPropertyDefinition extendedPropertyDefinition = prop as ExtendedPropertyDefinition;
		if (extendedPropertyDefinition != null)
		{
			return extendedPropertyDefinition.Name;
		}
		IndexedPropertyDefinition indexedPropertyDefinition = prop as IndexedPropertyDefinition;
		if (indexedPropertyDefinition != null)
		{
			return indexedPropertyDefinition.Index;
		}
		return string.Empty;
	}

	internal void EnsureRelevantResultMetadata(ResultTable relevantResultsTable)
	{
		if (relevantResultsTable == null)
		{
			throw new ArgumentNullException("relevantResultsTable");
		}
		if (!relevantResultsTable.Properties.ContainsKey("EWSEndpoint") && ewsUrl != null)
		{
			relevantResultsTable.Properties["EWSEndpoint"] = ewsUrl.ToString();
		}
	}
}
