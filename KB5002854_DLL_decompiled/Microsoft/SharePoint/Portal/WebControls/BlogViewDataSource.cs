using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class BlogViewDataSource : DataSourceControl
{
	private BlogDataSourceView m_View;

	private BlogView m_Owner;

	private bool m_IsPublic;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	public ParameterCollection SelectParameters => ((SPDataSourceView)GetView()).SelectParameters;

	[DefaultValue("")]
	public string SelectCommand
	{
		get
		{
			return ((SPDataSourceView)GetView()).SelectCommand;
		}
		set
		{
			((SPDataSourceView)GetView()).SelectCommand = value;
		}
	}

	[DefaultValue(false)]
	public bool UseInternalName
	{
		get
		{
			return ((SPDataSourceView)GetView()).UseInternalName;
		}
		set
		{
			((SPDataSourceView)GetView()).UseInternalName = value;
		}
	}

	[DefaultValue(false)]
	public bool IncludeHidden
	{
		get
		{
			return ((SPDataSourceView)GetView()).IncludeHidden;
		}
		set
		{
			((SPDataSourceView)GetView()).IncludeHidden = value;
		}
	}

	public BlogViewDataSource(BlogView owner, bool isPublic)
	{
		m_Owner = owner;
		m_IsPublic = isPublic;
	}

	protected override DataSourceView GetView(string viewName)
	{
		return (DataSourceView)(object)GetView();
	}

	private BlogDataSourceView GetView()
	{
		if (m_View == null)
		{
			m_View = new BlogDataSourceView(this, m_Owner, m_IsPublic);
		}
		return m_View;
	}
}
