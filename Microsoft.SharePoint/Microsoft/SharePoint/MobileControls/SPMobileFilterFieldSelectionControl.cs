using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002698 RID: 9880
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileFilterFieldSelectionControl : SPMobileItemFieldIterator
	{
		// Token: 0x1700734C RID: 29516
		// (get) Token: 0x06017DF7 RID: 97783 RVA: 0x00909C94 File Offset: 0x00907E94
		internal SelectionList ViewFieldSelectionList
		{
			get
			{
				if (this.m_viewFieldSelectionList == null)
				{
					this.m_viewFieldSelectionList = new SelectionList
					{
						BreakAfter = this.BreakAfter
					};
				}
				return this.m_viewFieldSelectionList;
			}
		}

		// Token: 0x1700734D RID: 29517
		// (get) Token: 0x06017DF8 RID: 97784 RVA: 0x00909CC8 File Offset: 0x00907EC8
		internal string SelectedViewFieldName
		{
			get
			{
				MobileListItem selection = this.ViewFieldSelectionList.Selection;
				if (selection == null)
				{
					return string.Empty;
				}
				return selection.Value;
			}
		}

		// Token: 0x06017DF9 RID: 97785 RVA: 0x00909CF0 File Offset: 0x00907EF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			foreach (object obj in this.View.ViewFields)
			{
				string text = (string)obj;
				SPField fieldByInternalName = this.List.Fields.GetFieldByInternalName(text, false);
				SPMobileBaseFieldControl spmobileBaseFieldControl = ((fieldByInternalName != null) ? fieldByInternalName.FieldRenderingMobileControl : null);
				if (spmobileBaseFieldControl != null)
				{
					spmobileBaseFieldControl.Field = fieldByInternalName;
					if (spmobileBaseFieldControl.IsViewFilterField)
					{
						MobileListItem mobileListItem = new MobileListItem
						{
							Text = fieldByInternalName.Title,
							Value = text
						};
						if (!base.MobilePage.IsPostBack)
						{
							mobileListItem.Selected = text.Equals(filterFieldQueryString);
						}
						this.ViewFieldSelectionList.Items.Add(mobileListItem);
					}
				}
			}
			this.Controls.Add(this.ViewFieldSelectionList);
		}

		// Token: 0x0400F336 RID: 62262
		private SelectionList m_viewFieldSelectionList;
	}
}
