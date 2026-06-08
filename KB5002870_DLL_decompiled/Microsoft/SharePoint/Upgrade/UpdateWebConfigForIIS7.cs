using System;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.13.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.3331.1000")]
internal class UpdateWebConfigForIIS7 : SPWebConfigIisSiteAction
{
	public override string Description => "Updates the web.config so SharePoint can run in IIS7 integrated mode.";

	public override void Upgrade()
	{
		if (SPAspConfigurationFile.EnsureOwssvrHandler(base.AppWebConfig))
		{
			base.Log.InfoTag(2467204u, "Owssvr handler web.config entry was added or modified.");
			base.AppWebConfigModified = true;
		}
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/handlers", "OPTIONSVerbHandler"))
		{
			base.Log.InfoTag(2467205u, "Added the handler entry to remove the OPTIONSVerbHandler.");
			base.AppWebConfigModified = true;
		}
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "AnonymousIdentification"))
		{
			base.Log.InfoTag(2467206u, "Added the entry to remove the AnonymousIdentification module.");
			base.AppWebConfigModified = true;
		}
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "FileAuthorization"))
		{
			base.Log.InfoTag(2467207u, "Added the entry to remove the FileAuthorization module.");
			base.AppWebConfigModified = true;
		}
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Profile"))
		{
			base.Log.InfoTag(2467208u, "Added the entry to remove the Profile.");
			base.AppWebConfigModified = true;
		}
		if (SPAspConfigurationFile.EnsureRemoveEntry(base.AppWebConfig, "configuration/system.webServer/modules", "Session"))
		{
			base.Log.InfoTag(2467209u, "Added the entry to remove the Session module.");
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode = base.AppWebConfig.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "configuration/system.webServer/modules/add[@name='{0}']", new object[1] { "SharePoint14Module" }));
		if (xmlNode == null)
		{
			string xml = string.Format(CultureInfo.InvariantCulture, "<add name=\"{0}\" preCondition=\"integratedMode\" />", new object[1] { "SharePoint14Module" });
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", base.AppWebConfig, xml);
			base.Log.InfoTag(2467210u, "Added the module entry for owssvr.dll to the web.config.");
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode2 = base.AppWebConfig.SelectSingleNode("configuration/system.serviceModel");
		if (xmlNode2 == null)
		{
			string xml2 = "<system.serviceModel>\r\n                      <serviceHostingEnvironment aspNetCompatibilityEnabled=\"true\" />\r\n                  </system.serviceModel>";
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration", base.AppWebConfig, xml2);
			base.Log.InfoTag(2467211u, "Add the system.ServiceModel section");
			base.AppWebConfigModified = true;
		}
		else if (!(xmlNode2.SelectSingleNode("serviceHostingEnvironment") is XmlElement xmlElement))
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.", base.AppWebConfig, "<serviceHostingEnvironment aspNetCompatibilityEnabled=\"true\" />");
			base.Log.InfoTag(2467212u, "Added the system.ServiceModel section");
			base.AppWebConfigModified = true;
		}
		else if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(xmlElement.GetAttribute("aspNetCompatibilityEnabled"), "true"))
		{
			xmlElement.SetAttribute("aspNetCompatibilityEnabled", "true");
			base.Log.InfoTag(2467213u, "Enabled the aspNetCompatibilityEnabled property.");
			base.AppWebConfigModified = true;
		}
		XmlNode xmlNode3 = base.AppWebConfig.SelectSingleNode("configuration/system.webServer/modules/add[@name='SPRequestModule']");
		if (xmlNode3 == null)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			Type type = executingAssembly.GetType("Microsoft.SharePoint.ApplicationRuntime.SPRequestModule");
			string xml3 = string.Format(CultureInfo.InvariantCulture, "<add name=\"SPRequestModule\" preCondition=\"integratedMode\" type=\"{0}\" />", new object[1] { type.AssemblyQualifiedName });
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", base.AppWebConfig, xml3);
			base.Log.InfoTag(2467214u, "Added the module entry for SPRequestModule to the web.config.");
			base.AppWebConfigModified = true;
		}
		XmlElement xmlElement2 = base.AppWebConfig.SelectSingleNode("configuration/system.webServer/modules") as XmlElement;
		if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(xmlElement2.GetAttribute("runAllManagedModulesForAllRequests"), "true"))
		{
			xmlElement2.SetAttribute("runAllManagedModulesForAllRequests", "true");
			base.Log.InfoTag(2467215u, "Set the runAllManagedModulesForAllRequests property to true for the modules node in the web.config.");
			base.AppWebConfigModified = true;
		}
	}
}
