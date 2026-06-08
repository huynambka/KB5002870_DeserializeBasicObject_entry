using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E8 RID: 5864
	internal static class SPUserCustomActionFormatter
	{
		// Token: 0x0600EED5 RID: 61141 RVA: 0x005D9714 File Offset: 0x005D7914
		private static void GetCustomActionAppInfo(out string oauthId, Guid appInstanceId, SPWeb web)
		{
			oauthId = string.Empty;
			SPAppInstance spappInstance = null;
			if (appInstanceId != Guid.Empty)
			{
				try
				{
					spappInstance = web.GetAppInstanceById(appInstanceId);
				}
				catch (Exception)
				{
				}
				if (spappInstance != null)
				{
					oauthId = spappInstance.AppPrincipalId;
				}
			}
		}

		// Token: 0x0600EED6 RID: 61142 RVA: 0x005D9760 File Offset: 0x005D7960
		internal static void FixAppCustomActionIfNeeded(string useThisCommandUIExtension, out string useThisCommandUIExtensionNew, Guid appInstanceId, SPWeb web, bool hostWebDialog, string hostWebDialogWidth, string hostWebDialogHeight, string actionTitle, string actionUrl, out string fixedActionUrl)
		{
			fixedActionUrl = actionUrl;
			string empty = string.Empty;
			string text = "descendant::*[name()='CommandUIHandler']";
			useThisCommandUIExtensionNew = useThisCommandUIExtension;
			if (appInstanceId != Guid.Empty)
			{
				SPUserCustomActionFormatter.GetCustomActionAppInfo(out empty, appInstanceId, web);
				if (!string.IsNullOrEmpty(actionUrl))
				{
					fixedActionUrl = SPUserCustomActionFormatter.GetCustomActionCommandScript(actionUrl, empty, hostWebDialog, hostWebDialogWidth, hostWebDialogHeight, actionTitle, appInstanceId);
				}
				if (!string.IsNullOrEmpty(useThisCommandUIExtension))
				{
					XmlDocument xmlDocument = new XmlDocument();
					StringReader stringReader = new StringReader(useThisCommandUIExtension);
					XmlReader xmlReader = XmlReader.Create(stringReader);
					xmlDocument.Load(xmlReader);
					XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
					XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(text, xmlNamespaceManager);
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement != null)
						{
							string text2 = SPUtility.XmlGetAttrVal(xmlElement, "CommandAction");
							if (!string.IsNullOrEmpty(text2))
							{
								string customActionCommandScript = SPUserCustomActionFormatter.GetCustomActionCommandScript(text2, empty, hostWebDialog, hostWebDialogWidth, hostWebDialogHeight, actionTitle, appInstanceId);
								xmlElement.SetAttribute("CommandAction", customActionCommandScript);
							}
						}
					}
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
					xmlDocument.WriteTo(xmlTextWriter);
					useThisCommandUIExtensionNew = stringWriter.ToString();
				}
			}
		}

		// Token: 0x0600EED7 RID: 61143 RVA: 0x005D98B0 File Offset: 0x005D7AB0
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
				throw new SPException(SPResource.GetString("AppsMayNotDeployJavascriptCustomActions", new object[0]));
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, hostWebDialog ? text : text2, new object[]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(appInstanceId.ToString("D")),
				SPHttpUtility.EcmaScriptStringLiteralEncode(oauthId),
				SPHttpUtility.EcmaScriptStringLiteralEncode(urlValue),
				hostWebDialogWidth,
				hostWebDialogHeight,
				(actionTitle != null) ? SPHttpUtility.EcmaScriptStringLiteralEncode(actionTitle) : null
			});
			return stringBuilder.ToString();
		}
	}
}
