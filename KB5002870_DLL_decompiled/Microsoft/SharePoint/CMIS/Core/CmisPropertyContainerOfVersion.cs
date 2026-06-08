using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

public class CmisPropertyContainerOfVersion
{
	protected Hashtable definitionSet;

	private static CmisPropertyContainerOfVersion emptyContainer = new CmisPropertyContainerOfVersion(null);

	protected SPListItemVersion TargetListItemVersion { get; set; }

	public CmisPropertyContainerOfVersion(SPListItemVersion item)
	{
		definitionSet = new Hashtable(StringComparer.OrdinalIgnoreCase);
		TargetListItemVersion = item;
		definitionSet.Add(enumPropertiesDocument.name.ToString(), "FileLeafRef");
		definitionSet.Add(enumPropertiesDocument.objectId.ToString(), new CmisPropertyOfObjectID(item));
		definitionSet.Add(enumPropertiesDocument.baseTypeId.ToString(), new CmisPropertyOfBaseTypeId(item));
		definitionSet.Add(enumPropertiesDocument.objectTypeId.ToString(), new CmisPropertyOfObjectTypeID(item));
		definitionSet.Add(enumPropertiesDocument.createdBy.ToString(), "Author");
		definitionSet.Add(enumPropertiesDocument.creationDate.ToString(), "Created");
		definitionSet.Add(enumPropertiesDocument.lastModifiedBy.ToString(), "Editor");
		definitionSet.Add(enumPropertiesDocument.lastModificationDate.ToString(), "Modified");
		definitionSet.Add(enumPropertiesDocument.changeToken.ToString(), "Modified");
		definitionSet.Add(enumPropertiesDocument.isImmutable.ToString(), new CmisPropertyOfIsImmutable(item));
		definitionSet.Add(enumPropertiesDocument.isLatestVersion.ToString(), new CmisPropertyOfIsLatestVersion(item));
		definitionSet.Add(enumPropertiesDocument.isMajorVersion.ToString(), new CmisPropertyOfIsMajorVersion(item));
		definitionSet.Add(enumPropertiesDocument.isLatestMajorVersion.ToString(), new CmisPropertyOfIsLatestMajorVersion(item));
		definitionSet.Add(enumPropertiesDocument.versionLabel.ToString(), new CmisPropertyOfVersionLabel(item));
		definitionSet.Add(enumPropertiesDocument.versionSeriesId.ToString(), new CmisPropertyOfVersionSeriesId(item));
		definitionSet.Add(enumPropertiesDocument.versionSeriesCheckedOutBy.ToString(), "CheckedOutTitle");
		definitionSet.Add(enumPropertiesDocument.versionSeriesCheckedOutId.ToString(), new CmisPropertyOfVersionSeriesCheckedoutId(item));
		definitionSet.Add(enumPropertiesDocument.checkinComment.ToString(), new CmisPropertyOfCheckinComment(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamLength.ToString(), "File_x0020_Size");
		definitionSet.Add(enumPropertiesDocument.contentStreamMimeType.ToString(), new CmisPropertyOfContentStreamMimeType(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamFileName.ToString(), "FileLeafRef");
		definitionSet.Add(enumPropertiesFolder.parentId.ToString(), new CmisPropertyOfParentId(item));
		definitionSet.Add(enumPropertiesFolder.allowedChildObjectTypeIds.ToString(), new CmisPropertyOfAllowedChildObjectTypeIds(item));
		definitionSet.Add(enumPropertiesDocument.isVersionSeriesCheckedOut.ToString(), new CmisPropertyOfIsVersionSeriesCheckedOut(item));
		definitionSet.Add(enumPropertiesFolder.path.ToString(), new CmisPropertyOfPath(item));
		definitionSet.Add(enumPropertiesDocument.contentStreamId.ToString(), new CmisPropertyOfContentStreamId(item));
	}

	public static SPFieldType GetSPFieldTypeByLocalName(SPListItem listItem, string localName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SPFieldType result = (SPFieldType)2;
		try
		{
			SPField val = CoreServiceHelper.TryGetSPField(listItem, localName, throwException: false);
			if (val != null)
			{
				result = val.Type;
			}
			return result;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(373791u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ((object)ex2).ToString());
			return result;
		}
	}

	public cmisProperty GetCmisProperty(SPField field)
	{
		return GetCmisProperty((object)field);
	}

	private cmisProperty GetCmisProperty(object parameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected I4, but got Unknown
		SPFieldType val = (SPFieldType)2;
		string text = null;
		if (parameter is SPField)
		{
			SPField val2 = (SPField)parameter;
			val = val2.Type;
			text = val2.StaticName;
		}
		else
		{
			text = parameter.ToString();
			string localNameByQueryName = GetLocalNameByQueryName(text);
			val = GetSPFieldTypeByLocalName(TargetListItemVersion.ListItem, localNameByQueryName);
		}
		cmisProperty val3 = null;
		SPFieldType val4 = val;
		switch (val4 - 1)
		{
		case 10:
			return (cmisProperty)(object)GetCmisPropertyUri(text);
		case 7:
			return (cmisProperty)(object)GetCmisPropertyBool(text);
		case 3:
			return (cmisProperty)(object)GetCmisPropertyDateTime(text);
		case 0:
			return (cmisProperty)(object)GetCmisPropertyInteger(text);
		case 8:
		case 9:
			return (cmisProperty)(object)GetCmisPropertyDecimal(text);
		default:
			return (cmisProperty)(object)GetCmisPropertyString(text);
		}
	}

	public cmisProperty GetCmisProperty(string queryName)
	{
		return GetCmisProperty((object)queryName);
	}

	private static bool IsFieldExisting(SPListItem item, string propertyName, out string propertyNameWithCase)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		propertyNameWithCase = null;
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val = item2;
			if (string.Equals(val.StaticName, propertyName, StringComparison.OrdinalIgnoreCase))
			{
				propertyNameWithCase = val.StaticName;
				return true;
			}
			if (string.Equals(val.Title, propertyName, StringComparison.OrdinalIgnoreCase))
			{
				propertyNameWithCase = val.Title;
				return true;
			}
		}
		return false;
	}

