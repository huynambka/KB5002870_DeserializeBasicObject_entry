using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPListItemEntityMetadata
{
	internal const string ListItemEntityTypeNameSuffix = "Item";

	internal const string ListEntityTypeNamespace = "SP.Data";

	private const string UserInfoListEntityTypeName = "UserInfo";

	internal const string ListItemEntityContainerNamespace = "SP";

	internal const string ListItemEntityContainerName = "ListData";

	internal const string ListItemEntityContainerFullName = "SP.ListData";

	internal const string EntityPropertyNameUnderscorePrefix = "OData_";

	internal const string EntityPropertyNameUnderscorePrefixUnderscore = "OData__";

	internal const string EntityNameUnderscorePrefix = "OData_";

	private bool m_includeAllFields;

	private SPList m_list;

	private List<SPField> m_fields;

	private List<SPListItemEntityScalarPropertyInfo> m_scalarFieldPropInfos;

	private Dictionary<string, SPListItemEntityScalarPropertyInfo> m_fieldInternalNameToScalarPropInfoMap;

	private List<SPFieldLookup> m_navigationFields;

	private static HashSet<string> s_listItemPropertyNames = new HashSet<string>(new string[14]
	{
		"AttachmentFiles", "ContentType", "DisplayName", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI", "FieldValuesAsHtml", "FieldValuesAsText", "FieldValuesForEdit", "File", "FileSystemObjectType",
		"Folder", "HasUniqueRoleAssignments", "Id", "ParentList"
	});

	private static HashSet<string> s_IncludedHiddenFields = new HashSet<string> { "GUID", "ContentTypeId" };

	public IEnumerable<SPListItemEntityScalarPropertyInfo> ScalarFieldPropInfos
	{
		get
		{
			EnsureInit();
			return m_scalarFieldPropInfos;
		}
	}

	public IEnumerable<SPFieldLookup> NavigationFields
	{
		get
		{
			EnsureInit();
			return m_navigationFields;
		}
	}

	public SPListItemEntityMetadata(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		m_list = list;
		m_fields = new List<SPField>();
		foreach (SPField field in list.Fields)
		{
			m_fields.Add(field);
		}
	}

	public SPListItemEntityMetadata(SPListItemCollection items)
	{
		if (items == null)
		{
			throw new ArgumentNullException("items");
		}
		m_list = items.List;
		m_fields = new List<SPField>();
		foreach (SPField field in items.Fields)
		{
			SPField fieldByInternalName = m_list.Fields.GetFieldByInternalName(field.InternalName, bThrowException: false);
			if (fieldByInternalName != null)
			{
				m_fields.Add(fieldByInternalName);
			}
		}
	}

	internal SPListItemEntityMetadata(SPList list, bool includeAllFields)
		: this(list)
	{
		m_includeAllFields = includeAllFields;
	}

	private void EnsureInit()
	{
		if (m_scalarFieldPropInfos == null)
		{
			InitPropInfos();
		}
	}

	internal SPListItemEntityScalarPropertyInfo GetScalarFieldPropInfo(string fieldName)
	{
		EnsureInit();
		return m_fieldInternalNameToScalarPropInfoMap[fieldName];
	}

	private void InitPropInfos()
	{
		m_scalarFieldPropInfos = new List<SPListItemEntityScalarPropertyInfo>();
		m_navigationFields = new List<SPFieldLookup>();
		m_fieldInternalNameToScalarPropInfoMap = new Dictionary<string, SPListItemEntityScalarPropertyInfo>();
		foreach (SPField field in m_fields)
		{
			if (!IsValidProperty(field, m_includeAllFields))
			{
				continue;
			}
			SPFieldLookup sPFieldLookup = null;
			if (field.Type != SPFieldType.Invalid)
			{
				sPFieldLookup = field as SPFieldLookup;
			}
			PropertyInformation propInfo = FieldAsScalarPropertyInfo(field);
			propInfo.ReadOnly = (field.ReadOnlyField && field.InternalName != "ContentTypeId" && field.InternalName != "_ModerationStatus" && field.InternalName != "_ModerationComments") || field.InternalName == "_CopySource" || field.InternalName == "_HasCopyDestinations" || field.InternalName == "ID" || field.InternalName == "Attachments";
			if (ODataUtility.IsScalarProperty(propInfo))
			{
				SPListItemEntityScalarPropertyInfo sPListItemEntityScalarPropertyInfo = new SPListItemEntityScalarPropertyInfo();
				if (sPFieldLookup == null || IsLookupToDocs(sPFieldLookup))
				{
					sPListItemEntityScalarPropertyInfo.FieldRefName = field.InternalName;
				}
				else
				{
					string entityPropertyName = GetEntityPropertyName(sPFieldLookup);
					if (propInfo.Name != entityPropertyName && !m_fields.Exists((SPField f) => GetEntityPropertyName(f) == propInfo.Name))
					{
						if (sPFieldLookup.IsDependentLookup)
						{
							if (!string.IsNullOrEmpty(sPFieldLookup.PrimaryFieldId))
							{
								SPField fieldById = m_list.Fields.GetFieldById(new Guid(sPFieldLookup.PrimaryFieldId), bThrowException: false);
								if (fieldById != null)
								{
									sPListItemEntityScalarPropertyInfo.FieldRefName = fieldById.InternalName;
								}
							}
							propInfo.ReadOnly = true;
						}
						else if (string.IsNullOrEmpty(sPFieldLookup.PrimaryFieldId))
						{
							sPListItemEntityScalarPropertyInfo.FieldRefName = field.InternalName;
						}
						else
						{
							ULS.SendTraceTag(1434775u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Skip lookup field {0} as it's not dependent lookup, but it has PrimaryFieldId {1}", sPFieldLookup.InternalName, sPFieldLookup.PrimaryFieldId);
						}
					}
				}
				if (!string.IsNullOrEmpty(sPListItemEntityScalarPropertyInfo.FieldRefName))
				{
					sPListItemEntityScalarPropertyInfo.PropertyInfo = propInfo;
					m_scalarFieldPropInfos.Add(sPListItemEntityScalarPropertyInfo);
					m_fieldInternalNameToScalarPropInfoMap[field.InternalName] = sPListItemEntityScalarPropertyInfo;
					if (!IsUserFieldStringIdPropertyKillSwitchActivated() && sPFieldLookup != null && field.Type == SPFieldType.User && !propInfo.ReadOnly)
					{
						bool allowMultipleValues = sPFieldLookup.AllowMultipleValues;
						PropertyInformation propertyInformation = new PropertyInformation();
						SPListItemEntityScalarPropertyInfo sPListItemEntityScalarPropertyInfo2 = new SPListItemEntityScalarPropertyInfo();
						propertyInformation.Name = field.InternalName + "StringId";
						propertyInformation.OriginalName = propInfo.OriginalName;
						propertyInformation.PropertyType = (allowMultipleValues ? typeof(string[]) : typeof(string));
						propertyInformation.PropertyODataType = ((!allowMultipleValues) ? ODataType.Primitive : ODataType.MultiValue);
						sPListItemEntityScalarPropertyInfo2.FieldRefName = sPListItemEntityScalarPropertyInfo.FieldRefName;
						sPListItemEntityScalarPropertyInfo2.PropertyInfo = propertyInformation;
						m_scalarFieldPropInfos.Add(sPListItemEntityScalarPropertyInfo2);
					}
				}
			}
			if (sPFieldLookup != null && !IsLookupToGlobalList(field) && !IsLookupToDocs(field) && !sPFieldLookup.IsDependentLookup && string.IsNullOrEmpty(sPFieldLookup.PrimaryFieldId))
			{
				m_navigationFields.Add(sPFieldLookup);
			}
		}
	}

	internal static bool IsValidProperty(SPField field, bool includeAllFields)
	{
		if (field.Type != SPFieldType.PageSeparator)
		{
			if (!includeAllFields)
			{
				return !s_listItemPropertyNames.Contains(field.InternalName);
			}
			return true;
		}
		return false;
	}

	internal static bool IsLookupToGlobalList(SPField field)
	{
		if (field is SPFieldLookup { LookupList: var lookupList } && (string.IsNullOrEmpty(lookupList) || SPUtility.IsGlobalList(lookupList)))
		{
			return true;
		}
		return false;
	}

	internal static bool IsLookupToDocs(SPField field)
	{
		return SPListItem.IsLookupToDocsField(field.InternalName);
	}

	internal static bool CheckSupportedProjectedFieldType(SPField showField)
	{
		SPFieldType type = showField.Type;
		if (type == SPFieldType.ContentTypeId || type == SPFieldType.Text || type == SPFieldType.Number || type == SPFieldType.Integer || type == SPFieldType.DateTime || type == SPFieldType.Guid || type == SPFieldType.Counter || type == SPFieldType.Currency)
		{
			return true;
		}
		if (showField is SPFieldCalculated { OutputType: SPFieldType.Text })
		{
			return true;
		}
		return false;
	}

	private static void SetLookupFieldAsScalarPropertyInfo(SPField field, PropertyInformation prop)
	{
		if (!IsLookupToDocs(field))
		{
			SPFieldLookup sPFieldLookup = field as SPFieldLookup;
			prop.Name = GetFieldLookupIdName(sPFieldLookup);
			if (sPFieldLookup.AllowMultipleValues)
			{
				prop.PropertyType = typeof(int[]);
				prop.PropertyODataType = ODataType.MultiValue;
			}
			else
			{
				prop.PropertyType = typeof(int);
				prop.PropertyODataType = ODataType.Primitive;
			}
			return;
		}
		prop.ReadOnly = true;
		switch (field.InternalName)
		{
		case "UniqueId":
		case "ClientId":
			prop.PropertyType = typeof(Guid);
			prop.PropertyODataType = ODataType.Primitive;
			break;
		case "Last_x0020_Modified":
		case "Created_x0020_Date":
			prop.PropertyType = typeof(DateTime);
			prop.PropertyODataType = ODataType.Primitive;
			break;
		case "FSObjType":
			prop.PropertyType = typeof(int);
			prop.PropertyODataType = ODataType.Primitive;
			break;
		case "FileRef":
		case "FileDirRef":
		case "FileLeafRef":
		case "_CheckinComment":
			prop.PropertyType = typeof(string);
			prop.PropertyODataType = ODataType.Primitive;
			break;
		case "File_x0020_Size":
		case "MetaInfo":
		case "ProgId":
		case "ScopeId":
		case "IsCheckedoutToLocal":
		case "ItemChildCount":
		case "FolderChildCount":
			prop.PropertyType = typeof(string);
			prop.PropertyODataType = ODataType.Invalid;
			break;
		case "DocConcurrencyNumber":
			prop.PropertyType = typeof(object);
			prop.PropertyODataType = ODataType.Invalid;
			break;
		}
	}

	private static void SetFieldAsScalarPropertyInfoDefaultCase(SPField field, PropertyInformation prop)
	{
		if (field.FieldValueType == null || field.FieldValueType == typeof(object))
		{
			prop.PropertyType = typeof(object);
			prop.PropertyODataType = ODataType.Invalid;
		}
		else
		{
			prop.PropertyType = field.FieldValueType;
			prop.PropertyODataType = GetODataType(field.FieldValueType);
		}
	}

	private static ODataType GetODataType(Type type)
	{
		if (ODataUtility.IsODataPrimitive(type))
		{
			return ODataType.Primitive;
		}
		ClientCallableTypeAttribute clientCallableTypeAttribute = (ClientCallableTypeAttribute)Attribute.GetCustomAttribute(type, typeof(ClientCallableTypeAttribute));
		if (clientCallableTypeAttribute != null && clientCallableTypeAttribute.ValueObject)
		{
			return ODataType.ComplexType;
		}
		if (typeof(IEnumerable).IsAssignableFrom(type))
		{
			Type elementType = ExpressionUtility.GetElementType(type);
			if (elementType != null)
			{
				ODataType oDataType = GetODataType(elementType);
				if (oDataType == ODataType.Primitive || oDataType == ODataType.ComplexType)
				{
					return ODataType.MultiValue;
				}
				return ODataType.Invalid;
			}
			return ODataType.Invalid;
		}
		return ODataType.Invalid;
	}

	internal static PropertyInformation FieldAsScalarPropertyInfo(SPField field)
	{
		PropertyInformation propertyInformation = new PropertyInformation();
		propertyInformation.Name = GetEntityPropertyName(field);
		propertyInformation.OriginalName = field.InternalName;
		switch (field.Type)
		{
		case SPFieldType.Boolean:
			propertyInformation.PropertyType = typeof(bool);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Attachments:
			propertyInformation.PropertyType = typeof(bool);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.AllDayEvent:
			propertyInformation.PropertyType = typeof(bool);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Calculated:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Choice:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Computed:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.ContentTypeId:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Counter:
			propertyInformation.PropertyType = typeof(int);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.CrossProjectLink:
			propertyInformation.PropertyType = typeof(bool);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Currency:
			propertyInformation.PropertyType = typeof(double);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.DateTime:
			propertyInformation.PropertyType = typeof(DateTime);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Error:
			propertyInformation.PropertyType = typeof(object);
			propertyInformation.PropertyODataType = ODataType.Invalid;
			break;
		case SPFieldType.File:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.GridChoice:
			propertyInformation.PropertyType = typeof(SPFieldRatingScaleQuestionAnswer[]);
			propertyInformation.PropertyODataType = ODataType.MultiValue;
			break;
		case SPFieldType.Guid:
			propertyInformation.PropertyType = typeof(Guid);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Integer:
			propertyInformation.PropertyType = typeof(int);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Lookup:
			SetLookupFieldAsScalarPropertyInfo(field, propertyInformation);
			break;
		case SPFieldType.ModStat:
			propertyInformation.PropertyType = typeof(int);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.MultiChoice:
			propertyInformation.PropertyType = typeof(string[]);
			propertyInformation.PropertyODataType = ODataType.MultiValue;
			break;
		case SPFieldType.Note:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Number:
			propertyInformation.PropertyType = typeof(double);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.PageSeparator:
			propertyInformation.PropertyType = typeof(object);
			propertyInformation.PropertyODataType = ODataType.Invalid;
			break;
		case SPFieldType.Recurrence:
			propertyInformation.PropertyType = typeof(bool);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.Text:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.ThreadIndex:
			propertyInformation.PropertyType = typeof(object);
			propertyInformation.PropertyODataType = ODataType.Invalid;
			break;
		case SPFieldType.Threading:
			propertyInformation.PropertyType = typeof(object);
			propertyInformation.PropertyODataType = ODataType.Invalid;
			break;
		case SPFieldType.URL:
			propertyInformation.PropertyType = typeof(SPFieldUrlValue);
			propertyInformation.PropertyODataType = ODataType.ComplexType;
			break;
		case SPFieldType.User:
		{
			SPFieldLookup sPFieldLookup = field as SPFieldLookup;
			propertyInformation.Name = GetFieldLookupIdName(sPFieldLookup);
			if (sPFieldLookup.AllowMultipleValues)
			{
				propertyInformation.PropertyType = typeof(int[]);
				propertyInformation.PropertyODataType = ODataType.MultiValue;
			}
			else
			{
				propertyInformation.PropertyType = typeof(int);
				propertyInformation.PropertyODataType = ODataType.Primitive;
			}
			break;
		}
		case SPFieldType.WorkflowEventType:
			propertyInformation.PropertyType = typeof(string);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		case SPFieldType.WorkflowStatus:
			propertyInformation.PropertyType = typeof(int);
			propertyInformation.PropertyODataType = ODataType.Primitive;
			break;
		default:
			SetFieldAsScalarPropertyInfoDefaultCase(field, propertyInformation);
			break;
		}
		propertyInformation.ExcludeFromDefaultRetrieval = IsExcludedFromDefaultRetrieval(field);
		return propertyInformation;
	}

	internal static string GetFieldLookupIdName(SPFieldLookup field)
	{
		return GetEntityPropertyName(field) + "Id";
	}

	internal static bool IsExcludedFromDefaultRetrieval(SPField field)
	{
		if (field.Type == SPFieldType.Computed || IsLookupToDocs(field) || IsLookupToGlobalList(field))
		{
			return true;
		}
		if (field.Hidden)
		{
			return !s_IncludedHiddenFields.Contains(field.InternalName);
		}
		if (field is SPFieldLookup { IsDependentLookup: not false })
		{
			return true;
		}
		return false;
	}

	internal static string GetListEntityTypeName(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.IsUserInformationList)
		{
			return "UserInfo";
		}
		string text = SPUtility.ConvertToServiceRelUrl(list.RootFolderUrl, list.ParentWebUrl);
		if (text.StartsWith("lists/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring("lists/".Length) + "List";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in text)
		{
			if (c == '_' || !char.IsLetterOrDigit(c))
			{
				stringBuilder.Append("_x");
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:x4}", new object[1] { (int)c });
				stringBuilder.Append("_");
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (!char.IsSurrogate(stringBuilder[0]))
		{
			stringBuilder[0] = char.ToUpperInvariant(stringBuilder[0]);
		}
		if (stringBuilder[0] == '_')
		{
			stringBuilder.Insert(0, "OData_");
		}
		return stringBuilder.ToString();
	}

	internal static string GetEntityPropertyName(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		string text = field.InternalName;
		if (text[0] == '_')
		{
			text = "OData_" + text;
		}
		return text;
	}

	internal static string GetEntityPropertyName(string fieldInternalName)
	{
		if (fieldInternalName[0] == '_')
		{
			fieldInternalName = "OData_" + fieldInternalName;
		}
		return fieldInternalName;
	}

	internal static string GetFieldInternalNameFromEntityPropertyName(string entityPropertyName)
	{
		if (entityPropertyName == null)
		{
			throw new ArgumentNullException("entityPropertyName");
		}
		if (entityPropertyName.StartsWith("OData__", StringComparison.Ordinal))
		{
			return entityPropertyName.Substring("OData_".Length);
		}
		return entityPropertyName;
	}

	internal static string GetEntitySetNameFromListItemEntityTypeName(string typeName)
	{
		return typeName + "s";
	}

	internal static string GetEntitySetFullNameFromListItemEntityTypeName(string typeName)
	{
		return "SP.ListData." + GetEntitySetNameFromListItemEntityTypeName(typeName);
	}

	internal static string GetListItemEntityTypeName(SPList list)
	{
		return list.EntityTypeName + "Item";
	}

	internal static bool IsUserFieldStringIdPropertyKillSwitchActivated()
	{
		Guid id = new Guid("8DEF88D1-37D2-4260-AF6F-0669D9579853");
		return SPKillSwitch.IsActivated(id, "4/7/2016", "Add StringId property for user fields to allow POST and GET with string values");
	}

	internal static Exception CreateInvalidQueryException(string message)
	{
		InvalidClientQueryException innerEx = new InvalidClientQueryException(message);
		return new SPException(message, innerEx);
	}
}
