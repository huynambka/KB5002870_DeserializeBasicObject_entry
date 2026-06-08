using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TableOfContentsTaxonomyToolPart : BaseTableOfContentsToolPart
{
	private readonly string startFromCurrentNodeLabelText = Resources.GetString("IBTaxNavStartFromCurrentNodeLabelText");

	private CheckBox startFromCurrentNodeCheckBox;

	protected override void CreateOrganizationSection()
	{
	}

	protected override void AddToContentSection(Table table)
	{
		startFromCurrentNodeCheckBox = new CheckBox
		{
			ID = ToolPartQualifier + "startFromCurrentNode",
			Visible = (SPContext.Current.Site.CompatibilityLevel != 14)
		};
		BaseTableOfContentsToolPart.AddRow(startFromCurrentNodeCheckBox, null, table);
		base.AddToContentSection(table);
	}

	protected override void PopulateContentSection()
	{
		startFromCurrentNodeCheckBox.Text = SPHttpUtility.HtmlEncode(startFromCurrentNodeLabelText);
		startFromCurrentNodeCheckBox.Checked = base.RelatedWebPart.StartFromCurrentNode;
		startFromBrowseButton.Visible = false;
		base.PopulateContentSection();
	}

	protected override void ApplyContentSectionChanges()
	{
		base.RelatedWebPart.StartFromCurrentNode = startFromCurrentNodeCheckBox.Checked;
		base.ApplyContentSectionChanges();
	}
}
