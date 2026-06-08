using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal abstract class CommonUtility
{
	internal static class RecordsRepositoryCustomProperty
	{
		internal const string FileSubmissionCustomPropertyType = "OfficialFileCustomType";

		internal const string FileSubmissionActionPropertyName = "OfficialFileAction";

		internal const string FileSubmissionAuditHistoryPropertyName = "AuditHistory";

		internal const string FileSubmissionAuditHistoryPropertyType = "Xml";
	}

	internal abstract class RoutingHelpers
	{
		internal static bool IsRoutingEnabledInWeb(SPWeb web)
		{
			SPFeature val = null;
			if (web.Features != null)
			{
				val = web.Features[DlcFeatureIds.DocumentRouting];
			}
			return val != null;
		}
	}

	internal const string SharePointSystemLogin = "SHAREPOINT\\system";

	internal const string FinalUrlParam = "Fnl";

	internal const string LinkUrlParam = "Lnk";

	internal const string MultiUserValueFormat = "-1{0}{1}";

	public const string CheckedOutFilesQuery = "<Where><IsNotNull><FieldRef Name='CheckoutUser'/></IsNotNull></Where>";

	internal static string LookUpFieldDelimiter = SPFieldMultiColumnValue.Delimiter;

	internal static readonly string[] LookUpFieldDelimiters = new string[1] { LookUpFieldDelimiter };

	internal static string StubPropertyKey => "vti_LinkFile";

	internal static void AddEventHandler(SPList list, string name, Type classType, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(list.EventReceivers, name, classType, type, sequenceNumber, (SPEventReceiverSynchronization)0);
	}

	internal static void AddEventHandler(SPList list, string name, Type classType, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(list.EventReceivers, name, classType, type, sequenceNumber, synchronization);
	}

	internal static void AddEventHandler(SPList list, string name, string assemblyName, string className, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(list.EventReceivers, name, assemblyName, className, type, sequenceNumber);
	}

	internal static void AddEventHandler(SPContentType ct, string name, Type classType, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(ct, name, classType, type, sequenceNumber, (SPEventReceiverSynchronization)0);
	}

	internal static void AddEventHandler(SPContentType ct, string name, Type classType, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (ct.ParentList != null)
		{
			AddEventHandler(ct.ParentList, name, classType, type, sequenceNumber, synchronization);
		}
		else
		{
			AddEventHandler(ct.EventReceivers, name, classType, type, sequenceNumber, synchronization);
		}
	}

	internal static void AddEventHandler(SPContentType ct, string name, string assemblyName, string className, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (ct.ParentList != null)
		{
			AddEventHandler(ct.ParentList, name, assemblyName, className, type, sequenceNumber);
		}
		else
		{
			AddEventHandler(ct.EventReceivers, name, assemblyName, className, type, sequenceNumber);
		}
	}

	internal static void AddEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, Type classType, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(sperdcol, name, classType, type, sequenceNumber, (SPEventReceiverSynchronization)0);
	}

	internal static void AddEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, Type classType, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (classType == null)
		{
			throw new ArgumentNullException("classType");
		}
		AddEventHandler(sperdcol, name, classType.Assembly.FullName, classType.FullName, type, sequenceNumber, synchronization);
	}

	internal static void AddEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, string assemblyName, string className, SPEventReceiverType type, int sequenceNumber)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		AddEventHandler(sperdcol, name, assemblyName, className, type, sequenceNumber, (SPEventReceiverSynchronization)0);
	}

	internal static void AddEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, string assemblyName, string className, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.AddEventHandler(sperdcol, name, assemblyName, className, type, sequenceNumber, synchronization);
	}

	internal static void RemoveEventHandler(SPList list, string name, SPEventReceiverType type)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		RemoveEventHandler(list.EventReceivers, name, type);
	}

	internal static void RemoveEventHandler(SPContentType ct, string name, SPEventReceiverType type)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		ULS.SendTraceTag(1953855599u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Removing event receiver from content type={0} with name={1}.", ct.Name, name);
		if (ct.ParentList != null)
		{
			RemoveEventHandler(ct.ParentList, name, type);
		}
		else
		{
			RemoveEventHandler(ct.EventReceivers, name, type);
		}
	}

	internal static void RemoveEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name)
	{
		if (sperdcol == null)
		{
			throw new ArgumentNullException("sperdcol");
		}
		for (int num = ((SPBaseCollection)sperdcol).Count - 1; num >= 0; num--)
		{
			SPEventReceiverDefinition val = sperdcol[num];
			if (val.Name == name)
			{
				val.Delete();
			}
		}
	}

	internal static void RemoveEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, SPEventReceiverType type)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (sperdcol == null)
		{
			throw new ArgumentNullException("sperdcol");
		}
		for (int num = ((SPBaseCollection)sperdcol).Count - 1; num >= 0; num--)
		{
			SPEventReceiverDefinition val = sperdcol[num];
			if (val.Name == name && val.Type == type)
			{
				val.Delete();
			}
		}
	}

	internal static SPEventReceiverDefinition GetEventHandler(SPEventReceiverDefinitionCollection sperdcol, string name, SPEventReceiverType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return CommonUtilities.GetEventHandler(sperdcol, name, type);
	}

	internal static SPField EnsureSetupListField(SPList list, string strField, string strFieldXml, bool fAddToDefaultView, SPAddFieldOptions fldopt)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPField val = null;
		try
		{
			val = list.Fields[strField];
		}
		catch (ArgumentException)
		{
		}
		if (val == null)
		{
			list.Fields.AddFieldAsXml(strFieldXml, fAddToDefaultView, fldopt);
			val = list.Fields.GetFieldByInternalName(strField);
		}
		return val;
	}

	internal static SPField EnsureSetupListField(SPList list, string strField, string strDescription, SPFieldType type, bool fRequired, bool fReadOnly, bool fSealed, string strDefaultValue)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1953855600u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Adding Field as xml.  List={0}, Field={1}", list.ID.ToString(), strField);
		SPField val = null;
		try
		{
			val = list.Fields[strField];
		}
		catch (ArgumentException)
		{
		}
		if (val == null)
		{
			list.Fields.Add(strField, type, false);
		}
		val = list.Fields[strField];
		val.Required = fRequired;
		val.ReadOnlyField = fReadOnly;
		if (!string.IsNullOrEmpty(strDescription))
		{
			val.Description = strDescription;
		}
		if (!string.IsNullOrEmpty(strDefaultValue))
		{
			val.DefaultValue = strDefaultValue;
		}
		if (fSealed)
		{
			EnsureSetupListFieldAttribute(val, "Sealed", "TRUE");
		}
		val.Update();
		return val;
	}

	internal static SPField AddFieldAsXml(SPContentType ct, string id, string displayName, string xmlDefinition, bool bDefaultView, SPAddFieldOptions ops)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		ULS.SendTraceTag(1953855601u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Adding Field as xml.  Content type={0}, Field ID={1}, Field Name={2}", ct.Name, id, displayName);
		Guid guid = new Guid(id);
		SPFieldCollection val = ((ct.ParentList == null) ? ct.ParentWeb.Fields : ct.ParentList.Fields);
		SPField val2 = null;
		try
		{
			val2 = val[guid];
		}
		catch (ArgumentException)
		{
			string text = val.AddFieldAsXml(xmlDefinition, bDefaultView, ops);
			val2 = val.GetFieldByInternalName(text);
			if (!displayName.StartsWith("$Resources:", StringComparison.OrdinalIgnoreCase))
			{
				val2.Title = displayName;
			}
			else
			{
				val2.Title = SPUtility.GetLocalizedString(displayName, (string)null, (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			}
			val2.Update();
		}
		try
		{
			ct.FieldLinks.Add(new SPFieldLink(val2));
		}
		catch (SPException)
		{
		}
		catch (ArgumentNullException)
		{
		}
		return val2;
	}

	internal static void EnsureSetupListFieldAttribute(SPField spfld, string strAttribute, string strValue)
	{
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(spfld.SchemaXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlAttribute xmlAttribute = (XmlAttribute)xmlDocument.DocumentElement.Attributes.GetNamedItem(strAttribute);
		if (xmlAttribute == null)
		{
			xmlAttribute = xmlDocument.CreateAttribute(strAttribute);
			xmlDocument.DocumentElement.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = strValue;
		spfld.SchemaXml = xmlDocument.InnerXml;
	}

	internal static SPField EnsureSetupListField(SPContentType ct, string strDisplayName, string strInternalName, Guid guidFieldId, string strDescription, SPFieldType type, bool fRequired, bool fReadOnly, bool fSealed)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return EnsureSetupListField(ct, strDisplayName, strInternalName, guidFieldId, strDescription, type, fRequired, fReadOnly, fSealed, fHidden: false, fClientHidden: false, null);
	}

	internal static SPField EnsureSetupListField(SPContentType ct, string strDisplayName, string strInternalName, Guid guidFieldId, string strDescription, SPFieldType type, bool fRequired, bool fReadOnly, bool fSealed, bool fHidden, bool fClientHidden, string strAdditionalAttributes)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(1953855602u, ULSCat.msoulscat_DLC_OfficialFile, ULSTraceLevel.Verbose, "Creating field named={0}.", strDisplayName);
		return AddFieldAsXml(ct, guidFieldId.ToString(), strDisplayName, string.Format(CultureInfo.InvariantCulture, "<Field ID=\"{0}\" Type=\"{1}\" DisplayName=\"{2}\" Name=\"{3}\" Required=\"{4}\" ReadOnly=\"{5}\" Sealed=\"{6}\" Description=\"{7}\" {8} {9} {10}/>", guidFieldId.ToString(), StringFromSPFieldType(type), SPEncode.HtmlEncode(strDisplayName), SPEncode.HtmlEncode(strInternalName), fRequired ? "TRUE" : "FALSE", fReadOnly ? "TRUE" : "FALSE", fSealed ? "TRUE" : "FALSE", SPEncode.HtmlEncode(strDescription), fHidden ? "Hidden=\"TRUE\"" : "", fClientHidden ? "ShowInNewForm=\"FALSE\" ShowInEditForm=\"FALSE\" ShowInFileDlg=\"FALSE\" " : "", (!string.IsNullOrEmpty(strAdditionalAttributes)) ? strAdditionalAttributes : ""), bDefaultView: false, (SPAddFieldOptions)8);
	}

	internal static string StringFromSPFieldType(SPFieldType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return ((object)type).ToString();
	}

	internal static Guid GuidFromString(string guidString)
	{
		if (string.IsNullOrEmpty(guidString))
		{
			return Guid.Empty;
		}
		Guid empty = Guid.Empty;
		try
		{
			return new Guid(guidString);
		}
		catch (FormatException)
		{
			return Guid.Empty;
		}
	}

	internal static string ConvertUserLoginFromWinClassicToClaims(string loginName, bool isLocalWebAppClaims)
	{
		string text = loginName;
		if (text != "SHAREPOINT\\system")
		{
			bool flag = SPClaimProviderManager.IsEncodedClaim(loginName);
			if (isLocalWebAppClaims && !flag)
			{
				try
				{
					text = SPClaimProviderManager.Local.ConvertIdentifierToClaim(loginName, (SPIdentifierTypes)1).ToEncodedString();
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(1735157297u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because Send To from a source with authentication type not configured on destination. Value {1}", ex.Message, loginName);
				}
			}
		}
		return text;
	}

	internal static string ResetLookupFieldValue(string fieldValue, bool isTaxonomyField, bool? isDestWebAppClaims)
	{
		string empty = string.Empty;
		if (string.IsNullOrEmpty(fieldValue))
		{
			return empty;
		}
		int num = fieldValue.IndexOf(LookUpFieldDelimiter, StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			string text = fieldValue.Substring(num, fieldValue.Length - num);
			if (!isTaxonomyField && isDestWebAppClaims.HasValue && isDestWebAppClaims.Value)
			{
				text = text.Substring(LookUpFieldDelimiter.Length);
				text = ConvertUserLoginFromWinClassicToClaims(text, isDestWebAppClaims.Value);
				text = LookUpFieldDelimiter + text;
			}
			return "-1" + text;
		}
		string text2 = fieldValue;
		if (!isTaxonomyField && isDestWebAppClaims.HasValue && isDestWebAppClaims.Value)
		{
			text2 = ConvertUserLoginFromWinClassicToClaims(text2, isDestWebAppClaims.Value);
		}
		return "-1" + LookUpFieldDelimiter + text2;
	}

	internal static string ResetMultiLookupValue(string fieldValue, bool isTaxonomyField, bool? isDestWebAppClaims)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return string.Empty;
		}
		string[] array = null;
		StringBuilder stringBuilder = new StringBuilder();
		if (isTaxonomyField)
		{
			char[] separator = new char[1] { TaxonomyField.TaxonomyMultipleTermDelimiter };
			array = fieldValue.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			bool flag = true;
			string[] array2 = array;
			foreach (string fieldValue2 in array2)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(LookUpFieldDelimiter);
				}
				stringBuilder.Append(ResetLookupFieldValue(fieldValue2, isTaxonomyField: true, isDestWebAppClaims));
			}
		}
		else
		{
			int num = fieldValue.IndexOf(LookUpFieldDelimiter, StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				return string.Empty;
			}
			array = fieldValue.Split(LookUpFieldDelimiters, StringSplitOptions.None);
			if (array.Length % 2 != 0)
			{
				return string.Empty;
			}
			for (int j = 1; j < array.Length; j += 2)
			{
				if (j > 1)
				{
					stringBuilder.Append(LookUpFieldDelimiter);
				}
				string text = array[j];
				if (isDestWebAppClaims.HasValue && isDestWebAppClaims.Value)
				{
					text = ConvertUserLoginFromWinClassicToClaims(text, isDestWebAppClaims.Value);
				}
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "-1{0}{1}", new object[2] { LookUpFieldDelimiter, text });
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool SetFieldValueOnItem(SPListItem item, SPField field, string value)
	{
		return SetFieldValueOnItem(item, field, value, null);
	}

	internal static bool SetFieldValueOnItem(SPListItem item, SPField field, string value, bool? isDestWebAppClaims)
	{
		Guid id = field.Id;
		switch (field.TypeAsString)
		{
		case "Computed":
			return false;
		case "DateTime":
			if (string.Compare(value, "[Today]", StringComparison.OrdinalIgnoreCase) == 0)
			{
				SPWeb web = item.Web;
				SPTimeZone timeZone = SPContext.GetContext(web).RegionalSettings.TimeZone;
				DateTime dateTime = timeZone.UTCToLocalTime(DateTime.UtcNow);
				item[id] = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime.Hour, 0, 0, new GregorianCalendar());
				break;
			}
			try
			{
				DateTime dateTime2 = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat(value);
				SPWeb web2 = item.Web;
				SPTimeZone timeZone2 = SPContext.GetContext(web2).RegionalSettings.TimeZone;
				item[id] = timeZone2.UTCToLocalTime(dateTime2);
			}
			catch (FormatException)
			{
				item[id] = null;
			}
			break;
		case "TaxonomyFieldType":
		{
			TaxonomyField taxonomyField = field as TaxonomyField;
			TaxonomyFieldValue taxValue = new TaxonomyFieldValue(value, taxonomyField);
			taxonomyField.SetFieldValue(item, taxValue);
			break;
		}
		case "TaxonomyFieldTypeMulti":
		{
			TaxonomyField taxonomyField2 = field as TaxonomyField;
			TaxonomyFieldValueCollection taxValueCollection = new TaxonomyFieldValueCollection(value, (SPField)(object)taxonomyField2);
			taxonomyField2.SetFieldValue(item, taxValueCollection);
			break;
		}
		case "Choice":
		case "Text":
		case "MultiChoice":
		case "Currency":
		case "Number":
		case "Boolean":
		case "Note":
			item[id] = field.GetFieldValue(value);
			break;
		case "Lookup":
		case "LookupMulti":
			return false;
		case "User":
		case "UserMulti":
		{
			SPFieldLookup val = (SPFieldLookup)(object)((field is SPFieldLookup) ? field : null);
			value = ((!val.AllowMultipleValues) ? ResetLookupFieldValue(value, isTaxonomyField: false, isDestWebAppClaims) : ResetMultiLookupValue(value, isTaxonomyField: false, isDestWebAppClaims));
			item[id] = field.GetFieldValue(value);
			break;
		}
		default:
			item[id] = field.GetFieldValue(value);
			break;
		}
		return true;
	}

	internal static void EnsureSiteUsers(SPListItem item)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Initialize web.SiteUsers - 1 RT", 2147483647u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(1) });
		try
		{
			if (((SPBaseCollection)item.Web.SiteUsers).Count == 0)
			{
				ULS.SendTraceTag(1735157298u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.VerboseEx, "SiteUsers is zero for web {0}", item.Web.ServerRelativeUrl);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static string GetFieldValueAsString(SPListItem item, SPField fld, bool dropSharePointGroups)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Invalid comparison between Unknown and I4
		if (item == null || fld == null)
		{
			return string.Empty;
		}
		SPFieldType type = fld.Type;
		object obj = null;
		try
		{
			obj = item[fld.Id];
		}
		catch (ArgumentException ex)
		{
			if ((int)fld.Type != 7)
			{
				throw;
			}
			ULS.SendTraceTag(1681352054u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because look up for field {1} was deleted. Field Schema: {2}", ex.Message, fld.Title, fld.SchemaXml);
		}
		if (obj == null)
		{
			return string.Empty;
		}
		SPFieldType val = type;
		if ((int)val != 4)
		{
			if ((int)val == 20)
			{
				return GetUserFieldValueByLoginName(fld, item, dropSharePointGroups);
			}
			return obj.ToString();
		}
		DateTime dateTime = (DateTime)obj;
		if (dateTime.Kind == DateTimeKind.Utc)
		{
			return dateTime.ToString("r", DateTimeFormatInfo.InvariantInfo);
		}
		return dateTime.ToUniversalTime().ToString("r", DateTimeFormatInfo.InvariantInfo);
	}

	internal static string GetUserFieldValueByLoginName(SPField fld, SPListItem item, bool dropSharePointGroups)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		if (fld == null || item == null || (int)fld.Type != 20)
		{
			return string.Empty;
		}
		object obj = item[fld.Id];
		StringBuilder stringBuilder = new StringBuilder(1024);
		SPFieldUser val = (SPFieldUser)fld;
		if (((SPFieldLookup)val).AllowMultipleValues)
		{
			SPFieldUserValueCollection val2 = (SPFieldUserValueCollection)obj;
			foreach (SPFieldUserValue item2 in (List<SPFieldUserValue>)(object)val2)
			{
				if (item2.User == null)
				{
					if (!dropSharePointGroups)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(LookUpFieldDelimiter);
						}
						stringBuilder.Append(((object)item2).ToString());
					}
				}
				else
				{
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(LookUpFieldDelimiter);
					}
					stringBuilder.Append(((SPFieldLookupValue)item2).LookupId.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(LookUpFieldDelimiter);
					stringBuilder.Append(((SPPrincipal)item2.User).LoginName);
				}
			}
		}
		else
		{
			string text = obj.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			SPFieldUserValue val3 = new SPFieldUserValue(item.Web, text);
			if (val3.User == null)
			{
				if (!dropSharePointGroups)
				{
					stringBuilder.Append(((object)val3).ToString());
				}
			}
			else
			{
				stringBuilder.Append(((SPFieldLookupValue)val3).LookupId.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(LookUpFieldDelimiter);
				stringBuilder.Append(((SPPrincipal)val3.User).LoginName);
			}
		}
		return stringBuilder.ToString();
	}

	private static SearchServiceApplicationProxy GetSearchApplicationProxy(SPServiceContext serviceContext)
	{
		if (serviceContext != (SPServiceContext)null)
		{
			SPServiceApplicationProxy defaultProxy = serviceContext.GetDefaultProxy(typeof(SearchServiceApplicationProxy));
			return (SearchServiceApplicationProxy)(object)((defaultProxy is SearchServiceApplicationProxy) ? defaultProxy : null);
		}
		return null;
	}

	internal static SearchServiceApplicationProxy GetSearchApplicationProxy(SPSite site)
	{
		return GetSearchApplicationProxy(site, shouldThrow: false);
	}

	internal static SearchServiceApplicationProxy GetSearchApplicationProxy(SPSite site, bool shouldThrow)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		try
		{
			SPServiceContext context = SPServiceContext.GetContext(site);
			return GetSearchApplicationProxy(context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963797298u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.High, "Exception while getting search service application proxy for site {2}: {0} {1}", ex.Message, ex.StackTrace, site.Url);
			if (shouldThrow)
			{
				throw;
			}
		}
		return null;
	}

	internal static bool CheckIfListContains(string strQuery, SPList list, SPFolder folder, bool fRecursive, bool overrideThrottling)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPQuery val = new SPQuery();
		val.Folder = folder;
		val.RowLimit = 1u;
		val.Query = strQuery;
		if (fRecursive)
		{
			val.ViewAttributes = "Scope=\"RecursiveAll\"";
		}
		val.ViewFields = "<FieldRef Name=\"ID\"/>";
		val.ViewFieldsOnly = true;
		if (overrideThrottling)
		{
			val.QueryThrottleMode = (SPQueryThrottleOption)1;
		}
		SPListItemCollection items = list.GetItems(val);
		return ((SPBaseCollection)items).Count > 0;
	}

	public static bool CheckIfListContains(string strQuery, SPList list, SPFolder folder, bool fRecursive)
	{
		return CheckIfListContains(strQuery, list, folder, fRecursive, overrideThrottling: false);
	}

	public static bool CheckIfListContainsEx(string strQuery, SPList list, SPFolder folder, bool fRecursive, bool fDefaultOnThrottle)
	{
		return CheckIfListContainsEx(strQuery, list, folder, fRecursive, fDefaultOnThrottle, overrideThrottling: false);
	}

	public static bool CheckIfListContainsEx(string strQuery, SPList list, SPFolder folder, bool fRecursive, bool fDefaultOnThrottle, bool overrideThrottling)
	{
		try
		{
			return CheckIfListContains(strQuery, list, folder, fRecursive, overrideThrottling);
		}
		catch (SPQueryThrottledException)
		{
			ULS.SendTraceTag(1701538872u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "Defaulting to {2} because we can't determine for certain if list {0} contains items that match a throttled query: {1}", list.Title, strQuery, fDefaultOnThrottle.ToString());
			return fDefaultOnThrottle;
		}
	}

	public static bool IsTaxonomyField(SPField field)
	{
		if (field == null)
		{
			return false;
		}
		string typeAsString = field.TypeAsString;
		if (string.IsNullOrEmpty(typeAsString))
		{
			return false;
		}
		if (!(typeAsString == "TaxonomyFieldType"))
		{
			return typeAsString == "TaxonomyFieldTypeMulti";
		}
		return true;
	}

	internal static void RemoveQuickLaunchHeadings(SPWeb web, SPQuickLaunchHeading[] headings)
	{
		SPNavigationNode val = null;
		for (int i = 0; i < headings.Length; i++)
		{
			val = web.Navigation.GetNodeById((int)headings[i]);
			if (val != null)
			{
				val.Delete();
			}
		}
	}

	internal static ICollection<SPOfficialFileHost> GetOfficialFileHosts(SPSite site)
	{
		List<SPOfficialFileHost> list = new List<SPOfficialFileHost>();
		ICollection<SPOfficialFileHost> officialFileHosts = site.WebApplication.OfficialFileHosts;
		if (officialFileHosts != null && officialFileHosts.Count > 0)
		{
			foreach (SPOfficialFileHost item in officialFileHosts)
			{
				list.Add(item);
			}
		}
		if (site.SiteSubscription != null)
		{
			officialFileHosts = SubscriptionSendToConnectionsCache.GetCachedSiteSubscriptionConnections(site.SiteSubscription.Id);
			if (officialFileHosts != null && officialFileHosts.Count > 0)
			{
				foreach (SPOfficialFileHost item2 in officialFileHosts)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	internal static ICollection<SPOfficialFileHost> GetOfficialFileHostsWithoutCache(SPSite site)
	{
		List<SPOfficialFileHost> list = new List<SPOfficialFileHost>();
		ICollection<SPOfficialFileHost> officialFileHosts = site.WebApplication.OfficialFileHosts;
		if (officialFileHosts != null && officialFileHosts.Count > 0)
		{
			foreach (SPOfficialFileHost item in officialFileHosts)
			{
				list.Add(item);
			}
		}
		if (site.SiteSubscription != null)
		{
			officialFileHosts = SubscriptionSendToConnectionsCache.GetSiteSubscriptionConnections(site.SiteSubscription.Id);
			if (officialFileHosts != null && officialFileHosts.Count > 0)
			{
				foreach (SPOfficialFileHost item2 in officialFileHosts)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	public static bool TryParseInt(string str, out int value)
	{
		return int.TryParse(str, NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
	}

	internal static void UpdateWebWithACPPermissions(SPWeb web)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			web.Update();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void ApproveFolderIfListRequires(SPList list, SPFolder folder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (folder == null)
		{
			throw new ArgumentNullException("folder");
		}
		if (folder.Item == null)
		{
			throw new ArgumentNullException("folder");
		}
		SPListItem item = folder.Item;
		if (list.EnableModeration)
		{
			item.ModerationInformation.Status = (SPModerationStatusType)0;
			((SPItem)item).Update();
		}
	}

	internal static void ApproveFileIfListRequires(SPList list, SPFile file)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (list.EnableModeration)
		{
			file.Approve(string.Empty);
		}
	}

	internal static void CheckInFile(SPFile file)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if ((int)file.CheckOutType != 2)
		{
			file.CheckIn(string.Empty, (SPCheckinType)1);
		}
	}

	internal static void SetItemNoCrawl(SPListItem item, bool value, bool updateItem)
	{
		if (item != null && ((SPItem)item).Fields.Contains(SPBuiltInFieldId.NoCrawl))
		{
			item[SPBuiltInFieldId.NoCrawl] = value;
			if (updateItem)
			{
				((SPItem)item).Update();
			}
		}
	}

	internal static void LoadXmlString(XmlDocument xmldoc, string strXml)
	{
		if (xmldoc == null)
		{
			throw new ArgumentNullException("xmldoc");
		}
		using StringReader input = new StringReader(strXml);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmldoc.Load(xmlTextReader);
	}

	internal static void LoadXmlStream(XmlDocument xmldoc, Stream input)
	{
		if (xmldoc == null)
		{
			throw new ArgumentNullException("xmldoc");
		}
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmldoc.Load(xmlTextReader);
	}

	internal static string GetVersionedLayoutsImageSource(string fileName)
	{
		return SPUtility.GetImageUrlWithRevision(CommonUtilities.EnsureUrlStartsWithSlash(SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "images"), fileName)));
	}

	internal static string CreateFieldXml(string displayName, string description, string staticName, string internalName, Guid fieldGuid, string type)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("Field");
		xmlElement.SetAttribute("Type", type);
		xmlElement.SetAttribute("DisplayName", displayName);
		xmlElement.SetAttribute("Description", description);
		xmlElement.SetAttribute("StaticName", staticName);
		xmlElement.SetAttribute("Name", internalName);
		xmlElement.SetAttribute("ID", fieldGuid.ToString("D"));
		return xmlElement.OuterXml;
	}
}
