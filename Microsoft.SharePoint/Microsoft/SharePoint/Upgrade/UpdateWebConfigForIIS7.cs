using System;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031FC RID: 12796
	[TargetSchemaVersion("4.0.13.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3331.1000")]
	internal class UpdateWebConfigForIIS7 : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D85 RID: 40325
		// (get) Token: 0x0601E7E3 RID: 124899 RVA: 0x00A80D50 File Offset: 0x00A7EF50
		public override string Description
		{
			get
			{
				return "Updates the web.config so SharePoint can run in IIS7 integrated mode.";
			}
		}

		// Token: 0x0601E7E4 RID: 124900 RVA: 0x00A80D58 File Offset: 0x00A7EF58
		public override void Upgrade()
		{
			if (SPAspConfigurationFile.EnsureOwssvrHandler(base.AppWebConfig))
			{
				base.Log.InfoTag(2467204U, "Owssvr handler web.config entry was added or modified.");
				base.AppWebConfigModified = true;
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/handlers", "OPTIONSVerbHandler"))
			{
				base.Log.InfoTag(2467205U, "Added the handler entry to remove the OPTIONSVerbHandler.");
				base.AppWebConfigModified = true;
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "AnonymousIdentification"))
			{
				base.Log.InfoTag(2467206U, "Added the entry to remove the AnonymousIdentification module.");
				base.AppWebConfigModified = true;
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "FileAuthorization"))
			{
				base.Log.InfoTag(2467207U, "Added the entry to remove the FileAuthorization module.");
				base.AppWebConfigModified = true;
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Profile"))
			{
				base.Log.InfoTag(2467208U, "Added the entry to remove the Profile.");
				base.AppWebConfigModified = true;
			}
			if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Session"))
			{
				base.Log.InfoTag(2467209U, "Added the entry to remove the Session module.");
				base.AppWebConfigModified = true;
			}
			if (base.AppWebConfig.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "configuration/system.webServer/modules/add[@name='{0}']", new object[] { "SharePoint14Module" })) == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<add name=\"{0}\" preCondition=\"integratedMode\" />", new object[] { "SharePoint14Module" });
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", base.AppWebConfig, text);
				base.Log.InfoTag(2467210U, "Added the module entry for owssvr.dll to the web.config.");
				base.AppWebConfigModified = true;
			}
			XmlNode xmlNode = base.AppWebConfig.SelectSingleNode("configuration/system.serviceModel");
			if (xmlNode == null)
			{
				string text2 = "<system.serviceModel>\r\n                      <serviceHostingEnvironment aspNetCompatibilityEnabled=\"true\" />\r\n                  </system.serviceModel>";
				SPUtility.AppendXmlElementToXmlDocument("configuration", base.AppWebConfig, text2);
				base.Log.InfoTag(2467211U, "Add the system.ServiceModel section");
				base.AppWebConfigModified = true;
			}
			else
			{
				XmlElement xmlElement = xmlNode.SelectSingleNode("serviceHostingEnvironment") as XmlElement;
				if (xmlElement == null)
				{
					SPUtility.AppendXmlElementToXmlDocument("configuration/system.", base.AppWebConfig, "<serviceHostingEnvironment aspNetCompatibilityEnabled=\"true\" />");
					base.Log.InfoTag(2467212U, "Added the system.ServiceModel section");
					base.AppWebConfigModified = true;
				}
				else if (!SPUtility.StsCompareStrings(xmlElement.GetAttribute("aspNetCompatibilityEnabled"), "true"))
				{
					xmlElement.SetAttribute("aspNetCompatibilityEnabled", "true");
					base.Log.InfoTag(2467213U, "Enabled the aspNetCompatibilityEnabled property.");
					base.AppWebConfigModified = true;
				}
			}
			if (base.AppWebConfig.SelectSingleNode("configuration/system.webServer/modules/add[@name='SPRequestModule']") == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				Type type = executingAssembly.GetType("Microsoft.SharePoint.ApplicationRuntime.SPRequestModule");
				string text3 = string.Format(CultureInfo.InvariantCulture, "<add name=\"SPRequestModule\" preCondition=\"integratedMode\" type=\"{0}\" />", new object[] { type.AssemblyQualifiedName });
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", base.AppWebConfig, text3);
				base.Log.InfoTag(2467214U, "Added the module entry for SPRequestModule to the web.config.");
				base.AppWebConfigModified = true;
			}
			XmlElement xmlElement2 = base.AppWebConfig.SelectSingleNode("configuration/system.webServer/modules") as XmlElement;
			if (!SPUtility.StsCompareStrings(xmlElement2.GetAttribute("runAllManagedModulesForAllRequests"), "true"))
			{
				xmlElement2.SetAttribute("runAllManagedModulesForAllRequests", "true");
				base.Log.InfoTag(2467215U, "Set the runAllManagedModulesForAllRequests property to true for the modules node in the web.config.");
				base.AppWebConfigModified = true;
			}
		}
	}
}