	internal static bool IsExisting(SPListItem item, string propertyName)
	{
		string propertyNameWithCase = null;
		if (IsFieldExisting(item, propertyName, out propertyNameWithCase))
		{
			return true;
		}
		CmisPropertyContainer cmisPropertyContainer = new CmisPropertyContainer(item);
		if (cmisPropertyContainer.definitionSet.ContainsKey(propertyName))
		{
			return true;
		}
		return false;
	}

	public static string GetDisplayNameByLocalName(SPContentType contentType, string localName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		if (contentType == null)
		{
			return localName;
		}
		foreach (SPField item in (SPBaseCollection)contentType.Fields)
		{
			SPField val = item;
			if (string.Equals(val.StaticName, localName, StringComparison.OrdinalIgnoreCase))
			{
				return val.Title;
			}
			if (string.Equals(val.InternalName, localName, StringComparison.OrdinalIgnoreCase))
			{
				return val.Title;
			}
		}
		return localName;
	}

	public static string GetLocalNameByQueryName(SPListItem item, string queryName)
	{
		if (item == null)
		{
			return GetLocalNameByQueryName((SPFieldCollection)null, queryName);
		}
		return GetLocalNameByQueryName(((SPItem)item).Fields, queryName);
	}

	public static string GetLocalNameByQueryName(SPList list, string queryName)
	{
		if (list == null)
		{
			return GetLocalNameByQueryName((SPFieldCollection)null, queryName);
		}
		return GetLocalNameByQueryName(list.Fields, queryName);
	}

