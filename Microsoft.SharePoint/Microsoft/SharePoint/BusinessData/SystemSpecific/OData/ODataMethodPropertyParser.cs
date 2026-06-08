using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200378C RID: 14220
	internal static class ODataMethodPropertyParser
	{
		// Token: 0x06020F40 RID: 134976 RVA: 0x00B69774 File Offset: 0x00B67974
		internal static string GetODataEntityUrl(IMethod method)
		{
			string text = string.Empty;
			INamedPropertyDictionary properties = method.GetProperties();
			if (!properties.ContainsKey("ODataEntityUrl"))
			{
				throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs7"), new object[] { "ODataEntityUrl", method.Name }));
			}
			text = (string)properties["ODataEntityUrl"];
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[] { text, "ODataEntityUrl", method.Name }));
			}
			return text;
		}

		// Token: 0x06020F41 RID: 134977 RVA: 0x00B69844 File Offset: 0x00B67A44
		internal static string GetHttpMethod(IMethod method, string[] allowedMethods, string defaultMethod = null)
		{
			string httpMethod = null;
			INamedPropertyDictionary properties = method.GetProperties();
			if (properties.ContainsKey("ODataHttpMethod"))
			{
				httpMethod = (string)properties["ODataHttpMethod"];
				httpMethod = httpMethod.ToUpper(CultureInfo.InvariantCulture);
				List<string> list = new List<string>(allowedMethods);
				int num = list.FindIndex((string s) => string.Compare(httpMethod, s, StringComparison.OrdinalIgnoreCase) == 0);
				if (num == -1)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[] { httpMethod, "ODataHttpMethod", method.Name }));
				}
			}
			else
			{
				if (string.IsNullOrEmpty(defaultMethod))
				{
					throw new MissingMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs7"), new object[] { "ODataHttpMethod", method.Name }));
				}
				httpMethod = defaultMethod;
			}
			return httpMethod;
		}

		// Token: 0x06020F42 RID: 134978 RVA: 0x00B6996C File Offset: 0x00B67B6C
		internal static string GetODataFormat(IMethod method)
		{
			string text = null;
			INamedPropertyDictionary properties = method.GetProperties();
			if (properties.ContainsKey("ODataFormat"))
			{
				text = (string)properties["ODataFormat"];
				if (string.IsNullOrEmpty(text))
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[] { text, "ODataFormat", method.Name }));
				}
			}
			return text;
		}

		// Token: 0x06020F43 RID: 134979 RVA: 0x00B699E8 File Offset: 0x00B67BE8
		internal static bool IsODataServiceOperation(IMethod method)
		{
			INamedPropertyDictionary properties = method.GetProperties();
			return ODataSystemPropertyParser.GetBoolean(properties, "ODataServiceOperation", true);
		}

		// Token: 0x06020F44 RID: 134980 RVA: 0x00B69A24 File Offset: 0x00B67C24
		internal static PayloadKind GetPayloadKind(IMethod method, PayloadKind defaultKind, string[] allowedKind)
		{
			PayloadKind payloadKind = defaultKind;
			INamedPropertyDictionary properties = method.GetProperties();
			if (properties.ContainsKey("ODataPayloadKind"))
			{
				string payload = (string)properties["ODataPayloadKind"];
				List<string> list = new List<string>(allowedKind);
				int num = list.FindIndex((string s) => string.Compare(payload, s, StringComparison.OrdinalIgnoreCase) == 0);
				if (num == -1)
				{
					throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemUtility_cs8"), new object[] { payload, "ODataPayloadKind", method.Name }));
				}
				payloadKind = (PayloadKind)global::System.ComponentModel.TypeDescriptor.GetConverter(typeof(PayloadKind)).ConvertFrom(payload);
			}
			return payloadKind;
		}

		// Token: 0x06020F45 RID: 134981 RVA: 0x00B69AF0 File Offset: 0x00B67CF0
		internal static string GetODataEntityType(ITypeDescriptor typeDescr)
		{
			return ODataMethodPropertyParser.GetODataStringPropertyValue(typeDescr, "ODataEntityType", false);
		}

		// Token: 0x06020F46 RID: 134982 RVA: 0x00B69AFE File Offset: 0x00B67CFE
		internal static string GetODataItemNavigationLink(ITypeDescriptor typeDescr, bool throwIfNotExist = false)
		{
			return ODataMethodPropertyParser.GetODataStringPropertyValue(typeDescr, "ODataNavigation", throwIfNotExist);
		}

		// Token: 0x06020F47 RID: 134983 RVA: 0x00B69B0C File Offset: 0x00B67D0C
		private static string GetODataStringPropertyValue(ITypeDescriptor typeDescr, string propName, bool throwIfNotExist = false)
		{
			INamedPropertyDictionary properties = typeDescr.GetProperties();
			string text = string.Empty;
			if (properties.ContainsKey(propName))
			{
				text = properties[propName] as string;
			}
			if (throwIfNotExist && string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidMetadataPropertyException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataSystemPropertyParser_cs6"), new object[] { propName, typeDescr.Name }));
			}
			return text;
		}
	}
}
