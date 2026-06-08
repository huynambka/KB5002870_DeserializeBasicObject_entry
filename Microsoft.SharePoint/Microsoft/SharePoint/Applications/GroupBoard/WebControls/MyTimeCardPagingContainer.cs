using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200358C RID: 13708
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyTimeCardPagingContainer : WebControl, INamingContainer
	{
		// Token: 0x0601FDE4 RID: 130532 RVA: 0x00B0BA59 File Offset: 0x00B09C59
		internal MyTimeCardPagingContainer(string absPath, TimeCardContext ctx)
		{
			this.m_absPath = absPath;
			this.m_tcContext = ctx;
			this.m_bRTL = MyTimeCardPagingContainer.IsRightToLeft();
		}

		// Token: 0x1700A3A2 RID: 41890
		// (get) Token: 0x0601FDE5 RID: 130533 RVA: 0x00B0BA94 File Offset: 0x00B09C94
		public string PrevImage
		{
			get
			{
				return this.imageUrl + (this.m_bRTL ? "prevbuttonrtl.gif" : "prevbutton.gif");
			}
		}

		// Token: 0x1700A3A3 RID: 41891
		// (get) Token: 0x0601FDE6 RID: 130534 RVA: 0x00B0BAB5 File Offset: 0x00B09CB5
		public string NextImage
		{
			get
			{
				return this.imageUrl + (this.m_bRTL ? "nextbuttonrtl.gif" : "nextbutton.gif");
			}
		}

		// Token: 0x0601FDE7 RID: 130535 RVA: 0x00B0BAD8 File Offset: 0x00B09CD8
		private static bool IsRightToLeft()
		{
			SPRegionalSettings regionalSettings = SPContext.Current.RegionalSettings;
			return regionalSettings != null && regionalSettings.IsRightToLeft;
		}

		// Token: 0x1700A3A4 RID: 41892
		// (get) Token: 0x0601FDE8 RID: 130536 RVA: 0x00B0BAFB File Offset: 0x00B09CFB
		public string PrevURL
		{
			get
			{
				return this.m_absPath + "?" + this.m_tcContext.PrevMonthQuery;
			}
		}

		// Token: 0x1700A3A5 RID: 41893
		// (get) Token: 0x0601FDE9 RID: 130537 RVA: 0x00B0BB18 File Offset: 0x00B09D18
		public string NextURL
		{
			get
			{
				return this.m_absPath + "?" + this.m_tcContext.NextMonthQuery;
			}
		}

		// Token: 0x1700A3A6 RID: 41894
		// (get) Token: 0x0601FDEA RID: 130538 RVA: 0x00B0BB38 File Offset: 0x00B09D38
		public bool PrevMonthVisible
		{
			get
			{
				return new DateTime(1601, 1, 1).AddMonths(-1) < this.m_tcContext.PrevMonth;
			}
		}

		// Token: 0x1700A3A7 RID: 41895
		// (get) Token: 0x0601FDEB RID: 130539 RVA: 0x00B0BB6C File Offset: 0x00B09D6C
		public bool NextMonthVisible
		{
			get
			{
				return new DateTime(8900, 12, 31).AddMonths(1) > this.m_tcContext.NextMonth;
			}
		}

		// Token: 0x1700A3A8 RID: 41896
		// (get) Token: 0x0601FDEC RID: 130540 RVA: 0x00B0BBA0 File Offset: 0x00B09DA0
		// (set) Token: 0x0601FDED RID: 130541 RVA: 0x00B0BBBB File Offset: 0x00B09DBB
		public SPRegionalSettings RegionalSettings
		{
			get
			{
				if (this.m_regionalSettings == null)
				{
					this.m_regionalSettings = GroupBoardUtility.ContextRegionalSettings();
				}
				return this.m_regionalSettings;
			}
			set
			{
				this.m_regionalSettings = value;
			}
		}

		// Token: 0x1700A3A9 RID: 41897
		// (get) Token: 0x0601FDEE RID: 130542 RVA: 0x00B0BBC4 File Offset: 0x00B09DC4
		public string HeaderMonth
		{
			get
			{
				DateTime dateTime = this.m_tcContext.QueryDate();
				SPRegionalSettings regionalSettings = this.RegionalSettings;
				return GroupBoardUtility.FormatedMonthYear(dateTime, regionalSettings);
			}
		}

		// Token: 0x0601FDEF RID: 130543 RVA: 0x00B0BBEB File Offset: 0x00B09DEB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.DataBind();
		}

		// Token: 0x04019FD8 RID: 106456
		private string imageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/";

		// Token: 0x04019FD9 RID: 106457
		private string m_absPath;

		// Token: 0x04019FDA RID: 106458
		private TimeCardContext m_tcContext;

		// Token: 0x04019FDB RID: 106459
		private bool m_bRTL;

		// Token: 0x04019FDC RID: 106460
		private SPRegionalSettings m_regionalSettings;
	}
}
