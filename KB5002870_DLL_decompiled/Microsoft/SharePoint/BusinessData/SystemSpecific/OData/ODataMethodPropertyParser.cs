using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataMethodPropertyParser
{
	internal static string GetODataEntityUrl(IMethod method)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataEntityUrl"))
		{
			empty = (string)((IReadOnlyDictionary<string, object>)(object)properties)["ODataEntityUrl"];
			if (string.IsNullOrWhiteSpace(empty))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[3]
				{
					empty,
					"ODataEntityUrl",
					((IMetadataStruct)method).Name
				}));
			}
			return empty;
		}
		throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs7"), new object[2]
		{
			"ODataEntityUrl",
			((IMetadataStruct)method).Name
		}));
	}

	internal static string GetHttpMethod(IMethod method, string[] allowedMethods, string defaultMethod = null)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		string httpMethod = null;
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataHttpMethod"))
		{
			httpMethod = (string)((IReadOnlyDictionary<string, object>)(object)properties)["ODataHttpMethod"];
			httpMethod = httpMethod.ToUpper(CultureInfo.InvariantCulture);
			List<string> list = new List<string>(allowedMethods);
			int num = list.FindIndex((string s) => string.Compare(httpMethod, s, StringComparison.OrdinalIgnoreCase) == 0);
			if (num == -1)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[3]
				{
					httpMethod,
					"ODataHttpMethod",
					((IMetadataStruct)method).Name
				}));
			}
		}
		else
		{
			if (string.IsNullOrEmpty(defaultMethod))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs7"), new object[2]
				{
					"ODataHttpMethod",
					((IMetadataStruct)method).Name
				}));
			}
			httpMethod = defaultMethod;
		}
		return httpMethod;
	}

	internal static string GetODataFormat(IMethod method)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataFormat"))
		{
			text = (string)((IReadOnlyDictionary<string, object>)(object)properties)["ODataFormat"];
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[3]
				{
					text,
					"ODataFormat",
					((IMetadataStruct)method).Name
				}));
			}
		}
		return text;
	}

	internal static bool IsODataServiceOperation(IMethod method)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		return ODataSystemPropertyParser.GetBoolean(properties, "ODataServiceOperation", defaultValue: true);
	}

	internal static PayloadKind GetPayloadKind(IMethod method, PayloadKind defaultKind, string[] allowedKind)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		PayloadKind result = defaultKind;
		INamedPropertyDictionary properties = ((IMetadataObject)method).GetProperties();
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataPayloadKind"))
		{
			string payload = (string)((IReadOnlyDictionary<string, object>)(object)properties)["ODataPayloadKind"];
			List<string> list = new List<string>(allowedKind);
			int num = list.FindIndex((string s) => string.Compare(payload, s, StringComparison.OrdinalIgnoreCase) == 0);
			if (num == -1)
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[3]
				{
					payload,
					"ODataPayloadKind",
					((IMetadataStruct)method).Name
				}));
			}
			result = (PayloadKind)TypeDescriptor.GetConverter(typeof(PayloadKind)).ConvertFrom(payload);
		}
		return result;
	}

	internal static string GetODataEntityType(ITypeDescriptor typeDescr)
	{
		return GetODataStringPropertyValue(typeDescr, "ODataEntityType");
	}

	internal static string GetODataItemNavigationLink(ITypeDescriptor typeDescr, bool throwIfNotExist = false)
	{
		return GetODataStringPropertyValue(typeDescr, "ODataNavigation", throwIfNotExist);
	}

	private static string GetODataStringPropertyValue(ITypeDescriptor typeDescr, string propName, bool throwIfNotExist = false)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		INamedPropertyDictionary properties = ((IMetadataObject)typeDescr).GetProperties();
		string text = string.Empty;
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey(propName))
		{
			text = ((IReadOnlyDictionary<string, object>)(object)properties)[propName] as string;
		}
		if (throwIfNotExist && string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs6"), new object[2]
			{
				propName,
				((IMetadataStruct)typeDescr).Name
			}));
		}
		return text;
	}
}
