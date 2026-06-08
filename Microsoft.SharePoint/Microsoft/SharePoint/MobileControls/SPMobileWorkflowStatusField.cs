using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002608 RID: 9736
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileWorkflowStatusField : SPMobileChoiceField
	{
		// Token: 0x06017B2A RID: 97066 RVA: 0x009000C0 File Offset: 0x008FE2C0
		protected override MobileControl CreateControlForDisplay()
		{
			this.LabelControl.Text = this.GetStatusText(this.TextLengthLimit);
			return this.LabelControl;
		}

		// Token: 0x06017B2B RID: 97067 RVA: 0x009000DF File Offset: 0x008FE2DF
		protected override MobileControl CreateControlForView()
		{
			this.LabelControl.Text = this.GetStatusText(base.OptionTextLengthLimit);
			return this.LabelControl;
		}

		// Token: 0x06017B2C RID: 97068 RVA: 0x00900100 File Offset: 0x008FE300
		private string GetStatusText(int textLimit)
		{
			string fieldValueAsText = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (!this.NeedEllipsisRendering)
			{
				return fieldValueAsText;
			}
			return SPMobileUtility.GetEllipsisString(fieldValueAsText, textLimit);
		}
	}
}
