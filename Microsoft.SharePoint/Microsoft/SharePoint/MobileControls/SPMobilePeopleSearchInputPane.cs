using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020026A0 RID: 9888
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePeopleSearchInputPane : Panel
	{
		// Token: 0x17007364 RID: 29540
		// (get) Token: 0x06017E21 RID: 97825 RVA: 0x0090A604 File Offset: 0x00908804
		public override string ID
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "__Mobile_PeopleSearchInput";
			}
		}

		// Token: 0x17007365 RID: 29541
		// (get) Token: 0x06017E22 RID: 97826 RVA: 0x0090A60B File Offset: 0x0090880B
		internal TextBox SearchInputTextBox
		{
			get
			{
				if (this.m_searchInputTextBox == null)
				{
					this.m_searchInputTextBox = new TextBox();
					this.m_searchInputTextBox.BreakAfter = false;
				}
				return this.m_searchInputTextBox;
			}
		}

		// Token: 0x06017E23 RID: 97827 RVA: 0x0090A634 File Offset: 0x00908834
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (!(base.Form is SPMobilePeoplePickerForm))
			{
				return;
			}
			base.OnInit(e);
			this.Controls.Add(this.SearchInputTextBox);
		}

		// Token: 0x0400F33F RID: 62271
		private TextBox m_searchInputTextBox;
	}
}
