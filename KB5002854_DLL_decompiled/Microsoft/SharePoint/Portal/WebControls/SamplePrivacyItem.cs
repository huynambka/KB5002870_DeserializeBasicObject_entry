using System;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SamplePrivacyItem : PrivacyItem
{
	public override PrivacyPolicyItem Policy => GetPrivacyPolicy(PrivacyPolicyIdConstants.MyLinksOnMySite);

	protected override Type ValidGroupEnumType
	{
		protected internal get
		{
			return typeof(PrivacyItemGroupType);
		}
	}

	internal SamplePrivacyItem(string title, string group)
	{
		m_strTitle = title;
		m_strGroup = group;
	}
}
