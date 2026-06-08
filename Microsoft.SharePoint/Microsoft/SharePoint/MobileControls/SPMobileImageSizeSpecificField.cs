using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025EC RID: 9708
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileImageSizeSpecificField : SPMobileComputedField
	{
		// Token: 0x170071C4 RID: 29124
		// (get) Token: 0x06017A7A RID: 96890 RVA: 0x008FD7D0 File Offset: 0x008FB9D0
		public override int TextLengthLimit
		{
			get
			{
				string text = this.TextLengthLimitKey;
				if (this.IsView)
				{
					text = this.TextLengthLimitKeyForView;
				}
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, text);
			}
		}

		// Token: 0x170071C5 RID: 29125
		// (get) Token: 0x06017A7B RID: 96891 RVA: 0x008FD7FF File Offset: 0x008FB9FF
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017A7C RID: 96892 RVA: 0x008FD804 File Offset: 0x008FBA04
		protected override MobileControl CreateControlForView()
		{
			string text = "ImageWidth";
			string text2 = "ImageHeight";
			bool flag = SPMobileUtility.IsValidField(this.Item, text);
			bool flag2 = SPMobileUtility.IsValidField(this.Item, text2);
			if (flag && flag2)
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text3 = Convert.ToString(this.Item[text], invariantCulture);
				string text4 = Convert.ToString(this.Item[text2], invariantCulture);
				if (!text3.Equals("0"))
				{
					string text5 = SPResource.GetString("MobileImageSize", new object[] { text3, text4 });
					int textLengthLimit = this.TextLengthLimit;
					if (this.NeedEllipsisRendering)
					{
						text5 = SPMobileUtility.GetEllipsisString(text5, textLengthLimit);
					}
					this.LabelControl.Text = text5;
				}
			}
			return this.LabelControl;
		}
	}
}
