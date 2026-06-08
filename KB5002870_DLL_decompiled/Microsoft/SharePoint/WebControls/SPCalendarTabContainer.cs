using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPCalendarTabContainer : RenderingTemplateContainer
{
	private object m_Obj;

	private SPContext m_spContext;

	private string m_Direction = string.Empty;

	public new object DataItem
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_Obj;
		}
	}

	public string Direction
	{
		get
		{
			if (string.IsNullOrEmpty(m_Direction))
			{
				m_Direction = SPResource.GetString("DirectionDirValue");
			}
			return m_Direction;
		}
		set
		{
			m_Direction = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		m_spContext = SPContext.GetContext(Context);
	}

	public SPCalendarTabContainer(object obj)
	{
		m_Obj = obj;
	}
}
