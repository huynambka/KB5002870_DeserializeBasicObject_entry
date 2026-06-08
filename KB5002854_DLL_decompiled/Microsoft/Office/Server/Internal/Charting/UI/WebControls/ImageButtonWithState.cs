using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ImageButtonWithState : WebControl, IPostBackEventHandler, INamingContainer
{
	public enum NState
	{
		On,
		Off
	}

	private HtmlImage _ImgButton = new HtmlImage();

	private HtmlInputHidden _HidState = new HtmlInputHidden();

	private Literal _LitJScript = new Literal();

	private string _ImageUrlFormatString = "{0}";

	private string _ImageOff = "out";

	private string _ImageOn = "on";

	private string _ImageOffOver = "onover";

	private string _ImageOnOver = "offover";

	private string _ImageDisabled = "dis";

	private string _DivClientId;

	private string _OnStateChangeJS;

	private bool _AutoPostBack = true;

	private bool _AutoTurnOff = true;

	public string ImageUrlFormatString
	{
		get
		{
			return _ImageUrlFormatString;
		}
		set
		{
			_ImageUrlFormatString = value;
		}
	}

	public string ImageOff
	{
		get
		{
			return _ImageOff;
		}
		set
		{
			_ImageOff = value;
		}
	}

	public string ImageOn
	{
		get
		{
			return _ImageOn;
		}
		set
		{
			_ImageOn = value;
		}
	}

	public string ImageOffOver
	{
		get
		{
			return _ImageOffOver;
		}
		set
		{
			_ImageOffOver = value;
		}
	}

	public string ImageOnOver
	{
		get
		{
			return _ImageOnOver;
		}
		set
		{
			_ImageOnOver = value;
		}
	}

	public string ImageDisabled
	{
		get
		{
			return _ImageDisabled;
		}
		set
		{
			_ImageDisabled = value;
		}
	}

	public string DivClientId
	{
		get
		{
			return _DivClientId;
		}
		set
		{
			_DivClientId = value;
		}
	}

	public string OnStateChangeJS
	{
		get
		{
			return _OnStateChangeJS;
		}
		set
		{
			_OnStateChangeJS = value;
		}
	}

	public NState State
	{
		get
		{
			if (_HidState.Value != "On" && _HidState.Value != "Off")
			{
				return NState.Off;
			}
			return (NState)Enum.Parse(typeof(NState), _HidState.Value);
		}
		set
		{
			_HidState.Value = value.ToString();
		}
	}

	public bool AutoPostBack
	{
		get
		{
			return _AutoPostBack;
		}
		set
		{
			_AutoPostBack = value;
		}
	}

	public bool AutoTurnOff
	{
		get
		{
			return _AutoTurnOff;
		}
		set
		{
			_AutoTurnOff = value;
		}
	}

	public event EventHandler StateChanged;

	protected virtual void OnStateChanged(EventArgs e)
	{
		if (this.StateChanged != null)
		{
			this.StateChanged(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		_ImgButton.ID = "imgButton";
		_HidState.ID = "hidState";
		_LitJScript.ID = "litJScript";
		_HidState.EnableViewState = false;
		_ImgButton.EnableViewState = false;
		_LitJScript.EnableViewState = false;
		Controls.Add(_ImgButton);
		Controls.Add(_HidState);
		Controls.Add(_LitJScript);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.ClientScript.RegisterClientScriptInclude("imageButtonWithState", Constant.Path.ContextLayoutsFolder + "/Chart/WebControls/Resources/ImageButtonWithState.js");
		Page.ClientScript.RegisterStartupScript(GetType(), "imageButtonWithStateStartUp_" + ClientID, string.Format(CultureInfo.InvariantCulture, "<script>{0}.Initialize();</script>", new object[1] { ClientID }));
		string text = ((_OnStateChangeJS == null) ? "" : _OnStateChangeJS.Replace("\"", "\\\""));
		string text2 = (_AutoPostBack ? Page.ClientScript.GetPostBackEventReference(this, "stateChanged").Replace("\"", "\\\"") : "");
		_LitJScript.Text = SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, "<script language=\"javascript\">\r\n\t\t\t\t\tvar {0} = new JImageButtonWithState(\"{1}\", \"{2}\", \"{3}\", \"{4}\", \"{5}\", \"{6}\", \"{7}\", \"{8}\", \"{9}\", \"{10}\", {11});\r\n\t\t\t\t</script>", ClientID, _ImgButton.ClientID, _HidState.ClientID, SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { _ImageOff })), SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { _ImageOn })), SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { _ImageOffOver })), SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { _ImageOnOver })), SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { _ImageDisabled })), SPHttpUtility.HtmlEncode(_DivClientId), SPHttpUtility.HtmlEncode(text), SPHttpUtility.HtmlEncode(text2), Enabled.ToString(CultureInfo.InvariantCulture).ToLower(CultureInfo.InvariantCulture)));
		_ImgButton.Src = string.Format(CultureInfo.InvariantCulture, _ImageUrlFormatString, new object[1] { (!Enabled) ? _ImageDisabled : ((State == NState.On) ? _ImageOn : _ImageOff) });
		_ImgButton.Attributes.Add("onclick", ClientID + ".Click()");
		_ImgButton.Attributes.Add("onmouseover", ClientID + ".MouseOver()");
		_ImgButton.Attributes.Add("onmouseout", ClientID + ".MouseOut()");
		if (_AutoTurnOff)
		{
			State = NState.Off;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaisePostBackEvent(string eventArgument)
	{
		OnStateChanged(EventArgs.Empty);
	}
}
