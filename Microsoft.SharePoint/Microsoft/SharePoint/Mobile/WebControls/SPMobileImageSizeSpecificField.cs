using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002536 RID: 9526
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileImageSizeSpecificField : SPMobileComputedField
	{
		// Token: 0x17006FF6 RID: 28662
		// (get) Token: 0x06017654 RID: 95828 RVA: 0x008ED514 File Offset: 0x008EB714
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

		// Token: 0x17006FF7 RID: 28663
		// (get) Token: 0x06017655 RID: 95829 RVA: 0x008ED543 File Offset: 0x008EB743
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017656 RID: 95830 RVA: 0x008ED548 File Offset: 0x008EB748
		protected override Control CreateControlForView()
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
					string text5 = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileImageSize", new object[] { text3, text4 });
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
