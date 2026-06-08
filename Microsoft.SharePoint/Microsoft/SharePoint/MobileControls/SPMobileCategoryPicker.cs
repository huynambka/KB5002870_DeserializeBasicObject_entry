using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200265F RID: 9823
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileCategoryPicker : SPMobileComponent
	{
		// Token: 0x170072D3 RID: 29395
		// (get) Token: 0x06017CE5 RID: 97509 RVA: 0x00906C97 File Offset: 0x00904E97
		internal string TargetCategory
		{
			get
			{
				return MoblogUtility.GetCategory();
			}
		}

		// Token: 0x170072D4 RID: 29396
		// (get) Token: 0x06017CE6 RID: 97510 RVA: 0x00906CA0 File Offset: 0x00904EA0
		private SPListItemCollection CategoriesListItems
		{
			get
			{
				SPList categoriesList = MoblogUtility.GetCategoriesList(this.MobileContext);
				if (categoriesList == null)
				{
					return null;
				}
				int rowLimit = SPMobileUtility.GetRowLimit(this.Web);
				string text = "<FieldRef Name='Title'/>";
				return categoriesList.GetItems(new SPQuery
				{
					RowLimit = (uint)rowLimit,
					ViewFields = text,
					Query = "<OrderBy>" + text + "</OrderBy>"
				});
			}
		}

		// Token: 0x170072D5 RID: 29397
		// (get) Token: 0x06017CE7 RID: 97511 RVA: 0x00906D01 File Offset: 0x00904F01
		internal string AllCategoriesText
		{
			get
			{
				return SPResource.GetString("MobileAllCategoriesText", new object[0]);
			}
		}

		// Token: 0x170072D6 RID: 29398
		// (get) Token: 0x06017CE8 RID: 97512 RVA: 0x00906D14 File Offset: 0x00904F14
		internal string AllCategoriesValue
		{
			get
			{
				int num = -1;
				return Convert.ToString(num, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170072D7 RID: 29399
		// (get) Token: 0x06017CE9 RID: 97513 RVA: 0x00906D2E File Offset: 0x00904F2E
		private MobileListItem AllCategoriesItem
		{
			get
			{
				return new MobileListItem(this.AllCategoriesText, this.AllCategoriesValue);
			}
		}

		// Token: 0x06017CEA RID: 97514 RVA: 0x00906D44 File Offset: 0x00904F44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.CategorySelectionListControl.Items.Clear();
			foreach (object obj in this.CategoriesListItems)
			{
				SPListItem splistItem = (SPListItem)obj;
				if (!this.AllCategoriesText.Equals(splistItem.Title))
				{
					MobileListItem mobileListItem = new MobileListItem();
					mobileListItem.Text = this.GetEllipsisString(splistItem.Title);
					mobileListItem.Value = Convert.ToString(mobileListItem.ID, CultureInfo.InvariantCulture);
					if (!string.IsNullOrEmpty(this.TargetCategory))
					{
						mobileListItem.Selected = this.TargetCategory.Equals(mobileListItem.Text);
					}
					this.CategorySelectionListControl.Items.Add(mobileListItem);
				}
			}
			this.CategorySelectionListControl.Items.Insert(0, this.AllCategoriesItem);
			this.Controls.Add(this.CategorySelectionListControl);
		}

		// Token: 0x170072D8 RID: 29400
		// (get) Token: 0x06017CEB RID: 97515 RVA: 0x00906E4C File Offset: 0x0090504C
		internal SPMobileSafeSelectionList CategorySelectionListControl
		{
			get
			{
				if (this.m_CategorySelectionListControl == null)
				{
					this.m_CategorySelectionListControl = new SPMobileSafeSelectionList();
					this.m_CategorySelectionListControl.BreakAfter = this.BreakAfter;
				}
				return this.m_CategorySelectionListControl;
			}
		}

		// Token: 0x0400F314 RID: 62228
		private SPMobileSafeSelectionList m_CategorySelectionListControl;
	}
}
