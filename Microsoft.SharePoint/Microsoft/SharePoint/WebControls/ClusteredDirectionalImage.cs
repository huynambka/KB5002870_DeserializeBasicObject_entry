using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C4 RID: 9156
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ClusteredDirectionalImage : ClusteredImage
	{
		// Token: 0x17006BC9 RID: 27593
		// (get) Token: 0x060167E9 RID: 92137 RVA: 0x0089BA8B File Offset: 0x00899C8B
		// (set) Token: 0x060167EA RID: 92138 RVA: 0x0089BA93 File Offset: 0x00899C93
		public int LTROffsetX { get; set; }

		// Token: 0x17006BCA RID: 27594
		// (get) Token: 0x060167EB RID: 92139 RVA: 0x0089BA9C File Offset: 0x00899C9C
		// (set) Token: 0x060167EC RID: 92140 RVA: 0x0089BAA4 File Offset: 0x00899CA4
		public int RTLOffsetX { get; set; }

		// Token: 0x17006BCB RID: 27595
		// (get) Token: 0x060167ED RID: 92141 RVA: 0x0089BAAD File Offset: 0x00899CAD
		// (set) Token: 0x060167EE RID: 92142 RVA: 0x0089BAD8 File Offset: 0x00899CD8
		public override int OffsetX
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTROffsetX;
				}
				return this.RTLOffsetX;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLOffsetX = value;
				this.LTROffsetX = value;
			}
		}

		// Token: 0x17006BCC RID: 27596
		// (get) Token: 0x060167EF RID: 92143 RVA: 0x0089BAF5 File Offset: 0x00899CF5
		// (set) Token: 0x060167F0 RID: 92144 RVA: 0x0089BAFD File Offset: 0x00899CFD
		public int LTROffsetY { get; set; }

		// Token: 0x17006BCD RID: 27597
		// (get) Token: 0x060167F1 RID: 92145 RVA: 0x0089BB06 File Offset: 0x00899D06
		// (set) Token: 0x060167F2 RID: 92146 RVA: 0x0089BB0E File Offset: 0x00899D0E
		public int RTLOffsetY { get; set; }

		// Token: 0x17006BCE RID: 27598
		// (get) Token: 0x060167F3 RID: 92147 RVA: 0x0089BB17 File Offset: 0x00899D17
		// (set) Token: 0x060167F4 RID: 92148 RVA: 0x0089BB44 File Offset: 0x00899D44
		public override int OffsetY
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTROffsetY;
				}
				return this.RTLOffsetY;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLOffsetY = value;
				this.LTROffsetY = value;
			}
		}

		// Token: 0x17006BCF RID: 27599
		// (get) Token: 0x060167F5 RID: 92149 RVA: 0x0089BB61 File Offset: 0x00899D61
		// (set) Token: 0x060167F6 RID: 92150 RVA: 0x0089BB69 File Offset: 0x00899D69
		public Unit LTRWidth { get; set; }

		// Token: 0x17006BD0 RID: 27600
		// (get) Token: 0x060167F7 RID: 92151 RVA: 0x0089BB72 File Offset: 0x00899D72
		// (set) Token: 0x060167F8 RID: 92152 RVA: 0x0089BB7A File Offset: 0x00899D7A
		public Unit RTLWidth { get; set; }

		// Token: 0x17006BD1 RID: 27601
		// (get) Token: 0x060167F9 RID: 92153 RVA: 0x0089BB83 File Offset: 0x00899D83
		// (set) Token: 0x060167FA RID: 92154 RVA: 0x0089BBB0 File Offset: 0x00899DB0
		public override Unit Width
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRWidth;
				}
				return this.RTLWidth;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLWidth = value;
				this.LTRWidth = value;
			}
		}

		// Token: 0x17006BD2 RID: 27602
		// (get) Token: 0x060167FB RID: 92155 RVA: 0x0089BBCD File Offset: 0x00899DCD
		// (set) Token: 0x060167FC RID: 92156 RVA: 0x0089BBD5 File Offset: 0x00899DD5
		public Unit LTRHeight { get; set; }

		// Token: 0x17006BD3 RID: 27603
		// (get) Token: 0x060167FD RID: 92157 RVA: 0x0089BBDE File Offset: 0x00899DDE
		// (set) Token: 0x060167FE RID: 92158 RVA: 0x0089BBE6 File Offset: 0x00899DE6
		public Unit RTLHeight { get; set; }

		// Token: 0x17006BD4 RID: 27604
		// (get) Token: 0x060167FF RID: 92159 RVA: 0x0089BBEF File Offset: 0x00899DEF
		// (set) Token: 0x06016800 RID: 92160 RVA: 0x0089BC1C File Offset: 0x00899E1C
		public override Unit Height
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (SPResource.GetString("DirectionDirValue", new object[0]) == "ltr")
				{
					return this.LTRHeight;
				}
				return this.RTLHeight;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.RTLHeight = value;
				this.LTRHeight = value;
			}
		}
	}
}
