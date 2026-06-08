using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBC RID: 7612
	internal class SPFeatureAppPartValidator : IAppPartValidator
	{
		// Token: 0x06012D0E RID: 77070 RVA: 0x00737CC4 File Offset: 0x00735EC4
		public bool IsValid(SPAppPart appPart, out string[] validationErrors)
		{
			SPFeatureAppPart spfeatureAppPart = appPart as SPFeatureAppPart;
			List<string> list = new List<string>();
			if (spfeatureAppPart.HasElementManifests())
			{
				string directoryName = Path.GetDirectoryName(spfeatureAppPart.FeatureFile.Uri.OriginalString);
				foreach (PackagePart packagePart in spfeatureAppPart.ElementManifests)
				{
					string directoryName2 = Path.GetDirectoryName(packagePart.Uri.OriginalString);
					if (!directoryName2.StartsWith(directoryName, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(2154766U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Element.Xml is not in the same folder or subfolder of the Feature.xml file. Element: {0}, Feature: {1}.", new object[]
						{
							packagePart.Uri.OriginalString,
							spfeatureAppPart.PathUri.OriginalString
						});
						list.Add(SPResource.GetString("FeatureElementNotUnderFeaturesPath", new object[0]));
					}
					this.ValidateIndividualElements(packagePart, list);
				}
			}
			if (list.Count > 0)
			{
				validationErrors = list.ToArray();
				return false;
			}
			validationErrors = null;
			return true;
		}

		// Token: 0x06012D0F RID: 77071 RVA: 0x00737DD4 File Offset: 0x00735FD4
		private void ValidateIndividualElements(PackagePart appPart, List<string> errors)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader xmlReader = XmlReader.Create(appPart.GetStream(), xmlReaderSettings))
			{
				xmlDocument.Load(xmlReader);
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
				xmlNamespaceManager.AddNamespace("Elements", "http://schemas.microsoft.com/sharepoint/");
				XmlNodeList xmlNodeList = xmlDocument.DocumentElement.SelectNodes(SPFeatureAppPartValidator.s_customactionXPath, xmlNamespaceManager);
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode(SPFeatureAppPartValidator.s_urlActionXPath);
						if (xmlElement2 != null)
						{
							string text = SPUtility.XmlGetAttrVal(xmlElement2, "Url");
							if (text != null)
							{
								this.ValidateCustomActionUrl(text, errors);
							}
						}
						XmlNodeList xmlNodeList2 = xmlElement.SelectNodes(SPFeatureAppPartValidator.s_commandUIHandlerXPath);
						foreach (object obj2 in xmlNodeList2)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							XmlElement xmlElement3 = xmlNode2 as XmlElement;
							if (xmlElement3 != null)
							{
								string text2 = SPUtility.XmlGetAttrVal(xmlElement3, "CommandAction");
								if (text2 != null)
								{
									this.ValidateCustomActionUrl(text2, errors);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06012D10 RID: 77072 RVA: 0x00737F80 File Offset: 0x00736180
		private void ValidateCustomActionUrl(string url, List<string> errors)
		{
			if (SPTenantAppUtils.IsAppLaunchUrlPrefixValid(url))
			{
				return;
			}
			string @string = SPResource.GetString("IllegalCustomActionUrl", new object[0]);
			errors.Add(string.Format(CultureInfo.CurrentUICulture, @string, new object[] { url }));
		}

		// Token: 0x0400C592 RID: 50578
		private static string s_customactionXPath = "Elements:CustomAction";

		// Token: 0x0400C593 RID: 50579
		private static string s_urlActionXPath = "descendant::*[name()='UrlAction']";

		// Token: 0x0400C594 RID: 50580
		private static string s_commandUIHandlerXPath = "descendant::*[name()='CommandUIHandler']";
	}
}
