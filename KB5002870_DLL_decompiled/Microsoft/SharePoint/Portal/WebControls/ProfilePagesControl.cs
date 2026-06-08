using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class ProfilePagesControl : WebControl
{
	private const string BdcApplicationsPage = "BDCApplications.aspx";

	private const string ViewBdcLobSystems = "ViewBDCLobSystems.aspx";

	private const string ViewBdcApplication = "ViewBDCApplication.aspx";

	private const string ViewBdcEntity = "ViewBDCEntity.aspx";

	private const string TenantPagePrefix = "TA_";

	private const string AppIdQueryString = "AppId";

	private const string CreateProfileRedirectorPage = "CreateProfileRedirector.aspx";

	private const string CreateProfileTenantPage = "TA_CreateProfileDialog.aspx";

	private const string SetHostUrlDialogPage = "SetHostUrlDialog.aspx";

	private const string SetHostUrlDialogTenantPage = "TA_SetHostUrlDialog.aspx";

	private const string ScriptTrue = "true";

	private const string ScriptFalse = "false";

	private const string ProfileHostUrlPropertyId = "Profile_HostURL";

	private const string EntityNameQueryString = "Name";

	private const string EntityNamespaceQueryString = "Namespace";

	private const string ScriptName = "ProfilePagesExtensionScript";

	private const string ScriptCreateProfileOnEntityList = "ManageCreateProfile();";

	private const string ScriptCreateProfileOnEntityDetails = "CreateProfileFromEntityName(\"{0}\", \"{1}\");";

	private const string ScriptEnableButtonsWithCreateProfile = "['BDCAdminManageTabProfilePagesManagementGroup', 'BDCAdminProfilePagesTabCreate', 'BDCAdminProfilePagesTabSetHost']";

	private const string ScriptEnableButtons = "['BDCAdminManageTabProfilePagesManagementGroup', 'BDCAdminProfilePagesTabSetHost']";

	private const string ScriptToInsertFormat = "\r\n        function _profilePagesRibbonInit()\r\n        {{\r\n                ExecuteOrDelayUntilScriptLoaded(_profilePagesAfterRibbonLoaded, 'SP.Ribbon.js');\r\n        }}\r\n        function _profilePagesAfterRibbonLoaded()\r\n        {{\r\n            try\r\n            {{\r\n                eval('Type.registerNamespace(\"ProfilePagesRibbon\");');\r\n                ProfilePagesRibbon.PageComponent = function ProfilePagesRibbon_PageComponent()\r\n                {{\r\n                    ProfilePagesRibbon.PageComponent.initializeBase(this);\r\n                }}\r\n            }}\r\n            catch(exception)\r\n            {{\r\n                return;\r\n            }}\r\n            ProfilePagesRibbon.PageComponent.prototype = \r\n            {{\r\n                init: function ProfilePagesRibbon_PageComponent$init(previousProvider) {{}},              \r\n                isFocusable: function ProfilePagesRibbon_PageComponent$isFocusable()\t{{ return false; }},\r\n                receiveFocus: function ProfilePagesRibbon_PageComponent$receiveFocus()\t{{ return true; }},\r\n                yieldFocus: function ProfilePagesRibbon_PageComponent$yieldFocus()      {{ return true; }},\r\n                getFocusedCommands: function ProfilePagesRibbon$getFocusedCommands()\t{{ return []; }},\r\n                getGlobalCommands: function ProfilePagesRibbon$getGlobalCommands()\t\t{{ return {4}; }},\r\n                canHandleCommand: function ProfilePagesRibbon$canHandleCommand(commandId)\r\n                {{\r\n                    var result = false;\r\n\r\n                    if (commandId == 'BDCAdminProfilePagesTabCreate')\r\n                    {{\r\n                        result = {2};\r\n                    }}\r\n                    else if ((commandId == 'BDCAdminProfilePagesTabSetHost') || (commandId == 'BDCAdminManageTabProfilePagesManagementGroup'))\r\n                    {{\r\n                        result = true;\r\n                    }}\r\n                    \r\n                    return result;\r\n                }},\r\n                handleCommand: function ProfilePagesRibbon$handleCommand(commandId, properties, sequence)\r\n                {{\r\n                    var result = false;\r\n\r\n                    if (commandId == 'BDCAdminProfilePagesTabCreate')\r\n                    {{\r\n                        {3}\r\n                        result = true;\r\n                    }}\r\n                    if (commandId == 'BDCAdminProfilePagesTabSetHost')\r\n                    {{\r\n                        ManageSetProfileHost();\r\n                        result = true;\r\n                    }}\r\n\r\n                    return result;\r\n                }}\r\n            }}\r\n\r\n            ProfilePagesRibbon.PageComponent.registerClass('ProfilePagesRibbon.PageComponent', CUI.Page.PageComponent);\r\n            SP.Ribbon.PageManager.get_instance().addPageComponent(new ProfilePagesRibbon.PageComponent());\r\n            SP.Ribbon.PageManager.get_instance().get_commandDispatcher().executeCommand(Commands.CommandIds.ApplicationStateChanged, null);\r\n        }}\r\n\r\n        if (_spBodyOnLoadCalled)\r\n            _profilePagesRibbonInit();\r\n        else if (_spBodyOnLoadFunctionNames != null)\r\n            _spBodyOnLoadFunctionNames.push('_profilePagesRibbonInit');\r\n\r\n        function ManageCreateProfile()\r\n        {{\r\n            var items = GetSelectedItems();\r\n            var displayName, entityName, entityNameSpace;\r\n            \r\n            if (selectedItemNumber == 0)\r\n            {{\r\n                alert(selectOneOrMoreItems);\r\n            }}\r\n            else\r\n            {{\r\n                var itemList = items.split(\",\");\r\n                var url = \"{0}\"\r\n                var i;\r\n                \r\n                for (i = 0; i < itemList.length; i++)\r\n                {{\r\n                    var item = itemList[i];\r\n                    \r\n                    entityName = document.getElementById(\"Name\"+item).value;\r\n                    entityNameSpace = document.getElementById(\"Namespace\"+item).value;\r\n\r\n                    if (i > 0)\r\n                    {{\r\n                        url += \"&\";\r\n                    }}\r\n                    \r\n                    url += \"EntityName\" + i + \"=\" + entityName;\r\n                    url += \"&EntityNS\" + i + \"=\" + entityNameSpace;\r\n                }}\r\n                \r\n                if (url.length > 1814)\r\n                {{\r\n                    if (confirm(\"{5}\"))\r\n                    {{\r\n                        OpenProfilePagesDialog(url);\r\n                    }}\r\n                }}\r\n                else\r\n                {{\r\n                    OpenProfilePagesDialog(url);\r\n                }}\r\n            }}\r\n        }}\r\n\r\n        function CreateProfileFromEntityName(entityName, entityNameSpace)\r\n        {{\r\n            var url = \"{0}EntityName0=\" + entityName + \"&EntityNS0=\" + entityNameSpace;\r\n\r\n            OpenProfilePagesDialog(url);\r\n        }}\r\n        \r\n        function CreateProfile(id)\r\n        {{\r\n            CreateProfileFromEntityName(document.getElementById(\"Name\"+id).value, document.getElementById(\"Namespace\"+id).value);\r\n        }}\r\n        \r\n        function ManageSetProfileHost()\r\n        {{\r\n            var url = \"{1}\";\r\n            \r\n            OpenProfilePagesDialog(url);\r\n        }}\r\n\r\n        function OpenProfilePagesDialog(url)\r\n        {{\r\n            var options = {{url: url, dialogReturnValueCallback: RefreshPage}};\r\n            SP.UI.ModalDialog.showModalDialog(options);\r\n        }}\r\n        ";

	private static readonly string[] SupportedSetHostCentralAdminPages = new string[4] { "BDCApplications.aspx", "ViewBDCLobSystems.aspx", "ViewBDCApplication.aspx", "ViewBDCEntity.aspx" };

	private static readonly string[] SupportedSetHostTenantAdminPages = new string[4] { "TA_BDCApplications.aspx", "TA_ViewBDCLobSystems.aspx", "TA_ViewBDCApplication.aspx", "TA_ViewBDCEntity.aspx" };

	private static readonly string[] SupportedCreateProfilePages = new string[4] { "ViewBDCApplication.aspx", "ViewBDCEntity.aspx", "TA_ViewBDCApplication.aspx", "TA_ViewBDCEntity.aspx" };

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPContext current = SPContext.Current;
		if (current != null && current.Web.UIVersion >= 4)
		{
			SPRibbon current2 = SPRibbon.GetCurrent(Page);
			if (current2 != null && ((Control)(object)current2).Visible)
			{
				RegisterRibbonExtensionScript();
			}
		}
	}

	private void RegisterRibbonExtensionScript()
	{
		string fileName = Path.GetFileName(Page.Request.PhysicalPath);
		bool flag = ArrayContainsStringIgnoreCase(SupportedSetHostTenantAdminPages, fileName);
		if (!flag && !ArrayContainsStringIgnoreCase(SupportedSetHostCentralAdminPages, fileName))
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		AdministrationMetadataCatalog val;
		if (flag)
		{
			stringBuilder.Append("TA_CreateProfileDialog.aspx");
			stringBuilder.Append('?');
			stringBuilder2.Append("TA_SetHostUrlDialog.aspx");
			val = ProfilePagesBdcAccessor.GetDefaultAdministrationMetadataCatalog(SPServiceContext.Current);
		}
		else
		{
			string text = Page.Request["AppId"];
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			stringBuilder.Append("CreateProfileRedirector.aspx");
			stringBuilder.Append('?');
			stringBuilder.Append("AppId");
			stringBuilder.Append('=');
			stringBuilder.Append(SPEncode.UrlEncodeAsUrl(text));
			stringBuilder.Append('&');
			stringBuilder2.Append("SetHostUrlDialog.aspx");
			stringBuilder2.Append('?');
			stringBuilder2.Append("AppId");
			stringBuilder2.Append('=');
			stringBuilder2.Append(SPEncode.UrlEncodeAsUrl(text));
			val = ProfilePagesBdcAccessor.GetAdministrationMetadataCatalogByAppID(text);
		}
		string value = string.Empty;
		if (val != null)
		{
			foreach (Property property in ((MetadataObject)val).Properties)
			{
				if (property.Name.Equals("Profile_HostURL"))
				{
					value = property.Value as string;
					break;
				}
			}
		}
		bool flag2 = !string.IsNullOrEmpty(value);
		string text2 = string.Empty;
		if (flag2)
		{
			if (!ArrayContainsStringIgnoreCase(SupportedCreateProfilePages, fileName))
			{
				flag2 = false;
			}
			else if (string.Equals(fileName, "ViewBDCApplication.aspx", StringComparison.OrdinalIgnoreCase) || string.Equals(fileName, "TA_ViewBDCApplication.aspx", StringComparison.OrdinalIgnoreCase))
			{
				text2 = "ManageCreateProfile();";
			}
			else if (string.Equals(fileName, "ViewBDCEntity.aspx", StringComparison.OrdinalIgnoreCase) || string.Equals(fileName, "TA_ViewBDCEntity.aspx", StringComparison.OrdinalIgnoreCase))
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "Name");
				string value3 = SPRequestParameterUtility.GetValue<string>(Page.Request, "Namespace");
				text2 = string.Format(CultureInfo.InvariantCulture, "CreateProfileFromEntityName(\"{0}\", \"{1}\");", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(value2),
					SPHttpUtility.EcmaScriptStringLiteralEncode(value3)
				});
			}
		}
		string text3 = string.Format(Thread.CurrentThread.CurrentUICulture, "\r\n        function _profilePagesRibbonInit()\r\n        {{\r\n                ExecuteOrDelayUntilScriptLoaded(_profilePagesAfterRibbonLoaded, 'SP.Ribbon.js');\r\n        }}\r\n        function _profilePagesAfterRibbonLoaded()\r\n        {{\r\n            try\r\n            {{\r\n                eval('Type.registerNamespace(\"ProfilePagesRibbon\");');\r\n                ProfilePagesRibbon.PageComponent = function ProfilePagesRibbon_PageComponent()\r\n                {{\r\n                    ProfilePagesRibbon.PageComponent.initializeBase(this);\r\n                }}\r\n            }}\r\n            catch(exception)\r\n            {{\r\n                return;\r\n            }}\r\n            ProfilePagesRibbon.PageComponent.prototype = \r\n            {{\r\n                init: function ProfilePagesRibbon_PageComponent$init(previousProvider) {{}},              \r\n                isFocusable: function ProfilePagesRibbon_PageComponent$isFocusable()\t{{ return false; }},\r\n                receiveFocus: function ProfilePagesRibbon_PageComponent$receiveFocus()\t{{ return true; }},\r\n                yieldFocus: function ProfilePagesRibbon_PageComponent$yieldFocus()      {{ return true; }},\r\n                getFocusedCommands: function ProfilePagesRibbon$getFocusedCommands()\t{{ return []; }},\r\n                getGlobalCommands: function ProfilePagesRibbon$getGlobalCommands()\t\t{{ return {4}; }},\r\n                canHandleCommand: function ProfilePagesRibbon$canHandleCommand(commandId)\r\n                {{\r\n                    var result = false;\r\n\r\n                    if (commandId == 'BDCAdminProfilePagesTabCreate')\r\n                    {{\r\n                        result = {2};\r\n                    }}\r\n                    else if ((commandId == 'BDCAdminProfilePagesTabSetHost') || (commandId == 'BDCAdminManageTabProfilePagesManagementGroup'))\r\n                    {{\r\n                        result = true;\r\n                    }}\r\n                    \r\n                    return result;\r\n                }},\r\n                handleCommand: function ProfilePagesRibbon$handleCommand(commandId, properties, sequence)\r\n                {{\r\n                    var result = false;\r\n\r\n                    if (commandId == 'BDCAdminProfilePagesTabCreate')\r\n                    {{\r\n                        {3}\r\n                        result = true;\r\n                    }}\r\n                    if (commandId == 'BDCAdminProfilePagesTabSetHost')\r\n                    {{\r\n                        ManageSetProfileHost();\r\n                        result = true;\r\n                    }}\r\n\r\n                    return result;\r\n                }}\r\n            }}\r\n\r\n            ProfilePagesRibbon.PageComponent.registerClass('ProfilePagesRibbon.PageComponent', CUI.Page.PageComponent);\r\n            SP.Ribbon.PageManager.get_instance().addPageComponent(new ProfilePagesRibbon.PageComponent());\r\n            SP.Ribbon.PageManager.get_instance().get_commandDispatcher().executeCommand(Commands.CommandIds.ApplicationStateChanged, null);\r\n        }}\r\n\r\n        if (_spBodyOnLoadCalled)\r\n            _profilePagesRibbonInit();\r\n        else if (_spBodyOnLoadFunctionNames != null)\r\n            _spBodyOnLoadFunctionNames.push('_profilePagesRibbonInit');\r\n\r\n        function ManageCreateProfile()\r\n        {{\r\n            var items = GetSelectedItems();\r\n            var displayName, entityName, entityNameSpace;\r\n            \r\n            if (selectedItemNumber == 0)\r\n            {{\r\n                alert(selectOneOrMoreItems);\r\n            }}\r\n            else\r\n            {{\r\n                var itemList = items.split(\",\");\r\n                var url = \"{0}\"\r\n                var i;\r\n                \r\n                for (i = 0; i < itemList.length; i++)\r\n                {{\r\n                    var item = itemList[i];\r\n                    \r\n                    entityName = document.getElementById(\"Name\"+item).value;\r\n                    entityNameSpace = document.getElementById(\"Namespace\"+item).value;\r\n\r\n                    if (i > 0)\r\n                    {{\r\n                        url += \"&\";\r\n                    }}\r\n                    \r\n                    url += \"EntityName\" + i + \"=\" + entityName;\r\n                    url += \"&EntityNS\" + i + \"=\" + entityNameSpace;\r\n                }}\r\n                \r\n                if (url.length > 1814)\r\n                {{\r\n                    if (confirm(\"{5}\"))\r\n                    {{\r\n                        OpenProfilePagesDialog(url);\r\n                    }}\r\n                }}\r\n                else\r\n                {{\r\n                    OpenProfilePagesDialog(url);\r\n                }}\r\n            }}\r\n        }}\r\n\r\n        function CreateProfileFromEntityName(entityName, entityNameSpace)\r\n        {{\r\n            var url = \"{0}EntityName0=\" + entityName + \"&EntityNS0=\" + entityNameSpace;\r\n\r\n            OpenProfilePagesDialog(url);\r\n        }}\r\n        \r\n        function CreateProfile(id)\r\n        {{\r\n            CreateProfileFromEntityName(document.getElementById(\"Name\"+id).value, document.getElementById(\"Namespace\"+id).value);\r\n        }}\r\n        \r\n        function ManageSetProfileHost()\r\n        {{\r\n            var url = \"{1}\";\r\n            \r\n            OpenProfilePagesDialog(url);\r\n        }}\r\n\r\n        function OpenProfilePagesDialog(url)\r\n        {{\r\n            var options = {{url: url, dialogReturnValueCallback: RefreshPage}};\r\n            SP.UI.ModalDialog.showModalDialog(options);\r\n        }}\r\n        ", stringBuilder.ToString(), stringBuilder2.ToString(), flag2 ? "true" : "false", text2, flag2 ? "['BDCAdminManageTabProfilePagesManagementGroup', 'BDCAdminProfilePagesTabCreate', 'BDCAdminProfilePagesTabSetHost']" : "['BDCAdminManageTabProfilePagesManagementGroup', 'BDCAdminProfilePagesTabSetHost']", SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString((LocStringId)14)));
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "ProfilePagesExtensionScript", text3);
	}

	private static bool ArrayContainsStringIgnoreCase(string[] array, string str)
	{
		bool result = false;
		foreach (string a in array)
		{
			if (string.Equals(a, str, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
