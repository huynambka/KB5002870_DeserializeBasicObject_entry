using System;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:membershipswizard")]
public class MembershipsWizardMicroView : PrivacyItemWizardMicroView
{
	public MembershipsWizardMicroView()
		: base(new MembershipLinkProvider())
	{
		((DataResultBase)this).ResultListID = "SPS_MEMWIZ";
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((DataResultBase)this).ColumnWidths = "40%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)4317) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4342) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4549) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + string.Empty + "; ";
		((DataResultBase)this).ColumnURIs = "Title; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Privacy; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "PolicyId; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Edit; ";
		((DataResultBase)this).LocIdForNoResults = (LocStringId)4550;
		((DataResultBase)this).ColumnNumberForEachItem = 4;
		base.OnInit(sender, e);
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		switch (iColumn)
		{
		case 1:
			GenerateHtmlForPrivacyEdit(oneDataRow, strbColumnHtml);
			break;
		case 2:
		{
			Guid guid = (Guid)oneDataRow["PolicyId"];
			if (guid == PrivacyPolicyIdConstants.MembershipsFromDistributionLists)
			{
				strbColumnHtml.Append(StringResourceManager.GetString((LocStringId)4548));
			}
			else if (guid == PrivacyPolicyIdConstants.MembershipsFromSharePointSites)
			{
				strbColumnHtml.Append(StringResourceManager.GetString((LocStringId)4547));
			}
			else
			{
				strbColumnHtml.Append(StringResourceManager.GetString((LocStringId)4546));
			}
			break;
		}
		case 3:
			GenerateHtmlForEditButton(oneDataRow, strbColumnHtml, "Membership");
			break;
		default:
			base.GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
			break;
		}
	}
}
