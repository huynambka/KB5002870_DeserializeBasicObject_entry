using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ToolbarButton : ToolbarObject, ICommandObject, IPWAPartChild
{
	public enum TriState
	{
		None,
		Unselected,
		Selected,
		Mixed
	}

	private static readonly object _Click = new object();

	protected string _Image;

	protected string _ImageAlt;

	protected string _CssClassImage;

	protected TriState _TriStatus;

	protected string _clientClick;

	protected string _commandName;

	protected string _eventArgument;

	protected bool _newwindow;

	protected bool _useCallback;

	protected PWAButton _Button;

	private PWAPart _pwaPart;

	private string _CommandId;

	public string Image
	{
		get
		{
			return _Image;
		}
		set
		{
			_Image = value;
		}
	}

	public string ImageAlt
	{
		get
		{
			return _ImageAlt;
		}
		set
		{
			_ImageAlt = value;
		}
	}

	public string CssClassImage
	{
		get
		{
			return _CssClassImage;
		}
		set
		{
			_CssClassImage = value;
		}
	}

	public TriState TriStatus
	{
		get
		{
			return _TriStatus;
		}
		set
		{
			_TriStatus = value;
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
			if (_Button != null)
			{
				_Button.OnClientClick = value;
			}
			_clientClick = value;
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
			if (_Button != null)
			{
				_Button.EventArgument = value;
			}
			_eventArgument = value;
		}
	}

	public override string ControlID => _Button.ClientID;

	public string ClientId => _Button.ClientID;

	public override Control UIControl => _Button;

	public override bool Enabled
	{
		get
		{
			return base.Enabled;
		}
		set
		{
			if (_Button != null)
			{
				_Button.Enabled = value;
			}
			base.Enabled = value;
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

	public PWAPart PwaPart
	{
		get
		{
			return _pwaPart;
		}
		set
		{
			_pwaPart = value;
			if (_CommandId != null)
			{
				_pwaPart.CommandHandlers[_CommandId].AppendItem(this);
			}
		}
	}

	public string ClientWrapperClass => "PJ.Utility.ToolbarCommandInterface";

	public string ExecuteCommand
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

	public string IconSrc
	{
		get
		{
			return _Image;
		}
		set
		{
			_Image = value;
		}
	}

	public string CommandId
	{
		get
		{
			return _CommandId;
		}
		set
		{
			if (PwaPart != null)
			{
				if (_CommandId != null)
				{
					PwaPart.CommandHandlers[_CommandId].RemoveItem(this);
				}
				PwaPart.CommandHandlers[value].AppendItem(this);
			}
			_CommandId = value;
		}
	}

	public event CommandEventHandler ServerClick
	{
		add
		{
			base.Events.AddHandler(_Click, value);
		}
		remove
		{
			base.Events.RemoveHandler(_Click, value);
		}
	}

	public ToolbarButton()
	{
		Text = null;
		_CssClassImage = "ToolbarButtonImage";
		_TriStatus = TriState.None;
	}

	public ToolbarButton(string sID, string sText, string sTitle, string sAccessKey, string sImage, string sImageAlt, string sCSSStyle, bool fDisplayState, bool fEnabledState, TriState eTriStatus, bool isReadOnlySafe = false)
		: base(sID, sText, sTitle, sAccessKey, sCSSStyle, Unit.Empty, fDisplayState, fEnabledState, isReadOnlySafe)
	{
		_Image = sImage;
		_ImageAlt = ((sImageAlt == null) ? _Title : sImageAlt);
		_TriStatus = eTriStatus;
		_CssClassImage = "ToolbarButtonImage";
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		_Button = new PWAButton();
		_Button.ID = ID + "_ToolbarButton";
		_Button.CssClass = "ToolbarButton";
		_Button.EventArgument = _eventArgument;
		if ((object)base.Events[_Click] != null)
		{
			_Button.Click += base.Events[_Click] as CommandEventHandler;
		}
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		htmlAnchor.Attributes.Add("class", "ms-calloutLink");
		htmlAnchor.Attributes.Add("style", "cursor: default;");
		htmlAnchor.Attributes.Add("tabindex", "-1");
		htmlAnchor.HRef = "javascript:;";
		htmlAnchor.Controls.Add(_Button);
		Controls.Add(htmlAnchor);
	}

	protected override void OnPreRender(EventArgs e)
	{
		FinializeButtonRender();
		base.OnPreRender(e);
	}

	protected virtual void FinializeButtonRender()
	{
		if (_Button == null)
		{
			return;
		}
		_Button.Alt = ((!string.IsNullOrEmpty(_ImageAlt)) ? _ImageAlt : (string.IsNullOrEmpty(_Title) ? _Text : _Title));
		_Button.Attributes.Add("accesskey", _AccessKey);
		_Button.CSSClassImage = _CssClassImage;
		_Button.Text = UnderlineAccessKey();
		_Button.Enabled = Enabled;
		_Button.CommandName = _commandName;
		_Button.NewWindow = _newwindow;
		_Button.UseCallback = _useCallback;
		if (Toolbar == null || Toolbar.IsServerInstanceReadOnly)
		{
			if (base.IsReadOnlySafe)
			{
				_Button.Attributes.Add("roSafeAction", "true");
			}
			else
			{
				_Button.Enabled = false;
			}
		}
		if (_Image != null)
		{
			_Button.ImageUrl = _Image;
		}
		if (Width != Unit.Empty)
		{
			_Button.Width = Width;
		}
		if (_clientClick != null)
		{
			_Button.OnClientClick = _clientClick;
		}
	}
}
