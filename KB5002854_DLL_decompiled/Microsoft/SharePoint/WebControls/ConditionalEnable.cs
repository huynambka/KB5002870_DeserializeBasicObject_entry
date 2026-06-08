using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ConditionalEnable : Control
{
	private string m_controlToEvaluate;

	private string m_controlId1;

	private string m_controlId2;

	private string m_controlId3;

	public string ControlToEvaluate
	{
		get
		{
			return m_controlToEvaluate;
		}
		set
		{
			m_controlToEvaluate = value;
		}
	}

	public string Control1
	{
		get
		{
			return m_controlId1;
		}
		set
		{
			m_controlId1 = value;
		}
	}

	public string Control2
	{
		get
		{
			return m_controlId2;
		}
		set
		{
			m_controlId2 = value;
		}
	}

	public string Control3
	{
		get
		{
			return m_controlId3;
		}
		set
		{
			m_controlId3 = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("new Array(\"");
		stringBuilder.Append(FindControl(ControlToEvaluate).ClientID);
		stringBuilder.Append("\"");
		if (!string.IsNullOrEmpty(m_controlId1))
		{
			stringBuilder.Append(",");
			stringBuilder.Append("\"");
			stringBuilder.Append(FindControl(m_controlId1).ClientID);
			stringBuilder.Append("\"");
		}
		if (!string.IsNullOrEmpty(m_controlId2))
		{
			stringBuilder.Append(",");
			stringBuilder.Append("\"");
			stringBuilder.Append(FindControl(m_controlId2).ClientID);
			stringBuilder.Append("\"");
		}
		if (!string.IsNullOrEmpty(m_controlId3))
		{
			stringBuilder.Append(",");
			stringBuilder.Append("\"");
			stringBuilder.Append(FindControl(m_controlId3).ClientID);
			stringBuilder.Append("\"");
		}
		stringBuilder.Append(")");
		SPPageContentManager.RegisterArrayDeclaration(Page, "g_conditionalEnable", stringBuilder.ToString());
		ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		SPPageContentManager.RegisterStartupScript(Page, typeof(ConditionalEnable), "startup", "ProcessConditions();");
	}
}