	public static string GetLocalNameByQueryName(SPFieldCollection fields, string queryName)
	{
		object obj = emptyContainer.definitionSet[queryName];
		if (obj != null)
		{
			if (obj is ICmisPropertyReadable)
			{
				return ((ICmisPropertyReadable)emptyContainer.definitionSet[queryName]).LocalName;
			}
			return obj.ToString();
		}
		if (fields != null)
		{
			SPField val = CoreServiceHelper.TryGetSPField(fields, queryName, throwException: true);
			return val.StaticName;
		}
		return queryName;
	}

	public string GetLocalNameByQueryName(string queryName)
	{
		SPListItem item = ((TargetListItemVersion == null) ? null : TargetListItemVersion.ListItem);
		return GetLocalNameByQueryName(item, queryName);
	}

	public static string GetQueryNameByLocalName(string localName, cmisProperty helperProperty)
	{
		if (helperProperty != null && helperProperty.queryName != null)
		{
			return helperProperty.queryName;
		}
		foreach (object key in emptyContainer.definitionSet.Keys)
		{
			object obj = emptyContainer.definitionSet[key];
			if (obj is ICmisPropertyReadable)
			{
				ICmisPropertyReadable cmisPropertyReadable = obj as ICmisPropertyReadable;
				if (string.Equals(cmisPropertyReadable.LocalName, localName, StringComparison.OrdinalIgnoreCase))
				{
					return cmisPropertyReadable.QueryName;
				}
			}
			else
			{
				string a = obj as string;
				if (string.Equals(a, localName, StringComparison.OrdinalIgnoreCase))
				{
					return key.ToString();
				}
			}
		}
		return localName;
	}

	public virtual cmisPropertyUri GetCmisPropertyUri(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisPropertyUri val = new cmisPropertyUri();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyUri val2 = val;
		string[] array = propertyEx.GetValue().Cast<string>().ToArray();
		if (array != null && array.Length > 0)
		{
			string text = array[0].Split(',')[0];
			array = new string[1] { text };
		}
		val2.value = array;
		return val2;
	}

	public virtual cmisPropertyUri GetCmisPropertyUri(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373792u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainerOfVersion::GetCmisPropertyUri() - queryName is null or targetListItemVersion is null. QueryName='{0}. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyUri(cmisPropertyReadable);
	}

