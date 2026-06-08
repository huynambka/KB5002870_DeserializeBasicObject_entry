using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SiteMapPage : PJWebPage
{
	protected XmlGrid _grid;

	protected RadioButtonList _expandPSLinks;

	protected HtmlInputHidden _siteMapInfo;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.SiteMap;
		}
	}

	private XmlGridStructure GridStruct
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			xmlGridStructure.Height = "900px";
			XmlGridTextColumn value = new XmlGridTextColumn("SM_TITLE", PJUtility.GetLocalizedString("ADMIN_SITEMAP_COLUMN_HEADER_NAME"), "SM_TITLE", editable: false, base.PjContext);
			XmlGridTextColumn value2 = new XmlGridTextColumn("SM_CUSTOM_TITLE", PJUtility.GetLocalizedString("ADMIN_SITEMAP_COLUMN_HEADER_CUSTOM_NAME"), "SM_CUSTOM_TITLE", editable: true, base.PjContext);
			XmlGridTextColumn value3 = new XmlGridTextColumn("SM_CUSTOM_URL", PJUtility.GetLocalizedString("ADMIN_SITEMAP_COLUMN_HEADER_CUSTOM_URL"), "SM_CUSTOM_URL", editable: true, base.PjContext);
			XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("SM_HIDDEN", PJUtility.GetLocalizedString("ADMIN_SITEMAP_COLUMN_HEADER_IS_SHOWING"), "SM_HIDDEN", editable: true, base.PjContext);
			xmlGridCheckboxColumn.SuperEditable = true;
			xmlGridCheckboxColumn.EnableGroupCheckbox = true;
			xmlGridStructure.Columns.Add(value);
			xmlGridStructure.Columns.Add(value2);
			xmlGridStructure.Columns.Add(value3);
			xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
			xmlGridStructure.FixedLayout = false;
			xmlGridStructure.ClientValidation = true;
			xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = true;
			xmlGridStructure.AllowRowDelete = true;
			xmlGridStructure.KeyColumn = "SM_UID";
			xmlGridStructure.ChangelistProps.Add("SM_DEFAULT", "SM_DEFAULT");
			xmlGridStructure.ChangelistProps.Add("SM_PARENT_UID", "SM_PARENT_UID");
			xmlGridStructure.ChangelistProps.Add("SM_ORDER", "SM_ORDER");
			return xmlGridStructure;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		if (((Page)(object)this).IsPostBack)
		{
			SaveClick();
		}
		else
		{
			base.PJWebPage_OnLoad(e);
			AddClientIDReferences();
			ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWAResxFile(new string[1] { "RibbonPage" }), false);
			ScriptLink.RegisterScriptAfterUI((Page)(object)this, "SP.Core.js", false, false);
			ScriptLink.RegisterScriptAfterUI((Page)(object)this, "CUI.js", false, false);
			InitControls();
			InitXmlGrid();
			InitRibbon(RibbonTab.Ribbon_Tabs_QuickLaunchSettings_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_QuickLaunchSettings_Home }, null, null);
			ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("ps.admin.js"), false, false);
		}
		LogUserEngagement("SiteMap");
	}

	protected override void OnLoadComplete(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoadComplete(e);
		PopulateXmlGrid();
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_grid);
		AddClientIDReference(_siteMapInfo);
	}

	private void InitControls()
	{
		if (!((Control)(object)this).Page.IsPostBack)
		{
			WebAdminDataSet.WebAdminDataTable webAdmin = base.PjContext.PSI.PWAWebService.AdminReadServerConfigSettings().WebAdmin;
			_expandPSLinks.Items[0].Selected = webAdmin[0].WADMIN_ALWAYS_EXPAND_NAV_LINKS;
			_expandPSLinks.Items[1].Selected = !webAdmin[0].WADMIN_ALWAYS_EXPAND_NAV_LINKS;
		}
	}

	private void InitXmlGrid()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			_grid.GridStructure = GridStruct;
		}
	}

	private void PopulateXmlGrid()
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		SiteMapDataSet siteMapDataSet = base.PjContext.PSI.PWAWebService.AdminReadSiteMapTyped();
		DataRowCollection rows = siteMapDataSet.SiteMap.Rows;
		List<DataRow> list = new List<DataRow>();
		foreach (DataRow item in rows)
		{
			if (item.Field<byte>("SM_TYPE") != 0)
			{
				list.Add(item);
			}
			else if (item.Field<Guid>("SM_UID") == PageGuid.Category_Main)
			{
				list.Add(item);
			}
			item.SetField("SM_HIDDEN", !item.Field<bool>("SM_HIDDEN"));
		}
		foreach (DataRow item2 in list)
		{
			rows.Remove(item2);
		}
		if (!siteMapDataSet.SiteMap.HasColumn("SM_TITLE"))
		{
			siteMapDataSet.SiteMap.Columns.Add("SM_TITLE", typeof(string));
		}
		foreach (DataRow item3 in rows)
		{
			string value = LocalizedSiteMapInfo.GetLocalizedSiteMapTitle(item3.Field<Guid>("SM_UID"), base.PjContext.LanguageCulture);
			if (string.IsNullOrEmpty(value))
			{
				value = item3.Field<string>("SM_CUSTOM_TITLE");
			}
			item3.SetField("SM_TITLE", value);
		}
		_grid.HeaderStyle.Height = new Unit(22);
		_grid.PagerStyle.Mode = PagerMode.NumericPages;
		_grid.DataSource = siteMapDataSet.SiteMap;
		_grid.AllowSorting = false;
		_grid.AllowPaging = false;
		_grid.DataBind();
	}

	public void SaveClick()
	{
		SiteMapDataSet siteMapds = new SiteMapDataSet();
		SiteMapDataSet.SiteMapDataTable siteMap = siteMapds.SiteMap;
		string value = _siteMapInfo.Value;
		XDocument xDocument = XDocument.Parse(value);
		IEnumerable<XElement> enumerable = xDocument.Root.Elements("siteMapValue");
		Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
		foreach (XElement item in enumerable)
		{
			Guid result = Guid.Empty;
			Guid result2 = Guid.Empty;
			string value2 = item.Attributes("SM_UID").First().Value;
			string value3 = item.Attributes("SM_PARENT_UID").First().Value;
			if (!Guid.TryParse(value2, out result))
			{
				result = PSUtility.NewSequentialUid();
				dictionary.Add(value2, result);
			}
			if (!Guid.TryParse(value3, out result2) && !dictionary.TryGetValue(value3, out result2))
			{
				result2 = PSUtility.NewSequentialUid();
				dictionary.Add(value3, result2);
			}
			string sM_CUSTOM_URL = PwaSiteMapProvider.SanitizeUrl(item.Attributes("SM_CUSTOM_URL").First().Value);
			siteMap.AddSiteMapRow(result, result2, null, null, 0, byte.Parse(item.Attributes("SM_ORDER").First().Value), SM_DEFAULT: false, sM_CUSTOM_URL, item.Attributes("SM_CUSTOM_TITLE").First().Value, null, !bool.Parse(item.Attributes("SM_HIDDEN").First().Value));
		}
		base.PjContext.TryPSITag(1054020u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			WebAdminDataSet webAdminDataSet = psi.PWAWebService.AdminReadServerConfigSettings();
			webAdminDataSet.WebAdmin[0].WADMIN_ALWAYS_EXPAND_NAV_LINKS = _expandPSLinks.Items[0].Selected;
			psi.PWAWebService.AdminUpdateServerConfigSettings(webAdminDataSet);
			psi.PWAWebService.AdminSetSiteMap(siteMapds);
			base.PjContext.RedirectPWAPage("Admin/Admin.aspx");
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}
}
