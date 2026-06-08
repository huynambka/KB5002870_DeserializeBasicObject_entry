using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B1 RID: 9137
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPCalendarItemContainer : RenderingTemplateContainer
	{
		// Token: 0x060166A8 RID: 91816 RVA: 0x00894574 File Offset: 0x00892774
		public SPCalendarItemContainer(object obj)
		{
			this.m_Obj = obj;
			ISPCalendarItem ispcalendarItem = this.m_Obj as ISPCalendarItem;
			if (ispcalendarItem != null)
			{
				this.m_bRecurrence = ispcalendarItem.IsRecurrence;
				this.m_bRecurrenceException = ispcalendarItem.IsRecurrenceException;
			}
		}

		// Token: 0x17006B4F RID: 27471
		// (get) Token: 0x060166A9 RID: 91817 RVA: 0x008945EC File Offset: 0x008927EC
		// (set) Token: 0x060166AA RID: 91818 RVA: 0x008945F4 File Offset: 0x008927F4
		public new bool DataBinding
		{
			get
			{
				return this.m_bDataBind;
			}
			set
			{
				this.m_bDataBind = value;
			}
		}

		// Token: 0x17006B50 RID: 27472
		// (get) Token: 0x060166AB RID: 91819 RVA: 0x008945FD File Offset: 0x008927FD
		public new object DataItem
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Obj;
			}
		}

		// Token: 0x17006B51 RID: 27473
		// (get) Token: 0x060166AC RID: 91820 RVA: 0x00894605 File Offset: 0x00892805
		// (set) Token: 0x060166AD RID: 91821 RVA: 0x0089460D File Offset: 0x0089280D
		public string DateTimeString
		{
			get
			{
				return this.m_strDateTime;
			}
			set
			{
				this.m_strDateTime = value;
			}
		}

		// Token: 0x17006B52 RID: 27474
		// (get) Token: 0x060166AE RID: 91822 RVA: 0x00894616 File Offset: 0x00892816
		// (set) Token: 0x060166AF RID: 91823 RVA: 0x0089461E File Offset: 0x0089281E
		public string DivClass
		{
			get
			{
				return this.m_strDivCssClass;
			}
			set
			{
				this.m_strDivCssClass = value;
			}
		}

		// Token: 0x17006B53 RID: 27475
		// (get) Token: 0x060166B0 RID: 91824 RVA: 0x00894627 File Offset: 0x00892827
		// (set) Token: 0x060166B1 RID: 91825 RVA: 0x0089462F File Offset: 0x0089282F
		public int TabIndex
		{
			get
			{
				return this.m_tabIndex;
			}
			set
			{
				this.m_tabIndex = value;
			}
		}

		// Token: 0x17006B54 RID: 27476
		// (get) Token: 0x060166B2 RID: 91826 RVA: 0x00894638 File Offset: 0x00892838
		// (set) Token: 0x060166B3 RID: 91827 RVA: 0x00894640 File Offset: 0x00892840
		public string MultiLineBreak
		{
			get
			{
				return this.m_MultiLineBreak;
			}
			set
			{
				this.m_MultiLineBreak = value;
			}
		}

		// Token: 0x17006B55 RID: 27477
		// (get) Token: 0x060166B4 RID: 91828 RVA: 0x00894649 File Offset: 0x00892849
		public string ExceptionExtension
		{
			get
			{
				if (!this.m_bRecurrenceException)
				{
					return "";
				}
				return "Ex";
			}
		}

		// Token: 0x17006B56 RID: 27478
		// (get) Token: 0x060166B5 RID: 91829 RVA: 0x0089465E File Offset: 0x0089285E
		public string ToolTip
		{
			get
			{
				if (!this.m_bRecurrence)
				{
					return "";
				}
				if (!this.m_bRecurrenceException)
				{
					return this.m_strRecurEvent;
				}
				return this.m_strExcepEvent;
			}
		}

		// Token: 0x17006B57 RID: 27479
		// (get) Token: 0x060166B6 RID: 91830 RVA: 0x00894683 File Offset: 0x00892883
		// (set) Token: 0x060166B7 RID: 91831 RVA: 0x0089468B File Offset: 0x0089288B
		public bool IsRecurrenceException
		{
			get
			{
				return this.m_bRecurrenceException;
			}
			set
			{
				this.m_bRecurrenceException = value;
			}
		}

		// Token: 0x17006B58 RID: 27480
		// (get) Token: 0x060166B8 RID: 91832 RVA: 0x00894694 File Offset: 0x00892894
		public string RecurrenceIconVisible
		{
			get
			{
				if (!this.m_bRecurrence)
				{
					return "ms-cal-hidden";
				}
				return "";
			}
		}

		// Token: 0x17006B59 RID: 27481
		// (get) Token: 0x060166B9 RID: 91833 RVA: 0x008946A9 File Offset: 0x008928A9
		// (set) Token: 0x060166BA RID: 91834 RVA: 0x008946B1 File Offset: 0x008928B1
		public bool IsRecurrence
		{
			get
			{
				return this.m_bRecurrence;
			}
			set
			{
				this.m_bRecurrence = value;
			}
		}

		// Token: 0x0400E572 RID: 58738
		private object m_Obj;

		// Token: 0x0400E573 RID: 58739
		private string m_strDateTime;

		// Token: 0x0400E574 RID: 58740
		private string m_strDivCssClass;

		// Token: 0x0400E575 RID: 58741
		private bool m_bDataBind;

		// Token: 0x0400E576 RID: 58742
		private int m_tabIndex;

		// Token: 0x0400E577 RID: 58743
		private string m_MultiLineBreak = string.Empty;

		// Token: 0x0400E578 RID: 58744
		private bool m_bRecurrenceException;

		// Token: 0x0400E579 RID: 58745
		private bool m_bRecurrence;

		// Token: 0x0400E57A RID: 58746
		private string m_strRecurEvent = SPResource.GetString("CalendarRecurEventAltText", new object[0]);

		// Token: 0x0400E57B RID: 58747
		private string m_strExcepEvent = SPResource.GetString("CalendarExceEventAltText", new object[0]);
	}
}
