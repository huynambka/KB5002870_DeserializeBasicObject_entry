using System;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A1 RID: 9889
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePeopleSearchResultPane : Panel
	{
		// Token: 0x17007366 RID: 29542
		// (get) Token: 0x06017E25 RID: 97829 RVA: 0x0090A671 File Offset: 0x00908871
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_PeopleSearchOutput";
			}
		}

		// Token: 0x17007367 RID: 29543
		// (get) Token: 0x06017E26 RID: 97830 RVA: 0x0090A678 File Offset: 0x00908878
		internal Label SearchResultLabel
		{
			get
			{
				if (this.m_searchResultLabel == null)
				{
					this.m_searchResultLabel = new Label();
					this.m_searchResultLabel.Font.Bold = BooleanOption.True;
					this.m_searchResultLabel.Text = SPResource.GetString("MobileSearchResultLabelText", new object[0]);
				}
				return this.m_searchResultLabel;
			}
		}

		// Token: 0x17007368 RID: 29544
		// (get) Token: 0x06017E27 RID: 97831 RVA: 0x0090A6CA File Offset: 0x009088CA
		internal Label ResultMessageLabel
		{
			get
			{
				if (this.m_resultMessageLabel == null)
				{
					this.m_resultMessageLabel = new Label();
					this.m_resultMessageLabel.ForeColor = Color.Red;
				}
				return this.m_resultMessageLabel;
			}
		}

		// Token: 0x17007369 RID: 29545
		// (get) Token: 0x06017E28 RID: 97832 RVA: 0x0090A6F5 File Offset: 0x009088F5
		internal SPMobileSelectionList SearchResultList
		{
			get
			{
				if (this.m_searchResultList == null)
				{
					this.m_searchResultList = new SPMobileSelectionList();
					this.m_searchResultList.SelectType = ListSelectType.Radio;
				}
				return this.m_searchResultList;
			}
		}

		// Token: 0x06017E29 RID: 97833 RVA: 0x0090A71C File Offset: 0x0090891C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.CreatePeopleSearchResultList();
			this.Controls.Add(this.SearchResultLabel);
			this.Controls.Add(this.ResultMessageLabel);
			this.Controls.Add(this.SearchResultList);
		}

		// Token: 0x06017E2A RID: 97834 RVA: 0x0090A76C File Offset: 0x0090896C
		internal void CreatePeopleSearchResultList()
		{
			if (this.SearchResultInHiddenVariable == null || this.SearchResultInHiddenVariable.Length == 0)
			{
				return;
			}
			if (this.SearchResultList.Items.Count > 0)
			{
				this.SearchResultList.Items.Clear();
			}
			foreach (string text in this.SearchResultInHiddenVariable)
			{
				string text2 = ";#";
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string[] array = text.Split(new string[] { text2 }, stringSplitOptions);
				if (array.Length == 2)
				{
					MobileListItem mobileListItem = new MobileListItem(array[1], array[0]);
					this.SearchResultList.Items.Add(mobileListItem);
				}
			}
			if (this.SearchResultList.Items.Count > 0 && this.SearchResultList.SelectedIndex == -1)
			{
				this.SearchResultList.SelectedIndex = 0;
			}
		}

		// Token: 0x1700736A RID: 29546
		// (get) Token: 0x06017E2B RID: 97835 RVA: 0x0090A844 File Offset: 0x00908A44
		private string[] SearchResultInHiddenVariable
		{
			get
			{
				string text = "PeopleSearchResult";
				string text2 = base.MobilePage.HiddenVariables[text] as string;
				if (string.IsNullOrEmpty(text2))
				{
					return null;
				}
				string text3 = ",#";
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				return text2.Split(new string[] { text3 }, stringSplitOptions);
			}
		}

		// Token: 0x0400F340 RID: 62272
		private Label m_searchResultLabel;

		// Token: 0x0400F341 RID: 62273
		private Label m_resultMessageLabel;

		// Token: 0x0400F342 RID: 62274
		private SPMobileSelectionList m_searchResultList;
	}
}