	public virtual cmisPropertyString GetCmisPropertyString(ICmisPropertyReadable propertyEx, bool shouldValueBeHidden)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisPropertyString val = new cmisPropertyString();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyString val2 = val;
		object[] value = propertyEx.GetValue();
		if (value != null)
		{
			val2.value = (shouldValueBeHidden ? new string[0] : value.Cast<string>().ToArray());
		}
		return val2;
	}

	public virtual cmisPropertyString GetCmisPropertyString(string queryName, bool shouldValueBeHidden)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373793u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionContainer::GetCmisPropertyString() - queryName is ull or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyString(cmisPropertyReadable, shouldValueBeHidden);
	}

	public virtual cmisPropertyString GetCmisPropertyString(string queryName)
	{
		return GetCmisPropertyString(queryName, shouldValueBeHidden: false);
	}

	public virtual cmisPropertyBoolean GetCmisPropertyBool(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		cmisPropertyBoolean val = new cmisPropertyBoolean();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyBoolean val2 = val;
		List<bool> list = new List<bool>();
		object[] value = propertyEx.GetValue();
		foreach (object obj in value)
		{
			try
			{
				list.Add(bool.Parse(obj.ToString()));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(373794u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			}
		}
		val2.value = list.ToArray();
		return val2;
	}

	public virtual cmisPropertyBoolean GetCmisPropertyBool(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373795u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionConainer::GetcmisPropertyBool() - queryName is null or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyBool(cmisPropertyReadable);
	}

	public virtual cmisPropertyDateTime GetCmisPropertyDateTime(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		cmisPropertyDateTime val = new cmisPropertyDateTime();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyDateTime val2 = val;
		List<DateTime> list = new List<DateTime>();
		object[] value = propertyEx.GetValue();
		foreach (object obj in value)
		{
			try
			{
				list.Add(DateTime.Parse(obj.ToString(), CultureInfo.CurrentCulture));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(373824u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			}
		}
		val2.value = list.ToArray();
		return val2;
	}

	public virtual cmisPropertyDateTime GetCmisPropertyDateTime(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373825u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionConainer::GetcmisPropertyDateTime() - queryName is null or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyDateTime(cmisPropertyReadable);
	}

	public virtual cmisPropertyDecimal GetCmisPropertyDecimal(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		cmisPropertyDecimal val = new cmisPropertyDecimal();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyDecimal val2 = val;
		List<decimal> list = new List<decimal>();
		object[] value = propertyEx.GetValue();
		foreach (object obj in value)
		{
			try
			{
				list.Add(decimal.Parse(obj.ToString(), CultureInfo.CurrentCulture));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(373826u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex.ToString());
			}
		}
		val2.value = list.ToArray();
		return val2;
	}

	public virtual cmisPropertyDecimal GetCmisPropertyDecimal(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373827u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionConainer::GetCmisPropertyDecimal() - queryName is null or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyDecimal(cmisPropertyReadable);
	}

	public virtual cmisPropertyId GetCmisPropertyId(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisPropertyId val = new cmisPropertyId();
		val.value = propertyEx.GetValue().Cast<string>().ToArray();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		return val;
	}

	public virtual cmisPropertyId GetCmisPropertyId(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373828u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionConainer::GetCmisPropertyId() - queryName is null or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyId(cmisPropertyReadable);
	}

	public virtual cmisPropertyInteger GetCmisPropertyInteger(ICmisPropertyReadable propertyEx)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		cmisPropertyInteger val = new cmisPropertyInteger();
		((cmisProperty)val).propertyDefinitionId = propertyEx.QueryName;
		((cmisProperty)val).localName = propertyEx.LocalName;
		((cmisProperty)val).displayName = propertyEx.DisplayName;
		((cmisProperty)val).queryName = propertyEx.QueryName;
		cmisPropertyInteger val2 = val;
		List<string> list = new List<string>();
		object[] value = propertyEx.GetValue();
		foreach (object obj in value)
		{
			list.Add(obj.ToString());
		}
		val2.value = list.ToArray();
		return val2;
	}

	public virtual cmisPropertyInteger GetCmisPropertyInteger(string queryName)
	{
		if (string.IsNullOrEmpty(queryName) || TargetListItemVersion == null)
		{
			ULS.SendTraceTag(373829u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "PropertyDefinitionConainer::GetCmisPropertyInteger() - queryName is null or TargetListItemVersion is null. QueryName='{0}'. Throwing.", (queryName != null) ? queryName : "NULL");
			throw new ArgumentNullException(CMISResourcesHelper.GetResourceString("CmisParameterPropertyKeyOrItemIsNull"));
		}
		ICmisPropertyReadable cmisPropertyReadable = GetCmisPropertyReadable(queryName);
		cmisPropertyReadable.TargetListItemVersion = TargetListItemVersion;
		return GetCmisPropertyInteger(cmisPropertyReadable);
	}

	public ICmisPropertyReadable GetCmisPropertyReadable(string queryName)
	{
		if (string.IsNullOrEmpty(queryName))
		{
			ULS.SendTraceTag(373830u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisPropertyNameIsNull"));
			ULS.SendTraceTag(373831u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "CmisPropertyContainerOfVersion::GetCmisPropertyReadeable() - queryName is null. Throwing.");
			throw new ArgumentNullException(queryName);
		}
		if (definitionSet.Contains(queryName))
		{
			if (definitionSet[queryName] is ICmisPropertyReadable)
			{
				return definitionSet[queryName] as ICmisPropertyReadable;
			}
			return new CmisPropertyOfDefault((string)definitionSet[queryName], queryName, null);
		}
		string localNameByQueryName = GetLocalNameByQueryName(queryName);
		return new CmisPropertyOfDefault(localNameByQueryName, queryName, null);
	}
}
