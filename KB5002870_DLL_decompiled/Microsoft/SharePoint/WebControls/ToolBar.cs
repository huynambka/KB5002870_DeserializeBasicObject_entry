using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class ToolBar : UserControl
{
	private const string strCssClass = "ms-toolbar";

	private const string strSeparatorHtml = "<td class='ms-separator'>{0}</td>";

	private ITemplate _Template_Buttons;

	private ITemplate _Template_RightButtons;

	private string _buttonSeparator;

	private string _rightButtonSeparator;

	protected RepeatedControls RptControls;

	protected RepeatedControls RightRptControls;

	private bool _btoolbarFocus;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Buttons
	{
		get
		{
			return _Template_Buttons;
		}
		set
		{
			_Template_Buttons = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_RightButtons
	{
		get
		{
			return _Template_RightButtons;
		}
		set
		{
			_Template_RightButtons = value;
		}
	}

	public string ButtonSeparator
	{
		get
		{
			if (_buttonSeparator != null)
			{
				return _buttonSeparator;
			}
			return string.Empty;
		}
		set
		{
			_buttonSeparator = value;
		}
	}

	public string RightButtonSeparator
	{
		get
		{
			if (_rightButtonSeparator != null)
			{
				return _rightButtonSeparator;
			}
			return string.Empty;
		}
		set
		{
			_rightButtonSeparator = value;
		}
	}

	public RepeatedControls Buttons => RptControls;

	public bool FocusOnToolbar
	{
		get
		{
			return _btoolbarFocus;
		}
		set
		{
			_btoolbarFocus = value;
		}
	}

	public RepeatedControls RightButtons => RightRptControls;

	public string CssClass
	{
		get
		{
			object obj = ViewState["CssClass"];
			if (obj != null)
			{
				return (string)obj;
			}
			return "ms-toolbar";
		}
		set
		{
			ViewState["CssClass"] = value;
		}
	}

	public bool RenderIfEmpty
	{
		get
		{
			object obj = ViewState["RenderIfEmpty"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RenderIfEmpty"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (Template_Buttons != null)
		{
			RptControls.Controls.Clear();
			if (!string.IsNullOrEmpty(ButtonSeparator))
			{
				RptControls.SeparatorHtml = string.Format(CultureInfo.InvariantCulture, "<td class='ms-separator'>{0}</td>", new object[1] { ButtonSeparator });
			}
			Template_Buttons.InstantiateIn(RptControls);
		}
		if (Template_RightButtons != null)
		{
			RightRptControls.Controls.Clear();
			if (!string.IsNullOrEmpty(RightButtonSeparator))
			{
				RightRptControls.SeparatorHtml = string.Format(CultureInfo.InvariantCulture, "<td class='ms-separator'>{0}</td>", new object[1] { RightButtonSeparator });
			}
			Template_RightButtons.InstantiateIn(RightRptControls);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (FocusOnToolbar && !SPPageContentManager.IsStartupScriptRegistered(Page, typeof(ToolBar), "_declareFocusVar"))
		{
			string script = "if(typeof(_spUseDefaultFocus) == \"undefined\") var _spUseDefaultFocus = true;";
			SPPageContentManager.RegisterStartupScript(Page, typeof(ToolBar), "_declareFocusVar", script);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		EnsureChildControls();
		if (RenderIfEmpty || RptControls.HasVisibleChildControls || RightRptControls.HasVisibleChildControls)
		{
			if (FocusOnToolbar)
			{
				RptControls.BeforeControlHtml = "<td class=\"ms-toolbar\" nowrap=\"nowrap\" id = \"_spFocusHere\">";
				RightRptControls.BeforeControlHtml = "<td class=\"ms-toolbar\" nowrap=\"nowrap\" id = \"_spFocusHere\">";
			}
			base.Render(output);
		}
	}
}
