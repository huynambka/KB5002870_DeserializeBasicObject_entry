using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RepeatedControls : Control, INamingContainer
{
	private string _headerHtml;

	private string _footerHtml;

	private string _separatorHtml;

	private string _beforeControlHtml;

	private string _afterControlHtml;

	private ITemplate _Template_Controls;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string HeaderHtml
	{
		get
		{
			if (_headerHtml != null)
			{
				return _headerHtml;
			}
			return string.Empty;
		}
		set
		{
			_headerHtml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string FooterHtml
	{
		get
		{
			if (_footerHtml != null)
			{
				return _footerHtml;
			}
			return string.Empty;
		}
		set
		{
			_footerHtml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string SeparatorHtml
	{
		get
		{
			if (_separatorHtml != null)
			{
				return _separatorHtml;
			}
			return string.Empty;
		}
		set
		{
			_separatorHtml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string BeforeControlHtml
	{
		get
		{
			if (_beforeControlHtml != null)
			{
				return _beforeControlHtml;
			}
			return string.Empty;
		}
		set
		{
			_beforeControlHtml = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public string AfterControlHtml
	{
		get
		{
			if (_afterControlHtml != null)
			{
				return _afterControlHtml;
			}
			return string.Empty;
		}
		set
		{
			_afterControlHtml = value;
		}
	}

	public bool RenderIfEmpty
	{
		get
		{
			object obj = ViewState["RenderIfEmpty"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["RenderIfEmpty"] = value;
		}
	}

	internal bool HasVisibleChildControls
	{
		get
		{
			EnsureChildControls();
			foreach (Control control in Controls)
			{
				if (control.Visible && !(control is LiteralControl))
				{
					return true;
				}
			}
			return false;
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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (Template_Controls != null)
		{
			Template_Controls.InstantiateIn(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!Visible)
		{
			return;
		}
		EnsureChildControls();
		if (!RenderIfEmpty && !HasVisibleChildControls)
		{
			return;
		}
		bool flag = true;
		writer.Write(SPHttpUtility.NoEncode(HeaderHtml));
		foreach (Control control in Controls)
		{
			if (control.Visible && !(control is LiteralControl))
			{
				if (!flag)
				{
					writer.Write(SPHttpUtility.NoEncode(SeparatorHtml));
				}
				else
				{
					flag = false;
				}
				writer.Write(SPHttpUtility.NoEncode(BeforeControlHtml));
				control.RenderControl(writer);
				writer.Write(SPHttpUtility.NoEncode(AfterControlHtml));
			}
		}
		writer.Write(SPHttpUtility.NoEncode(FooterHtml));
	}
}
