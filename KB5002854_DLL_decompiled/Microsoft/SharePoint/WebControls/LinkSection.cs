using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class LinkSection : UserControl
{
	private ITemplate _Template_Title;

	private ITemplate _Template_Image;

	private ITemplate _Template_Description;

	private ITemplate _Template_Links;

	private ITemplate _Template_OtherControls;

	protected PlaceHolder PlaceHolderTitle;

	protected PlaceHolder PlaceHolderImage;

	protected PlaceHolder PlaceHolderDescription;

	protected PlaceHolder PlaceHolderDescriptionRow;

	protected PlaceHolder PlaceHolderOtherControls;

	protected Literal LiteralTitle;

	protected Literal LiteralDescription;

	protected Control RptControls;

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

	public string Description
	{
		get
		{
			if (ViewState["Description"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Description"] = value;
		}
	}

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
	public ITemplate Template_Image
	{
		get
		{
			return _Template_Image;
		}
		set
		{
			_Template_Image = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Description
	{
		get
		{
			return _Template_Description;
		}
		set
		{
			_Template_Description = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Links
	{
		get
		{
			return _Template_Links;
		}
		set
		{
			_Template_Links = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_OtherControls
	{
		get
		{
			return _Template_OtherControls;
		}
		set
		{
			_Template_OtherControls = value;
		}
	}

	public Control Links => RptControls;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Title != null && PlaceHolderTitle != null)
		{
			PlaceHolderTitle.Controls.Clear();
			Template_Title.InstantiateIn(PlaceHolderTitle);
		}
		if (Template_Image != null && PlaceHolderImage != null)
		{
			PlaceHolderImage.Controls.Clear();
			Template_Image.InstantiateIn(PlaceHolderImage);
		}
		if (Template_Description != null && PlaceHolderDescription != null)
		{
			PlaceHolderDescription.Controls.Clear();
			Template_Description.InstantiateIn(PlaceHolderDescription);
		}
		if (Template_Links != null && RptControls != null)
		{
			RptControls.Controls.Clear();
			Template_Links.InstantiateIn(RptControls);
		}
		if (Template_OtherControls != null && PlaceHolderOtherControls != null)
		{
			PlaceHolderOtherControls.Controls.Clear();
			Template_OtherControls.InstantiateIn(PlaceHolderOtherControls);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Template_Title == null && LiteralTitle != null)
		{
			LiteralTitle.Text = SPHttpUtility.HtmlEncode(Title);
		}
		if (Template_Description == null)
		{
			if (string.IsNullOrEmpty(Description) && PlaceHolderDescriptionRow != null)
			{
				PlaceHolderDescriptionRow.Visible = false;
			}
			else if (LiteralDescription != null)
			{
				LiteralDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Description);
			}
		}
	}
}
