using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPListItemEntityCollectionCamlQueryBuilder
{
	internal enum FieldRefUsage
	{
		Where,
		OrderBy,
		WhereIsNull
	}

	private class SPProjectedFieldInfo
	{
		private SPFieldLookup m_field;

		private string m_targetField;

		public SPFieldLookup Field => m_field;

		public string TargetField => m_targetField;

		public SPProjectedFieldInfo(SPFieldLookup field, string targetField)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			m_field = field;
			m_targetField = targetField;
		}
	}

	private const int DefaultRowLimit = 100;

	private const string ContentTypePropertyName = "ContentType";

	private SPListItemEntityMetadata m_entityMetadata;

	private SPList m_list;

	private RESTfulQuery m_restQuery;

	private List<SPField> m_fields = new List<SPField>();

	private List<SPProjectedFieldInfo> m_projectedFields = new List<SPProjectedFieldInfo>();

	private SPQuery m_camlQuery;

	private Dictionary<string, string> m_propertyNameToFieldInternalNameMap = new Dictionary<string, string>();

	private List<SPListItemEntityLookupPropertyInfo> m_lookupPropInfos = new List<SPListItemEntityLookupPropertyInfo>();

	private int? m_itemId;

	private static Dictionary<string, string> s_fieldNamesRequiredByProperty = new Dictionary<string, string>
	{
		{ "Attachments", "AttachmentFiles" },
		{ "ContentTypeId", "ContentType" }
	};

	private static readonly Guid DontUseLookupIdForFSObjTypeValueComparisons = new Guid("06BE860A-E5C8-43E4-AF31-CDCD2371356A");

	private List<SPField> ExplicitViewFields => m_fields;

	private List<SPProjectedFieldInfo> ProjectedFields => m_projectedFields;

	public SPQuery CamlQuery => m_camlQuery;

	internal IEnumerable<SPListItemEntityScalarPropertyInfo> ScalarPropInfos => m_entityMetadata.ScalarFieldPropInfos;

	internal IEnumerable<SPListItemEntityLookupPropertyInfo> LookupPropInfos => m_lookupPropInfos;

	public SPListItemEntityCollectionCamlQueryBuilder(SPList list, RESTfulQuery restQuery)
		: this(list, restQuery, null)
	{
	}

	public SPListItemEntityCollectionCamlQueryBuilder(SPList list, RESTfulQuery restQuery, int? itemId, bool includeAllFields = false)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (restQuery == null)
		{
			throw new ArgumentNullException("restQuery");
		}
		m_list = list;
		m_restQuery = restQuery;
		m_itemId = itemId;
		if (!SPKillSwitch.IsActivated(new Guid("977777DB-6A32-48E0-8B08-D6C87806CAD9"), "12/28/2017", "Add an option to include all fields in the query"))
		{
			m_entityMetadata = new SPListItemEntityMetadata(m_list, includeAllFields);
		}
		else
		{
			m_entityMetadata = new SPListItemEntityMetadata(m_list);
		}
		m_propertyNameToFieldInternalNameMap = new Dictionary<string, string>();
		foreach (SPListItemEntityScalarPropertyInfo scalarFieldPropInfo in m_entityMetadata.ScalarFieldPropInfos)
		{
			m_propertyNameToFieldInternalNameMap[scalarFieldPropInfo.PropertyInfo.Name] = scalarFieldPropInfo.FieldRefName;
		}
		foreach (SPFieldLookup navigationField in m_entityMetadata.NavigationFields)
		{
			m_propertyNameToFieldInternalNameMap[SPListItemEntityMetadata.GetEntityPropertyName(navigationField)] = navigationField.InternalName;
		}
		m_propertyNameToFieldInternalNameMap["ContentType"] = "ContentType";
		m_camlQuery = BuildCamlQuery();
	}

	private bool IsRequiredFieldForSelectedProperty(string fieldName)
	{
		if (s_fieldNamesRequiredByProperty.TryGetValue(fieldName, out var value))
		{
			return m_restQuery.ShouldSelectProperty(value);
		}
		return false;
	}

	private void ParseSelectAndExpand()
	{
		foreach (SPListItemEntityScalarPropertyInfo scalarFieldPropInfo in m_entityMetadata.ScalarFieldPropInfos)
		{
			if (m_restQuery.ShouldSelectProperty(scalarFieldPropInfo.PropertyInfo.Name, scalarFieldPropInfo.PropertyInfo.ExcludeFromDefaultRetrieval) || IsRequiredFieldForSelectedProperty(scalarFieldPropInfo.FieldRefName))
			{
				SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(scalarFieldPropInfo.FieldRefName);
				ExplicitViewFields.Add(fieldByInternalName);
			}
		}
		foreach (SPFieldLookup navigationField in m_entityMetadata.NavigationFields)
		{
			string entityPropertyName = SPListItemEntityMetadata.GetEntityPropertyName(navigationField);
			if (m_restQuery.Expand != null && m_restQuery.Expand.Properties.ContainsKey(entityPropertyName) && (m_restQuery.Select == null || !m_restQuery.Select.Properties.ContainsKey(entityPropertyName)))
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", entityPropertyName));
			}
			if (m_restQuery.Select == null || !m_restQuery.Select.Properties.ContainsKey(entityPropertyName))
			{
				continue;
			}
			RestSelectExpandQuery restSelectExpandQuery = m_restQuery.Select.Properties[entityPropertyName];
			if (restSelectExpandQuery.Properties.Count == 0 || restSelectExpandQuery.HasWildcard)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", entityPropertyName));
			}
			if (m_restQuery.Expand == null || !m_restQuery.Expand.Properties.ContainsKey(entityPropertyName))
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupFieldQuery", entityPropertyName));
			}
			if (SPListItemEntityMetadata.IsLookupToGlobalList(navigationField))
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldGlobalList", entityPropertyName));
			}
			string lookupList = navigationField.LookupList;
			if (string.IsNullOrEmpty(lookupList))
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldNoLookupList", entityPropertyName));
			}
			Guid guid = new Guid(lookupList);
			SPList sPList;
			if (guid == m_list.Lists.Web.UserInfoListId)
			{
				sPList = m_list.Lists.Web.SiteUserInfoList;
			}
			else
			{
				if (navigationField.LookupWebId != m_list.Lists.Web.ID)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldCrossWeb", entityPropertyName));
				}
				sPList = m_list.Lists.Web.Lists.GetListById(guid, bThrowException: false);
			}
			if (sPList == null)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupFieldNoLookupList", entityPropertyName));
			}
			SPListItemEntityLookupPropertyInfo sPListItemEntityLookupPropertyInfo = new SPListItemEntityLookupPropertyInfo();
			sPListItemEntityLookupPropertyInfo.TargetListItemEntityTypeFullName = sPList.ListItemEntityTypeFullName;
			string listItemEntityTypeName = SPListItemEntityMetadata.GetListItemEntityTypeName(sPList);
			sPListItemEntityLookupPropertyInfo.TargetListItemEntitySetFullName = SPListItemEntityMetadata.GetEntitySetFullNameFromListItemEntityTypeName(listItemEntityTypeName);
			foreach (string key in restSelectExpandQuery.Properties.Keys)
			{
				if (!restSelectExpandQuery.Properties[key].IsEmpty)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", entityPropertyName, key));
				}
				PropertyInformation propertyInformation = new PropertyInformation();
				propertyInformation.Name = key;
				propertyInformation.OriginalName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(key);
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				string fieldRefName;
				if (key == "ID" || key == "Id")
				{
					ExplicitViewFields.Add(navigationField);
					propertyInformation.PropertyType = typeof(int);
					fieldRefName = navigationField.InternalName;
				}
				else
				{
					string fieldInternalNameFromEntityPropertyName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(key);
					AddProjectedField(navigationField, fieldInternalNameFromEntityPropertyName);
					SPField field = sPList.Fields.GetField(fieldInternalNameFromEntityPropertyName, bThrowException: false);
					if (field == null)
					{
						ULS.SendTraceTag(2425757u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "The target field {0} does not exists for the lookup field {1}", key, entityPropertyName);
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", entityPropertyName, key));
					}
					if (!SPListItemEntityMetadata.CheckSupportedProjectedFieldType(field))
					{
						ULS.SendTraceTag(2425758u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "The target field {0} cannot be used as projected field for the lookup field {1}", key, entityPropertyName);
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidLookupTargetFieldQuery", entityPropertyName, key));
					}
					PropertyInformation propertyInformation2 = SPListItemEntityMetadata.FieldAsScalarPropertyInfo(field);
					propertyInformation.PropertyODataType = propertyInformation2.PropertyODataType;
					propertyInformation.PropertyType = propertyInformation2.PropertyType;
					fieldRefName = GetProjectedFieldName(navigationField, fieldInternalNameFromEntityPropertyName);
				}
				SPListItemEntityScalarPropertyInfo sPListItemEntityScalarPropertyInfo = new SPListItemEntityScalarPropertyInfo();
				sPListItemEntityScalarPropertyInfo.FieldRefName = fieldRefName;
				sPListItemEntityScalarPropertyInfo.PropertyInfo = propertyInformation;
				sPListItemEntityLookupPropertyInfo.TargetItemPropInfos.Add(sPListItemEntityScalarPropertyInfo);
			}
			sPListItemEntityLookupPropertyInfo.FieldName = navigationField.InternalName;
			m_lookupPropInfos.Add(sPListItemEntityLookupPropertyInfo);
			ExplicitViewFields.Add(navigationField);
		}
	}

	private void CheckSelectAndExpand()
	{
		Dictionary<string, SPListItemEntityScalarPropertyInfo> dictionary = new Dictionary<string, SPListItemEntityScalarPropertyInfo>();
		foreach (SPListItemEntityScalarPropertyInfo scalarPropInfo in ScalarPropInfos)
		{
			dictionary[scalarPropInfo.PropertyInfo.Name] = scalarPropInfo;
		}
		Dictionary<string, SPListItemEntityLookupPropertyInfo> dictionary2 = new Dictionary<string, SPListItemEntityLookupPropertyInfo>();
		foreach (SPListItemEntityLookupPropertyInfo lookupPropInfo in LookupPropInfos)
		{
			dictionary2[SPListItemEntityMetadata.GetEntityPropertyName(lookupPropInfo.FieldName)] = lookupPropInfo;
		}
		ServerStub serverStub = ProxyMap.GetServerStub(typeof(SPListItem), RESTfulOperationContext.Current.RequestProcessor.ServiceHost);
		if (m_restQuery.Select != null)
		{
			foreach (string key in m_restQuery.Select.Properties.Keys)
			{
				if (!dictionary.ContainsKey(key) && !dictionary2.ContainsKey(key) && !serverStub.TryGetPropertyInfo(key, RESTfulOperationContext.Current.RequestProcessor.ProxyContext, out var _))
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_UnknownField", key));
				}
			}
		}
		if (m_restQuery.Expand == null)
		{
			return;
		}
		foreach (string key2 in m_restQuery.Expand.Properties.Keys)
		{
			bool flag = dictionary2.ContainsKey(key2);
			if (!flag && serverStub.TryGetPropertyInfo(key2, RESTfulOperationContext.Current.RequestProcessor.ProxyContext, out var property2) && !property2.IsStatic && (property2.PropertyODataType == ODataType.Entity || property2.PropertyODataType == ODataType.Feed))
			{
				flag = true;
			}
			if (!flag)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_UnknownField", key2));
			}
		}
	}

	private void AddProjectedField(SPFieldLookup fieldLookup, string targetFieldInternalName)
	{
		if (!ProjectedFields.Exists((SPProjectedFieldInfo projectedField) => projectedField.Field.InternalName == fieldLookup.InternalName && projectedField.TargetField == targetFieldInternalName))
		{
			ProjectedFields.Add(new SPProjectedFieldInfo(fieldLookup, targetFieldInternalName));
		}
	}

	private SPQuery BuildCamlQuery()
	{
		SPQuery sPQuery = new SPQuery();
		sPQuery.DatesInUtc = true;
		sPQuery.ViewAttributes = "Scope=\"RecursiveAll\"";
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriter writer = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		});
		ParseSelectAndExpand();
		CheckSelectAndExpand();
		SetViewFields(sPQuery, writer, stringBuilder);
		if (m_itemId.HasValue && m_restQuery.QueryableExpression != null && (m_restQuery.QueryableExpression.Filter != null || m_restQuery.QueryableExpression.OrderBys != null || m_restQuery.QueryableExpression.Take.HasValue))
		{
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		}
		if (m_itemId.HasValue)
		{
			sPQuery.ItemIdQuery = true;
			sPQuery.SingleItemId = m_itemId.Value;
			sPQuery.Query = "<Where><Eq><FieldRef Name=\"ID\" /><Value Type=\"Counter\">" + m_itemId.Value.ToString(CultureInfo.InvariantCulture) + "</Value></Eq></Where>";
		}
		else
		{
			SetViewQuery(sPQuery, writer, stringBuilder);
		}
		SetProjectedFields(sPQuery, writer, stringBuilder);
		SetRowLimit(sPQuery);
		SetPagingPosition(sPQuery);
		ULS.SendTraceTag(1434774u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "ListRootFolderUrl={0}, CAML query: {1}", m_list.RootFolderUrl, sPQuery.ViewXml);
		return sPQuery;
	}

	private void SetViewFields(SPQuery query, XmlWriter writer, StringBuilder sb)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (SPField explicitViewField in ExplicitViewFields)
		{
			if (!hashSet.Contains(explicitViewField.InternalName))
			{
				writer.WriteStartElement("FieldRef");
				writer.WriteAttributeString("Name", explicitViewField.InternalName);
				if (explicitViewField is SPFieldLookup)
				{
					writer.WriteAttributeString("LookupId", "TRUE");
				}
				writer.WriteEndElement();
				hashSet.Add(explicitViewField.InternalName);
			}
		}
		foreach (SPProjectedFieldInfo projectedField in ProjectedFields)
		{
			writer.WriteStartElement("FieldRef");
			writer.WriteAttributeString("Name", GetProjectedFieldName(projectedField.Field, projectedField.TargetField));
			writer.WriteEndElement();
		}
		writer.Flush();
		query.ViewFields = ((sb.Length == 0) ? " " : sb.ToString());
		sb.Remove(0, sb.Length);
	}

	private void SetProjectedFields(SPQuery query, XmlWriter writer, StringBuilder sb)
	{
		foreach (SPProjectedFieldInfo projectedField in ProjectedFields)
		{
			writer.WriteStartElement("Field");
			writer.WriteAttributeString("Name", GetProjectedFieldName(projectedField.Field, projectedField.TargetField));
			if (projectedField.Field.AllowMultipleValues)
			{
				writer.WriteAttributeString("Type", "LookupMulti");
			}
			else
			{
				writer.WriteAttributeString("Type", "Lookup");
			}
			writer.WriteAttributeString("FieldRef", projectedField.Field.InternalName);
			writer.WriteAttributeString("ShowField", projectedField.TargetField);
			writer.WriteEndElement();
		}
		writer.Flush();
		query.ProjectedFields = sb.ToString();
		sb.Remove(0, sb.Length);
	}

	private void SetRowLimit(SPQuery query)
	{
		if (m_itemId.HasValue)
		{
			query.RowLimit = 1u;
		}
		else if (m_restQuery.QueryableExpression != null && m_restQuery.QueryableExpression.Take.HasValue && m_restQuery.QueryableExpression.Take.Value > 0)
		{
			query.RowLimit = (uint)m_restQuery.QueryableExpression.Take.Value;
		}
		else
		{
			query.RowLimit = 100u;
		}
	}

	private void SetPagingPosition(SPQuery query)
	{
		if (!m_itemId.HasValue && m_restQuery.QueryableExpression != null && !string.IsNullOrEmpty(m_restQuery.QueryableExpression.SkipToken))
		{
			query.ListItemCollectionPosition = new SPListItemCollectionPosition(m_restQuery.QueryableExpression.SkipToken);
		}
	}

	private void SetViewQuery(SPQuery query, XmlWriter writer, StringBuilder sb)
	{
		if (m_restQuery.QueryableExpression != null && m_restQuery.QueryableExpression.Filter != null)
		{
			SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhere(writer, m_restQuery.QueryableExpression.Filter, SetFieldRef, SetValue);
		}
		if (m_restQuery.QueryableExpression != null && m_restQuery.QueryableExpression.OrderBys != null)
		{
			SPListItemEntityCollectionCamlQueryBuilderUtilities.SetOrderBy(writer, m_restQuery.QueryableExpression.OrderBys, SetFieldRef);
		}
		writer.Flush();
		query.Query = sb.ToString();
		sb.Remove(0, sb.Length);
	}

	private string GetProjectedFieldName(SPFieldLookup field, string targetFieldInternalName)
	{
		return field.InternalName + "_x005f_" + targetFieldInternalName;
	}

	private SPFieldType? SetFieldRef(XmlWriter writer, string fieldPath, FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction)
	{
		bool flag = false;
		string[] array = fieldPath.Split('/');
		string text = null;
		SPFieldType? result = null;
		if (array.Length == 1)
		{
			string text2 = array[0];
			if (text2 == "Id")
			{
				text2 = "ID";
			}
			if (!m_propertyNameToFieldInternalNameMap.TryGetValue(text2, out var value))
			{
				ULS.SendTraceTag(3410081u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from property name {0}", text2);
				throw new SPException(SPResource.GetString("FieldGoneByName", text2));
			}
			SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(value);
			CheckFieldRefUsage(fieldByInternalName, fieldRefUsage);
			text = fieldByInternalName.InternalName;
			result = fieldByInternalName.Type;
			flag = fieldByInternalName is SPFieldLookup;
			bool flag2 = !SPKillSwitch.IsActivated(DontUseLookupIdForFSObjTypeValueComparisons, "08/17/2018", "LookupId property should be false for FSObjType lookup field value comparisons");
			if (flag && fieldRefUsage != FieldRefUsage.WhereIsNull && (text == "FileRef" || text == "FileDirRef" || (flag2 && text == "FSObjType")))
			{
				flag = false;
			}
		}
		else if (array.Length == 2)
		{
			string text3 = array[0];
			if (!m_propertyNameToFieldInternalNameMap.TryGetValue(text3, out var fieldName))
			{
				ULS.SendTraceTag(3410082u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from property name {0}", text3);
				throw new SPException(SPResource.GetString("FieldGoneByName", text3));
			}
			SPField fieldByInternalName2 = m_list.Fields.GetFieldByInternalName(fieldName);
			CheckFieldRefUsage(fieldByInternalName2, fieldRefUsage);
			SPFieldUrl sPFieldUrl = fieldByInternalName2 as SPFieldUrl;
			SPFieldLookup sPFieldLookup = fieldByInternalName2 as SPFieldLookup;
			if (sPFieldUrl != null)
			{
				if (array[1] != "Url")
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_InvalidUrlFieldQuery", fieldName));
				}
				text = fieldName;
			}
			else
			{
				if (sPFieldLookup == null)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
				}
				if (array[1] == "Id" || array[1] == "ID")
				{
					flag = true;
					text = fieldByInternalName2.InternalName;
					result = SPFieldType.Integer;
				}
				else
				{
					string text4 = array[1];
					string targetFiledInternalName = SPListItemEntityMetadata.GetFieldInternalNameFromEntityPropertyName(text4);
					SPField showField = sPFieldLookup.GetShowField(m_list.Lists.Web, targetFiledInternalName);
					if (showField != null)
					{
						if (!SPListItemEntityMetadata.CheckSupportedProjectedFieldType(showField))
						{
							throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_NotSupportedLookupTargetFieldQuery", fieldName, text4));
						}
						result = showField.Type;
					}
					else
					{
						result = null;
					}
					text = GetProjectedFieldName(sPFieldLookup, targetFiledInternalName);
					if (!ProjectedFields.Exists((SPProjectedFieldInfo projectedField) => projectedField.Field.InternalName == fieldName && projectedField.TargetField == targetFiledInternalName))
					{
						ProjectedFields.Add(new SPProjectedFieldInfo(sPFieldLookup, targetFiledInternalName));
					}
				}
			}
		}
		if (text == null)
		{
			ULS.SendTraceTag(2216128u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "Cannot get field name from {0}", fieldPath);
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		}
		writer.WriteStartElement("FieldRef");
		writer.WriteAttributeString("Name", text);
		if (flag)
		{
			writer.WriteAttributeString("LookupId", "TRUE");
		}
		attributeAction?.Invoke(writer);
		writer.WriteEndElement();
		return result;
	}

	private void CheckFieldRefUsage(SPField field, FieldRefUsage fieldRefUsage)
	{
		switch (fieldRefUsage)
		{
		case FieldRefUsage.Where:
		case FieldRefUsage.WhereIsNull:
			if ((!field.Filterable && !field.FilterableNoRecurrence) || field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Invalid)
			{
				ULS.SendTraceTag(3991698u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field cannot be used in filter. Name={0}, Filterable={1}, FilterableNoRecurrence={2}, Type={3}", field.InternalName, field.Filterable, field.FilterableNoRecurrence, field.Type);
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_UnsupportedFieldFilter", field.InternalName, field.TypeAsString));
			}
			break;
		case FieldRefUsage.OrderBy:
			if (!field.Sortable || field.Type == SPFieldType.Calculated || field.Type == SPFieldType.Invalid)
			{
				ULS.SendTraceTag(3991699u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.High, "The field cannot be used in order by. Name={0}, Sortable={1}, Type={2}", field.InternalName, field.Sortable, field.Type);
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_UnsupportedFieldSort", field.InternalName, field.TypeAsString));
			}
			break;
		}
	}

	private void SetValue(XmlWriter writer, EdmParserNode parseNode, SPFieldType? fieldType)
	{
		if (parseNode.NodeType != EdmParserNodeType.Literal)
		{
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		}
		string text = (fieldType.HasValue ? fieldType.Value.ToString() : ((parseNode.TokenType != Tokens.True && parseNode.TokenType != Tokens.False) ? ((parseNode.TokenType != Tokens.Decimal && parseNode.TokenType != Tokens.Double) ? ((parseNode.TokenType != Tokens.Integer && parseNode.TokenType != Tokens.Integer64) ? ((parseNode.TokenType == Tokens.Guid) ? SPFieldType.Guid.ToString() : ((parseNode.TokenType == Tokens.String) ? SPFieldType.Text.ToString() : ((parseNode.TokenType != Tokens.DateTime && parseNode.TokenType != Tokens.DateTimeOffset) ? SPFieldType.Text.ToString() : SPFieldType.DateTime.ToString()))) : SPFieldType.Integer.ToString()) : SPFieldType.Number.ToString()) : SPFieldType.Boolean.ToString()));
		writer.WriteStartElement("Value");
		writer.WriteAttributeString("Type", text);
		if (text == SPFieldType.DateTime.ToString())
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
}
