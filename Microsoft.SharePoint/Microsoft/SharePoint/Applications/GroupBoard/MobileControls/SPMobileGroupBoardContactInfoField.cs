using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x0200269B RID: 9883
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal class SPMobileGroupBoardContactInfoField : SPMobileChoiceField
	{
		// Token: 0x17007352 RID: 29522
		// (get) Token: 0x06017E03 RID: 97795 RVA: 0x00909F18 File Offset: 0x00908118
		protected override StringCollection ChoiceOptionTexts
		{
			get
			{
				if (this.m_contactInfoChoices == null)
				{
					this.m_contactInfoChoices = new StringCollection();
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text = this.ListItem["Name"].ToString();
					int num = Convert.ToInt32(text.Substring(0, text.IndexOf(";#", StringComparison.Ordinal)), invariantCulture);
					SPUser byID = this.Web.SiteUsers.GetByID(num);
					if (byID != null)
					{
						GroupBoardUtility.AddDefaultContactInfoChoices(byID, this.m_contactInfoChoices);
						GroupBoardUtility.AddMyContactInfoChoices(this.ListItem, this.m_contactInfoChoices);
					}
				}
				return this.m_contactInfoChoices;
			}
		}

		// Token: 0x06017E04 RID: 97796 RVA: 0x00909FA6 File Offset: 0x009081A6
		protected override MobileControl CreateControlForView()
		{
			return this.MailToOrPhoneCallLink ?? base.CreateControlForView();
		}

		// Token: 0x06017E05 RID: 97797 RVA: 0x00909FB8 File Offset: 0x009081B8
		protected override MobileControl CreateControlForDisplay()
		{
			return this.MailToOrPhoneCallLink ?? base.CreateControlForDisplay();
		}

		// Token: 0x17007353 RID: 29523
		// (get) Token: 0x06017E06 RID: 97798 RVA: 0x00909FCA File Offset: 0x009081CA
		internal override bool EnablePhoneCallLink
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007354 RID: 29524
		// (get) Token: 0x06017E07 RID: 97799 RVA: 0x00909FD0 File Offset: 0x009081D0
		private MobileControl MailToOrPhoneCallLink
		{
			get
			{
				if (this.ItemFieldValue == null)
				{
					return null;
				}
				string text = Convert.ToString(this.ItemFieldValue, CultureInfo.InvariantCulture);
				string text2 = SPMobileChoiceParser.Parse(text, 0);
				return base.TryCreateMailToOrPhoneCallLink(text2);
			}
		}

		// Token: 0x0400F338 RID: 62264
		private StringCollection m_contactInfoChoices;
	}
}
