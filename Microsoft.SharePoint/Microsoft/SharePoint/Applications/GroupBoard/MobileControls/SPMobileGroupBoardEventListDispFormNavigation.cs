using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034FB RID: 13563
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardEventListDispFormNavigation : SPMobileDispFormNavigation
	{
		// Token: 0x1700A2B1 RID: 41649
		// (get) Token: 0x0601F9C0 RID: 129472 RVA: 0x00AF7D70 File Offset: 0x00AF5F70
		protected override string TextLengthLimitKey
		{
			get
			{
				if (this.PageType == PAGETYPE.PAGE_VIEW)
				{
					return "mobile_fieldtextlimitforview";
				}
				return base.TextLengthLimitKey;
			}
		}

		// Token: 0x1700A2B2 RID: 41650
		// (get) Token: 0x0601F9C1 RID: 129473 RVA: 0x00AF7D87 File Offset: 0x00AF5F87
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700A2B3 RID: 41651
		// (get) Token: 0x0601F9C2 RID: 129474 RVA: 0x00AF7D8C File Offset: 0x00AF5F8C
		// (set) Token: 0x0601F9C3 RID: 129475 RVA: 0x00AF7E98 File Offset: 0x00AF6098
		public override string Text
		{
			get
			{
				string text = base.Text;
				if (string.IsNullOrEmpty(text))
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string text2 = "Title";
					if (!SPMobileUtility.IsValidField(this.Item, text2))
					{
						text2 = "LinkTitle";
						if (!SPMobileUtility.IsValidField(this.Item, text2))
						{
							text2 = string.Empty;
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						text = Convert.ToString(this.Item[text2], invariantCulture);
						if (this.NeedEllipsisRendering)
						{
							text = this.GetEllipsisString(text);
						}
					}
					else
					{
						text = SPResource.GetString("MobileListItemNoTitle", new object[0]);
					}
					string text3 = "Location";
					string text4 = (SPMobileUtility.IsValidField(this.Item, text3) ? Convert.ToString(this.Item[text3], invariantCulture) : string.Empty);
					if (!string.IsNullOrEmpty(text4))
					{
						if (this.NeedEllipsisRendering)
						{
							text4 = this.GetEllipsisString(text4);
						}
						string @string = SPResource.GetString("MobileSRPersonalViewLinkFormat", new object[0]);
						text = string.Format(invariantCulture, @string, new object[] { text, text4 });
					}
				}
				return text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1700A2B4 RID: 41652
		// (get) Token: 0x0601F9C4 RID: 129476 RVA: 0x00AF7EA1 File Offset: 0x00AF60A1
		protected override string PageFileName
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return "dispsr.aspx";
			}
		}

		// Token: 0x1700A2B5 RID: 41653
		// (get) Token: 0x0601F9C5 RID: 129477 RVA: 0x00AF7EA8 File Offset: 0x00AF60A8
		protected override bool DisplayNavigation
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601F9C6 RID: 129478 RVA: 0x00AF7EAC File Offset: 0x00AF60AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GenerateUrl()
		{
			string text = SPMobileUtility.GetUrlWithListId(this.PageFileName, this.List);
			if (!string.IsNullOrEmpty(text))
			{
				if (this.View != null)
				{
					text = SPMobileUtility.AppendViewQueryString(text, this.View.ID);
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text2 = Convert.ToString(this.Item["Id"], invariantCulture);
				text = SPMobileUtility.AppendItemQueryString(text, text2);
				text = GroupBoardMobileUtility.AppendDate(text, GroupBoardMobileUtility.GetCurrentDate());
				if (!SPUtility.IsAnonymousAccess)
				{
					int currentUserId = GroupBoardMobileUtility.GetCurrentUserId();
					text = GroupBoardMobileUtility.AppendUserId(text, Convert.ToString(currentUserId, invariantCulture));
				}
			}
			else
			{
				text = base.GenerateUrl();
			}
			return text;
		}
	}
}
