using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ToolBarButton : UserControl, IPostBackEventHandler
{
	private ITemplate _Template_Control;

	protected PlaceHolder PlaceHolderImage;

	protected HtmlAnchor LinkImage;

	protected Image ImageOfButton;

	protected PlaceHolder PlaceHolderControl;

	protected HtmlAnchor LinkText;

	private static readonly object s_EventClick = new object();

	private static readonly object s_EventCommand = new object();

	public string Text
	{
		get
		{
			if (ViewState["Text"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}

	public string ToolTip
	{
		get
		{
			if (ViewState["ToolTip"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["ToolTip"] = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			if (ViewState["ImageUrl"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				throw new ArgumentException();
			}
			ViewState["ImageUrl"] = value;
		}
	}

	public string NavigateUrl
	{
		get
		{
			if (ViewState["NavigateUrl"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["NavigateUrl"] = value;
		}
	}

	public string Padding
	{
		get
		{
			if (ViewState["Padding"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Padding"] = value;
		}
	}

	public string AccessKey
	{
		get
		{
			if (ViewState["AccessKey"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["AccessKey"] = value;
		}
	}

	public string OnClientClick
	{
		get
		{
			if (ViewState["OnClientClick"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["OnClientClick"] = value;
		}
	}

	public string CommandName
	{
		get
		{
			string text = (string)ViewState["CommandName"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["CommandName"] = value;
		}
	}

	public string CommandArgument
	{
		get
		{
			string text = (string)ViewState["CommandArgument"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["CommandArgument"] = value;
		}
	}

	public string QueryStringParametersToInclude
	{
		get
		{
			string text = (string)ViewState["QueryStringParametersToInclude"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["QueryStringParametersToInclude"] = value;
		}
	}

	public string RequiredQueryStringParametersToInclude
	{
		get
		{
			string text = (string)ViewState["RequiredQueryStringParametersToInclude"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["RequiredQueryStringParametersToInclude"] = value;
		}
	}

	public bool ToggleOn
	{
		get
		{
			object obj = ViewState["ToggleOn"];
			return obj != null && (bool)obj;
		}
		set
		{
			ViewState["ToggleOn"] = value;
		}
	}

	public short TabIndex
	{
		get
		{
			object obj = ViewState["TabIndex"];
			return (short)((obj != null) ? ((short)obj) : 0);
		}
		set
		{
			ViewState["TabIndex"] = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Control
	{
		get
		{
			return _Template_Control;
		}
		set
		{
			_Template_Control = value;
		}
	}

	public event EventHandler Click
	{
		add
		{
			base.Events.AddHandler(s_EventClick, value);
		}
		remove
		{
			base.Events.RemoveHandler(s_EventClick, value);
		}
	}

	public event CommandEventHandler Command
	{
		add
		{
			base.Events.AddHandler(s_EventCommand, value);
		}
		remove
		{
			base.Events.RemoveHandler(s_EventCommand, value);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Control != null)
		{
			PlaceHolderControl.Controls.Clear();
			Template_Control.InstantiateIn(PlaceHolderControl);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (string.IsNullOrEmpty(ImageUrl))
		{
			PlaceHolderImage.Visible = false;
		}
		else
		{
			ImageOfButton.ImageUrl = SPHttpUtility.UrlPathEncode(ImageUrl, allowHashParameter: false);
		}
		LinkText.Attributes["rel"] = base.Attributes["rel"];
		LinkImage.Attributes["rel"] = base.Attributes["rel"];
		LinkText.InnerHtml = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Text);
		if (!string.IsNullOrEmpty(ToolTip))
		{
			LinkText.Attributes["title"] = SPHttpUtility.NoEncode(ToolTip);
			LinkImage.Attributes["title"] = SPHttpUtility.NoEncode(ToolTip);
			ImageOfButton.AlternateText = SPHttpUtility.NoEncode(ToolTip);
		}
		else
		{
			LinkImage.Attributes["title"] = SPHttpUtility.NoEncode(Text);
			ImageOfButton.AlternateText = SPHttpUtility.NoEncode(Text);
		}
		string[] array = RequiredQueryStringParametersToInclude.Split(';');
		foreach (string text in array)
		{
			if (text.Length > 0 && SPRequestParameterUtility.GetValue<string>(base.Request, text) == null)
			{
				Visible = false;
				break;
			}
		}
		SetNavigateUrlOnControls();
		if (!string.IsNullOrEmpty(OnClientClick))
		{
			LinkText.Attributes["onclick"] = SPHttpUtility.NoEncode(OnClientClick);
			LinkImage.Attributes["onclick"] = SPHttpUtility.NoEncode(OnClientClick);
		}
		if (!string.IsNullOrEmpty(AccessKey))
		{
			LinkText.Attributes["accesskey"] = SPHttpUtility.NoEncode(AccessKey);
		}
		if (ViewState["TabIndex"] != null)
		{
			LinkText.Attributes["tabindex"] = TabIndex.ToString(CultureInfo.InvariantCulture);
			LinkImage.Attributes["tabindex"] = TabIndex.ToString(CultureInfo.InvariantCulture);
		}
	}

	private void SetNavigateUrlOnControls()
	{
		EventHandler eventHandler = (EventHandler)base.Events[s_EventClick];
		if (eventHandler != null)
		{
			LinkImage.HRef = "javascript:" + SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, string.Empty));
			LinkText.HRef = "javascript:" + SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, string.Empty));
			NavigateUrl = "javascript:" + SPHttpUtility.NoEncode(Page.ClientScript.GetPostBackEventReference(this, string.Empty));
			return;
		}
		List<string> list = new List<string>();
		string[] array = RequiredQueryStringParametersToInclude.Split(';');
		foreach (string text in array)
		{
			if (text.Length > 0 && !list.Contains(text))
			{
				list.Add(text);
			}
		}
		string[] array2 = QueryStringParametersToInclude.Split(';');
		foreach (string text2 in array2)
		{
			if (text2.Length > 0 && !list.Contains(text2))
			{
				list.Add(text2);
			}
		}
		string text3 = NavigateUrl;
		if (!string.IsNullOrEmpty(text3) && !SPUtility.StsStartsWith(text3, "/") && text3.IndexOf(":") < 0 && !string.IsNullOrEmpty(SPUtility.OriginalServerRelativeRequestUrl))
		{
			string text4 = SPUtility.OriginalServerRelativeRequestUrl;
			int num = text4.IndexOf('?');
			if (num < 0)
			{
				num = text4.IndexOf('#');
			}
			if (num >= 0)
			{
				text4 = text4.Substring(0, num);
			}
			num = text4.LastIndexOf('/');
			if (num >= 0)
			{
				text4 = text4.Substring(0, num);
			}
			text4 = SPHttpUtility.UrlPathEncode(text4, allowHashParameter: false);
			text3 = text4 + "/" + text3;
		}
		text3 = SPUtilityInternal.AppendQueryParametersToUrl(text3, list, base.Request.QueryString);
		LinkText.HRef = SPHttpUtility.HtmlEncode(text3);
		LinkImage.HRef = SPHttpUtility.HtmlEncode(text3);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		OnClick(new EventArgs());
		OnCommand(new CommandEventArgs(CommandName, CommandArgument));
	}

	protected virtual void OnClick(EventArgs e)
	{
		((EventHandler)base.Events[s_EventClick])?.Invoke(this, e);
	}

	protected virtual void OnCommand(CommandEventArgs e)
	{
		((CommandEventHandler)base.Events[s_EventCommand])?.Invoke(this, e);
		RaiseBubbleEvent(this, e);
	}
}
