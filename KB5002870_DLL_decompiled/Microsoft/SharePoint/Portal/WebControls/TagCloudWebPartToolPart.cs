using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class TagCloudWebPartToolPart : ToolPart, INamingContainer
{
	private const string ToolPartQualifier = "TagCloudWebPartToolPart";

	private TagCloudWebPart m_tcwp;

	private HtmlSelect m_ddTagsBy;

	protected override void OnInit(EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((Part)(object)this).Title = StringResourceManager.GetString((LocStringId)7610);
		m_tcwp = ((ToolPart)this).ParentToolPane.SelectedWebPart as TagCloudWebPart;
		if (m_tcwp == null)
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7612));
		}
		((ToolPart)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((Control)(object)this).Page.IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new WebPartPageUserException(StringResourceManager.GetString((LocStringId)7206));
		}
		((Control)this).OnLoad(e);
	}

	protected override void RenderContents(HtmlTextWriter htw)
	{
		((WebControl)this).RenderContents(htw);
	}

	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public override void ApplyChanges()
	{
		m_tcwp.UserScope = (TagCloudUserScope)m_ddTagsBy.SelectedIndex;
		((ToolPart)this).ApplyChanges();
	}

	protected override void CreateChildControls()
	{
		CreateToolPartControls();
		((Control)this).CreateChildControls();
	}

	private static void AddTableRow(Table table, Control control)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(control);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	private void CreateToolPartControls()
	{
		Table table = new Table();
		table.CellPadding = 2;
		table.CellSpacing = 2;
		table.Style["border-collapse"] = "collapse";
		Label label = new Label();
		label.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7617));
		AddTableRow(table, label);
		m_ddTagsBy = new HtmlSelect();
		m_ddTagsBy.ID = "TagCloudWebPartToolPartTagsByDropDown";
		m_ddTagsBy.Items.Add(StringResourceManager.GetString((LocStringId)7618));
		m_ddTagsBy.Items.Add(StringResourceManager.GetString((LocStringId)7619));
		m_ddTagsBy.Items.Add(StringResourceManager.GetString((LocStringId)7620));
		try
		{
			m_ddTagsBy.SelectedIndex = (int)m_tcwp.UserScope;
		}
		catch (ArgumentOutOfRangeException)
		{
			m_ddTagsBy.SelectedIndex = 0;
		}
		AddTableRow(table, m_ddTagsBy);
		((Control)(object)this).Controls.Add(table);
	}
}
