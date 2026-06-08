using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class DocumentsMicroBase : DocumentsBase
{
	private bool m_bShowOriginatingSiteRoot = true;

	[DefaultValue(true)]
	[Resources("UserProfileViewer_MyDocuments_ShowOriginatingRootSite_Text", "", "")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowOriginatingSiteRoot
	{
		get
		{
			return m_bShowOriginatingSiteRoot;
		}
		set
		{
			m_bShowOriginatingSiteRoot = value;
		}
	}

	public DocumentsMicroBase()
	{
		((DataResultBase)this).SupportActionsMenu = false;
		((DataResultBase)this).IncludeManagementControls = false;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		if (m_bShowOriginatingSiteRoot)
		{
			((DataResultBase)this).ColumnURIs = "Title;SiteName";
			((DataResultBase)this).ColumnWidths = "60%, 40%";
			((DataResultBase)this).ColumnNumberForEachItem = 2;
		}
		else
		{
			((DataResultBase)this).ColumnURIs = "Title";
			((DataResultBase)this).ColumnWidths = "100%";
			((DataResultBase)this).ColumnNumberForEachItem = 1;
		}
		base.OnInit(sender, e);
	}

	internal override string GenerateHtmlResultFooter()
	{
		DataSet queryResults = ((QueryResultBase)this).GetQueryResults();
		if (queryResults == null || queryResults.Tables.Count == 0 || queryResults.Tables[0].Rows.Count == 0 || queryResults.Tables[0].Rows.Count <= ((DataResultBase)this).MaxMatchingItemsNumber)
		{
			return string.Empty;
		}
		if (m_objProfile == null)
		{
			return string.Empty;
		}
		return "<tr><td></td><td class=ms-pvtbicon></td><td class='ms-pvtbbutton ms-vb' colspan=" + checked(((DataResultBase)this).TotalColumnNumber - 1).ToString(NumberFormatInfo.CurrentInfo) + ">\n<a href=\"" + m_strMoreUrl + "\">" + SearchCommon.GetLocResourceString((LocStringId)4480) + "</a></td></tr>";
	}
}
