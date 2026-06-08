using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200267A RID: 9850
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePostsRefreshNavigation : SPMobileButtonNavigation
	{
		// Token: 0x1700730E RID: 29454
		// (get) Token: 0x06017D67 RID: 97639 RVA: 0x00908324 File Offset: 0x00906524
		public override string RedirectUrl
		{
			get
			{
				if (string.IsNullOrEmpty(base.RedirectUrl))
				{
					string text = string.Empty;
					if (this.CategoryPicker != null)
					{
						string text2 = "bloghome.aspx";
						text = SPMobileUtility.GetPageUrl(text2, this.Web);
						text = MoblogUtility.AppendViewType(text, false);
						SPMobileSafeSelectionList categorySelectionListControl = this.CategoryPicker.CategorySelectionListControl;
						if (categorySelectionListControl.Selection != null)
						{
							string allCategoriesValue = this.CategoryPicker.AllCategoriesValue;
							if (!allCategoriesValue.Equals(categorySelectionListControl.Selection.Value))
							{
								text = MoblogUtility.AppendCategoryQueryString(text, categorySelectionListControl.Selection.Text);
							}
						}
					}
					base.RedirectUrl = text;
				}
				return base.RedirectUrl;
			}
		}

		// Token: 0x1700730F RID: 29455
		// (get) Token: 0x06017D68 RID: 97640 RVA: 0x009083B9 File Offset: 0x009065B9
		public override SPList List
		{
			get
			{
				return MoblogUtility.GetPostsList(this.MobileContext);
			}
		}

		// Token: 0x17007310 RID: 29456
		// (get) Token: 0x06017D69 RID: 97641 RVA: 0x009083C6 File Offset: 0x009065C6
		protected override bool DisplayNavigation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17007311 RID: 29457
		// (get) Token: 0x06017D6A RID: 97642 RVA: 0x009083C9 File Offset: 0x009065C9
		// (set) Token: 0x06017D6B RID: 97643 RVA: 0x009083D1 File Offset: 0x009065D1
		public string ControlForRefresh
		{
			get
			{
				return this.m_ControlForRefresh;
			}
			set
			{
				this.m_ControlForRefresh = value;
			}
		}

		// Token: 0x17007312 RID: 29458
		// (get) Token: 0x06017D6C RID: 97644 RVA: 0x009083DA File Offset: 0x009065DA
		internal SPMobileCategoryPicker CategoryPicker
		{
			get
			{
				if (this.m_CategoryPicker == null)
				{
					this.m_CategoryPicker = this.FindCategoryPicker(base.MobilePage);
				}
				return this.m_CategoryPicker;
			}
		}

		// Token: 0x06017D6D RID: 97645 RVA: 0x009083FC File Offset: 0x009065FC
		internal SPMobileCategoryPicker FindCategoryPicker(Control parent)
		{
			Control control = null;
			foreach (object obj in parent.Controls)
			{
				Control control2 = (Control)obj;
				if (control2.ID == this.ControlForRefresh)
				{
					control = control2;
					break;
				}
				if (control2.Controls.Count > 0)
				{
					control = this.FindCategoryPicker(control2);
					if (control != null)
					{
						break;
					}
				}
			}
			return control as SPMobileCategoryPicker;
		}

		// Token: 0x0400F322 RID: 62242
		private string m_ControlForRefresh;

		// Token: 0x0400F323 RID: 62243
		private SPMobileCategoryPicker m_CategoryPicker;
	}
}
