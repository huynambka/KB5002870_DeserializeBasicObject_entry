using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B7 RID: 4791
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPCalendarViewStyle : IComparable<SPCalendarViewStyle>
	{
		// Token: 0x0600BDA1 RID: 48545 RVA: 0x004CD739 File Offset: 0x004CB939
		internal SPCalendarViewStyle(SPCalendarViewStyleCollection viewstyles, int iIndex)
		{
			this.m_CalViewStyles = viewstyles;
			this.m_node = this.m_CalViewStyles.CalendarViewStyleXmlNode.ChildNodes.Item(iIndex);
		}

		// Token: 0x0600BDA2 RID: 48546 RVA: 0x004CD764 File Offset: 0x004CB964
		internal SPCalendarViewStyle(SPCalendarViewStyleCollection viewstyles, string strDisplayName, string strType, string strTemplate, bool bDefault, int iSequence, string strAccessKey, string strImageName, int iImageWidth, int iImageHeight)
		{
			this.m_CalViewStyles = viewstyles;
			this.m_strDisplayName = strDisplayName;
			this.m_strTemplate = strTemplate;
			this.m_strType = strType;
			this.m_bDefault = bDefault;
			this.m_iSequence = iSequence;
			this.m_strAccessKey = strAccessKey;
			this.m_strImageName = strImageName;
			this.m_iImageWidth = iImageWidth;
			this.m_iImageHeight = iImageHeight;
		}

		// Token: 0x1700389B RID: 14491
		// (get) Token: 0x0600BDA3 RID: 48547 RVA: 0x004CD7C4 File Offset: 0x004CB9C4
		internal SPCalendarViewStyleCollection ViewStyles
		{
			get
			{
				return this.m_CalViewStyles;
			}
		}

		// Token: 0x1700389C RID: 14492
		// (get) Token: 0x0600BDA4 RID: 48548 RVA: 0x004CD7CC File Offset: 0x004CB9CC
		public string Title
		{
			get
			{
				if (this.m_strDisplayName == null && this.m_node != null)
				{
					this.m_strDisplayName = SPGlobal.GetNamedStringItem(this.m_node, "Title");
				}
				return this.m_strDisplayName;
			}
		}

		// Token: 0x1700389D RID: 14493
		// (get) Token: 0x0600BDA5 RID: 48549 RVA: 0x004CD7FA File Offset: 0x004CB9FA
		public string Template
		{
			get
			{
				if (this.m_strTemplate == null && this.m_node != null)
				{
					this.m_strTemplate = SPGlobal.GetNamedStringItem(this.m_node, "Template");
				}
				return this.m_strTemplate;
			}
		}

		// Token: 0x1700389E RID: 14494
		// (get) Token: 0x0600BDA6 RID: 48550 RVA: 0x004CD828 File Offset: 0x004CBA28
		public string Type
		{
			get
			{
				if (this.m_strType == null && this.m_node != null)
				{
					this.m_strTemplate = SPGlobal.GetNamedStringItem(this.m_node, "Type");
				}
				return this.m_strType;
			}
		}

		// Token: 0x1700389F RID: 14495
		// (get) Token: 0x0600BDA7 RID: 48551 RVA: 0x004CD856 File Offset: 0x004CBA56
		// (set) Token: 0x0600BDA8 RID: 48552 RVA: 0x004CD88B File Offset: 0x004CBA8B
		public bool Default
		{
			get
			{
				if (!this.m_bInitDefault && this.m_node != null)
				{
					this.m_bDefault = SPGlobal.GetNamedBoolItem(this.m_node, "Default");
					this.m_bInitDefault = true;
				}
				return this.m_bDefault;
			}
			set
			{
				this.m_bDefault = value;
				this.m_bInitDefault = true;
			}
		}

		// Token: 0x170038A0 RID: 14496
		// (get) Token: 0x0600BDA9 RID: 48553 RVA: 0x004CD89B File Offset: 0x004CBA9B
		public int Sequence
		{
			get
			{
				if (this.m_iSequence == 0 && this.m_node != null)
				{
					SPGlobal.GetNamedIntItem(this.m_node, "Sequence", out this.m_iSequence);
				}
				return this.m_iSequence;
			}
		}

		// Token: 0x170038A1 RID: 14497
		// (get) Token: 0x0600BDAA RID: 48554 RVA: 0x004CD8CA File Offset: 0x004CBACA
		// (set) Token: 0x0600BDAB RID: 48555 RVA: 0x004CD8F8 File Offset: 0x004CBAF8
		public string AccessKey
		{
			get
			{
				if (this.m_strAccessKey == null && this.m_node != null)
				{
					this.m_strAccessKey = SPGlobal.GetNamedStringItem(this.m_node, "AccessKey");
				}
				return this.m_strAccessKey;
			}
			set
			{
				this.m_strAccessKey = value;
			}
		}

		// Token: 0x170038A2 RID: 14498
		// (get) Token: 0x0600BDAC RID: 48556 RVA: 0x004CD901 File Offset: 0x004CBB01
		// (set) Token: 0x0600BDAD RID: 48557 RVA: 0x004CD92F File Offset: 0x004CBB2F
		public string ImageName
		{
			get
			{
				if (this.m_strImageName == null && this.m_node != null)
				{
					this.m_strImageName = SPGlobal.GetNamedStringItem(this.m_node, "ImageName");
				}
				return this.m_strImageName;
			}
			set
			{
				this.m_strImageName = value;
			}
		}

		// Token: 0x170038A3 RID: 14499
		// (get) Token: 0x0600BDAE RID: 48558 RVA: 0x004CD938 File Offset: 0x004CBB38
		// (set) Token: 0x0600BDAF RID: 48559 RVA: 0x004CD972 File Offset: 0x004CBB72
		public int ImageHeight
		{
			get
			{
				if (this.m_iImageHeight == 0 && this.m_node != null)
				{
					SPGlobal.GetNamedIntItem(this.m_node, "ImageHeight", out this.m_iImageHeight);
				}
				if (this.m_iImageHeight != -1)
				{
					return this.m_iImageHeight;
				}
				return 0;
			}
			set
			{
				this.m_iImageHeight = value;
			}
		}

		// Token: 0x170038A4 RID: 14500
		// (get) Token: 0x0600BDB0 RID: 48560 RVA: 0x004CD97B File Offset: 0x004CBB7B
		// (set) Token: 0x0600BDB1 RID: 48561 RVA: 0x004CD9B5 File Offset: 0x004CBBB5
		public int ImageWidth
		{
			get
			{
				if (this.m_iImageWidth == 0 && this.m_node != null)
				{
					SPGlobal.GetNamedIntItem(this.m_node, "ImageWidth", out this.m_iImageWidth);
				}
				if (this.m_iImageWidth != -1)
				{
					return this.m_iImageWidth;
				}
				return 0;
			}
			set
			{
				this.m_iImageWidth = value;
			}
		}

		// Token: 0x0600BDB2 RID: 48562 RVA: 0x004CD9BE File Offset: 0x004CBBBE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int CompareTo(SPCalendarViewStyle otherViewStyle)
		{
			if (otherViewStyle == null)
			{
				return -1;
			}
			return this.Sequence - otherViewStyle.Sequence;
		}

		// Token: 0x04006F8B RID: 28555
		private const string strDefault = "Default";

		// Token: 0x04006F8C RID: 28556
		private const string strSequence = "Sequence";

		// Token: 0x04006F8D RID: 28557
		private const string strAccessKey = "AccessKey";

		// Token: 0x04006F8E RID: 28558
		private const string strImageName = "ImageName";

		// Token: 0x04006F8F RID: 28559
		private const string strImageWidth = "ImageWidth";

		// Token: 0x04006F90 RID: 28560
		private const string strImageHeight = "ImageHeight";

		// Token: 0x04006F91 RID: 28561
		private SPCalendarViewStyleCollection m_CalViewStyles;

		// Token: 0x04006F92 RID: 28562
		private XmlNode m_node;

		// Token: 0x04006F93 RID: 28563
		private string m_strDisplayName;

		// Token: 0x04006F94 RID: 28564
		private string m_strTemplate;

		// Token: 0x04006F95 RID: 28565
		private string m_strType;

		// Token: 0x04006F96 RID: 28566
		private bool m_bDefault;

		// Token: 0x04006F97 RID: 28567
		private bool m_bInitDefault;

		// Token: 0x04006F98 RID: 28568
		private int m_iSequence;

		// Token: 0x04006F99 RID: 28569
		private string m_strAccessKey;

		// Token: 0x04006F9A RID: 28570
		private string m_strImageName;

		// Token: 0x04006F9B RID: 28571
		private int m_iImageWidth;

		// Token: 0x04006F9C RID: 28572
		private int m_iImageHeight;
	}
}
