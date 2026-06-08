using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class LanguageSpecificContent : SPControl, INamingContainer
{
	private ITemplate m_template;

	public string Languages { get; set; }

	[TemplateContainer(typeof(LanguageSpecificContent))]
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
		if (contextWeb == null)
		{
			return;
		}
		bool flag = false;
		if (!string.IsNullOrEmpty(Languages))
		{
			uint language = contextWeb.Language;
			string[] array = Languages.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string s = text.Trim();
				if (uint.TryParse(s, out var result) && result == language)
				{
					flag = true;
					break;
				}
			}
		}
		if (m_template != null && flag)
		{
			m_template.InstantiateIn(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		EnsureChildControls();
	}
}
