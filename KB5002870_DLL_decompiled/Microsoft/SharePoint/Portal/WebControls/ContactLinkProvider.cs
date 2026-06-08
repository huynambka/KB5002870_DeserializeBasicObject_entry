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
public class ContactLinkProvider : LinkProvider
{
	private ColleagueManager m_objItemManager;

	private UserProfile m_objProfile;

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

	public ContactLinkProvider()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		DeleteOneLocId = (LocStringId)4358;
		DeleteMultipleLocId = (LocStringId)4359;
		LinkMode = "Person";
		CreateNewLocId = (LocStringId)4362;
		CreateNewTooltipLocId = (LocStringId)8031;
		EditLocId = (LocStringId)6983;
		EditTooltipLocId = (LocStringId)6987;
		DeleteLocId = (LocStringId)6984;
		AdminPageLocId = (LocStringId)4473;
		ExpandGroupLocId = (LocStringId)4380;
		CollapseGroupLocId = (LocStringId)4381;
		CreateNewIconFile = "addcolleagues_16.png";
		EditIconFile = "managecolleagues_16.png";
		RemoveIconFile = "removecolleague.png";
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
		Colleague[] items = m_objItemManager.GetItems(effectivePrivacy);
		foreach (PrivacyItem privacyItem in items)
		{
			Colleague colleague = (Colleague)privacyItem;
			if (profilePropertyLoader == null || !profilePropertyLoader.DisplayContacts.ContainsKey(colleague.Profile.ID))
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
				m_objItemManager = userProfile.Colleagues;
				LinkItemManager = m_objItemManager;
			}
			IsFeatureDisabled = GetPrivacyPolicy(PrivacyPolicyIdConstants.MyColleaguesOnMySite).PrivacyPolicy == PrivacyPolicy.Disabled;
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

	public override string GetDetailLink()
	{
		if (m_objProfile != null && m_objProfile.IsSelf)
		{
			return UserProfileGlobal.GetMySitePortalLayoutsUrl(m_objProfile, "MyContactLinks.aspx");
		}
		return null;
	}

	public override DataSet GetDataSet(Page page)
	{
		DataSet dataSet = m_objItemManager.GetDataSet(MySitePublicWebPartPage.GetEffectivePrivacy(page));
		if (IsPublicView(page) && page is IPersonalPage personalPage)
		{
			List<DataRow> list = new List<DataRow>();
			Hashtable displayContacts = personalPage.ProfilePropertyLoader.DisplayContacts;
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				Guid guid = (Guid)row["LinkUserID"];
				if (displayContacts.ContainsKey(guid) && (int)displayContacts[guid] < 35)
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
		return dataSet;
	}

	internal override void Refresh()
	{
		if (m_objProfile != null)
		{
			UserProfileManager userProfileManager = new UserProfileManager();
			m_objProfile = userProfileManager.GetUserProfile(m_objProfile.RecordId);
			m_objItemManager = m_objProfile.Colleagues;
			LinkItemManager = m_objItemManager;
		}
	}
}
