using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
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
public abstract class ViewHeader : UserControl
{
	private ITemplate _Template_Left;

	private ITemplate _Template_Center;

	private ITemplate _Template_Right;

	protected PlaceHolder LeftPlaceHolder;

	protected Literal HeaderTextLiteral;

	protected PlaceHolder CenterPlaceHolder;

	protected PlaceHolder RightPlaceHolder;

	protected TableCell Cell1;

	protected TableCell Cell2;

	public string HeaderText
	{
		get
		{
			if (ViewState["HeaderText"] is string result)
			{
				return result;
			}
			return string.Empty;
		}
		set
		{
			ViewState["HeaderText"] = value;
		}
	}

	public bool UseFullWidth
	{
		get
		{
			object obj = ViewState["UseFullWidth"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["UseFullWidth"] = value;
		}
	}

	public string InlineStyle
	{
		get
		{
			return ViewState["ViewHeaderInlineStyle"] as string;
		}
		set
		{
			ViewState["ViewHeaderInlineStyle"] = value;
		}
	}

	protected string ExtraAttributesToRender
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (UseFullWidth)
			{
				stringBuilder.Append(" width=\"100%\" ");
			}
			if (!string.IsNullOrEmpty(InlineStyle))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "style=\"{0}\"", new object[1] { InlineStyle });
			}
			return stringBuilder.ToString();
		}
	}

	public bool AutoFitWidthToContents
	{
		get
		{
			object obj = ViewState["AutoFitWidthToContents"];
			if (obj != null)
			{
				return (bool)obj;
			}
			return false;
		}
		set
		{
			ViewState["AutoFitWidthToContents"] = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Left
	{
		get
		{
			return _Template_Left;
		}
		set
		{
			_Template_Left = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Center
	{
		get
		{
			return _Template_Center;
		}
		set
		{
			_Template_Center = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Right
	{
		get
		{
			return _Template_Right;
		}
		set
		{
			_Template_Right = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Left != null)
		{
			LeftPlaceHolder.Controls.Clear();
			Template_Left.InstantiateIn(LeftPlaceHolder);
		}
		if (Template_Center != null)
		{
			CenterPlaceHolder.Controls.Clear();
			Template_Center.InstantiateIn(CenterPlaceHolder);
		}
		if (Template_Right != null)
		{
			RightPlaceHolder.Controls.Clear();
			Template_Right.InstantiateIn(RightPlaceHolder);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (Template_Left == null)
		{
			HeaderTextLiteral.Text = SPHttpUtility.HtmlEncode(HeaderText);
		}
		if (AutoFitWidthToContents)
		{
			Unit width = new Unit(1.0, UnitType.Percentage);
			if (Cell1 != null)
			{
				Cell1.Width = width;
			}
			if (Cell2 != null)
			{
				Cell2.Width = width;
			}
		}
	}
}
