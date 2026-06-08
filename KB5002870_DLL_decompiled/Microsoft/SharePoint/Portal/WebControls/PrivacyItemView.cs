using System;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class PrivacyItemView : QueryResultBase, IDesignTimeHtmlProvider
{
	protected LinkProvider m_LinkProvider;

	protected int m_nTotalMatches;

	protected override string DesignTimeHtml
	{
		get
		{
			string text = string.Empty;
			if (((Part)(object)this).Title != null && ((Part)(object)this).Title.Length > 0)
			{
				text = ((Part)(object)this).Title + ": ";
			}
			return text + StringResourceManager.GetString((LocStringId)5795);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		string designTimeHtml = ((WebPartLoc)(object)this).DesignTimeHtml;
		if (designTimeHtml != null && designTimeHtml.Length > 0)
		{
			((WebPart)this).UseDefaultStyles = ((WebPartLoc)this).UseDefaultStylesWithDesignTimeText;
			return designTimeHtml;
		}
		return null;
	}

	public PrivacyItemView(LinkProvider linkProvider)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		m_LinkProvider = linkProvider;
		((QueryResultBase)this).DesignTimeUseNoResults = false;
		((DataResultBase)this).ShouldEncodeUrlBasePath = false;
		((WebPartLoc)this).RenderDesignTimeAsNormal = true;
		((DataResultBase)this).RowNumberForEachItem = 1;
		((DataResultBase)this).ExpandGroupString = StringResourceManager.GetString(m_LinkProvider.ExpandGroupLocId);
		((DataResultBase)this).CollapseGroupString = StringResourceManager.GetString(m_LinkProvider.CollapseGroupLocId);
		((DataResultBase)this).SupportSearchSummary = false;
		((QueryResultBase)this).SupportCopySearchResult = false;
		((DataResultBase)this).SupportQueryTime = false;
		((DataResultBase)this).SupportExpandCollapseAll = false;
		((DataResultBase)this).SupportShowHideDetail = false;
		((QueryResultBase)this).EnableGroupSeeFullListLink = false;
		((DataResultBase)this).SupportRowSeparator = true;
		((DataResultBase)this).EnableSmartGrouping = true;
		((DataResultBase)this).EnableGroupTypeInGroupbyTitle = false;
		((DataResultBase)this).LocIdForEmptyGroupTitle = (LocStringId)4339;
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ScriptLink.Register(((Control)(object)this).Page, "portal.js", false);
		try
		{
			m_LinkProvider.OnInit(GetUserProfile());
		}
		catch (PrivacyPolicyNotFoundException ex)
		{
			ULS.SendTraceTag(930115956u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Critical Error retrieving privacy policy: {0}", ex);
			throw new SPException(StringResourceManager.GetString((LocStringId)7216));
		}
		if (m_LinkProvider.IsFeatureDisabled)
		{
			((WebPart)(object)this).Hidden = true;
		}
		((DataResultBase)this).OnLoad(sender, e);
	}

	internal override string GenerateHtmlGroupTitle(DataRow objectDataRow, string strGroupByWhichColumnName, GroupKeyInfo gki, int iGroupIndex)
	{
		if (!((DataResultBase)this).m_bNeedGroupBy)
		{
			return string.Empty;
		}
		string empty = string.Empty;
		empty = ((!string.IsNullOrEmpty(gki.strGroupKey)) ? gki.strGroupKey : ((DataResultBase)this).TextForEmptyGroupTitle);
		StringBuilder stringBuilder = ((DataResultBase)this).AcquireStringBuilder(256);
		stringBuilder.Append("<SPAN class=\"ms-sectionheader\" tabindex=\"0\" alt=\"");
		stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(empty));
		stringBuilder.Append("\">");
		if (empty == QuickLinksConstants.LocString_BestBetGroup)
		{
			stringBuilder.Append("<img src=\"");
			stringBuilder.Append(SPHttpUtility.HtmlUrlAttributeEncode(((DataResultBase)this).SafeGetResourceFileUrl(ResourceFileContext.SharedImage, "star.gif")));
			stringBuilder.Append("\" alt=\"");
			stringBuilder.Append(HttpEncodingUtility.HtmlAttributeEncode(((DataResultBase)this).GetLocResourceString((LocStringId)189)));
			stringBuilder.Append("\"> ");
		}
		stringBuilder.Append(SPHttpUtility.HtmlEncode(empty));
		stringBuilder.Append("</SPAN>");
		string result = stringBuilder.ToString();
		((DataResultBase)this).ReleaseStringBuilder(stringBuilder);
		return result;
	}

	protected override object GetQueryResults(object obj)
	{
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			return null;
		}
		if (((WebPart)(object)this).Hidden)
		{
			return null;
		}
		string detailLink = m_LinkProvider.GetDetailLink();
		if (detailLink != null)
		{
			((WebPart)(object)this).TitleUrl = SPHttpUtility.HtmlUrlAttributeEncode(detailLink);
		}
		DataSet dataSet = GetDataSet();
		if (dataSet != null)
		{
			m_nTotalMatches = ((dataSet.Tables.Count > 0) ? dataSet.Tables[0].Rows.Count : 0);
		}
		return dataSet;
	}

	protected virtual DataSet GetDataSet()
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		DataSet dataSet = m_LinkProvider.GetDataSet(((Control)(object)this).Page);
		if (dataSet != null)
		{
			dataSet.Tables[0].Columns["PageURL"].ColumnName = "DAV:href";
			if (dataSet.Tables[0].Columns.Contains("ContentClass"))
			{
				dataSet.Tables[0].Columns["ContentClass"].ColumnName = "DAV:contentclass";
			}
		}
		return dataSet;
	}

	protected UserProfile GetUserProfile()
	{
		if (((Control)(object)this).Page is IPersonalPage)
		{
			ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(((Control)(object)this).Page);
			if (!((IPersonalPage)((Control)(object)this).Page).IsPersonal && (profilePropertyLoader == null || profilePropertyLoader.IsError))
			{
				((WebPart)(object)this).Hidden = true;
				return null;
			}
			if (profilePropertyLoader == null)
			{
				return ProfileLoader.GetProfileLoader().GetUserProfile();
			}
			return profilePropertyLoader.ProfileLoaded;
		}
		try
		{
			return PersonalSpaceGlobal2.GetUserProfileNotPersonalPage(((Control)(object)this).Page);
		}
		catch (UnauthorizedAccessException)
		{
			((WebPart)(object)this).Hidden = true;
			return null;
		}
	}

	protected void GenerateHtmlForPrivacyLevel(StringBuilder strbColumnHtml, Privacy privacyLevel, Privacy selectedPrivacy, Privacy defaultPrivacy)
	{
		strbColumnHtml.Append("<option value='");
		int num = (int)privacyLevel;
		strbColumnHtml.Append(num.ToString(NumberFormatInfo.CurrentInfo));
		strbColumnHtml.Append("'");
		if (privacyLevel == selectedPrivacy)
		{
			strbColumnHtml.Append(" selected");
		}
		strbColumnHtml.Append(">");
		if (privacyLevel == defaultPrivacy)
		{
			strbColumnHtml.Append("[");
		}
		strbColumnHtml.Append(UserProfileGlobal.GetPublicOrPrivateLocalizedString(privacyLevel));
		if (privacyLevel == defaultPrivacy)
		{
			strbColumnHtml.Append("]");
		}
		strbColumnHtml.Append("</option>");
	}
}
