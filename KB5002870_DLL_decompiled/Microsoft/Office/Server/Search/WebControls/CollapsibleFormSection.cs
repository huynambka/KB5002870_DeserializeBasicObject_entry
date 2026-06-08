using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

public class CollapsibleFormSection : UserControl
{
	private ITemplate _Template_Title;

	private ITemplate _Template_Controls;

	protected PlaceHolder PlaceHolderTitle;

	protected PlaceHolder PlaceHolderControls;

	protected Literal LiteralTitle;

	protected Image ImgHideShow;

	private bool collapsed;

	private string style;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Title
	{
		get
		{
			return _Template_Title;
		}
		set
		{
			_Template_Title = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Controls
	{
		get
		{
			return _Template_Controls;
		}
		set
		{
			_Template_Controls = value;
		}
	}

	public string Title
	{
		get
		{
			if (ViewState["Title"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public bool Collapsed
	{
		get
		{
			return collapsed;
		}
		set
		{
			collapsed = value;
		}
	}

	public string Style
	{
		get
		{
			return style;
		}
		set
		{
			style = value;
		}
	}

	public string ImageClientId => ImgHideShow.ClientID;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Title != null)
		{
			PlaceHolderTitle.Controls.Clear();
			Template_Title.InstantiateIn(PlaceHolderTitle);
		}
		if (Template_Controls != null)
		{
			PlaceHolderControls.Controls.Clear();
			Template_Controls.InstantiateIn(PlaceHolderControls);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Template_Title == null)
		{
			LiteralTitle.Text = SPHttpUtility.HtmlEncode(Title);
		}
		Page.RegisterHiddenField(ClientID + "State", collapsed.ToString(CultureInfo.InvariantCulture).ToUpperInvariant());
		Page.RegisterStartupScript("TestScript", "<script language=\"javascript\">function SectionClicked(clientId) {var fieldId = clientId + 'State'; if(document.getElementById(fieldId).value =='TRUE') {document.getElementById(fieldId).value = 'FALSE';} else {document.getElementById(fieldId).value = 'TRUE';} }</script>");
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.IsPostBack && Visible)
		{
			if (Page.Request.Form[ClientID + "State"].Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				collapsed = true;
			}
			else
			{
				collapsed = false;
			}
		}
	}
}
