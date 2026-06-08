using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x020034F2 RID: 13554
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPMobileGroupBoardEventListDateRangeContainer : MobileControl, INamingContainer
	{
		// Token: 0x1700A296 RID: 41622
		// (get) Token: 0x0601F98E RID: 129422 RVA: 0x00AF7737 File Offset: 0x00AF5937
		// (set) Token: 0x0601F98F RID: 129423 RVA: 0x00AF773F File Offset: 0x00AF593F
		public virtual string StartDateStr
		{
			get
			{
				return this.m_StartDateStr;
			}
			set
			{
				this.m_StartDateStr = value;
			}
		}

		// Token: 0x1700A297 RID: 41623
		// (get) Token: 0x0601F990 RID: 129424 RVA: 0x00AF7748 File Offset: 0x00AF5948
		// (set) Token: 0x0601F991 RID: 129425 RVA: 0x00AF7750 File Offset: 0x00AF5950
		public virtual string StartTimeStr
		{
			get
			{
				return this.m_StartTimeStr;
			}
			set
			{
				this.m_StartTimeStr = value;
			}
		}

		// Token: 0x1700A298 RID: 41624
		// (get) Token: 0x0601F992 RID: 129426 RVA: 0x00AF7759 File Offset: 0x00AF5959
		// (set) Token: 0x0601F993 RID: 129427 RVA: 0x00AF7761 File Offset: 0x00AF5961
		public virtual string EndDateStr
		{
			get
			{
				return this.m_EndDateStr;
			}
			set
			{
				this.m_EndDateStr = value;
			}
		}

		// Token: 0x1700A299 RID: 41625
		// (get) Token: 0x0601F994 RID: 129428 RVA: 0x00AF776A File Offset: 0x00AF596A
		// (set) Token: 0x0601F995 RID: 129429 RVA: 0x00AF7772 File Offset: 0x00AF5972
		public virtual string EndTimeStr
		{
			get
			{
				return this.m_EndTimeStr;
			}
			set
			{
				this.m_EndTimeStr = value;
			}
		}

		// Token: 0x1700A29A RID: 41626
		// (get) Token: 0x0601F996 RID: 129430
		public abstract string FormatString { get; }

		// Token: 0x1700A29B RID: 41627
		// (get) Token: 0x0601F997 RID: 129431
		public abstract string Text { get; }

		// Token: 0x04019E12 RID: 106002
		private string m_StartDateStr = string.Empty;

		// Token: 0x04019E13 RID: 106003
		private string m_StartTimeStr = string.Empty;

		// Token: 0x04019E14 RID: 106004
		private string m_EndDateStr = string.Empty;

		// Token: 0x04019E15 RID: 106005
		private string m_EndTimeStr = string.Empty;
	}
}
