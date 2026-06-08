using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.FileServices.Exceptions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal class CamlQueryBuilderForListItems
{
	private readonly SPQuery m_camlQuery;

	private readonly SPListItemEntityMetadata m_entityMetadata;

	private readonly SPList m_list;

	private readonly Dictionary<string, string> m_propertyNameToFieldInternalNameMap = new Dictionary<string, string>();

	private readonly RESTfulQuery m_restfulQuery;

	private static readonly Guid BlockNonIndexFieldQueriesKillSwitch = Guid.Parse("529b1b8e-6f95-4d06-9dfa-0fec7c5e6597");

	public SPQuery CamlQuery => m_camlQuery;

	public CamlQueryBuilderForListItems(SPList list, RESTfulQuery restfulQuery)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (restfulQuery == null)
		{
			throw new ArgumentNullException("restfulQuery");
		}
		m_entityMetadata = new SPListItemEntityMetadata(list, true);
		m_list = list;
		m_restfulQuery = restfulQuery;
		foreach (SPListItemEntityScalarPropertyInfo scalarFieldPropInfo in m_entityMetadata.ScalarFieldPropInfos)
		{
			m_propertyNameToFieldInternalNameMap[scalarFieldPropInfo.PropertyInfo.Name] = scalarFieldPropInfo.FieldRefName;
		}
		foreach (SPFieldLookup navigationField in m_entityMetadata.NavigationFields)
		{
			m_propertyNameToFieldInternalNameMap[((SPField)navigationField).InternalName + "LookupId"] = ((SPField)navigationField).InternalName;
		}
		m_camlQuery = BuildCamlQuery();
	}

	private static void CheckFieldRefUsage(SPField field, FieldRefUsage fieldRefUsage)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)fieldRefUsage == 0)
		{
			if ((!field.Filterable && !field.FilterableNoRecurrence) || (int)field.Type == 17 || (int)field.Type == 0)
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "A field provided for filtering is not valid in that context");
			}
		}
		else if ((int)fieldRefUsage == 1 && (!field.Sortable || (int)field.Type == 17 || (int)field.Type == 0))
		{
			throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "A field provided for ordering is not valid in that context");
		}
	}

	private SPQuery BuildCamlQuery()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.RowLimit = 200u;
		val.ViewAttributes = "Scope=\"Recursive\"";
		SPQuery val2 = val;
		CamlQueryBuilder.SetProjectedFields(val2);
		CamlQueryBuilder.SetRowLimit(val2, m_restfulQuery);
		CamlQueryBuilder.SetPagingPosition(val2, m_restfulQuery);
		SetViewQuery(val2);
		return val2;
	}

	private SPFieldType? SetFieldRef(XmlWriter writer, string fieldPath, FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		SPFieldType? result = null;
		bool flag = false;
		string[] array = fieldPath.Split('/');
		if (array.Length == 2 && array[0].Equals("fields", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = array[1];
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = SPListItemEntityMetadata.GetEntityPropertyName(text2);
			}
			if (!m_propertyNameToFieldInternalNameMap.TryGetValue(text2, out var value))
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "A provided field name is not recognized");
			}
			SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(value);
			if (!FeatureHelper.Instance.IsKilled(BlockNonIndexFieldQueriesKillSwitch, "20180213", "BlockNonIndexFieldQueriesKillSwitch") && !fieldByInternalName.Indexed && !FileServiceHelper.IsNonIndexedColumnQueryAllowed())
			{
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Field '" + text2 + "' cannot be referenced in filter or orderby as it is not indexed. Provide the 'Prefer: HonorNonIndexedQueriesWarningMayFailRandomly' header to allow this, but be warned that such queries may fail on large lists.");
			}
			CheckFieldRefUsage(fieldByInternalName, fieldRefUsage);
			text = fieldByInternalName.InternalName;
			result = fieldByInternalName.Type;
			flag = fieldByInternalName is SPFieldLookup;
			writer.WriteStartElement("FieldRef");
			writer.WriteAttributeString("Name", text);
			if (flag)
			{
				writer.WriteAttributeString("LookupId", "TRUE");
			}
			attributeAction?.Invoke(writer);
			writer.WriteEndElement();
		}
		return result;
	}

	private void SetValue(XmlWriter writer, EdmParserNode parseNode, SPFieldType? fieldType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (parseNode.NodeType != EdmParserNodeType.Literal)
		{
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
		}
		string text = (fieldType.HasValue ? ((object)fieldType.Value).ToString() : ((parseNode.TokenType != Tokens.True && parseNode.TokenType != Tokens.False) ? ((parseNode.TokenType != Tokens.Decimal && parseNode.TokenType != Tokens.Double) ? ((parseNode.TokenType != Tokens.Integer && parseNode.TokenType != Tokens.Integer64) ? ((parseNode.TokenType == Tokens.Guid) ? ((object)(SPFieldType)14).ToString() : ((parseNode.TokenType == Tokens.String) ? ((object)(SPFieldType)2).ToString() : ((parseNode.TokenType != Tokens.DateTime && parseNode.TokenType != Tokens.DateTimeOffset) ? ((object)(SPFieldType)2).ToString() : ((object)(SPFieldType)4).ToString()))) : ((object)(SPFieldType)1).ToString()) : ((object)(SPFieldType)9).ToString()) : ((object)(SPFieldType)8).ToString()));
		writer.WriteStartElement("Value");
		writer.WriteAttributeString("Type", text);
		if (text == ((object)(SPFieldType)4).ToString())
		{
			writer.WriteAttributeString("IncludeTimeValue", "TRUE");
			writer.WriteAttributeString("StorageTZ", "TRUE");
			DateTime dateTime = DateTime.Parse(parseNode.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
			if (dateTime.Kind == DateTimeKind.Unspecified)
			{
				dateTime = SPContext.Current.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
			}
			else if (dateTime.Kind == DateTimeKind.Local)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			writer.WriteValue(SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime));
		}
		else
		{
			writer.WriteValue(parseNode.Value);
		}
		writer.WriteEndElement();
	}

	private void SetViewQuery(SPQuery query)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			if (m_restfulQuery.QueryableExpression != null && m_restfulQuery.QueryableExpression.Filter != null)
			{
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhere<SPFieldType?>(xmlWriter, m_restfulQuery.QueryableExpression.Filter, (SetFieldRefDelegate<SPFieldType?>)SetFieldRef, (SetValueDelegate<SPFieldType?>)SetValue, (GetConvertedValueDelegate)null);
			}
			if (m_restfulQuery.QueryableExpression != null && m_restfulQuery.QueryableExpression.OrderBys != null)
			{
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetOrderBy<SPFieldType?>(xmlWriter, m_restfulQuery.QueryableExpression.OrderBys, (SetFieldRefDelegate<SPFieldType?>)SetFieldRef);
			}
		}
		query.Query = stringBuilder.ToString();
	}
}
