using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ViewSearchForm : SPControl, IAttributeAccessor
{
	private string m_strPrompt;

	private string m_strGo;

	private string m_strView;

	private string m_strAction;

	public string Prompt
	{
		get
		{
			return m_strPrompt;
		}
		set
		{
			m_strPrompt = value;
		}
	}

	public string Go
	{
		get
		{
			return m_strGo;
		}
		set
		{
			m_strGo = value;
		}
	}

	public string View
	{
		get
		{
			return m_strView;
		}
		set
		{
			m_strView = value;
		}
	}

	public string Action
	{
		get
		{
			return m_strAction;
		}
		set
		{
			m_strAction = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ViewSearchForm Control Render"))
		{
			if (Context == null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			SPRequest request = contextWeb.Request;
			if (!FShowSearchForm(Context, contextWeb, View))
			{
				return;
			}
			bool bRenderFormTag = false;
			if (Action != null)
			{
				Control parent = Parent;
				while (parent != null && !(parent is HtmlForm))
				{
					parent = parent.Parent;
				}
				bRenderFormTag = parent == null;
			}
			string value = request.RenderSearchForm(base.PageUri.ToString(), Prompt, Go, Action, View, bRenderFormTag);
			output.Write(value);
		}
	}

	public bool FShowSearchForm(HttpContext context, SPWeb web, string viewGuid)
	{
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetAttribute(string key)
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void SetAttribute(string key, string value)
	{
	}
}
