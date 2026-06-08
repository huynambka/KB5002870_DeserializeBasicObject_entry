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
	// Token: 0x02003507 RID: 13575
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListNotReturnLabel : SPMobileComponent
	{
		// Token: 0x1700A2CA RID: 41674
		// (get) Token: 0x0601F9F4 RID: 129524 RVA: 0x00AF8868 File Offset: 0x00AF6A68
		private bool GoingHomeFldValue
		{
			get
			{
				string text = "GoingHome";
				return SPMobileUtility.GetBooleanFieldValue(this.Item, text);
			}
		}

		// Token: 0x0601F9F5 RID: 129525 RVA: 0x00AF8888 File Offset: 0x00AF6A88
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.GoingHomeFldValue)
			{
				this.Controls.Clear();
				this.LabelControl.Text = SPResource.GetString("MobileWANotReturnLabelText", new object[0]);
				this.Controls.Add(this.LabelControl);
			}
		}

		// Token: 0x1700A2CB RID: 41675
		// (get) Token: 0x0601F9F6 RID: 129526 RVA: 0x00AF88D4 File Offset: 0x00AF6AD4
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

		// Token: 0x04019E25 RID: 106021
		private Label m_Label;
	}
}
