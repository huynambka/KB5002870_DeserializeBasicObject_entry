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
public abstract class LinkProvider
{
	public LocStringId DeleteOneLocId;

	public LocStringId DeleteMultipleLocId;

	public bool IsFeatureDisabled;

	public string LinkMode = string.Empty;

	public LocStringId CreateNewLocId;

	public LocStringId? CreateNewTooltipLocId = null;

	public LocStringId EditLocId;

	public LocStringId EditTooltipLocId;

	public LocStringId DeleteLocId = (LocStringId)1848;

	public LocStringId AdminPageLocId;

	public object LinkItemManager;

	public LocStringId ExpandGroupLocId;

	public LocStringId CollapseGroupLocId;

	internal string CreateNewIconFile;

	internal string EditIconFile;

	internal string RemoveIconFile;

	internal int? m_Count;

	private Dictionary<Guid, IPrivacyPolicyItem> m_privacyPolicy = new Dictionary<Guid, IPrivacyPolicyItem>(2);

	private bool enableSampleData = true;

	public virtual int Count => m_Count ?? 0;

	public bool EnableSampleData
	{
		get
		{
			return enableSampleData;
		}
		set
		{
			enableSampleData = value;
		}
	}

	public virtual bool ShowNewLink => true;

	public abstract string GetDetailLink();

	public abstract PrivacyItem[] GetItems(Page page);

	public abstract DataSet GetDataSet(Page page);

	public abstract void OnInit(UserProfile userProfile);

	public abstract void Delete(int linkId);

	public abstract IEnumerable GetEnumerable();

	internal virtual void Refresh()
	{
	}

	protected internal IPrivacyPolicyItem GetPrivacyPolicy(Guid policyId)
	{
		if (!m_privacyPolicy.TryGetValue(policyId, out var value))
		{
			PrivacyPolicyManager privacyPolicy = ProfileLoader.GetProfileLoader().GetUserProfileManager().GetPrivacyPolicy();
			value = privacyPolicy[policyId];
			m_privacyPolicy[policyId] = value;
		}
		return value;
	}

	protected internal bool IsPublicView(Page page)
	{
		MySitePublicWebPartPage mySitePublicWebPartPage = page as MySitePublicWebPartPage;
		return mySitePublicWebPartPage != null;
	}

	internal static SamplePrivacyItem[] GetSampleData()
	{
		string text = StringResourceManager.GetString((LocStringId)7327);
		string text2 = StringResourceManager.GetString((LocStringId)7328);
		List<SamplePrivacyItem> list = new List<SamplePrivacyItem>(5);
		list.Add(new SamplePrivacyItem(text2 + " 1", text));
		list.Add(new SamplePrivacyItem(text2 + " 2", text));
		list.Add(new SamplePrivacyItem(text2 + " 3", text));
		list.Add(new SamplePrivacyItem(text2 + " 4", text));
		list.Add(new SamplePrivacyItem(text2 + " 5", text));
		return list.ToArray();
	}
}
