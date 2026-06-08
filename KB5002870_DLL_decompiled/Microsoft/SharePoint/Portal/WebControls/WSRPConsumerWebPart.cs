using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("Text")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:WSRPConsumerWebPart runat=server></{0}:WSRPConsumerWebPart>")]
[XmlRoot(Namespace = "Microsoft.SharePoint.Portal.WebControls")]
public class WSRPConsumerWebPart : WebPart, IDesignTimeHtmlProvider
{
	private const string defaultStringValue = "";

	private const string PageSubmitScriptName = "OnWSRPPageSubmit";

	private const string IFrameResizeScriptName = "WSRPIFrameResize";

	private const string FormSubmitStatementKey = "WSRPFormSubmit";

	private const string PageSubmitScript = "\r\n             function OnWSRPPageSubmit()\r\n             {\r\n                  var iframe;\r\n                  for(var i=0;i<window.frames.length;i++)\r\n                  {\r\n                     try\r\n                     {\r\n                           if (window.frames[i].name.indexOf('WSRPIFrame_')==0)\r\n                           {\r\n\r\n                                iframe=window.frames[i];\r\n                                var elems = iframe.document.getElementsByTagName('input');\r\n                                var pageForm = document.forms[0];\r\n                                if (elems != null)\r\n                                {\r\n                                    for (var j=0;j<elems.length;j++)\r\n                                    {\r\n                                        if (elems[j].type=='hidden')\r\n                                        {\r\n                                            var e = elems[j].cloneNode(true);\r\n                                            pageForm.insertAdjacentElement('afterBegin', e); \r\n                                        }                                   \r\n                                                                       \r\n                                    }                        \r\n                                }   \r\n                           }\r\n                    }\r\n                    catch(ex)\r\n                    {\r\n                    }\r\n                  }      \r\n             }\r\n\r\n        ";

	private const string IFrameResizeScript = "\r\n             function WSRPIFrameResize(iframeId,divId)\r\n             {                \r\n                 var div = document.getElementById(divId);\r\n                 if (div != null)\r\n                 {                    \r\n                    var parent = (div.parentNode)?div.parentNode:div.parentElement;\r\n                    parent.removeChild(div);\r\n                 }\r\n                 var iframe = document.getElementById(iframeId);\r\n                 if (iframe != null)\r\n                 {\r\n                    iframe.style.height = \r\n                        iframe.contentWindow.document.body.scrollHeight+'px';\r\n                    iframe.style.width = \r\n                        iframe.contentWindow.document.body.scrollWidth+'px';\r\n    \r\n                 }\r\n\r\n             }\r\n        ";

	private bool isDirty;

	private string producerName;

	private string portletTitle;

	private string markupLocation;

	private string portletHandle;

	private string portletState;

	private string registrationHandle;

	private string registrationState;

	private string savedPortlets;

	private bool isAnonymous = true;

	private string currentPortletHandle;

	private string currentPortletState;

	private string mode;

