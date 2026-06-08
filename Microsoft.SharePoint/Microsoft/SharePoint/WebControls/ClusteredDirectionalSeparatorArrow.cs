using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C5 RID: 9157
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClusteredDirectionalSeparatorArrow : WebControl
	{
		// Token: 0x06016802 RID: 92162 RVA: 0x0089BC44 File Offset: 0x00899E44
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			ClusteredDirectionalImage clusteredDirectionalImage = new ClusteredDirectionalImage();
			clusteredDirectionalImage.AlternateText = this.AlternateText;
			if (this.ClassName != null)
			{
				clusteredDirectionalImage.ClassName = this.ClassName;
			}
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				clusteredDirectionalImage.ImageUrl = SPUtility.GetThemedImageUrl("/_layouts/15/images/spcommon.png?rev=43", "spcommon");
				clusteredDirectionalImage.LTRHeight = 16;
				clusteredDirectionalImage.LTROffsetX = 109;
				clusteredDirectionalImage.LTROffsetY = 232;
				clusteredDirectionalImage.LTRWidth = 16;
				clusteredDirectionalImage.RTLHeight = 16;
				clusteredDirectionalImage.RTLOffsetX = 235;
				clusteredDirectionalImage.RTLOffsetY = 228;
				clusteredDirectionalImage.RTLWidth = 16;
			}
			else
			{
				clusteredDirectionalImage.ImageUrl = "/_layouts/images/fgimg.png";
				clusteredDirectionalImage.LTRHeight = 11;
				clusteredDirectionalImage.LTROffsetX = 0;
				clusteredDirectionalImage.LTROffsetY = 585;
				clusteredDirectionalImage.LTRWidth = 11;
				clusteredDirectionalImage.RTLHeight = 11;
				clusteredDirectionalImage.RTLOffsetX = 0;
				clusteredDirectionalImage.RTLOffsetY = 596;
				clusteredDirectionalImage.RTLWidth = 11;
			}
			this.Controls.Add(clusteredDirectionalImage);
		}

		// Token: 0x17006BD5 RID: 27605
		// (get) Token: 0x06016803 RID: 92163 RVA: 0x0089BD6C File Offset: 0x00899F6C
		// (set) Token: 0x06016804 RID: 92164 RVA: 0x0089BD74 File Offset: 0x00899F74
		public string ClassName { get; set; }

		// Token: 0x17006BD6 RID: 27606
		// (get) Token: 0x06016805 RID: 92165 RVA: 0x0089BD7D File Offset: 0x00899F7D
		// (set) Token: 0x06016806 RID: 92166 RVA: 0x0089BD85 File Offset: 0x00899F85
		public string AlternateText
		{
			get
			{
				return this.m_alternateText;
			}
			set
			{
				this.m_alternateText = value;
			}
		}

		// Token: 0x0400E648 RID: 58952
		private string m_alternateText = ":";
	}
}
