using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200150E RID: 5390
	internal class SPListItemEntityMetadata
	{
		// Token: 0x0600DBCB RID: 56267 RVA: 0x005679FC File Offset: 0x00565BFC
		public SPListItemEntityMetadata(SPList list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			this.m_list = list;
			this.m_fields = new List<SPField>();
			foreach (object obj in list.Fields)
			{
				SPField spfield = (SPField)obj;
				this.m_fields.Add(spfield);
			}
		}

		// Token: 0x0600DBCC RID: 56268 RVA: 0x00567A80 File Offset: 0x00565C80
		public SPListItemEntityMetadata(SPListItemCollection items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			this.m_list = items.List;
			this.m_fields = new List<SPField>();
			foreach (object obj in items.Fields)
			{
				SPField spfield = (SPField)obj;
				SPField fieldByInternalName = this.m_list.Fields.GetFieldByInternalName(spfield.InternalName, false);
				if (fieldByInternalName != null)
				{
					this.m_fields.Add(fieldByInternalName);
				}
			}
		}

		// Token: 0x0600DBCD RID: 56269 RVA: 0x00567B24 File Offset: 0x00565D24
		internal SPListItemEntityMetadata(SPList list, bool includeAllFields)
			: this(list)
		{
			this.m_includeAllFields = includeAllFields;
		}

		// Token: 0x0600DBCE RID: 56270 RVA: 0x00567B34 File Offset: 0x00565D34
		private void EnsureInit()
		{
			if (this.m_scalarFieldPropInfos == null)
			{
				this.InitPropInfos();
			}
		}

		// Token: 0x170043C1 RID: 17345
		// (get) Token: 0x0600DBCF RID: 56271 RVA: 0x00567B44 File Offset: 0x00565D44
		public IEnumerable<SPListItemEntityScalarPropertyInfo> ScalarFieldPropInfos
		{
			get
			{
				this.EnsureInit();
				return this.m_scalarFieldPropInfos;
			}
		}

		// Token: 0x0600DBD0 RID: 56272 RVA: 0x00567B52 File Offset: 0x00565D52
		internal SPListItemEntityScalarPropertyInfo GetScalarFieldPropInfo(string fieldName)
		{
			this.EnsureInit();
			return this.m_fieldInternalNameToScalarPropInfoMap[fieldName];
		}

		// Token: 0x170043C2 RID: 17346
		// (get) Token: 0x0600DBD1 RID: 56273 RVA: 0x00567B66 File Offset: 0x00565D66
		public IEnumerable<SPFieldLookup> NavigationFields
		{
			get
			{
				this.EnsureInit();
				return this.m_navigationFields;
			}
		}

		// Token: 0x0600DBD2 RID: 56274 RVA: 0x00567B94 File Offset: 0x00565D94
		private void InitPropInfos()
		{
			this.m_scalarFieldPropInfos = new List<SPListItemEntityScalarPropertyInfo>();
			this.m_navigationFields = new List<SPFieldLookup>();
			this.m_fieldInternalNameToScalarPropInfoMap = new Dictionary<string, SPListItemEntityScalarPropertyInfo>();
			foreach (SPField spfield in this.m_fields)
			{
				if (SPListItemEntityMetadata.IsValidProperty(spfield, this.m_includeAllFields))
				{
					SPFieldLookup spfieldLookup = null;
					if (spfield.Type != SPFieldType.Invalid)
					{
						spfieldLookup = spfield as SPFieldLookup;
					}
					PropertyInformation propInfo = SPListItemEntityMetadata.FieldAsScalarPropertyInfo(spfield);
					propInfo.ReadOnly = (spfield.ReadOnlyField && spfield.InternalName != "ContentTypeId" && spfield.InternalName != "_ModerationStatus" && spfield.InternalName != "_ModerationComments") || spfield.InternalName == "_CopySource" || spfield.InternalName == "_HasCopyDestinations" || spfield.InternalName == "ID" || spfield.InternalName == "Attachments";
					if (ODataUtility.IsScalarProperty(propInfo))
					{
						SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo = new SPListItemEntityScalarPropertyInfo();
						if (spfieldLookup == null || SPListItemEntityMetadata.IsLookupToDocs(spfieldLookup))
						{
							splistItemEntityScalarPropertyInfo.FieldRefName = spfield.InternalName;
						}
						else
						{
							string entityPropertyName = SPListItemEntityMetadata.GetEntityPropertyName(spfieldLookup);
							if (propInfo.Name != entityPropertyName)
							{
								if (!this.m_fields.Exists((SPField f) => SPListItemEntityMetadata.GetEntityPropertyName(f) == propInfo.Name))
								{
									if (spfieldLookup.IsDependentLookup)
									{
										if (!string.IsNullOrEmpty(spfieldLookup.PrimaryFieldId))
										{
											SPField fieldById = this.m_list.Fields.GetFieldById(new Guid(spfieldLookup.PrimaryFieldId), false);
											if (fieldById != null)
											{
												splistItemEntityScalarPropertyInfo.FieldRefName = fieldById.InternalName;
											}
										}
										propInfo.ReadOnly = true;
									}
									else if (string.IsNullOrEmpty(spfieldLookup.PrimaryFieldId))
									{
										splistItemEntityScalarPropertyInfo.FieldRefName = spfield.InternalName;
									}
									else
									{
										ULS.SendTraceTag(1434775U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Skip lookup field {0} as it's not dependent lookup, but it has PrimaryFieldId {1}", new object[] { spfieldLookup.InternalName, spfieldLookup.PrimaryFieldId });
									}
								}
							}
						}
						if (!string.IsNullOrEmpty(splistItemEntityScalarPropertyInfo.FieldRefName))
						{
							splistItemEntityScalarPropertyInfo.PropertyInfo = propInfo;
							this.m_scalarFieldPropInfos.Add(splistItemEntityScalarPropertyInfo);
							this.m_fieldInternalNameToScalarPropInfoMap[spfield.InternalName] = splistItemEntityScalarPropertyInfo;
							if (!SPListItemEntityMetadata.IsUserFieldStringIdPropertyKillSwitchActivated() && spfieldLookup != null && spfield.Type == SPFieldType.User && !propInfo.ReadOnly)
							{
								bool allowMultipleValues = spfieldLookup.AllowMultipleValues;
								PropertyInformation propertyInformation = new PropertyInformation();
								SPListItemEntityScalarPropertyInfo splistItemEntityScalarPropertyInfo2 = new SPListItemEntityScalarPropertyInfo();
								propertyInformation.Name = spfield.InternalName + "StringId";
								propertyInformation.OriginalName = propInfo.OriginalName;
								propertyInformation.PropertyType = (allowMultipleValues ? typeof(string[]) : typeof(string));
								propertyInformation.PropertyODataType = (allowMultipleValues ? ODataType.MultiValue : ODataType.Primitive);
								splistItemEntityScalarPropertyInfo2.FieldRefName = splistItemEntityScalarPropertyInfo.FieldRefName;
								splistItemEntityScalarPropertyInfo2.PropertyInfo = propertyInformation;
								this.m_scalarFieldPropInfos.Add(splistItemEntityScalarPropertyInfo2);
							}
						}
					}
					if (spfieldLookup != null && !SPListItemEntityMetadata.IsLookupToGlobalList(spfield) && !SPListItemEntityMetadata.IsLookupToDocs(spfield) && !spfieldLookup.IsDependentLookup && string.IsNullOrEmpty(spfieldLookup.PrimaryFieldId))
					{
						this.m_navigationFields.Add(spfieldLookup);
					}
				}
			}
		}

		// Token: 0x0600DBD3 RID: 56275 RVA: 0x00567F28 File Offset: 0x00566128
		internal static bool IsValidProperty(SPField field, bool includeAllFields)
		{
			return field.Type != SPFieldType.PageSeparator && (includeAllFields || !SPListItemEntityMetadata.s_listItemPropertyNames.Contains(field.InternalName));
		}

		// Token: 0x0600DBD4 RID: 56276 RVA: 0x00567F50 File Offset: 0x00566150
		internal static bool IsLookupToGlobalList(SPField field)
		{
			SPFieldLookup spfieldLookup = field as SPFieldLookup;
			if (spfieldLookup != null)
			{
				string lookupList = spfieldLookup.LookupList;
				if (string.IsNullOrEmpty(lookupList) || SPUtility.IsGlobalList(lookupList))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600DBD5 RID: 56277 RVA: 0x00567F81 File Offset: 0x00566181
		internal static bool IsLookupToDocs(SPField field)
		{
			return SPListItem.IsLookupToDocsField(field.InternalName);
		}

		// Token: 0x0600DBD6 RID: 56278 RVA: 0x00567F90 File Offset: 0x00566190
		internal static bool CheckSupportedProjectedFieldType(SPField showField)
		{
			SPFieldType type = showField.Type;
			if (type == SPFieldType.ContentTypeId || type == SPFieldType.Text || type == SPFieldType.Number || type == SPFieldType.Integer || type == SPFieldType.DateTime || type == SPFieldType.Guid || type == SPFieldType.Counter || type == SPFieldType.Currency)
			{
				return true;
			}
			SPFieldCalculated spfieldCalculated = showField as SPFieldCalculated;
			return spfieldCalculated != null && spfieldCalculated.OutputType == SPFieldType.Text;
		}

		// Token: 0x0600DBD7 RID: 56279 RVA: 0x00567FE0 File Offset: 0x005661E0
		private static void SetLookupFieldAsScalarPropertyInfo(SPField field, PropertyInformation prop)
		{
			if (SPListItemEntityMetadata.IsLookupToDocs(field))
			{
				prop.ReadOnly = true;
				string internalName;
				switch (internalName = field.InternalName)
				{
				case "UniqueId":
				case "ClientId":
					prop.PropertyType = typeof(Guid);
					prop.PropertyODataType = ODataType.Primitive;
					return;
				case "Last_x0020_Modified":
				case "Created_x0020_Date":
					prop.PropertyType = typeof(DateTime);
					prop.PropertyODataType = ODataType.Primitive;
					return;
				case "FSObjType":
					prop.PropertyType = typeof(int);
					prop.PropertyODataType = ODataType.Primitive;
					return;
				case "FileRef":
				case "FileDirRef":
				case "FileLeafRef":
				case "_CheckinComment":
					prop.PropertyType = typeof(string);
					prop.PropertyODataType = ODataType.Primitive;
					return;
				case "File_x0020_Size":
				case "MetaInfo":
				case "ProgId":
				case "ScopeId":
				case "IsCheckedoutToLocal":
				case "ItemChildCount":
				case "FolderChildCount":
					prop.PropertyType = typeof(string);
					prop.PropertyODataType = ODataType.Invalid;
					return;
				case "DocConcurrencyNumber":
					prop.PropertyType = typeof(object);
					prop.PropertyODataType = ODataType.Invalid;
					break;

					return;
				}
				return;
			}
			SPFieldLookup spfieldLookup = field as SPFieldLookup;
			prop.Name = SPListItemEntityMetadata.GetFieldLookupIdName(spfieldLookup);
			if (spfieldLookup.AllowMultipleValues)
			{
				prop.PropertyType = typeof(int[]);
				prop.PropertyODataType = ODataType.MultiValue;
				return;
			}
			prop.PropertyType = typeof(int);
			prop.PropertyODataType = ODataType.Primitive;
		}

		// Token: 0x0600DBD8 RID: 56280 RVA: 0x00568230 File Offset: 0x00566430
		private static void SetFieldAsScalarPropertyInfoDefaultCase(SPField field, PropertyInformation prop)
		{
			if (field.FieldValueType == null || field.FieldValueType == typeof(object))
			{
				prop.PropertyType = typeof(object);
				prop.PropertyODataType = ODataType.Invalid;
				return;
			}
			prop.PropertyType = field.FieldValueType;
			prop.PropertyODataType = SPListItemEntityMetadata.GetODataType(field.FieldValueType);
		}

		// Token: 0x0600DBD9 RID: 56281 RVA: 0x00568298 File Offset: 0x00566498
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
			if (!typeof(IEnumerable).IsAssignableFrom(type))
			{
				return ODataType.Invalid;
			}
			Type elementType = Microsoft.SharePoint.Utilities.ExpressionUtility.GetElementType(type);
			if (!(elementType != null))
			{
				return ODataType.Invalid;
			}
			ODataType odataType = SPListItemEntityMetadata.GetODataType(elementType);
			if (odataType == ODataType.Primitive || odataType == ODataType.ComplexType)
			{
				return ODataType.MultiValue;
			}
			return ODataType.Invalid;
		}

		// Token: 0x0600DBDA RID: 56282 RVA: 0x0056830C File Offset: 0x0056650C
		internal static PropertyInformation FieldAsScalarPropertyInfo(SPField field)
		{
			PropertyInformation propertyInformation = new PropertyInformation();
			propertyInformation.Name = SPListItemEntityMetadata.GetEntityPropertyName(field);
			propertyInformation.OriginalName = field.InternalName;
			switch (field.Type)
			{
			case SPFieldType.Integer:
				propertyInformation.PropertyType = typeof(int);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Text:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Note:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.DateTime:
				propertyInformation.PropertyType = typeof(DateTime);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Counter:
				propertyInformation.PropertyType = typeof(int);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Choice:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Lookup:
				SPListItemEntityMetadata.SetLookupFieldAsScalarPropertyInfo(field, propertyInformation);
				break;
			case SPFieldType.Boolean:
				propertyInformation.PropertyType = typeof(bool);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Number:
				propertyInformation.PropertyType = typeof(double);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Currency:
				propertyInformation.PropertyType = typeof(double);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.URL:
				propertyInformation.PropertyType = typeof(SPFieldUrlValue);
				propertyInformation.PropertyODataType = ODataType.ComplexType;
				break;
			case SPFieldType.Computed:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Threading:
				propertyInformation.PropertyType = typeof(object);
				propertyInformation.PropertyODataType = ODataType.Invalid;
				break;
			case SPFieldType.Guid:
				propertyInformation.PropertyType = typeof(Guid);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.MultiChoice:
				propertyInformation.PropertyType = typeof(string[]);
				propertyInformation.PropertyODataType = ODataType.MultiValue;
				break;
			case SPFieldType.GridChoice:
				propertyInformation.PropertyType = typeof(SPFieldRatingScaleQuestionAnswer[]);
				propertyInformation.PropertyODataType = ODataType.MultiValue;
				break;
			case SPFieldType.Calculated:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.File:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Attachments:
				propertyInformation.PropertyType = typeof(bool);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.User:
			{
				SPFieldLookup spfieldLookup = field as SPFieldLookup;
				propertyInformation.Name = SPListItemEntityMetadata.GetFieldLookupIdName(spfieldLookup);
				if (spfieldLookup.AllowMultipleValues)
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
			case SPFieldType.Recurrence:
				propertyInformation.PropertyType = typeof(bool);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.CrossProjectLink:
				propertyInformation.PropertyType = typeof(bool);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.ModStat:
				propertyInformation.PropertyType = typeof(int);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.Error:
				propertyInformation.PropertyType = typeof(object);
				propertyInformation.PropertyODataType = ODataType.Invalid;
				break;
			case SPFieldType.ContentTypeId:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.PageSeparator:
				propertyInformation.PropertyType = typeof(object);
				propertyInformation.PropertyODataType = ODataType.Invalid;
				break;
			case SPFieldType.ThreadIndex:
				propertyInformation.PropertyType = typeof(object);
				propertyInformation.PropertyODataType = ODataType.Invalid;
				break;
			case SPFieldType.WorkflowStatus:
				propertyInformation.PropertyType = typeof(int);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.AllDayEvent:
				propertyInformation.PropertyType = typeof(bool);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			case SPFieldType.WorkflowEventType:
				propertyInformation.PropertyType = typeof(string);
				propertyInformation.PropertyODataType = ODataType.Primitive;
				break;
			default:
				SPListItemEntityMetadata.SetFieldAsScalarPropertyInfoDefaultCase(field, propertyInformation);
				break;
			}
			propertyInformation.ExcludeFromDefaultRetrieval = SPListItemEntityMetadata.IsExcludedFromDefaultRetrieval(field);
			return propertyInformation;
		}

		// Token: 0x0600DBDB RID: 56283 RVA: 0x0056873A File Offset: 0x0056693A
		internal static string GetFieldLookupIdName(SPFieldLookup field)
		{
			return SPListItemEntityMetadata.GetEntityPropertyName(field) + "Id";
		}

		// Token: 0x0600DBDC RID: 56284 RVA: 0x0056874C File Offset: 0x0056694C
		internal static bool IsExcludedFromDefaultRetrieval(SPField field)
		{
			if (field.Type == SPFieldType.Computed || SPListItemEntityMetadata.IsLookupToDocs(field) || SPListItemEntityMetadata.IsLookupToGlobalList(field))
			{
				return true;
			}
			if (field.Hidden)
			{
				return !SPListItemEntityMetadata.s_IncludedHiddenFields.Contains(field.InternalName);
			}
			SPFieldLookup spfieldLookup = field as SPFieldLookup;
			return spfieldLookup != null && spfieldLookup.IsDependentLookup;
		}

		// Token: 0x0600DBDD RID: 56285 RVA: 0x005687A8 File Offset: 0x005669A8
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
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0:x4}", new object[] { (int)c });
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

		// Token: 0x0600DBDE RID: 56286 RVA: 0x005688C0 File Offset: 0x00566AC0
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

		// Token: 0x0600DBDF RID: 56287 RVA: 0x005688FA File Offset: 0x00566AFA
		internal static string GetEntityPropertyName(string fieldInternalName)
		{
			if (fieldInternalName[0] == '_')
			{
				fieldInternalName = "OData_" + fieldInternalName;
			}
			return fieldInternalName;
		}

		// Token: 0x0600DBE0 RID: 56288 RVA: 0x00568915 File Offset: 0x00566B15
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

		// Token: 0x0600DBE1 RID: 56289 RVA: 0x00568945 File Offset: 0x00566B45
		internal static string GetEntitySetNameFromListItemEntityTypeName(string typeName)
		{
			return typeName + "s";
		}

		// Token: 0x0600DBE2 RID: 56290 RVA: 0x00568952 File Offset: 0x00566B52
		internal static string GetEntitySetFullNameFromListItemEntityTypeName(string typeName)
		{
			return "SP.ListData." + SPListItemEntityMetadata.GetEntitySetNameFromListItemEntityTypeName(typeName);
		}

		// Token: 0x0600DBE3 RID: 56291 RVA: 0x00568964 File Offset: 0x00566B64
		internal static string GetListItemEntityTypeName(SPList list)
		{
			return list.EntityTypeName + "Item";
		}

		// Token: 0x0600DBE4 RID: 56292 RVA: 0x00568978 File Offset: 0x00566B78
		internal static bool IsUserFieldStringIdPropertyKillSwitchActivated()
		{
			Guid guid = new Guid("8DEF88D1-37D2-4260-AF6F-0669D9579853");
			return SPKillSwitch.IsActivated(guid, "4/7/2016", "Add StringId property for user fields to allow POST and GET with string values");
		}

		// Token: 0x0600DBE5 RID: 56293 RVA: 0x005689A4 File Offset: 0x00566BA4
		internal static Exception CreateInvalidQueryException(string message)
		{
			InvalidClientQueryException ex = new InvalidClientQueryException(message);
			return new SPException(message, ex);
		}

		// Token: 0x04008AC6 RID: 35526
		internal const string ListItemEntityTypeNameSuffix = "Item";

		// Token: 0x04008AC7 RID: 35527
		internal const string ListEntityTypeNamespace = "SP.Data";

		// Token: 0x04008AC8 RID: 35528
		private const string UserInfoListEntityTypeName = "UserInfo";

		// Token: 0x04008AC9 RID: 35529
		internal const string ListItemEntityContainerNamespace = "SP";

		// Token: 0x04008ACA RID: 35530
		internal const string ListItemEntityContainerName = "ListData";

		// Token: 0x04008ACB RID: 35531
		internal const string ListItemEntityContainerFullName = "SP.ListData";

		// Token: 0x04008ACC RID: 35532
		internal const string EntityPropertyNameUnderscorePrefix = "OData_";

		// Token: 0x04008ACD RID: 35533
		internal const string EntityPropertyNameUnderscorePrefixUnderscore = "OData__";

		// Token: 0x04008ACE RID: 35534
		internal const string EntityNameUnderscorePrefix = "OData_";

		// Token: 0x04008ACF RID: 35535
		private bool m_includeAllFields;

		// Token: 0x04008AD0 RID: 35536
		private SPList m_list;

		// Token: 0x04008AD1 RID: 35537
		private List<SPField> m_fields;

		// Token: 0x04008AD2 RID: 35538
		private List<SPListItemEntityScalarPropertyInfo> m_scalarFieldPropInfos;

		// Token: 0x04008AD3 RID: 35539
		private Dictionary<string, SPListItemEntityScalarPropertyInfo> m_fieldInternalNameToScalarPropInfoMap;

		// Token: 0x04008AD4 RID: 35540
		private List<SPFieldLookup> m_navigationFields;

		// Token: 0x04008AD5 RID: 35541
		private static HashSet<string> s_listItemPropertyNames = new HashSet<string>(new string[]
		{
			"AttachmentFiles", "ContentType", "DisplayName", "EffectiveBasePermissions", "EffectiveBasePermissionsForUI", "FieldValuesAsHtml", "FieldValuesAsText", "FieldValuesForEdit", "File", "FileSystemObjectType",
			"Folder", "HasUniqueRoleAssignments", "Id", "ParentList"
		});

		// Token: 0x04008AD6 RID: 35542
		private static HashSet<string> s_IncludedHiddenFields = new HashSet<string> { "GUID", "ContentTypeId" };
	}
}
