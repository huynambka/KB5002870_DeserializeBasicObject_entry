using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031F2 RID: 12786
	[TargetSchemaVersion("4.0.4.0", FromBuild = "12.0.0.4518", ToBuild = "14.0.0.0")]
	internal class EnsureAjaxWebConfig : SPWebConfigIisSiteAction
	{
		// Token: 0x17009D74 RID: 40308
		// (get) Token: 0x0601E7AD RID: 124845 RVA: 0x00A7F7E5 File Offset: 0x00A7D9E5
		public override string Description
		{
			get
			{
				return "Ensure Microsoft Ajax related configuration in web.config.";
			}
		}

		// Token: 0x0601E7AE RID: 124846 RVA: 0x00A7F7EC File Offset: 0x00A7D9EC
		public override void Upgrade()
		{
			base.Log.InfoTag(2467161U, string.Format(CultureInfo.InvariantCulture, "Upgrading web config file at {0}", new object[] { base.AppWebConfigPath }));
			if (EnsureAjaxWebConfig.EnsureAjaxEntries(base.AppWebConfig))
			{
				base.AppWebConfigModified = true;
			}
		}

		// Token: 0x0601E7AF RID: 124847 RVA: 0x00A7F840 File Offset: 0x00A7DA40
		private static bool UpdateAssemblyName(XmlNode node)
		{
			if (node == null)
			{
				return false;
			}
			bool flag = false;
			if (node.Attributes != null)
			{
				foreach (object obj in node.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					if (xmlAttribute.Value != null && xmlAttribute.Value.IndexOf("System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", StringComparison.Ordinal) >= 0)
					{
						xmlAttribute.Value = xmlAttribute.Value.Replace("System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35", "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
						flag = true;
					}
				}
			}
			if (node.ChildNodes != null)
			{
				foreach (object obj2 in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					if (EnsureAjaxWebConfig.UpdateAssemblyName(xmlNode))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E7B0 RID: 124848 RVA: 0x00A7F938 File Offset: 0x00A7DB38
		private static bool UpdateAssemblyName(XmlDocument webConfig, string path)
		{
			bool flag = false;
			XmlNode xmlNode = webConfig.SelectSingleNode(path);
			if (xmlNode != null && EnsureAjaxWebConfig.UpdateAssemblyName(xmlNode))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0601E7B1 RID: 124849 RVA: 0x00A7F960 File Offset: 0x00A7DB60
		public static bool EnsureAjaxEntries(XmlDocument webConfig)
		{
			bool flag = false;
			flag = EnsureAjaxWebConfig.UpdateAssemblyName(webConfig, "configuration/configSections") || flag;
			flag = EnsureAjaxWebConfig.UpdateAssemblyName(webConfig, "configuration/system.web") || flag;
			flag = EnsureAjaxWebConfig.UpdateAssemblyName(webConfig, "configuration/system.webServer") || flag;
			flag = EnsureAjaxWebConfig.UpdateAssemblyName(webConfig, "configuration/system.web.extensions") || flag;
			if (webConfig.SelectSingleNode("configuration/configSections/sectionGroup[@name='system.web.extensions']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/configSections", webConfig, "<sectionGroup name=\"system.web.extensions\" type=\"System.Web.Configuration.SystemWebExtensionsSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n      <sectionGroup name=\"scripting\" type=\"System.Web.Configuration.ScriptingSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"scriptResourceHandler\" type=\"System.Web.Configuration.ScriptingScriptResourceHandlerSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\"/>\r\n        <sectionGroup name=\"webServices\" type=\"System.Web.Configuration.ScriptingWebServicesSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"jsonSerialization\" type=\"System.Web.Configuration.ScriptingJsonSerializationSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"Everywhere\" />\r\n          <section name=\"profileService\" type=\"System.Web.Configuration.ScriptingProfileServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n          <section name=\"authenticationService\" type=\"System.Web.Configuration.ScriptingAuthenticationServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n        </sectionGroup>\r\n      </sectionGroup>\r\n    </sectionGroup>");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/SharePoint/SafeControls/SafeControl[@Assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35'][@Namespace='System.Web.UI']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/SharePoint/SafeControls", webConfig, "<SafeControl Assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" Namespace=\"System.Web.UI\" TypeName=\"*\" Safe=\"True\" AllowRemoteDesigner=\"True\" SafeAgainstScript=\"False\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.web/httpHandlers/add[@path='*_AppService.axd']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<add verb=\"*\" path=\"*_AppService.axd\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.web/compilation/assemblies/add[@assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/compilation/assemblies", webConfig, "<add assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.web/pages/controls/add[@assembly='System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35'][@tagPrefix='asp'][@namespace='System.Web.UI']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/pages/controls", webConfig, "<add tagPrefix=\"asp\" namespace=\"System.Web.UI\" assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.web/httpHandlers/remove[@verb='*'][@path='*.asmx']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<remove verb=\"*\" path=\"*.asmx\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.web/httpHandlers/add[@verb='*'][@path='*.asmx']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.web/httpHandlers", webConfig, "<add verb=\"*\" path=\"*.asmx\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/validation") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer", webConfig, "<validation validateIntegratedModeConfiguration=\"false\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/modules/add[@name='ScriptModule']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/modules", webConfig, "<add name=\"ScriptModule\" preCondition=\"integratedMode\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/remove[@name='WebServiceHandlerFactory-Integrated']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<remove name=\"WebServiceHandlerFactory-Integrated\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptHandlerFactory']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptHandlerFactory\" verb=\"*\" path=\"*.asmx\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptHandlerFactoryAppServices']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptHandlerFactoryAppServices\" verb=\"*\" path=\"*_AppService.axd\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			if (webConfig.SelectSingleNode("configuration/system.webServer/handlers/add[@name='ScriptResource']") == null)
			{
				SPUtility.AppendXmlElementToXmlDocument("configuration/system.webServer/handlers", webConfig, "<add name=\"ScriptResource\" preCondition=\"integratedMode\" verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />");
				flag = true;
			}
			return flag;
		}

		// Token: 0x0401931E RID: 103198
		private const string Ajax10AssemblyFullName = "System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x0401931F RID: 103199
		private const string Ajax40AssemblyFullName = "System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35";

		// Token: 0x04019320 RID: 103200
		private const string AjaxSectionGroup = "<sectionGroup name=\"system.web.extensions\" type=\"System.Web.Configuration.SystemWebExtensionsSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n      <sectionGroup name=\"scripting\" type=\"System.Web.Configuration.ScriptingSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"scriptResourceHandler\" type=\"System.Web.Configuration.ScriptingScriptResourceHandlerSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\"/>\r\n        <sectionGroup name=\"webServices\" type=\"System.Web.Configuration.ScriptingWebServicesSectionGroup, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\">\r\n          <section name=\"jsonSerialization\" type=\"System.Web.Configuration.ScriptingJsonSerializationSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"Everywhere\" />\r\n          <section name=\"profileService\" type=\"System.Web.Configuration.ScriptingProfileServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n          <section name=\"authenticationService\" type=\"System.Web.Configuration.ScriptingAuthenticationServiceSection, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" requirePermission=\"false\" allowDefinition=\"MachineToApplication\" />\r\n        </sectionGroup>\r\n      </sectionGroup>\r\n    </sectionGroup>";

		// Token: 0x04019321 RID: 103201
		private const string AjaxSafeControl2 = "<SafeControl Assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" Namespace=\"System.Web.UI\" TypeName=\"*\" Safe=\"True\" AllowRemoteDesigner=\"True\" SafeAgainstScript=\"False\" />";

		// Token: 0x04019322 RID: 103202
		private const string AjaxHandler1 = "<add verb=\"*\" path=\"*_AppService.axd\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x04019323 RID: 103203
		private const string AjaxHandler2 = "<add verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" validate=\"false\" />";

		// Token: 0x04019324 RID: 103204
		private const string AjaxHttpModule = "<add name=\"ScriptModule\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x04019325 RID: 103205
		private const string AjaxAssembly = "<add assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x04019326 RID: 103206
		private const string AjaxControl = "<add tagPrefix=\"asp\" namespace=\"System.Web.UI\" assembly=\"System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x04019327 RID: 103207
		private const string AjaxHandlerRemoveAsmx = "<remove verb=\"*\" path=\"*.asmx\" />";

		// Token: 0x04019328 RID: 103208
		private const string AjaxHandlerAsmx = "<add verb=\"*\" path=\"*.asmx\" validate=\"false\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x04019329 RID: 103209
		private const string AjaxWebServerValidation = "<validation validateIntegratedModeConfiguration=\"false\" />";

		// Token: 0x0401932A RID: 103210
		private const string AjaxWebServerScriptModule = "<add name=\"ScriptModule\" preCondition=\"integratedMode\" type=\"System.Web.Handlers.ScriptModule, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x0401932B RID: 103211
		private const string AjaxWebServerRemoveWebServiceHandlerFactory = "<remove name=\"WebServiceHandlerFactory-Integrated\" />";

		// Token: 0x0401932C RID: 103212
		private const string AjaxWebServerScriptHandlerFactory = "<add name=\"ScriptHandlerFactory\" verb=\"*\" path=\"*.asmx\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x0401932D RID: 103213
		private const string AjaxWebServerScriptHandlerFactoryAppServices = "<add name=\"ScriptHandlerFactoryAppServices\" verb=\"*\" path=\"*_AppService.axd\" preCondition=\"integratedMode\" type=\"System.Web.Script.Services.ScriptHandlerFactory, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";

		// Token: 0x0401932E RID: 103214
		private const string AjaxWebServerScriptResource = "<add name=\"ScriptResource\" preCondition=\"integratedMode\" verb=\"GET,HEAD\" path=\"ScriptResource.axd\" type=\"System.Web.Handlers.ScriptResourceHandler, System.Web.Extensions, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35\" />";
	}
}
