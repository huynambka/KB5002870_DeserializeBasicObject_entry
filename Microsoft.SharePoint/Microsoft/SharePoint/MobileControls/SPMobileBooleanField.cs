using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002604 RID: 9732
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileBooleanField : SPMobileBaseChoiceField
	{
		// Token: 0x17007215 RID: 29205
		// (get) Token: 0x06017B17 RID: 97047 RVA: 0x008FFC74 File Offset: 0x008FDE74
		public override object Value
		{
			get
			{
				return this.SelectionListControl.Selection != null;
			}
		}

		// Token: 0x06017B18 RID: 97048 RVA: 0x008FFC8C File Offset: 0x008FDE8C
		protected override MobileControl CreateControlForNew()
		{
			MobileControl mobileControl = null;
			if (this.Field != null)
			{
				MobileListItem mobileListItem = new MobileListItem();
				if (!this.Page.IsPostBack)
				{
					mobileListItem.Selected = Convert.ToBoolean(this.ItemFieldValue, CultureInfo.InvariantCulture);
				}
				this.SelectionListControl.SelectType = ListSelectType.CheckBox;
				this.SelectionListControl.Items.Add(mobileListItem);
				mobileControl = this.SelectionListControl;
			}
			return mobileControl;
		}

		// Token: 0x17007216 RID: 29206
		// (get) Token: 0x06017B19 RID: 97049 RVA: 0x008FFCF1 File Offset: 0x008FDEF1
		internal override bool IsViewFilterField
		{
			get
			{
				return true;
			}
		}
	}
}
