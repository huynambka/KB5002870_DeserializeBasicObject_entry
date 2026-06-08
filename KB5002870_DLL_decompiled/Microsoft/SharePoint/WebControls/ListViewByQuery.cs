using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ListViewByQuery : WebControl
{
	private SPList m_list;

	private SPQuery m_query;

	private bool m_fDisableSort;

	private bool m_fDisableFilter;

	private NameValueCollection m_camlVariables;

	public SPList List
	{
		get
		{
			return m_list;
		}
		set
		{
			m_list = value;
		}
	}

	public SPQuery Query
	{
		get
		{
			return m_query;
		}
		set
		{
			m_query = value;
		}
	}

	public bool DisableSort
	{
		get
		{
			return m_fDisableSort;
		}
		set
		{
			m_fDisableSort = value;
		}
	}

	public bool DisableFilter
	{
		get
		{
			return m_fDisableFilter;
		}
		set
		{
			m_fDisableFilter = value;
		}
	}

	internal NameValueCollection CamlVariables
	{
		get
		{
			return m_camlVariables;
		}
		set
		{
			m_camlVariables = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(Page, "inplview.js", localizable: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (DisableSort)
		{
			List.ParentWeb.Request.SetVar(List.ParentWeb.Url, "SortDisable", "TRUE");
		}
		if (DisableFilter)
		{
			List.ParentWeb.Request.SetVar(List.ParentWeb.Url, "FilterDisable", "TRUE");
		}
		List.ParentWeb.Request.SetVar(List.ParentWeb.Url, "MasterVersion", List.ParentWeb.UIVersion.ToString(CultureInfo.InvariantCulture));
		if (CamlVariables != null)
		{
			string[] allKeys = CamlVariables.AllKeys;
			foreach (string text in allKeys)
			{
				List.ParentWeb.Request.SetVar(List.ParentWeb.Url, text, CamlVariables[text]);
			}
		}
		string value = List.RenderAsHtml(m_query);
		writer.Write(value);
	}
}
