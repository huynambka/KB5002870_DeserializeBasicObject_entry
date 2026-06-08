using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UIVersionedContent : SPControl, INamingContainer
{
	private string m_verUI = "3";

	private ITemplate m_template;

	public string UIVersion
	{
		get
		{
			return m_verUI;
		}
		set
		{
			m_verUI = value;
		}
	}

	[TemplateContainer(typeof(UIVersionedContent))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate ContentTemplate
	{
		get
		{
			return m_template;
		}
		set
		{
			m_template = value;
		}
	}

	public override ControlCollection Controls
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureChildControls();
			return base.Controls;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		SPWeb contextWeb = SPControl.GetContextWeb(Context);
		if (m_template != null && contextWeb != null && SPUtility.UIVersionsAreCompatible(contextWeb.UIVersion, UIVersion))
		{
			m_template.InstantiateIn(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}
}
