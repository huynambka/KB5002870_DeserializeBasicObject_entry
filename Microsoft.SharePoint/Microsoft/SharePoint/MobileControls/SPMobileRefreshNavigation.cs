using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002688 RID: 9864
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileRefreshNavigation : SPMobileButtonNavigation
	{
		// Token: 0x1700732D RID: 29485
		// (get) Token: 0x06017DAD RID: 97709 RVA: 0x00908DA0 File Offset: 0x00906FA0
		// (set) Token: 0x06017DAE RID: 97710 RVA: 0x00908E10 File Offset: 0x00907010
		public override string RedirectUrl
		{
			get
			{
				if (string.IsNullOrEmpty(base.RedirectUrl) && this.ListViewIterator != null)
				{
					SelectionList listViewSelectionListControl = this.ListViewIterator.ListViewSelectionListControl;
					string value = listViewSelectionListControl.Selection.Value;
					SPView view = this.List.GetView(new Guid(value));
					string viewUrl = SPMobileUtility.GetViewUrl(this.List, view);
					base.RedirectUrl = SPMobileUtility.AppendViewModeQueryString(viewUrl, SPMobileUtility.GetViewMode());
				}
				return base.RedirectUrl;
			}
			set
			{
				base.RedirectUrl = value;
			}
		}

		// Token: 0x1700732E RID: 29486
		// (get) Token: 0x06017DAF RID: 97711 RVA: 0x00908E19 File Offset: 0x00907019
		// (set) Token: 0x06017DB0 RID: 97712 RVA: 0x00908E21 File Offset: 0x00907021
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

		// Token: 0x1700732F RID: 29487
		// (get) Token: 0x06017DB1 RID: 97713 RVA: 0x00908E2A File Offset: 0x0090702A
		internal SPMobileListViewIterator ListViewIterator
		{
			get
			{
				if (this.m_ListViewIterator == null)
				{
					this.m_ListViewIterator = this.FindListViewIterator(base.MobilePage);
				}
				return this.m_ListViewIterator;
			}
		}

		// Token: 0x06017DB2 RID: 97714 RVA: 0x00908E4C File Offset: 0x0090704C
		internal SPMobileListViewIterator FindListViewIterator(Control parent)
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
					control = this.FindListViewIterator(control2);
					if (control != null)
					{
						break;
					}
				}
			}
			return control as SPMobileListViewIterator;
		}

		// Token: 0x17007330 RID: 29488
		// (get) Token: 0x06017DB3 RID: 97715 RVA: 0x00908ED8 File Offset: 0x009070D8
		protected override bool DisplayNavigation
		{
			get
			{
				return this.ListViewIterator != null && this.ListViewIterator.ListViewSelectionListControl.Items.Count > 1;
			}
		}

		// Token: 0x0400F32A RID: 62250
		private string m_ControlForRefresh;

		// Token: 0x0400F32B RID: 62251
		private SPMobileListViewIterator m_ListViewIterator;
	}
}
