using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ClientPivotControl : WebControl
{
	private const int DEFAULT_SURFACED_PIVOT_COUNT = 3;

	private ArrayList m_allOptions;

	private int m_surfacedPivotCount;

	private Dictionary<string, object> m_dictControlProperties;

	public string PivotContainerId { get; set; }

	public int SurfacedPivotCount
	{
		get
		{
			return m_surfacedPivotCount;
		}
		set
		{
			m_surfacedPivotCount = value;
		}
	}

	public bool ShowMenuCloseOption { get; set; }

	public bool ShowMenuCheckboxes { get; set; }

	public bool ShowMenuIcons { get; set; }

	internal ArrayList AllOptions => m_allOptions;

	private Dictionary<string, object> ControlProperties
	{
		get
		{
			if (m_dictControlProperties == null)
			{
				m_dictControlProperties = new Dictionary<string, object>();
				m_dictControlProperties["PivotParentId"] = ClientID;
				m_dictControlProperties["PivotContainerId"] = PivotContainerId;
				m_dictControlProperties["SurfacedPivotCount"] = SurfacedPivotCount;
				m_dictControlProperties["ShowMenuIcons"] = ShowMenuIcons;
				m_dictControlProperties["ShowMenuClose"] = ShowMenuCloseOption;
				m_dictControlProperties["ShowMenuCheckboxes"] = ShowMenuCheckboxes;
				m_dictControlProperties["Width"] = Width.ToString();
				m_dictControlProperties["AllOptions"] = m_allOptions;
			}
			return m_dictControlProperties;
		}
	}

	public ClientPivotControl()
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			throw new NotSupportedException();
		}
		m_allOptions = new ArrayList();
		m_surfacedPivotCount = 3;
	}

	public void AddMenuOption(ClientPivotControlMenuOption option)
	{
		m_allOptions.Add(option);
	}

	public void AddMenuSeparator()
	{
		int count = m_allOptions.Count;
		if (count != 0 && !(m_allOptions[count - 1].GetType() == typeof(ClientPivotControlMenuSeparator)))
		{
			m_allOptions.Add(new ClientPivotControlMenuSeparator());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.Register(this, Page, "clienttemplates.js", localizable: false, defer: false);
		ScriptLink.RegisterOnDemand(this, Page, "core.js", localizable: false);
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientPivotControl_InitStandaloneControlWrapper(");
		stringBuilder.Append(javaScriptSerializer.Serialize(ControlProperties));
		stringBuilder.Append(");");
		string key = "InitPivotControl" + ClientID;
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(ClientPivotControl), key))
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(ClientPivotControl), key, stringBuilder.ToString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Id, ClientID);
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.RenderEndTag();
	}
}
