using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TabStrip : Panel
{
	public enum ExpandedStatus
	{
		Collapsed,
		Expanded
	}

	public enum ViewOptionsType
	{
		View,
		Filter,
		Group,
		Search,
		FilterGroupSearch
	}

	private ExpandedStatus _TabStripExpandedStaus;

	public ExpandedStatus TabStripExpandedStaus
	{
		get
		{
			return _TabStripExpandedStaus;
		}
		set
		{
			_TabStripExpandedStaus = value;
		}
	}

	public TabStrip()
	{
	}

	public TabStrip(string sID)
		: this()
	{
		ID = sID;
	}

	public TabStripPanel AddTab(string alias)
	{
		TabStripPanel tabStripPanel = new TabStripPanel(alias, ID);
		Controls.Add(tabStripPanel);
		return tabStripPanel;
	}

	public TabStripPanel InsertTabAt(int index, string alias)
	{
		TabStripPanel tabStripPanel = new TabStripPanel(alias, ID);
		Controls.AddAt(index, tabStripPanel);
		return tabStripPanel;
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterScriptAfterUI(Page, PJUtility.PWALibraryPath("TabStrip.js"), false);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID, PJUtility.FormatString("var {0} = new TabStrip('{1}');", ID, ClientID), addScriptTags: true);
		base.Render(writer);
	}
}
