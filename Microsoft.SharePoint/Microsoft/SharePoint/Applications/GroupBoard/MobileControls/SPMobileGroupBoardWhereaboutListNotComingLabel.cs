using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003506 RID: 13574
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListNotComingLabel : SPMobileComponent
	{
		// Token: 0x1700A2C8 RID: 41672
		// (get) Token: 0x0601F9F0 RID: 129520 RVA: 0x00AF87C8 File Offset: 0x00AF69C8
		private bool GoFromHomeFldValue
		{
			get
			{
				string text = "GoFromHome";
				return SPMobileUtility.GetBooleanFieldValue(this.Item, text);
			}
		}

		// Token: 0x0601F9F1 RID: 129521 RVA: 0x00AF87E8 File Offset: 0x00AF69E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.GoFromHomeFldValue)
			{
				this.Controls.Clear();
				this.LabelControl.Text = SPResource.GetString("MobileWANotComingLabelText", new object[0]);
				this.Controls.Add(this.LabelControl);
			}
		}

		// Token: 0x1700A2C9 RID: 41673
		// (get) Token: 0x0601F9F2 RID: 129522 RVA: 0x00AF8834 File Offset: 0x00AF6A34
		protected virtual Label LabelControl
		{
			get
			{
				if (this.m_Label == null)
				{
					this.m_Label = new Label();
					this.m_Label.BreakAfter = this.BreakAfter;
				}
				return this.m_Label;
			}
		}

		// Token: 0x04019E24 RID: 106020
		private Label m_Label;
	}
}
