using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPUserCustomActionFormatter
{
	private static void GetCustomActionAppInfo(out string oauthId, Guid appInstanceId, SPWeb web)
	{
		oauthId = string.Empty;
		SPAppInstance sPAppInstance = null;
		if (appInstanceId != Guid.Empty)
		{
			try
			{
				sPAppInstance = web.GetAppInstanceById(appInstanceId);
			}
			catch (Exception)
			{
			}
			if (sPAppInstance != null)
			{
				oauthId = sPAppInstance.AppPrincipalId;
			}
		}
	}

	internal static void FixAppCustomActionIfNeeded(string useThisCommandUIExtension, out string useThisCommandUIExtensionNew, Guid appInstanceId, SPWeb web, bool hostWebDialog, string hostWebDialogWidth, string hostWebDialogHeight, string actionTitle, string actionUrl, out string fixedActionUrl)
	{
		fixedActionUrl = actionUrl;
		string oauthId = string.Empty;
		string xpath = "descendant::*[name()='CommandUIHandler']";
		useThisCommandUIExtensionNew = useThisCommandUIExtension;
		if (!(appInstanceId != Guid.Empty))
		{
			return;
		}
		GetCustomActionAppInfo(out oauthId, appInstanceId, web);
		if (!string.IsNullOrEmpty(actionUrl))
		{
			fixedActionUrl = GetCustomActionCommandScript(actionUrl, oauthId, hostWebDialog, hostWebDialogWidth, hostWebDialogHeight, actionTitle, appInstanceId);
		}
		if (string.IsNullOrEmpty(useThisCommandUIExtension))
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		StringReader input = new StringReader(useThisCommandUIExtension);
		XmlReader reader = XmlReader.Create(input);
		xmlDocument.Load(reader);
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
		XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(xpath, nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			if (item is XmlElement xmlElement)
			{
				string text = SPUtility.XmlGetAttrVal(xmlElement, "CommandAction");
				if (!string.IsNullOrEmpty(text))
				{
					string customActionCommandScript = GetCustomActionCommandScript(text, oauthId, hostWebDialog, hostWebDialogWidth, hostWebDialogHeight, actionTitle, appInstanceId);
					xmlElement.SetAttribute("CommandAction", customActionCommandScript);
				}
			}
		}
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter w = new XmlTextWriter(stringWriter);
		xmlDocument.WriteTo(w);
		useThisCommandUIExtensionNew = stringWriter.ToString();
	}

	private static string GetCustomActionCommandScript(string urlValue, string oauthId, bool hostWebDialog, string hostWebDialogWidth, string hostWebDialogHeight, string actionTitle, Guid appInstanceId)
	{
		string text = "javascript:LaunchApp('{0}', '{1}', '{2}', {{width:{3},height:{4},title:'{5}'}});";
		string text2 = "javascript:LaunchApp('{0}', '{1}', '{2}', null);";
		if (urlValue == null)
		{
			return "";
		}
		if (urlValue.Trim().StartsWith("javascript:", StringComparison.OrdinalIgnoreCase))
		{
			throw new SPException(SPResource.GetString("AppsMayNotDeployJavascriptCustomActions"));
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, hostWebDialog ? text : text2, SPHttpUtility.EcmaScriptStringLiteralEncode(appInstanceId.ToString("D")), SPHttpUtility.EcmaScriptStringLiteralEncode(oauthId), SPHttpUtility.EcmaScriptStringLiteralEncode(urlValue), hostWebDialogWidth, hostWebDialogHeight, (actionTitle != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(actionTitle) : null);
		return stringBuilder.ToString();
	}
}
