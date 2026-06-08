using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

internal static class BDCAdminHelper
{
	private static readonly Guid XSSInRouterMessageFixKillSwitch = new Guid("29afe689-22d2-47fe-a496-5a71c80548f1");

	internal static void SetLastModifiedTime(MetadataObject metadataObject)
	{
		RemovePropertyFromSlice("LastModifiedTimestamp", "_BCS_Config", metadataObject);
		metadataObject.Properties.Add("LastModifiedTimestamp", (object)DateTime.UtcNow, "_BCS_Config");
	}

	internal static Property FindProperty(string name, MetadataObject metadataObject)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		foreach (Property property in metadataObject.Properties)
		{
			if (property.Name.Equals(name, StringComparison.Ordinal))
			{
				return property;
			}
		}
		return null;
	}

	internal static void RemovePropertyFromSlice(string propertyName, string settingName, MetadataObject metadataObject)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (settingName == null)
		{
			throw new ArgumentNullException("settingName");
		}
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		bool flag = false;
		IEnumerator<Property> enumerator = metadataObject.Properties.GetEnumerator(settingName);
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Name == propertyName)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			metadataObject.Properties.Remove(propertyName, settingName);
		}
	}

	internal static object GetPropertyValue(string propertyName, MetadataObject metadataObject)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		Property val = FindProperty(propertyName, metadataObject);
		if (val != null)
		{
			return val.Value;
		}
		return null;
	}

	internal static string GetFilterTypeLocalizedName(FilterType filterType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected I4, but got Unknown
		return (filterType - 1) switch
		{
			19 => SPResource.GetString("BDC_FiltersTypeActivityId", new object[0]), 
			16 => SPResource.GetString("BDC_FiltersTypeBatching", new object[0]), 
			17 => SPResource.GetString("BDC_FiltersTypeBatchingTermination", new object[0]), 
			0 => SPResource.GetString("BDC_FiltersTypeComparison", new object[0]), 
			13 => SPResource.GetString("BDC_FiltersTypeInput", new object[0]), 
			15 => SPResource.GetString("BDC_FiltersTypeInputOutput", new object[0]), 
			2 => SPResource.GetString("BDC_FiltersTypeLastId", new object[0]), 
			3 => SPResource.GetString("BDC_FiltersTypeLimit", new object[0]), 
			14 => SPResource.GetString("BDC_FiltersTypeOutput", new object[0]), 
			4 => SPResource.GetString("BDC_FiltersTypePageNumber", new object[0]), 
			5 => SPResource.GetString("BDC_FiltersTypePassword", new object[0]), 
			7 => SPResource.GetString("BDC_FiltersTypeSsoTicket", new object[0]), 
			8 => SPResource.GetString("BDC_FiltersTypeTimestamp", new object[0]), 
			9 => SPResource.GetString("BDC_FiltersTypeUserContext", new object[0]), 
			18 => SPResource.GetString("BDC_FiltersTypeUserCulture", new object[0]), 
			10 => SPResource.GetString("BDC_FiltersTypeUsername", new object[0]), 
			11 => SPResource.GetString("BDC_FiltersTypeUserProfile", new object[0]), 
			12 => SPResource.GetString("BDC_FiltersTypeWildcard", new object[0]), 
			20 => SPResource.GetString("BDC_FiltersTypeSorting", new object[0]), 
			_ => string.Empty, 
		};
	}

	internal static void FindAndRemoveProperty(string propertyName, MetadataObject metadataObject)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (metadataObject == null)
		{
			throw new ArgumentNullException("metadataObject");
		}
		PropertyCollection properties = metadataObject.Properties;
		if (FindProperty(propertyName, metadataObject) != null)
		{
			properties.Remove(propertyName);
		}
	}

	internal static string ConvertBoolToStringForJavascript(bool value)
	{
		if (value)
		{
			return "true";
		}
		return "false";
	}

	internal static string ConvertBoolToString(Dictionary<string, bool> enableRibbonCommands, string key)
	{
		if (enableRibbonCommands.ContainsKey(key))
		{
			return ConvertBoolToStringForJavascript(enableRibbonCommands[key]);
		}
		return "false";
	}

	internal static string GetNavigateUrlAppendGoToPage(string url)
	{
		if (url == null)
		{
			return string.Empty;
		}
		url = SPHttpUtility.UrlPathEncode(url, false);
		url = SPHttpUtility.EcmaScriptStringLiteralEncode(url);
		return url;
	}

	internal static void ValidateUrl(string urlFormat)
	{
		if (string.IsNullOrEmpty(urlFormat))
		{
			throw new ArgumentNullException("urlFormat");
		}
		int num = urlFormat.IndexOf('?');
		if (num != -1)
		{
			new Uri(urlFormat.Substring(0, num), UriKind.RelativeOrAbsolute);
		}
		else
		{
			new Uri(urlFormat, UriKind.RelativeOrAbsolute);
		}
	}

	internal static void ValidateInputUrl(string urlFormat, out bool isValid, out string error)
	{
		error = string.Empty;
		isValid = false;
		if (!SPKillSwitch.IsActivated(XSSInRouterMessageFixKillSwitch, "10/04/2017", "XSSFixForRouterMessage"))
		{
			if (SPUrlUtility.IsValidAbsoluteWebUrl(urlFormat))
			{
				isValid = true;
			}
			else
			{
				error = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidInputUri", new object[0]);
			}
			return;
		}
		try
		{
			Uri uri = new Uri(urlFormat);
			if (uri.IsAbsoluteUri && (!(uri.Scheme != Uri.UriSchemeHttp) || !(uri.Scheme != Uri.UriSchemeHttps)))
			{
				isValid = true;
			}
		}
		catch (UriFormatException)
		{
			isValid = false;
		}
		catch (ArgumentNullException)
		{
			isValid = false;
		}
		if (!isValid)
		{
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidInputUri", new object[0]);
		}
	}

	internal static int GetFieldIndex(ArrayList fields, string parameterName)
	{
		if (fields == null)
		{
			throw new ArgumentNullException("fields");
		}
		if (string.IsNullOrEmpty(parameterName))
		{
			throw new ArgumentNullException("parameterName");
		}
		DisplayParameter displayParameter = null;
		for (int i = 0; i < fields.Count; i++)
		{
			displayParameter = fields[i] as DisplayParameter;
			if (string.Equals(displayParameter.ParameterName, parameterName, StringComparison.Ordinal))
			{
				return i;
			}
		}
		return -1;
	}

	internal static bool ValidateFormDigest()
	{
		bool result = false;
		try
		{
			result = SPUtility.ValidateFormDigest();
		}
		catch (Exception e)
		{
			LogException(e, "BdcAdminHelper.ValidateFormDigest");
		}
		return result;
	}

	internal static void RedirectToErrorPage(string error, bool showRefreshLink, HttpRequest request)
	{
		if (showRefreshLink)
		{
			SPUtility.TransferToErrorPage(error + "\n\n{0}", SPResource.GetString(CultureInfo.CurrentUICulture, "RefreshPage", new object[0]), request.UrlReferrer.ToString());
		}
		else
		{
			SPUtility.TransferToErrorPage(error);
		}
	}

	internal static void LogException(Exception e, string methodName)
	{
		if (e != null)
		{
			ULS.SendTraceTag(1369088u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Exception thrown in method {0}. Exception type is {1}. The error message is {2}", new object[3]
			{
				methodName,
				e.GetType().FullName,
				e.Message
			}));
			Exception ex = e;
			int num = 1;
			while (ex != null)
			{
				ULS.SendTraceTag(1369089u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, "Inner exception " + num + ": ");
				ULS.SendTraceTag(1369090u, (ULSCatBase)(object)ULSCat.msoulscat_SPS_BusinessData, (ULSTraceLevel)10, ex.ToString());
				ex = ex.InnerException;
				num++;
			}
		}
	}

	internal static void ParseConnectionType(HttpRequest request, out bool isOnPrem)
	{
		isOnPrem = true;
		string text = request.Params["Type"];
		if (!string.IsNullOrWhiteSpace(text) && string.Compare(text, "Online", StringComparison.OrdinalIgnoreCase) == 0)
		{
			isOnPrem = false;
		}
	}
}
