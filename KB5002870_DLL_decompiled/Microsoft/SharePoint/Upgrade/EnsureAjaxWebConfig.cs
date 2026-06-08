using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.0.0")]
internal class EnsureAjaxWebConfig : SPWebConfigIisSiteAction
{
	private const string Ajax10AssemblyFullName = "System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string Ajax40AssemblyFullName = "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

	private const string AjaxSectionGroup = "<sectionGroup name=\"system.web.extensions\" type=\"System.Web.Configuration.SystemWebExtensionsSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n      <sectionGroup name=\"scripting\" type=\"System.Web.Configuration.ScriptingSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"scriptResourceHandler\" type=\"System.Web.Configuration.ScriptingScriptResourceHandlerSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\"/>\r\n        <sectionGroup name=\"webServices\" type=\"System.Web.Configuration.ScriptingWebServicesSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"jsonSerialization\" type=\"System.Web.Configuration.ScriptingJsonSerializationSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"Everywhere\" />\r\n          <section name=\"profileService\" type=\"System.Web.Configuration.ScriptingProfileServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n          <section name=\"authenticationService\" type=\"System.Web.Configuration.ScriptingAuthenticationServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n        </sectionGroup>\r\n      </sectionGroup>\r\n    </sectionGroup>";

	private const string AjaxSafeControl2 = "<SafeControl Assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" Namespace=\"System.Web.UI\" TypeName=\"*\" Safe=\"True\" AllowRemoteDesigner=\"True\" SafeAgainstScript=\"False\" />";

	private const string AjaxHandler1 = "<add verb=\"*\" path=\"*_AppService.axd\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxHandler2 = "<add verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" validate=\"false\" />";

	private const string AjaxHttpModule = "<add name=\"ScriptModule\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxAssembly = "<add assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxControl = "<add tagPrefix=\"asp\" namespace=\"System.Web.UI\" assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxHandlerRemoveAsmx = "<remove verb=\"*\" path=\"*.asmx\" />";

	private const string AjaxHandlerAsmx = "<add verb=\"*\" path=\"*.asmx\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxWebServerValidation = "<validation validateIntegratedModeConfiguration=\"false\" />";

	private const string AjaxWebServerScriptModule = "<add name=\"ScriptModule\" preCondition=\"integratedMode\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxWebServerRemoveWebServiceHandlerFactory = "<remove name=\"WebServiceHandlerFactory-Integrated\" />";

	private const string AjaxWebServerScriptHandlerFactory = "<add name=\"ScriptHandlerFactory\" verb=\"*\" path=\"*.asmx\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxWebServerScriptHandlerFactoryAppServices = "<add name=\"ScriptHandlerFactoryAppServices\" verb=\"*\" path=\"*_AppService.axd\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	private const string AjaxWebServerScriptResource = "<add name=\"ScriptResource\" preCondition=\"integratedMode\" verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

	public override string Description => "Ensure Microsoft Ajax related configuration in web.config.";

	public override void Upgrade()
	{
		base.Log.InfoTag(2467161u, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[1] { base.AppWebConfigPath }));
		if (EnsureAjaxEntries(base.AppWebConfig))
		{
			base.AppWebConfigModified = true;
		}
	}

	private static bool UpdateAssemblyName(XmlNode node)
	{
		if (node == null)
		{
			return false;
		}
		bool result = false;
		if (node.Attributes != null)
		{
			foreach (XmlAttribute attribute in node.Attributes)
			{
				if (attribute.Value != null && attribute.Value.IndexOf("System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", StringComparison.Ordinal) >= 0)
				{
					attribute.Value = attribute.Value.Replace("System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
					result = true;
				}
			}
		}
		if (node.ChildNodes != null)
		{
			foreach (XmlNode childNode in node.ChildNodes)
			{
				if (UpdateAssemblyName(childNode))
				{
					result = true;
				}
			}
		}
		return result;
	}

	private static bool UpdateAssemblyName(XmlDocument webConfig, string path)
	{
		bool result = false;
		XmlNode xmlNode = webConfig.SelectSingleNode(path);
		if (xmlNode != null && UpdateAssemblyName(xmlNode))
		{
			result = true;
		}
		return result;
	}

	public static bool EnsureAjaxEntries(XmlDocument webConfig)
	{
		bool flag = false;
		flag = UpdateAssemblyName(webConfig, "configuration/configSections") || flag;
		flag = UpdateAssemblyName(webConfig, "configuration/system.web") || flag;
		flag = UpdateAssemblyName(webConfig, "configuration/system.webServer") || flag;
		flag = UpdateAssemblyName(webConfig, "configuration/system.web.extensions") || flag;
		XmlNode xmlNode = webConfig.SelectSingleNode("configuration/configSections/sectionGroup[@name='system.web.extensions']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/configSections", webConfig, "<sectionGroup name=\"system.web.extensions\" type=\"System.Web.Configuration.SystemWebExtensionsSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n      <sectionGroup name=\"scripting\" type=\"System.Web.Configuration.ScriptingSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"scriptResourceHandler\" type=\"System.Web.Configuration.ScriptingScriptResourceHandlerSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\"/>\r\n        <sectionGroup name=\"webServices\" type=\"System.Web.Configuration.ScriptingWebServicesSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"jsonSerialization\" type=\"System.Web.Configuration.ScriptingJsonSerializationSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"Everywhere\" />\r\n          <section name=\"profileService\" type=\"System.Web.Configuration.ScriptingProfileServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n          <section name=\"authenticationService\" type=\"System.Web.Configuration.ScriptingAuthenticationServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n        </sectionGroup>\r\n      </sectionGroup>\r\n    </sectionGroup>");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/SharePoint/SafeControls/SafeControl[@Assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35'][@Namespace='System.Web.UI']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", webConfig, "<SafeControl Assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" Namespace=\"System.Web.UI\" TypeName=\"*\" Safe=\"True\" AllowRemoteDesigner=\"True\" SafeAgainstScript=\"False\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.web/httpHandlers/add[@path='*_AppService.axd']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<add verb=\"*\" path=\"*_AppService.axd\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.web/pages/controls/add[@assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35'][@tagPrefix='asp'][@namespace='System.Web.UI']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/pages/controls", webConfig, "<add tagPrefix=\"asp\" namespace=\"System.Web.UI\" assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.web/httpHandlers/remove[@verb='*'][@path='*.asmx']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<remove verb=\"*\" path=\"*.asmx\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.web/httpHandlers/add[@verb='*'][@path='*.asmx']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<add verb=\"*\" path=\"*.asmx\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/validation");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer", webConfig, "<validation validateIntegratedModeConfiguration=\"false\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/modules/add[@name='ScriptModule']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", webConfig, "<add name=\"ScriptModule\" preCondition=\"integratedMode\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/remove[@name='WebServiceHandlerFactory-Integrated']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<remove name=\"WebServiceHandlerFactory-Integrated\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptHandlerFactory']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptHandlerFactory\" verb=\"*\" path=\"*.asmx\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptHandlerFactoryAppServices']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptHandlerFactoryAppServices\" verb=\"*\" path=\"*_AppService.axd\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		xmlNode = webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptResource']");
		if (xmlNode == null)
		{
			Microsoft.SharePoint.Utilities.SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptResource\" preCondition=\"integratedMode\" verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
			flag = true;
		}
		return flag;
	}
}
