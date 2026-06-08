using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002607 RID: 9735
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileModStatField : SPMobileChoiceField
	{
		// Token: 0x06017B26 RID: 97062 RVA: 0x00900040 File Offset: 0x008FE240
		protected override MobileControl CreateControlForDisplay()
		{
			return this.CreateControlForView();
		}

		// Token: 0x06017B27 RID: 97063 RVA: 0x00900048 File Offset: 0x008FE248
		protected override MobileControl CreateControlForView()
		{
			string text = this.Field.GetFieldValueAsText(this.ItemFieldValue);
			if (this.NeedEllipsisRendering)
			{
				text = this.GetEllipsisString(text);
			}
			this.LabelControl.Text = text;
			return this.LabelControl;
		}

		// Token: 0x06017B28 RID: 97064 RVA: 0x00900089 File Offset: 0x008FE289
		protected override string GetEllipsisString(string source)
		{
			if (this.PageType == PAGETYPE.PAGE_VIEW)
			{
				return SPMobileUtility.GetEllipsisString(source, this.TextLengthLimit);
			}
			if (this.PageType == PAGETYPE.PAGE_DISPLAYFORM)
			{
				return SPMobileUtility.GetEllipsisString(source, base.OptionTextLengthLimit);
			}
			return source;
		}
	}
}
