using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200254C RID: 9548
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileAttachmentsField : SPMobileBaseFieldControl
	{
		// Token: 0x17007024 RID: 28708
		// (get) Token: 0x060176BC RID: 95932 RVA: 0x008EED3B File Offset: 0x008ECF3B
		public SPFieldAttachments AttachmentsField
		{
			get
			{
				return this.Field as SPFieldAttachments;
			}
		}

		// Token: 0x17007025 RID: 28709
		// (get) Token: 0x060176BD RID: 95933 RVA: 0x008EED48 File Offset: 0x008ECF48
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_attachmentsfieldtextlimit";
			}
		}

		// Token: 0x17007026 RID: 28710
		// (get) Token: 0x060176BE RID: 95934 RVA: 0x008EED4F File Offset: 0x008ECF4F
		protected override string SubControlNumberLimitKey
		{
			get
			{
				return "mobile_attachmentsfieldnumberlimit";
			}
		}

		// Token: 0x17007027 RID: 28711
		// (get) Token: 0x060176BF RID: 95935 RVA: 0x008EED56 File Offset: 0x008ECF56
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return this.Value != null;
			}
		}

		// Token: 0x060176C0 RID: 95936 RVA: 0x008EED64 File Offset: 0x008ECF64
		protected override Control CreateControlForDisplay()
		{
			bool flag = Convert.ToBoolean(this.ItemFieldValue, CultureInfo.InvariantCulture);
			if (flag && this.ListItem != null && this.Field != null)
			{
				Control control = new SPMobileControlContainer();
				SPAttachmentCollection attachments = this.ListItem.Attachments;
				string urlPrefix = attachments.UrlPrefix;
				int num = 0;
				foreach (object obj in attachments)
				{
					string text = (string)obj;
					if (this.NeedEllipsisRendering && num >= this.SubControlNumberLimit)
					{
						if (control.Controls.Count > 0)
						{
							LiteralText literalText = new LiteralText();
							literalText.Text = this.FieldValueSeparator;
							literalText.BreakAfter = false;
							control.Controls.Add(literalText);
						}
						LiteralText literalText2 = new LiteralText();
						literalText2.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileEllipsisSymbol", new object[0]);
						literalText2.BreakAfter = false;
						control.Controls.Add(literalText2);
						break;
					}
					num++;
					if (control.Controls.Count > 0)
					{
						LiteralText literalText3 = new LiteralText();
						literalText3.Text = this.FieldValueSeparator;
						literalText3.BreakAfter = false;
						control.Controls.Add(literalText3);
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
					control.Controls.Add(link);
				}
				return control;
			}
			return null;
		}
	}
}
