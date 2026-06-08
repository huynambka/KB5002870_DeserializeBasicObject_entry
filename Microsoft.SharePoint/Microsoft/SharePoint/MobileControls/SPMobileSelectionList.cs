using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025FD RID: 9725
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSelectionList : SelectionList
	{
		// Token: 0x06017AEC RID: 97004 RVA: 0x008FF311 File Offset: 0x008FD511
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.Form.Activate += this.OnFormActivate;
			base.Form.Deactivate += this.OnFormDeactivate;
			base.OnInit(e);
		}

		// Token: 0x06017AED RID: 97005 RVA: 0x008FF348 File Offset: 0x008FD548
		private void OnFormActivate(object sender, EventArgs e)
		{
			this.m_formActivated = true;
		}

		// Token: 0x06017AEE RID: 97006 RVA: 0x008FF351 File Offset: 0x008FD551
		private void OnFormDeactivate(object sender, EventArgs e)
		{
			this.m_formDeactivated = true;
		}

		// Token: 0x17007206 RID: 29190
		// (get) Token: 0x06017AEF RID: 97007 RVA: 0x008FF35A File Offset: 0x008FD55A
		private bool IsFormReactivated
		{
			get
			{
				return base.MobilePage.IsPostBack && this.m_formActivated;
			}
		}

		// Token: 0x17007207 RID: 29191
		// (get) Token: 0x06017AF0 RID: 97008 RVA: 0x008FF371 File Offset: 0x008FD571
		private bool IsPostBackOnDeactiveForm
		{
			get
			{
				return !this.m_formDeactivated && base.Form != base.MobilePage.ActiveForm;
			}
		}

		// Token: 0x06017AF1 RID: 97009 RVA: 0x008FF394 File Offset: 0x008FD594
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadPrivateViewState(object state)
		{
			if (!base.IsMultiSelect)
			{
				base.SelectedIndex = Convert.ToInt32(state, CultureInfo.InvariantCulture);
				return;
			}
			if (base.Items.Count == 1)
			{
				string text = string.Empty;
				if (this.IsPostBackOnDeactiveForm || this.IsFormReactivated)
				{
					base.SelectedIndex = Convert.ToInt32(state, CultureInfo.InvariantCulture);
					return;
				}
				text = SPRequestParameterUtility.GetValue<string>(base.MobilePage.Request, this.ClientID, SPRequestParameterSource.Form);
				if (string.IsNullOrEmpty(text))
				{
					base.SelectedIndex = -1;
					return;
				}
			}
			else
			{
				List<int> list = state as List<int>;
				foreach (int num in list)
				{
					if (num < base.Items.Count)
					{
						base.Items[num].Selected = true;
					}
				}
			}
		}

		// Token: 0x06017AF2 RID: 97010 RVA: 0x008FF47C File Offset: 0x008FD67C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SavePrivateViewState()
		{
			if (!base.IsMultiSelect)
			{
				return base.SelectedIndex;
			}
			if (base.Items.Count == 1)
			{
				return base.SelectedIndex;
			}
			int num = 0;
			List<int> list = new List<int>();
			foreach (object obj in base.Items)
			{
				MobileListItem mobileListItem = (MobileListItem)obj;
				if (mobileListItem.Selected)
				{
					list.Add(num);
				}
				num++;
			}
			return list;
		}

		// Token: 0x0400F2A7 RID: 62119
		private bool m_formActivated;

		// Token: 0x0400F2A8 RID: 62120
		private bool m_formDeactivated;
	}
}