	[Browsable(false)]
	[DefaultValue(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsDirty
	{
		get
		{
			return isDirty;
		}
		set
		{
			isDirty = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(true)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool IsAnonymous
	{
		get
		{
			return isAnonymous;
		}
		set
		{
			isAnonymous = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ProducerName
	{
		get
		{
			return producerName;
		}
		set
		{
			producerName = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PortletTitle
	{
		get
		{
			return portletTitle;
		}
		set
		{
			portletTitle = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SavedPortlets
	{
		get
		{
			return savedPortlets;
		}
		set
		{
			savedPortlets = value;
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string MarkupLocation
	{
		get
		{
			return markupLocation;
		}
		set
		{
			markupLocation = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string RegistrationHandle
	{
		get
		{
			return registrationHandle;
		}
		set
		{
			registrationHandle = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string RegistrationState
	{
		get
		{
			return registrationState;
		}
		set
		{
			registrationState = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PortletHandle
	{
		get
		{
			return portletHandle;
		}
		set
		{
			portletHandle = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string PortletState
	{
		get
		{
			return portletState;
		}
		set
		{
			portletState = value;
		}
	}

	private string PortletMode
	{
		get
		{
			if (mode == null)
			{
				mode = (((WebPart)this).BrowserDesignMode ? "wsrp:edit" : "wsrp:view");
			}
			return mode;
		}
		set
		{
			mode = value;
		}
	}

	private string QualifiedName => ((Control)(object)this).ID.Replace(":", "_");

	private string WindowDisplayState
	{
		get
		{
			if (((Part)(object)this).ChromeState != PartChromeState.Minimized)
			{
				return "wsrp:normal";
			}
			return "wsrp:minimized";
		}
	}

	private string CurrentPortletHandle
	{
		get
		{
			if (currentPortletHandle == null)
			{
				string text = WSRPUtility.Format("{0}{1}{2}", "WSRPPortletHandle", "_", QualifiedName);
				if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1) != null)
				{
					currentPortletHandle = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1);
				}
				else
				{
					currentPortletHandle = PortletHandle;
				}
			}
			return currentPortletHandle;
		}
		set
		{
			currentPortletHandle = value;
		}
	}

	private string CurrentPortletState
	{
		get
		{
			if (currentPortletState == null)
			{
				string text = WSRPUtility.Format("{0}{1}{2}", "WSRPPortletState", "_", QualifiedName);
				if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1) != null)
				{
					currentPortletState = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1);
				}
				else
				{
					currentPortletState = PortletState;
				}
			}
			return currentPortletState;
		}
		set
		{
			currentPortletState = value;
		}
	}

	private string SessionID
	{
		get
		{
			string text = WSRPUtility.Format("{0}_{1}", "WSRPSessionId", QualifiedName);
			return SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1);
		}
	}

	private string SessionExpiry
	{
		get
		{
			string text = WSRPUtility.Format("{0}_{1}", "WSRPSessionExpiry", QualifiedName);
			return SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, text, (SPRequestParameterSource)1);
		}
	}

	public WSRPConsumerWebPart()
	{
		((Control)this).PreRender += WebPartPreRender;
	}

	private void WebPartPreRender(object sender, EventArgs e)
	{
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, "OnWSRPPageSubmit"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "OnWSRPPageSubmit", "\r\n             function OnWSRPPageSubmit()\r\n             {\r\n                  var iframe;\r\n                  for(var i=0;i<window.frames.length;i++)\r\n                  {\r\n                     try\r\n                     {\r\n                           if (window.frames[i].name.indexOf('WSRPIFrame_')==0)\r\n                           {\r\n\r\n                                iframe=window.frames[i];\r\n                                var elems = iframe.document.getElementsByTagName('input');\r\n                                var pageForm = document.forms[0];\r\n                                if (elems != null)\r\n                                {\r\n                                    for (var j=0;j<elems.length;j++)\r\n                                    {\r\n                                        if (elems[j].type=='hidden')\r\n                                        {\r\n                                            var e = elems[j].cloneNode(true);\r\n                                            pageForm.insertAdjacentElement('afterBegin', e); \r\n                                        }                                   \r\n                                                                       \r\n                                    }                        \r\n                                }   \r\n                           }\r\n                    }\r\n                    catch(ex)\r\n                    {\r\n                    }\r\n                  }      \r\n             }\r\n\r\n        ");
		}
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, "WSRPIFrameResize"))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "WSRPIFrameResize", "\r\n             function WSRPIFrameResize(iframeId,divId)\r\n             {                \r\n                 var div = document.getElementById(divId);\r\n                 if (div != null)\r\n                 {                    \r\n                    var parent = (div.parentNode)?div.parentNode:div.parentElement;\r\n                    parent.removeChild(div);\r\n                 }\r\n                 var iframe = document.getElementById(iframeId);\r\n                 if (iframe != null)\r\n                 {\r\n                    iframe.style.height = \r\n                        iframe.contentWindow.document.body.scrollHeight+'px';\r\n                    iframe.style.width = \r\n                        iframe.contentWindow.document.body.scrollWidth+'px';\r\n    \r\n                 }\r\n\r\n             }\r\n        ");
		}
		if (!SPPageContentManager.IsOnSubmitStatementRegistered(((Control)(object)this).Page, "WSRPFormSubmit"))
		{
			SPPageContentManager.RegisterOnSubmitStatement(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "WSRPFormSubmit", WSRPUtility.Format("{0}();", "OnWSRPPageSubmit"));
		}
	}

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static void RegisterDataPoints()
	{
		if (IsWSRPInSKU())
		{
			SQM.SetDpValue(SQMDP.DATAID_WSRPPRODUCERS, WSRPConfigurationToolPart.ProducerCount);
		}
	}

	private static bool IsWSRPInSKU()
	{
		return BdcSQMLogger.IsBDCInSKU();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (IsConfigured())
		{
			ResetIfRequired();
			PopulateDisplayControls();
			((Control)(object)this).RenderChildren(output);
		}
		else
		{
			RenderMessage(ConstructConfigurationErrorMessage(), output, MessageKind.Informative, encode: false);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[4]
		{
			new WSRPConfigurationToolPart(),
			new WSRPUserIdentityToolPart(),
			(ToolPart)new WebPartToolPart(),
			(ToolPart)new CustomPropertyToolPart()
		};
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void CreateWebPartMenu()
	{
		((WebPart)this).CreateWebPartMenu();
		if (IsConfigured())
		{
			AddWebPartMenu(WSRPDisplayStrings.HelpMenuText, HelpMenuItemClicked);
			AddWebPartMenu(WSRPDisplayStrings.PreviewMenuText, PreviewMenuItemClicked);
			AddWebPartMenu(WSRPDisplayStrings.ViewMenuText, ViewMenuItemClicked);
			if (((WebPart)this).BrowserDesignMode)
			{
				AddWebPartMenu(WSRPDisplayStrings.SavePortletMenuText, SaveMenuItemClicked);
			}
		}
	}

	private void SaveMenuItemClicked(object sender, EventArgs args)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PortletHandle = CurrentPortletHandle;
		PortletState = CurrentPortletState;
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(((Control)(object)this).Page);
		SPWebPartManager val = (SPWebPartManager)(object)((currentWebPartManager is SPWebPartManager) ? currentWebPartManager : null);
		if (val != null && (int)val.GetPermissions((WebPart)(object)this) == 0)
		{
			((WebPart)this).SaveProperties = true;
		}
	}

	private void HelpMenuItemClicked(object sender, EventArgs args)
	{
		PortletMode = "wsrp:help";
	}

	private void PreviewMenuItemClicked(object sender, EventArgs args)
	{
		PortletMode = "wsrp:preview";
	}

	private void ViewMenuItemClicked(object sender, EventArgs args)
	{
		PortletMode = (((WebPart)this).BrowserDesignMode ? "wsrp:edit" : "wsrp:view");
	}

	private bool IsConfigured()
	{
		if (string.IsNullOrEmpty(ProducerName) || string.IsNullOrEmpty(MarkupLocation) || string.IsNullOrEmpty(PortletHandle))
		{
			return false;
		}
		Dictionary<string, WSRPProducer> producers = WSRPConfigurationToolPart.Producers;
		if (producers.ContainsKey(ProducerName))
		{
			WSRPProducer wSRPProducer = producers[ProducerName];
			return string.Equals(MarkupLocation, wSRPProducer.MarkupUrl, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private void ResetIfRequired()
	{
		if (IsDirty)
		{
			CurrentPortletHandle = PortletHandle;
			PortletState = null;
			CurrentPortletState = null;
			IsDirty = false;
			((WebPart)this).SaveProperties = true;
		}
	}

	private void AddWebPartMenu(string displayText, EventHandler onClickHandler)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		string text = WSRPUtility.Format("{0}{1}{2}", QualifiedName, "_", displayText);
		MenuItem val = new MenuItem(displayText, text, onClickHandler);
		((WebPart)this).WebPartMenu.MenuItems.Add(val);
	}

	private void PopulateDisplayControls()
	{
		string text = WSRPUtility.Format("{0}{1}{2}", "WSRPPlaceHolderDiv", "_", QualifiedName);
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl(HtmlConstants.Div);
		htmlGenericControl.Attributes.Add(HtmlConstants.Id, text);
		htmlGenericControl.Attributes.Add(HtmlConstants.Align, HtmlConstants.Center);
		((Control)(object)this).Controls.Add(htmlGenericControl);
		htmlGenericControl.Controls.Add(new LiteralControl(HtmlConstants.BRTag));
		string text2 = WSRPUtility.ConstructMessage(WSRPDisplayStrings.WebPartLoadInProgress);
		htmlGenericControl.Controls.Add(new LiteralControl(text2));
		htmlGenericControl.Controls.Add(new LiteralControl(HtmlConstants.BRTag));
		string resourceFileUrl = ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, "CRPERSPC.GIF");
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl(HtmlConstants.Img);
		htmlGenericControl2.Attributes.Add(HtmlConstants.Src, resourceFileUrl);
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		htmlGenericControl.Controls.Add(new LiteralControl(HtmlConstants.BRTag));
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl(HtmlConstants.Div);
		((Control)(object)this).Controls.Add(htmlGenericControl3);
		string text3 = WSRPUtility.Format("{0}{1}{2}", "WSRPIFrame", "_", QualifiedName);
		string url = ResourceFilePath.LayoutsPageUrlWithSubWeb("WSRPMarkupProxy.aspx");
		url = WSRPUtility.GetMappedUrl(url);
		HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl(HtmlConstants.IFrame);
		htmlGenericControl4.Attributes.Add(HtmlConstants.Width, "100%");
		_ = ((WebPart)this).BrowserDesignMode;
		htmlGenericControl4.Attributes.Add(HtmlConstants.Src, WSRPUtility.Format("{0}?{1}", url, BuildQueryString()));
		htmlGenericControl4.Attributes.Add(HtmlConstants.Id, text3);
		htmlGenericControl4.Attributes.Add(HtmlConstants.Name, text3);
		htmlGenericControl4.Attributes.Add(HtmlConstants.FrameBorder, "0");
		htmlGenericControl4.Attributes.Add(HtmlConstants.Scrolling, "no");
		htmlGenericControl4.Attributes.Add(HtmlConstants.OnLoad, WSRPUtility.Format("{0}('{1}','{2}');", "WSRPIFrameResize", text3, text));
		htmlGenericControl3.Controls.Add(htmlGenericControl4);
	}

	private string BuildQueryString()
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		if (!string.IsNullOrEmpty(ProducerName))
		{
			stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPProducer", ProducerName));
		}
		if (SessionID != null)
		{
			stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPSessionId", SessionID));
		}
		if (SessionExpiry != null)
		{
			stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPSessionExpiry", SessionExpiry));
		}
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPPortletHandle", CurrentPortletHandle));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPPortletState", CurrentPortletState));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPRegistrationHandle", RegistrationHandle));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPRegistrationState", RegistrationState));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPMode", PortletMode));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPWindowState", WindowDisplayState));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}&", "WSRPQualifiedName", QualifiedName));
		stringBuilder.Append(WSRPUtility.Format("{0}={1}", "WSRPIsAnonymous", IsAnonymous.ToString()));
		return stringBuilder.ToString();
	}

	private string GetEditWebPartLink()
	{
		return string.Format(CultureInfo.CurrentCulture, WSRPDisplayStrings.SelectPortletServer, new object[1] { ToolPane.GetShowToolPaneEvent((WebPart)(object)this, WebPartManager.EditDisplayMode) });
	}

	private void RenderMessage(string message, HtmlTextWriter writer, MessageKind messageKind, bool encode)
	{
		if (writer != null && !string.IsNullOrEmpty(message))
		{
			MessagePanel messagePanel = new MessagePanel();
			messagePanel.SuppressNonErrorMessagesInViewMode = false;
			((Control)(object)this).Controls.Add(messagePanel);
			messagePanel.AddMessage(messageKind, encode, message);
			messagePanel.RenderControl(writer);
			((Control)(object)this).Controls.Remove(messagePanel);
		}
	}

	private string ConstructConfigurationErrorMessage()
	{
		string result = WSRPDisplayStrings.ConfigurationError;
		if (((WebPart)this).Zone != null || ((WebPart)this).BrowserDesignMode)
		{
			result = GetEditWebPartLink();
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		if (!IsConfigured())
		{
			return ConstructConfigurationErrorMessage();
		}
		return StringResourceManager.GetString((LocStringId)6512);
	}
}
