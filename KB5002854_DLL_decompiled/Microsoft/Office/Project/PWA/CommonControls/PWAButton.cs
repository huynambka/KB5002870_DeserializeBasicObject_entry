using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultEvent("Click")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PWAButton : WebControl, IPostBackDataHandler, IPostBackEventHandler
{
	private static readonly object EventClick = new object();

	private bool _causesValidation;

	private string _CSSClass;

	private string _CSSClassDisabled;

	private string _CSSClassImage;

	private string _commandName;

	private string _eventArgument;

	private string _clientClick;

	private string _imageUrl;

	private string _text;

	private string _alt;

	private bool _newwindow;

	private bool _useCallback;

	public bool CausesValidation
	{
		get
		{
			return _causesValidation;
		}
		set
		{
			_causesValidation = value;
		}
	}

	public string CSSClassImage
	{
		get
		{
			return _CSSClassImage;
		}
		set
		{
			_CSSClassImage = value;
		}
	}

	public override string CssClass
	{
		get
		{
			return _CSSClass;
		}
		set
		{
			_CSSClass = value;
		}
	}

	public string CssClassDisabled
	{
		get
		{
			return _CSSClassDisabled;
		}
		set
		{
			_CSSClassDisabled = value;
		}
	}

	public string CommandName
	{
		get
		{
			return _commandName;
		}
		set
		{
			_commandName = value;
		}
	}

	public string EventArgument
	{
		get
		{
			return _eventArgument;
		}
		set
		{
			_eventArgument = value;
		}
	}

	public string OnClientClick
	{
		get
		{
			return _clientClick;
		}
		set
		{
			_clientClick = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return _imageUrl;
		}
		set
		{
			_imageUrl = value;
		}
	}

	public string Text
	{
		get
		{
			return _text;
		}
		set
		{
			_text = value;
		}
	}

	public string Alt
	{
		get
		{
			return _alt;
		}
		set
		{
			_alt = value;
			if (_alt == null)
			{
				_alt = string.Empty;
			}
		}
	}

	public bool NewWindow
	{
		get
		{
			return _newwindow;
		}
		set
		{
			_newwindow = value;
		}
	}

	public bool UseCallback
	{
		get
		{
			return _useCallback;
		}
		set
		{
			_useCallback = value;
		}
	}

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Button;

	public event CommandEventHandler Click
	{
		add
		{
			base.Events.AddHandler(EventClick, value);
		}
		remove
		{
			base.Events.RemoveHandler(EventClick, value);
		}
	}

	public PWAButton()
	{
		_causesValidation = true;
		_CSSClass = string.Empty;
		_CSSClassDisabled = string.Empty;
		_CSSClassImage = string.Empty;
		_commandName = string.Empty;
		_eventArgument = string.Empty;
		_clientClick = string.Empty;
		_imageUrl = string.Empty;
		_text = string.Empty;
		_alt = string.Empty;
		_newwindow = false;
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (_imageUrl.Length > 0)
		{
			Image image = new Image();
			image.ImageUrl = _imageUrl;
			image.AlternateText = _alt;
			image.CssClass = _CSSClassImage;
			image.Style[HtmlTextWriterStyle.VerticalAlign] = "middle";
			Controls.Add(image);
		}
		if (_alt.Length > 0)
		{
			base.Attributes.Add("title", _alt);
		}
		if (UseCallback)
		{
			string callbackScriptReference = CallbackScriptManager.GetCallbackScriptReference(this, EventArgument);
			base.Attributes.Add("onclick", string.Format(CultureInfo.InvariantCulture, "{0};{1}; return false;", new object[2] { _clientClick, callbackScriptReference }));
		}
		else
		{
			Page.RegisterRequiresPostBack(this);
			Page.ClientScript.GetPostBackEventReference(this, string.Empty);
			if (_newwindow)
			{
				base.Attributes.Add("onclick", PJUtility.FormatString("PJ_PostbackInNewWindow('{0}');", NamingContainer.UniqueID + '$' + ID));
			}
			else if (_clientClick.Length > 0)
			{
				base.Attributes.Add("onclick", "var __ret =" + _clientClick + "; if (!__ret){return false;} else {" + Page.ClientScript.GetPostBackEventReference(this, "") + ";}");
			}
			else if (base.Attributes["onclick"] == null)
			{
				base.Attributes.Add("onclick", Page.ClientScript.GetPostBackEventReference(this, EventArgument));
			}
		}
		if (!Enabled)
		{
			base.Attributes.Add("disabled", "true");
			base.Attributes.Add("class", (_CSSClassDisabled != string.Empty) ? _CSSClassDisabled : (_CSSClass + "Disabled"));
		}
		else
		{
			base.Attributes.Remove("disabled");
			base.Attributes.Add("class", _CSSClass);
		}
		if (!string.IsNullOrEmpty(_text))
		{
			Label label = new Label();
			label.Text = _text;
			label.Style[HtmlTextWriterStyle.VerticalAlign] = "middle";
			Controls.Add(label);
		}
		base.OnPreRender(e);
	}

	protected virtual void OnClick(CommandEventArgs e)
	{
		((CommandEventHandler)base.Events[EventClick])?.Invoke(this, e);
	}

	public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
	{
		return false;
	}

	public void RaisePostDataChangedEvent()
	{
	}

	public void RaisePostBackEvent(string eventArgument)
	{
		if (_causesValidation)
		{
			Page.Validate();
		}
		OnClick(new CommandEventArgs(CommandName, eventArgument));
	}
}
