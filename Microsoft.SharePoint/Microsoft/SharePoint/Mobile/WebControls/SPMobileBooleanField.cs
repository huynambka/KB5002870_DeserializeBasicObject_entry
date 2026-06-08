using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200254D RID: 9549
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileBooleanField : SPMobileBaseChoiceField
	{
		// Token: 0x17007028 RID: 28712
		// (get) Token: 0x060176C2 RID: 95938 RVA: 0x008EEF64 File Offset: 0x008ED164
		public override object Value
		{
			get
			{
				if (this.SelectionListControl.Items.Count > 0)
				{
					return this.SelectionListControl.Items[0].Selected;
				}
				return false;
			}
		}

		// Token: 0x060176C3 RID: 95939 RVA: 0x008EEF9C File Offset: 0x008ED19C
		protected override Control CreateControlForNew()
		{
			Control control = null;
			if (this.Field != null)
			{
				ListItem listItem = new ListItem();
				if (!this.Page.IsPostBack)
				{
					listItem.Selected = Convert.ToBoolean(this.ItemFieldValue, CultureInfo.InvariantCulture);
				}
				base.SelectType = SPMobileBaseChoiceField.ListSelectType.CheckBox;
				this.SelectionListControl.Items.Add(listItem);
				control = this.SelectionListControl;
			}
			return control;
		}

		// Token: 0x17007029 RID: 28713
		// (get) Token: 0x060176C4 RID: 95940 RVA: 0x008EEFFC File Offset: 0x008ED1FC
		internal override bool IsViewFilterField
		{
			get
			{
				return true;
			}
		}
	}
}
