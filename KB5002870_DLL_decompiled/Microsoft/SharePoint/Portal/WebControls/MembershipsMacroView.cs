using System;
using System.Data;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:sharepoint:portal:memberships")]
public class MembershipsMacroView : QuickLinksMacroView
{
	public MembershipsMacroView()
		: base(new MembershipLinkProvider())
	{
		base.ShowNewButton = false;
		base.ShowSuggestButton = false;
		base.ShowDeleteButton = false;
		base.ShowCopyToTagButton = false;
		base.ShowItemMenu = false;
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		bool flag = false;
		UserProfile userProfile = GetUserProfile();
		if (userProfile != null)
		{
			flag = userProfile.IsSelf;
		}
		((DataResultBase)this).ColumnWidths = "50%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + (flag ? "10%;" : string.Empty);
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnWidths = ((DataResultBase)this).ColumnWidths + "20%;";
		((DataResultBase)this).ColumnDisplayNames = StringResourceManager.GetString((LocStringId)4316) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + (flag ? (StringResourceManager.GetString((LocStringId)4342) + "; ") : string.Empty);
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4333) + "; ";
		((DataResultBase)this).ColumnDisplayNames = ((DataResultBase)this).ColumnDisplayNames + StringResourceManager.GetString((LocStringId)4554) + "; ";
		((DataResultBase)this).ColumnURIs = "Title; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + (flag ? "Privacy; " : string.Empty);
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "Group; ";
		((DataResultBase)this).ColumnURIs = ((DataResultBase)this).ColumnURIs + "MemberCount; ";
		((DataResultBase)this).ColumnNumberForEachItem = (flag ? 4 : 3);
		((DataResultBase)this).MaxGroupPreviewNum = -1;
		((DataResultBase)this).GroupByList = StringResourceManager.GetString((LocStringId)4553) + ", ";
		((DataResultBase)this).GroupByList = ((DataResultBase)this).GroupByList + "PolicyId; ";
		((DataResultBase)this).SupportRowSeparator = false;
		((DataResultBase)this).SupportPaging = false;
		if (!flag)
		{
			base.ShowEditButton = false;
		}
		base.OnInit(sender, e);
		((DataResultBase)this).LocIdForNoResults = (LocStringId)4550;
	}

	internal override string GetItemIconUrl(DataRow objectDataRow, string strContentclass, string strFileName, int iPixelSize, out string strDescription)
	{
		Guid sourceId = (Guid)objectDataRow["PolicyId"];
		return MembershipLinkProvider.GetIconUrlFromSource(sourceId, out strDescription);
	}

	protected override void GenerateHtmlForRowColumn(DataRow oneDataRow, StringBuilder strbColumnHtml, int iColumn)
	{
		if (((DataResultBase)this).m_rgColumnURIs[iColumn] == "PolicyId")
		{
			Guid guid = (Guid)oneDataRow[((DataResultBase)this).m_rgColumnURIs[iColumn]];
			if (guid == PrivacyPolicyIdConstants.MembershipsFromDistributionLists)
			{
				strbColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4548)));
			}
			else if (guid == PrivacyPolicyIdConstants.MembershipsFromSharePointSites)
			{
				strbColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4547)));
			}
			else
			{
				strbColumnHtml.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4546)));
			}
		}
		else
		{
			base.GenerateHtmlForRowColumn(oneDataRow, strbColumnHtml, iColumn);
		}
	}

	internal override string GenerateHtmlGroupTitle(DataRow objectDataRow, string strGroupByWhichColumnName, GroupKeyInfo gki, int iGroupIndex)
	{
		if (strGroupByWhichColumnName == "PolicyId")
		{
			Guid guid = (Guid)objectDataRow[strGroupByWhichColumnName];
			string empty = string.Empty;
			empty = ((guid == PrivacyPolicyIdConstants.MembershipsFromDistributionLists) ? StringResourceManager.GetString((LocStringId)4548) : ((!(guid == PrivacyPolicyIdConstants.MembershipsFromSharePointSites)) ? StringResourceManager.GetString((LocStringId)4546) : StringResourceManager.GetString((LocStringId)4547)));
			gki.strGroupKey = empty;
		}
		return base.GenerateHtmlGroupTitle(objectDataRow, strGroupByWhichColumnName, gki, iGroupIndex);
	}
}
