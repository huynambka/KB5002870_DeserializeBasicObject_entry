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
public class QuickLinkProvider : LinkProvider
{
	private QuickLinkManager m_objItemManager;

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

	public QuickLinkProvider()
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
		LinkMode = "Link";
		CreateNewLocId = (LocStringId)4361;
		EditLocId = (LocStringId)6985;
		EditTooltipLocId = (LocStringId)6988;
		AdminPageLocId = (LocStringId)4366;
		ExpandGroupLocId = (LocStringId)4382;
		CollapseGroupLocId = (LocStringId)4383;
	}

	public override void OnInit(UserProfile userProfile)
	{
		if (m_objItemManager == null)
		{
			m_objProfile = userProfile;
			if (userProfile != null)
			{
				m_objItemManager = userProfile.QuickLinks;
			}
			IsFeatureDisabled = GetPrivacyPolicy(PrivacyPolicyIdConstants.MyLinksOnMySite).PrivacyPolicy == PrivacyPolicy.Disabled;
		}
	}

	public override PrivacyItem[] GetItems(Page page)
	{
		if (base.EnableSampleData && SPContext.Current.IsDesignTime)
		{
			return LinkProvider.GetSampleData();
		}
		Privacy effectivePrivacy = MySitePublicWebPartPage.GetEffectivePrivacy(page);
		List<PrivacyItem> list = new List<PrivacyItem>();
		QuickLink[] items = m_objItemManager.GetItems(effectivePrivacy);
		foreach (PrivacyItem item in items)
		{
			list.Add(item);
		}
		return list.ToArray();
	}

	public override void Delete(int linkId)
	{
		m_objItemManager[linkId].Delete();
	}

	internal void CopyToTag(int linkId)
	{
		m_objItemManager[linkId].CopyToTag();
	}

	public override IEnumerable GetEnumerable()
	{
		return m_objItemManager.GetItems();
	}

	public override DataSet GetDataSet(Page page)
	{
		return m_objItemManager.GetDataSet(MySitePublicWebPartPage.GetEffectivePrivacy(page));
	}

	public override string GetDetailLink()
	{
		if (m_objProfile != null && m_objProfile.IsSelf)
		{
			return UserProfileGlobal.GetMySitePortalLayoutsUrl(m_objProfile, "MyQuickLinks.aspx");
		}
		return null;
	}
}
