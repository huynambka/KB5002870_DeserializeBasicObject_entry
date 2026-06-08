using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ScriptDescriptorComponentType("AjaxControlToolkit.PopupControlBehavior")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[TargetControlType(typeof(Control))]
public sealed class PopupControlExtender : ExtenderControlBase
{
	private bool _shouldClose;

	private string _closeString;

	private Page _proxyForCurrentPopup;

	private EventHandler _pagePreRenderHandler;

	[DefaultValue("")]
	[ExtenderControlProperty]
	[IDReferenceProperty(typeof(WebControl))]
	[RequiredProperty]
	public string PopupControlID
	{
		get
		{
			return GetPropertyValue("PopupControlID", "");
		}
		set
		{
			SetPropertyValue("PopupControlID", value);
		}
	}

	[DefaultValue("")]
	[ExtenderControlProperty]
	public string PopupShowingScript
	{
		get
		{
			return GetPropertyValue("PopupShowingScript", "");
		}
		set
		{
			SetPropertyValue("PopupShowingScript", value);
		}
	}

	[DefaultValue("")]
	[ExtenderControlProperty]
	public string PopupHiddenScript
	{
		get
		{
			return GetPropertyValue("PopupHiddenScript", "");
		}
		set
		{
			SetPropertyValue("PopupHiddenScript", value);
		}
	}

	[DefaultValue(0)]
	[ExtenderControlProperty]
	public int HoverDelay
	{
		get
		{
			return GetPropertyValue("HoverDelay", 0);
		}
		set
		{
			SetPropertyValue("HoverDelay", value);
		}
	}

	[DefaultValue(0)]
	[ExtenderControlProperty]
	public int UnhoverDelay
	{
		get
		{
			return GetPropertyValue("UnhoverDelay", 0);
		}
		set
		{
			SetPropertyValue("UnhoverDelay", value);
		}
	}

	public PopupControlExtender()
	{
	}

	private PopupControlExtender(Page page)
	{
		_proxyForCurrentPopup = page;
		_pagePreRenderHandler = Page_PreRender;
		_proxyForCurrentPopup.PreRender += _pagePreRenderHandler;
	}

	public static PopupControlExtender GetProxyForCurrentPopup(Page page)
	{
		return new PopupControlExtender(page);
	}

	public void Cancel()
	{
		_closeString = "$$CANCEL$$";
		_shouldClose = true;
	}

	public void Commit(string result)
	{
		_closeString = result;
		_shouldClose = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ScriptLink.RegisterScriptAfterUI(Page, "ajaxtoolkit.js", false);
		if (_pagePreRenderHandler == null)
		{
			_pagePreRenderHandler = Page_PreRender;
			Page.PreRender += _pagePreRenderHandler;
		}
	}

	private void Page_PreRender(object sender, EventArgs e)
	{
		if (_shouldClose)
		{
			Close(_closeString);
		}
	}

	private void Close(string result)
	{
		if (_proxyForCurrentPopup == null)
		{
			ScriptManager.GetCurrent(Page).RegisterDataItem(base.TargetControl, result);
			return;
		}
		LiteralControl literalControl = new LiteralControl();
		literalControl.ID = "_PopupControl_Proxy_ID_";
		_proxyForCurrentPopup.Controls.Add(literalControl);
		ScriptManager.GetCurrent(_proxyForCurrentPopup).RegisterDataItem(literalControl, result);
	}
}
