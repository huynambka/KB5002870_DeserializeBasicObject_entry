using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002603 RID: 9731
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileAttachmentsField : SPMobileBaseFieldControl
	{
		// Token: 0x17007211 RID: 29201
		// (get) Token: 0x06017B11 RID: 97041 RVA: 0x008FFA47 File Offset: 0x008FDC47
		public SPFieldAttachments AttachmentsField
		{
			get
			{
				return this.Field as SPFieldAttachments;
			}
		}

		// Token: 0x17007212 RID: 29202
		// (get) Token: 0x06017B12 RID: 97042 RVA: 0x008FFA54 File Offset: 0x008FDC54
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_attachmentsfieldtextlimit";
			}
		}

		// Token: 0x17007213 RID: 29203
		// (get) Token: 0x06017B13 RID: 97043 RVA: 0x008FFA5B File Offset: 0x008FDC5B
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_attachmentsfieldnumberlimit";
			}
		}

		// Token: 0x17007214 RID: 29204
		// (get) Token: 0x06017B14 RID: 97044 RVA: 0x008FFA62 File Offset: 0x008FDC62
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return this.Value != null;
			}
		}

		// Token: 0x06017B15 RID: 97045 RVA: 0x008FFA70 File Offset: 0x008FDC70
		protected override MobileControl CreateControlForDisplay()
		{
			bool flag = Convert.ToBoolean(this.ItemFieldValue, CultureInfo.InvariantCulture);
			if (flag && this.ListItem != null && this.Field != null)
			{
				MobileControl mobileControl = new SPMobileControlContainer();
				mobileControl.BreakAfter = this.BreakAfter;
				SPAttachmentCollection attachments = this.ListItem.Attachments;
				string urlPrefix = attachments.UrlPrefix;
				int num = 0;
				foreach (object obj in attachments)
				{
					string text = (string)obj;
					if (this.NeedEllipsisRendering && num >= this.SubControlNumberLimit)
					{
						if (mobileControl.Controls.Count > 0)
						{
							LiteralText literalText = new LiteralText();
							literalText.Text = this.FieldValueSeparator;
							literalText.BreakAfter = false;
							mobileControl.Controls.Add(literalText);
						}
						LiteralText literalText2 = new LiteralText();
						literalText2.Text = SPResource.GetString("MobileEllipsisSymbol", new object[0]);
						literalText2.BreakAfter = false;
						mobileControl.Controls.Add(literalText2);
						break;
					}
					num++;
					if (mobileControl.Controls.Count > 0)
					{
						LiteralText literalText3 = new LiteralText();
						literalText3.Text = this.FieldValueSeparator;
						literalText3.BreakAfter = false;
						mobileControl.Controls.Add(literalText3);
					}
					string text2 = text;
					if (this.NeedEllipsisRendering)
					{
						text2 = this.GetEllipsisString(text);
					}
					string text3 = SPHttpUtility.UrlPathEncode(urlPrefix + text, true, true);
					text3 = SPMobileUtility.AppendMobileQueryString(text3, true);
					if (SPMobileUtility.GetViewerForTheFile(text3) != null)
					{
						text3 = SPMobileUtility.AppendSourceQueryString(text3, SPMobileUtility.GetCurrentUrl());
					}
					Link link = new Link
					{
						Text = text2,
						NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(text3),
						BreakAfter = false
					};
					mobileControl.Controls.Add(link);
				}
				return mobileControl;
			}
			return null;
		}
	}
}
