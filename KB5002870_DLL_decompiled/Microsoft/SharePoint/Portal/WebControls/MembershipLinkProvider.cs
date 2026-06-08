using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MembershipLinkProvider : LinkProvider
{
	private MembershipManager m_objItemManager;

	private UserProfile m_objProfile;

	public override bool ShowNewLink => false;

	public override int Count
	{
		get
		{
			if (!m_Count.HasValue)
			{
				m_Count = m_objItemManager.GetItems().Length;
			}
			return m_Count.Value;
		}
	}

	public MembershipLinkProvider()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		DeleteOneLocId = (LocStringId)4356;
		DeleteMultipleLocId = (LocStringId)4357;
		LinkMode = "Membership";
		CreateNewLocId = (LocStringId)4361;
		EditLocId = (LocStringId)6986;
		EditTooltipLocId = (LocStringId)6989;
		AdminPageLocId = (LocStringId)4493;
		ExpandGroupLocId = (LocStringId)4384;
		CollapseGroupLocId = (LocStringId)4385;
	}

	public override PrivacyItem[] GetItems(Page page)
	{
		if (base.EnableSampleData && SPContext.Current.IsDesignTime)
		{
			return LinkProvider.GetSampleData();
		}
		Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(page);
		List<PrivacyItem> list = new List<PrivacyItem>();
		ProfilePropertyLoader profilePropertyLoader = null;
		if (page is IPersonalPage personalPage)
		{
			profilePropertyLoader = personalPage.ProfilePropertyLoader;
		}
		Membership[] items = m_objItemManager.GetItems(effectivePrivacy);
		foreach (PrivacyItem privacyItem in items)
		{
			MemberGroup membershipGroup = ((Membership)privacyItem).MembershipGroup;
			if (profilePropertyLoader == null || !profilePropertyLoader.DisplayMemberships.ContainsKey(membershipGroup.Id))
			{
				list.Add(privacyItem);
			}
		}
		return list.ToArray();
	}

	public override void OnInit(UserProfile userProfile)
	{
		if (m_objItemManager == null)
		{
			m_objProfile = userProfile;
			if (userProfile != null)
			{
				m_objItemManager = userProfile.Memberships;
			}
			IsFeatureDisabled = GetPrivacyPolicy(PrivacyPolicyIdConstants.MembershipsFromSharePointSites).PrivacyPolicy == PrivacyPolicy.Disabled && GetPrivacyPolicy(PrivacyPolicyIdConstants.MembershipsFromDistributionLists).PrivacyPolicy == PrivacyPolicy.Disabled;
		}
	}

	public override void Delete(int linkId)
	{
		m_objItemManager[linkId].Delete();
	}

	public override IEnumerable GetEnumerable()
	{
		return m_objItemManager.GetItems();
	}

	public override DataSet GetDataSet(Page page)
	{
		return GetDataSet(page, MembershipSortType.Size);
	}

	public DataSet GetDataSet(Page page, MembershipSortType sortBy)
	{
		DataSet dataSet = m_objItemManager.GetDataSet(MySitePublicWebPartPage.GetEffectivePrivacy(page), sortBy);
		if (IsPublicView(page) && page is IPersonalPage personalPage)
		{
			List<DataRow> list = new List<DataRow>();
			Hashtable displayMemberships = personalPage.ProfilePropertyLoader.DisplayMemberships;
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				long num = (long)row["LinkMemberGroupId"];
				if (displayMemberships.ContainsKey(num))
				{
					list.Add(row);
				}
			}
			foreach (DataRow item in list)
			{
				item.Delete();
			}
			dataSet.AcceptChanges();
		}
		bool flag = GetPrivacyPolicy(PrivacyPolicyIdConstants.MembershipsFromSharePointSites).PrivacyPolicy == PrivacyPolicy.Disabled;
		bool flag2 = GetPrivacyPolicy(PrivacyPolicyIdConstants.MembershipsFromDistributionLists).PrivacyPolicy == PrivacyPolicy.Disabled;
		if (flag || flag2)
		{
			List<DataRow> list2 = new List<DataRow>();
			foreach (DataRow row2 in dataSet.Tables[0].Rows)
			{
				Guid guid = (Guid)row2["PolicyId"];
				if ((flag && guid.Equals(PrivacyPolicyIdConstants.MembershipsFromSharePointSites)) || (flag2 && guid.Equals(PrivacyPolicyIdConstants.MembershipsFromDistributionLists)))
				{
					list2.Add(row2);
				}
			}
			foreach (DataRow item2 in list2)
			{
				item2.Delete();
			}
			dataSet.AcceptChanges();
		}
		return dataSet;
	}

	public override string GetDetailLink()
	{
		if (m_objProfile != null && m_objProfile.IsSelf)
		{
			return UserProfileGlobal.GetMySitePortalLayoutsUrl(m_objProfile, "MyMemberships.aspx");
		}
		return null;
	}

	internal static string GetIconUrlFromSource(Guid sourceId, out string strDescription)
	{
		string empty = string.Empty;
		if (sourceId == PrivacyPolicyIdConstants.MembershipsFromDistributionLists)
		{
			empty = "memberships_16.png";
			strDescription = StringResourceManager.GetString((LocStringId)4545);
		}
		else if (sourceId == PrivacyPolicyIdConstants.MembershipsFromSharePointSites)
		{
			empty = "SharePointFoundation16.png";
			strDescription = StringResourceManager.GetString((LocStringId)4544);
		}
		else
		{
			empty = "memberother.gif";
			strDescription = StringResourceManager.GetString((LocStringId)4546);
		}
		return ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, empty);
	}
}
