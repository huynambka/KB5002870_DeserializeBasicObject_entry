using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.Services.WebService;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossListCsdlWriter : IListCsdlWriter
{
	private delegate void ApplyFieldProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes);

	private enum TryOpenListResult
	{
		Success,
		NotFound,
		AppAuthorizationFailure
	}

	private const int maxSingleLineLength = 4000;

	private const string defaultScale = "3";

	private const string defaultPrecision = "3";

	private const string userInfoListName = "UserInfo";

	private const string dateTime = "Date/Time";

	private const string date = "Date";

	private static XmlDocument helperDocument;

	private static Lazy<Dictionary<SPFieldType, ApplyFieldProperties>> s_FieldTypePropertyDelegates = new Lazy<Dictionary<SPFieldType, ApplyFieldProperties>>(() => new Dictionary<SPFieldType, ApplyFieldProperties>
	{
		{
			(SPFieldType)2,
			ApplyTextProperties
		},
		{
			(SPFieldType)4,
			ApplyDateTimeProperties
		},
		{
			(SPFieldType)10,
			ApplyCurrencyProperties
		},
		{
			(SPFieldType)9,
			ApplyNumberProperties
		},
		{
			(SPFieldType)11,
			ApplyUrlProperties
		},
		{
			(SPFieldType)18,
			ApplyUrlProperties
		},
		{
			(SPFieldType)17,
			ApplyCalculatedProperties
		},
		{
			(SPFieldType)20,
			ApplyUserProperties
		}
	}, LazyThreadSafetyMode.PublicationOnly);

	public static string UserInfoListName => "UserInfo";

	private static XmlDocument HelperDocument
	{
		get
		{
			if (helperDocument == null)
			{
				helperDocument = new XmlDocument();
			}
			return helperDocument;
		}
	}

	public string GetListCsdl(Application app, string siteUrl, Guid listID, out string tableName)
	{
		Func<SafeSPWeb, SPList> openListDelegate = (SafeSPWeb web) => web.Lists[listID];
		Func<SafeSPWeb, Exception> authFailureDelegate = delegate(SafeSPWeb web)
		{
			string authUrl = string.Format(CultureInfo.InvariantCulture, "{0}/_layouts/{1}/OAuthAuthorize.aspx?client_id={2}&response_type=code&scope=List.{3}.Read&IsDlg=true", SPHttpUtility.UrlPathEncode(web.Url, false, true, true), "16", SPHttpUtility.UrlKeyValueEncode(SPAppRequestContext.Current.AppIdentifier), SPHttpUtility.UrlKeyValueEncode(listID.ToString("D")));
			return new AppUnauthorizedException(authUrl);
		};
		Func<SPList, string> generateObjectNameDelegate = (SPList list) => AccessObjectCollection.GenerateObjectName(app, list.Title);
		return _GetListCsdl(siteUrl, openListDelegate, authFailureDelegate, generateObjectNameDelegate, listID.ToString("D"), out tableName);
	}

	public string GetListCsdlForRefresh(Application app, string siteUrl, string listInternalName, string tableName)
	{
		Func<SafeSPWeb, SPList> openListDelegate = (SafeSPWeb web) => listInternalName.Equals(UserInfoListName, StringComparison.OrdinalIgnoreCase) ? web.SiteUserInfoList : web.Lists.TryGetList(listInternalName);
		Func<SafeSPWeb, Exception> authFailureDelegate = delegate
		{
			ULS.SendTraceTag(2397511u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Monitorable, "App authorization failed during refresh action. Link is broken.");
			return new UnauthorizedAccessException();
		};
		Func<SPList, string> generateObjectNameDelegate = (SPList list) => tableName;
		string tableName2;
		return _GetListCsdl(siteUrl, openListDelegate, authFailureDelegate, generateObjectNameDelegate, listInternalName, out tableName2);
	}

	private static string _GetListCsdl(string siteUrl, Func<SafeSPWeb, SPList> openListDelegate, Func<SafeSPWeb, Exception> authFailureDelegate, Func<SPList, string> generateObjectNameDelegate, string traceName, out string tableName)
	{
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Invalid comparison between Unknown and I4
		using SafeSPSite safeSPSite = SharePointHelperMethods.GetSite(siteUrl, null);
		SafeSPWeb web = safeSPSite.OpenWeb();
		try
		{
			SPList list = null;
			bool isUserList = false;
			Func<SPList> func = () => openListDelegate(web);
			ULS.SendTraceTag(2127442u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Creating link to list '{0}'.", traceName);
			switch (TryOpenListWrapper(func, out list))
			{
			case TryOpenListResult.NotFound:
				ULS.SendTraceTag(1418769u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "GetListCsdl: Unable to find list '{0}' under site '{1}'", traceName, siteUrl);
				throw new AccessWebServiceException(AccessServerMessageId.ExternalData_InvalidSource);
			case TryOpenListResult.AppAuthorizationFailure:
				throw authFailureDelegate(web);
			default:
			{
				if (list.ID == web.SiteUserInfoList.ID)
				{
					isUserList = true;
				}
				tableName = generateObjectNameDelegate(list);
				string text = AccessObject.MakeValidCsdlName(tableName);
				EntityContainerEntitySet entityContainerEntitySet = new EntityContainerEntitySet();
				entityContainerEntitySet.Name = text;
				entityContainerEntitySet.EntityType = TableDefinition.AccessStorePrefix.LocalName + "." + text;
				EntityContainerEntitySet entityContainerEntitySet2 = entityContainerEntitySet;
				List<XmlAttribute> list2 = new List<XmlAttribute>();
				list2.Add(CreateAxlAttribute(TableDefinition.AxlDisplayNameAttribute.LocalName, tableName));
				entityContainerEntitySet2.AnyAttr = list2.ToArray();
				EntityContainer entityContainer = new EntityContainer();
				entityContainer.Name = "AccessStoreContainer";
				entityContainer.Items = new object[1] { entityContainerEntitySet2 };
				EntityContainer entityContainer2 = entityContainer;
				List<TEntityProperty> properties = new List<TEntityProperty>();
				TEntityKeyElement keyOfIdField = new TEntityKeyElement();
				HashSet<string> selectedFields = new HashSet<string>(SqlIdentifierComparer.Comparer);
				Action<SPField> addFieldToProperties = delegate(SPField field)
				{
					if (selectedFields.Add(field.Title))
					{
						AddFieldToPropertiesList(field, properties, keyOfIdField);
					}
				};
				Action<Guid> action = delegate(Guid fieldGuid)
				{
					SPField obj = list.Fields[fieldGuid];
					addFieldToProperties(obj);
				};
				foreach (Guid defaultStartingDisplayFieldId in GetDefaultStartingDisplayFieldIds(isUserList))
				{
					action(defaultStartingDisplayFieldId);
				}
				foreach (string item in (SPBaseCollection)list.DefaultView.ViewFields)
				{
					SPField fieldByInternalName = list.Fields.GetFieldByInternalName(item);
					if ((int)fieldByInternalName.Type == 12)
					{
						XElement xElement = XElement.Parse(fieldByInternalName.SchemaXml);
						XName xName = "Field";
						if (xElement.Name == xName)
						{
							string text3 = (string)xElement.Attribute("DisplayNameSrcField");
							if (text3 != null)
							{
								fieldByInternalName = list.Fields.GetFieldByInternalName(text3);
							}
						}
					}
					if (IsSupportedField(fieldByInternalName))
					{
						addFieldToProperties(fieldByInternalName);
					}
				}
				foreach (Guid defaultEndingDisplayFieldId in GetDefaultEndingDisplayFieldIds())
				{
					action(defaultEndingDisplayFieldId);
				}
				TEntityType tEntityType = new TEntityType();
				tEntityType.AnyAttr = new XmlAttribute[4]
				{
					CreateDefaultNamespaceAttribute(TableDefinition.NameAttribute.LocalName, text),
					CreateAxlAttribute(TableDefinition.AxlDisplayNameAttribute.LocalName, tableName),
					CreateAxlAttribute(TableDefinition.AxlSiteURLAttribute.LocalName, siteUrl),
					CreateAxlAttribute(TableDefinition.AxlInternalNameAttribute.LocalName, list.Title)
				};
				tEntityType.Key = keyOfIdField;
				tEntityType.Items = properties.ToArray();
				TEntityType tEntityType2 = tEntityType;
				TSchema tSchema = new TSchema();
				tSchema.Namespace = TableDefinition.AccessStorePrefix.LocalName;
				tSchema.EntityType = new TEntityType[1] { tEntityType2 };
				tSchema.EntityContainer = new EntityContainer[1] { entityContainer2 };
				TSchema o = tSchema;
				XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("axl", "http://schemas.microsoft.com/office/accessservices/2010/12/application");
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(TSchema));
				xmlSerializer.Serialize(stringWriter, o, xmlSerializerNamespaces);
				return stringWriter.ToString();
			}
			}
		}
		finally
		{
			if (web != null)
			{
				((IDisposable)web).Dispose();
			}
		}
	}

	private static void AddFieldToPropertiesList(SPField field, List<TEntityProperty> properties, TEntityKeyElement keyOfIdField)
	{
		TEntityProperty tEntityProperty = CreatePropertyFromSPField(field);
		properties.Add(tEntityProperty);
		if (field.Id == SPBuiltInFieldId.ID)
		{
			keyOfIdField.PropertyRef = new TPropertyRef[1];
			keyOfIdField.PropertyRef[0] = new TPropertyRef();
			keyOfIdField.PropertyRef[0].Name = tEntityProperty.Name;
		}
	}

	private static IEnumerable<Guid> GetDefaultStartingDisplayFieldIds(bool isUserList)
	{
		if (isUserList)
		{
			yield return SPBuiltInFieldId.Title;
		}
	}

	public static IEnumerable<Guid> GetDefaultEndingDisplayFieldIds()
	{
		yield return SPBuiltInFieldId.ID;
		yield return SPBuiltInFieldId.Created;
		yield return SPBuiltInFieldId.Author;
		yield return SPBuiltInFieldId.Modified;
		yield return SPBuiltInFieldId.Editor;
	}

	private static string UnderlyingDateTimeFromSPFormat(SPDateTimeFieldFormatType formatType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)formatType != 1)
		{
			return "Date";
		}
		return "Date/Time";
	}

	private static void ApplyDateTimeProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPFieldDateTime val = (SPFieldDateTime)field;
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlUnderlyingTypeAttribute.LocalName, UnderlyingDateTimeFromSPFormat(val.DisplayFormat)));
		entityProperty.Scale = "3";
	}

	private static string CurrencyLocaleNameFromLocale(int localeID)
	{
		RegionInfo regionInfo = new RegionInfo(localeID);
		return regionInfo.Name;
	}

	private static string CurrencySymbolFromLocale(int localeID)
	{
		RegionInfo regionInfo = new RegionInfo(localeID);
		return regionInfo.CurrencySymbol;
	}

	private static void ApplyCurrencyProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldCurrency val = (SPFieldCurrency)field;
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlCurrencyLocaleAttribute.LocalName, CurrencyLocaleNameFromLocale(val.CurrencyLocaleId)));
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlCurrencySymbolAttribute.LocalName, CurrencySymbolFromLocale(val.CurrencyLocaleId)));
	}

	private static string PrecisionFromSPNumberFormatTypes(SPNumberFormatTypes n)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected I4, but got Unknown
		if ((int)n != -1)
		{
			return ((int)n).ToString(CultureInfo.InvariantCulture);
		}
		return "3";
	}

	private static void ApplyNumberProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPFieldNumber val = (SPFieldNumber)field;
		entityProperty.Precision = PrecisionFromSPNumberFormatTypes(val.DisplayFormat);
	}

	private static void ApplyUserProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		entityProperty.Unicode = true;
		entityProperty.MaxLength = "Max";
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlTextTypeAttribute.LocalName, "SingleLine"));
	}

	private static void ApplyTextProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldText val = (SPFieldText)field;
		entityProperty.Unicode = true;
		entityProperty.MaxLength = val.MaxLength.ToString(CultureInfo.InvariantCulture);
		if (val.MaxLength > 4000)
		{
			propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlTextTypeAttribute.LocalName, "MultipleLines"));
		}
		else
		{
			propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlTextTypeAttribute.LocalName, "SingleLine"));
		}
	}

	private static void ApplyUrlProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		entityProperty.Unicode = true;
		entityProperty.MaxLength = "Max";
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlTextTypeAttribute.LocalName, "Hyperlink"));
	}

	private static void ApplyDefaultTextProperties(TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		entityProperty.Unicode = true;
		entityProperty.MaxLength = "Max";
		propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlTextTypeAttribute.LocalName, "MultipleLines"));
	}

	private static void ApplyCalculatedProperties(SPField field, TEntityProperty entityProperty, List<XmlAttribute> propertyAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SPFieldCalculated val = (SPFieldCalculated)field;
		SPFieldType realSPFieldType = GetRealSPFieldType(field);
		if (IsStringSPFieldType(realSPFieldType))
		{
			ApplyDefaultTextProperties(entityProperty, propertyAttributes);
			return;
		}
		SPFieldType val2 = realSPFieldType;
		if ((int)val2 != 4)
		{
			switch (val2 - 9)
			{
			case 0:
				entityProperty.Precision = PrecisionFromSPNumberFormatTypes(val.DisplayFormat);
				break;
			case 1:
				propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlCurrencyLocaleAttribute.LocalName, CurrencyLocaleNameFromLocale(val.CurrencyLocaleId)));
				propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlCurrencySymbolAttribute.LocalName, CurrencySymbolFromLocale(val.CurrencyLocaleId)));
				break;
			}
		}
		else
		{
			propertyAttributes.Add(CreateAxlAttribute(TableDefinition.AxlUnderlyingTypeAttribute.LocalName, UnderlyingDateTimeFromSPFormat(val.DateFormat)));
			entityProperty.Scale = "3";
		}
	}

	public static string GetFieldNameFromSPField(SPField field)
	{
		if (IsValidAxlNameExtended(field.Title))
		{
			return field.Title;
		}
		return field.InternalName;
	}

	private static bool IsValidAxlNameExtended(string name)
	{
		char[] anyOf = new char[3] { ';', '\'', '`' };
		return DesignUtilities.IsValidAxlName(name) && name.IndexOfAny(anyOf) == -1 && !name.Equals("_AppHomeForm", StringComparison.Ordinal);
	}

	private static TEntityProperty CreatePropertyFromSPField(SPField field)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		string fieldNameFromSPField = GetFieldNameFromSPField(field);
		string name = AccessObject.MakeValidCsdlName(fieldNameFromSPField);
		TEntityProperty tEntityProperty = new TEntityProperty();
		tEntityProperty.Name = name;
		tEntityProperty.Type = GetTypeFromSPField(field);
		tEntityProperty.Nullable = !field.Required;
		TEntityProperty tEntityProperty2 = tEntityProperty;
		List<XmlAttribute> list = new List<XmlAttribute>();
		SPFieldType type = field.Type;
		if (s_FieldTypePropertyDelegates.Value.TryGetValue(type, out var value))
		{
			value(field, tEntityProperty2, list);
		}
		else if (IsStringSPFieldType(type))
		{
			ApplyDefaultTextProperties(tEntityProperty2, list);
		}
		list.Add(CreateAxlAttribute(TableDefinition.AxlInternalNameAttribute.LocalName, field.InternalName));
		list.Add(CreateAxlAttribute(TableDefinition.AxlDisplayNameAttribute.LocalName, fieldNameFromSPField));
		tEntityProperty2.AnyAttr = list.ToArray();
		return tEntityProperty2;
	}

	private static XmlAttribute CreateAxlAttribute(string name, string value)
	{
		XmlAttribute xmlAttribute = HelperDocument.CreateAttribute("axl", name, "http://schemas.microsoft.com/office/accessservices/2010/12/application");
		xmlAttribute.Value = value;
		return xmlAttribute;
	}

	private static XmlAttribute CreateDefaultNamespaceAttribute(string name, string value)
	{
		XmlAttribute xmlAttribute = HelperDocument.CreateAttribute(name);
		xmlAttribute.Value = value;
		return xmlAttribute;
	}

	private static bool IsStringSPFieldType(SPFieldType fieldType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if ((int)fieldType != 4 && (int)fieldType != 9 && (int)fieldType != 10 && (int)fieldType != 8 && (int)fieldType != 29 && (int)fieldType != 21 && (int)fieldType != 22 && (int)fieldType != 1)
		{
			return (int)fieldType != 5;
		}
		return false;
	}

	public static SPFieldType GetRealSPFieldType(SPField field)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType val = field.Type;
		if ((int)val == 17)
		{
			SPFieldCalculated val2 = (SPFieldCalculated)field;
			val = val2.OutputType;
		}
		return val;
	}

	private static string GetTypeFromSPField(SPField field)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		string result = null;
		SPFieldType realSPFieldType = GetRealSPFieldType(field);
		if (IsStringSPFieldType(realSPFieldType))
		{
			return "String";
		}
		SPFieldType val = realSPFieldType;
		switch (val - 1)
		{
		default:
			switch (val - 21)
			{
			case 0:
			case 1:
				goto IL_0071;
			}
			if ((int)val != 29)
			{
				break;
			}
			goto IL_0071;
		case 3:
			result = "DateTime";
			break;
		case 8:
		case 9:
			result = "Double";
			break;
		case 7:
			goto IL_0071;
		case 0:
		case 4:
			result = "Int32";
			break;
		case 1:
		case 2:
		case 5:
		case 6:
			break;
			IL_0071:
			result = "Boolean";
			break;
		}
		return result;
	}

	private static bool IsSupportedType(SPFieldType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected I4, but got Unknown
		switch (type - 1)
		{
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 13:
		case 16:
		case 17:
		case 19:
			return true;
		default:
			return false;
		}
	}

	private static bool IsMultiValueLookup(SPField field)
	{
		SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
		if (val != null)
		{
			return val.AllowMultipleValues;
		}
		return false;
	}

	internal static bool IsSupportedField(SPField field)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!field.Hidden && IsSupportedType(field.Type))
		{
			return !IsMultiValueLookup(field);
		}
		return false;
	}

	private static TryOpenListResult TryOpenListWrapper(Func<SPList> func, out SPList list)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		list = null;
		TryOpenListResult tryOpenListResult;
		try
		{
			ULS.ShipAssertTag(2127446u, ULSCat.msoulscat_ACCSRV_ExternalData, SPAppRequestContext.Current != null, "Expected SPAppRequestContext for app permission validation.");
			SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
			try
			{
				list = func();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			tryOpenListResult = ((list == null) ? TryOpenListResult.NotFound : ((!((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)1)) ? TryOpenListResult.AppAuthorizationFailure : TryOpenListResult.Success));
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(2127447u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Verbose, "Converting expected UnauthorizedAccessException to AppAuthenticationFailure code. Exception: {{{0}}}", ex);
			tryOpenListResult = TryOpenListResult.AppAuthorizationFailure;
		}
		ULS.SendTraceTag(2127448u, ULSCat.msoulscat_ACCSRV_ExternalData, ULSTraceLevel.Medium, "Validated access to list. Result: {0}", tryOpenListResult.ToString("G"));
		return tryOpenListResult;
	}
}
