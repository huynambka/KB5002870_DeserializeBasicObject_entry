using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer("Microsoft.SharePoint.Portal.WebControls.Designer.QueryResultsDesigner")]
[Guid("9f40ce06-e668-46d8-8739-efb4678e7c36")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:ListResultsBase")]
public abstract class ListResultsBase : DataResultBase
{
	internal const string m_strECB = "ECB";

	private int m_iStartRowIndex;

	private int m_iEndRowIndex;

	internal override bool SupportSearchSummary => false;

	internal override bool SupportQueryTime => false;

	public override bool SupportShowHideDetail => false;

	public override int RowNumberForEachItem => 1;

	internal override bool SupportRowSeparator => true;

	public ListResultsBase()
	{
		base.MaxMatchingItemsNumber = 50;
		base.SupportPaging = false;
		base.SupportActionsMenu = true;
		base.FixLayout = false;
		base.SpacingStyleSheetID = 70;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		if (!base.OnlyShowUpUnderPortalSite || ((WebPartLoc)this).UnderPortalSite)
		{
			base.OnInit(sender, e);
			if (string.IsNullOrEmpty(base.DataColumnURISchema))
			{
				throw new ArgumentException("DataColumn Schema not specified in subclass.");
			}
			if (string.IsNullOrEmpty(base.ColumnURIs))
			{
				throw new ArgumentException("Column URIs not specified in subclass.");
			}
			base.ColumnNumberForEachItem = m_rgColumnURIs.Length;
		}
	}

	protected sealed override object IssueQuery(string strQuery, int startRowIndex, int endRowIndex)
	{
		m_iStartRowIndex = startRowIndex;
		m_iEndRowIndex = endRowIndex;
		return m_dataStorage;
	}

	protected sealed override object GetQueryResults(object queryHandle)
	{
		FillListData(m_iStartRowIndex, m_iEndRowIndex);
		return m_dataStorage;
	}

	protected virtual void FillListData(int startRowIndex, int endRowIndex)
	{
	}

	internal override string GenerateMenuButtonHtmlForItem(object oneDataRow, int iRow, string strHtmlInECB)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (!base.SupportActionsMenu)
		{
			return string.Empty;
		}
		HtmlMenuButton val = null;
		if (IsResultTableContainsColumn("ECB"))
		{
			try
			{
				val = (HtmlMenuButton)GetDataRowColumnValue(oneDataRow, "ECB");
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
		if (val != null)
		{
			return val.RenderAsHtml();
		}
		return string.Empty;
	}
}
