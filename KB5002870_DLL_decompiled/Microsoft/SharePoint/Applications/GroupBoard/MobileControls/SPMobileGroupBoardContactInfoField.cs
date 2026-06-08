using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
internal class SPMobileGroupBoardContactInfoField : SPMobileChoiceField
{
	private StringCollection m_contactInfoChoices;

	protected override StringCollection ChoiceOptionTexts
	{
		get
		{
			if (m_contactInfoChoices == null)
			{
				m_contactInfoChoices = new StringCollection();
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = ListItem["Name"].ToString();
				int id = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), invariantCulture);
				SPUser byID = Web.SiteUsers.GetByID(id);
				if (byID != null)
				{
					GroupBoardUtility.AddDefaultContactInfoChoices(byID, m_contactInfoChoices);
					GroupBoardUtility.AddMyContactInfoChoices(ListItem, m_contactInfoChoices);
				}
			}
			return m_contactInfoChoices;
		}
	}

	internal override bool EnablePhoneCallLink => true;

	private MobileControl MailToOrPhoneCallLink
	{
		get
		{
			if (ItemFieldValue == null)
			{
				return null;
			}
			string str = Convert.ToString(ItemFieldValue, CultureInfo.InvariantCulture);
			string fieldValue = SPMobileChoiceParser.Parse(str, 0);
			return TryCreateMailToOrPhoneCallLink(fieldValue);
		}
	}

	protected override MobileControl CreateControlForView()
	{
		return MailToOrPhoneCallLink ?? base.CreateControlForView();
	}

	protected override MobileControl CreateControlForDisplay()
	{
		return MailToOrPhoneCallLink ?? base.CreateControlForDisplay();
	}
}
