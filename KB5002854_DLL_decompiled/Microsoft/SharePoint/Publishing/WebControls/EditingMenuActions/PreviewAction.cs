using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PreviewAction : ConsoleAction
{
	[DataContract]
	internal class JsonMobileChannel
	{
		[DataMember]
		internal string alias;

		[DataMember]
		internal string name;
	}

	[DataContract]
	internal class JsonPreview
	{
		[DataMember]
		internal List<JsonMobileChannel> mobileChannels;

		[DataMember]
		internal string inputPagePreviewClientId;

		[DataMember]
		internal string previewFn;
	}

	private const string PreviewPagePostBackEventArgument = "previewPage";

	private const string InputPagePreviewClientId = "previewInChannelId";

	public override AuthoringStates RequiredStates => AuthoringStates.SaveConflictExistsFalse;

	public override SPBasePermissions UserRights => (SPBasePermissions)1;

	public override string NavigateUrl => "javascript:" + PreviewPostBack();

	public PreviewAction()
	{
		DisplayText = string.Format(CultureInfo.CurrentCulture, Resources.GetString("PreviewPage"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RaisePostBackEvent(string eventArgument)
	{
		//IL_015d: Expected O, but got Unknown
		try
		{
			if (!EnsureItemSavedIfEditMode(forceSave: false, eventArgument, "previewPage"))
			{
				return;
			}
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(ConsoleUtilities.PreviewUrl(SPAlternateUrl.ContextUri));
			if (Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileInUse)
			{
				string text2 = Page.Request.Form["previewInChannelId"];
				if (text2 != null)
				{
					string text3 = text;
					text = text3 + "&" + Microsoft.SharePoint.Publishing.Mobile.Constants.QueryStringAndCookieKey + "=" + text2;
				}
			}
			SPPageContentManager.RegisterHiddenField(Page, "consolePagePreviewAlreadyRun", "0");
			string text4 = "\nif (browseris.ie55up) {\n  var prevReadyState = '';\n  if (document.onreadystatechange != null)\n  {\n    prevReadyState = document.onreadystatechange;\n  }\n  document.onreadystatechange=fnConsoleLaunchPreviewWindow;\n  function fnConsoleLaunchPreviewWindow()\n  {\n     if (document.readyState==\"complete\")\n     {\n        if(prevReadyState != null && prevReadyState != '')\n        {\n            eval(prevReadyState);\n        }\n        if (document.forms['" + SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name) + "'].consolePagePreviewAlreadyRun.value != \"1\") {\n           window.top.open('" + text + "', '_blank');\n           document.forms['" + SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.Name) + "'].consolePagePreviewAlreadyRun.value = \"1\";\n        }\n     }\n  }\n} else {\n  window.top.open('" + text + "', '_blank');\n}";
			SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PreviewAction), "pagePreview", text4);
			ULS.SendTraceTag(929459575u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Console: Page previewed: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(929459576u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Console: Failed to preview page: {0}", ((Exception)(object)ex2).Message);
			ConsoleNode consoleNode = new ConsoleNode();
			ConsoleNode consoleNode2 = new ConsoleNode(consoleNode);
			consoleNode2.Action = new ExitWithoutSavingAction();
			consoleNode2.Action.ID = "previewPageErrorActionExitNoSave";
			consoleNode.ChildConsoleNodes.Add(consoleNode2);
			ShowError((Exception)(object)ex2, new ConsoleError(((Exception)(object)ex2).Message, consoleNode));
		}
		finally
		{
			CachedObjectFactoryUtils.FlushCurrentItemCachedState();
		}
	}

	internal string PreviewPostBack()
	{
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(PreviewAction), "singleRequest", "var g_previewRequested = false;");
		return "if(!g_previewRequested){g_previewRequested=true;" + Page.ClientScript.GetPostBackEventReference(this, "previewPage") + ";}";
	}

	public override string[] GetRibbonTabIdsWhereConsoleActionIsShown()
	{
		return new string[1] { "Ribbon.WikiPageTab" };
	}

	public override void RegisterClientData()
	{
		RegisterDefaultScript();
		JsonPreview jsonPreview = new JsonPreview();
		jsonPreview.previewFn = PreviewPostBack();
		if (Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileInUse)
		{
			SPPageContentManager.RegisterHiddenField(Page, "previewInChannelId", DeviceChannel.DefaultChannelAlias);
			jsonPreview.inputPagePreviewClientId = "previewInChannelId";
			jsonPreview.mobileChannels = new List<JsonMobileChannel>();
			CachedMobileChannelBase[] activeMobileChannels = CacheManagerFactory.GetManagerForContextSite().MobileCache.ActiveMobileChannels;
			for (int i = 0; i < activeMobileChannels.Length; i = checked(i + 1))
			{
				JsonMobileChannel jsonMobileChannel = new JsonMobileChannel();
				jsonMobileChannel.alias = activeMobileChannels[i].Alias;
				jsonMobileChannel.name = activeMobileChannels[i].Name;
				jsonPreview.mobileChannels.Add(jsonMobileChannel);
			}
		}
		jsonPreview.OutputJson(Page, "preview");
	}
}
