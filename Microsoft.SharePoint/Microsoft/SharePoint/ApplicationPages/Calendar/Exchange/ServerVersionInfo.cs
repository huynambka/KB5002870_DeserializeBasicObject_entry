using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000F14 RID: 3860
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(AnonymousType = true, Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[Serializable]
	public class ServerVersionInfo
	{
		// Token: 0x1700309A RID: 12442
		// (get) Token: 0x06009EB9 RID: 40633 RVA: 0x0040CA2E File Offset: 0x0040AC2E
		// (set) Token: 0x06009EBA RID: 40634 RVA: 0x0040CA36 File Offset: 0x0040AC36
		[XmlAttribute]
		public int MajorVersion
		{
			get
			{
				return this.majorVersionField;
			}
			set
			{
				this.majorVersionField = value;
			}
		}

		// Token: 0x1700309B RID: 12443
		// (get) Token: 0x06009EBB RID: 40635 RVA: 0x0040CA3F File Offset: 0x0040AC3F
		// (set) Token: 0x06009EBC RID: 40636 RVA: 0x0040CA47 File Offset: 0x0040AC47
		[XmlIgnore]
		public bool MajorVersionSpecified
		{
			get
			{
				return this.majorVersionFieldSpecified;
			}
			set
			{
				this.majorVersionFieldSpecified = value;
			}
		}

		// Token: 0x1700309C RID: 12444
		// (get) Token: 0x06009EBD RID: 40637 RVA: 0x0040CA50 File Offset: 0x0040AC50
		// (set) Token: 0x06009EBE RID: 40638 RVA: 0x0040CA58 File Offset: 0x0040AC58
		[XmlAttribute]
		public int MinorVersion
		{
			get
			{
				return this.minorVersionField;
			}
			set
			{
				this.minorVersionField = value;
			}
		}

		// Token: 0x1700309D RID: 12445
		// (get) Token: 0x06009EBF RID: 40639 RVA: 0x0040CA61 File Offset: 0x0040AC61
		// (set) Token: 0x06009EC0 RID: 40640 RVA: 0x0040CA69 File Offset: 0x0040AC69
		[XmlIgnore]
		public bool MinorVersionSpecified
		{
			get
			{
				return this.minorVersionFieldSpecified;
			}
			set
			{
				this.minorVersionFieldSpecified = value;
			}
		}

		// Token: 0x1700309E RID: 12446
		// (get) Token: 0x06009EC1 RID: 40641 RVA: 0x0040CA72 File Offset: 0x0040AC72
		// (set) Token: 0x06009EC2 RID: 40642 RVA: 0x0040CA7A File Offset: 0x0040AC7A
		[XmlAttribute]
		public int MajorBuildNumber
		{
			get
			{
				return this.majorBuildNumberField;
			}
			set
			{
				this.majorBuildNumberField = value;
			}
		}

		// Token: 0x1700309F RID: 12447
		// (get) Token: 0x06009EC3 RID: 40643 RVA: 0x0040CA83 File Offset: 0x0040AC83
		// (set) Token: 0x06009EC4 RID: 40644 RVA: 0x0040CA8B File Offset: 0x0040AC8B
		[XmlIgnore]
		public bool MajorBuildNumberSpecified
		{
			get
			{
				return this.majorBuildNumberFieldSpecified;
			}
			set
			{
				this.majorBuildNumberFieldSpecified = value;
			}
		}

		// Token: 0x170030A0 RID: 12448
		// (get) Token: 0x06009EC5 RID: 40645 RVA: 0x0040CA94 File Offset: 0x0040AC94
		// (set) Token: 0x06009EC6 RID: 40646 RVA: 0x0040CA9C File Offset: 0x0040AC9C
		[XmlAttribute]
		public int MinorBuildNumber
		{
			get
			{
				return this.minorBuildNumberField;
			}
			set
			{
				this.minorBuildNumberField = value;
			}
		}

		// Token: 0x170030A1 RID: 12449
		// (get) Token: 0x06009EC7 RID: 40647 RVA: 0x0040CAA5 File Offset: 0x0040ACA5
		// (set) Token: 0x06009EC8 RID: 40648 RVA: 0x0040CAAD File Offset: 0x0040ACAD
		[XmlIgnore]
		public bool MinorBuildNumberSpecified
		{
			get
			{
				return this.minorBuildNumberFieldSpecified;
			}
			set
			{
				this.minorBuildNumberFieldSpecified = value;
			}
		}

		// Token: 0x170030A2 RID: 12450
		// (get) Token: 0x06009EC9 RID: 40649 RVA: 0x0040CAB6 File Offset: 0x0040ACB6
		// (set) Token: 0x06009ECA RID: 40650 RVA: 0x0040CABE File Offset: 0x0040ACBE
		[XmlAttribute]
		public string Version
		{
			get
			{
				return this.versionField;
			}
			set
			{
				this.versionField = value;
			}
		}

		// Token: 0x04005ACD RID: 23245
		private int majorVersionField;

		// Token: 0x04005ACE RID: 23246
		private bool majorVersionFieldSpecified;

		// Token: 0x04005ACF RID: 23247
		private int minorVersionField;

		// Token: 0x04005AD0 RID: 23248
		private bool minorVersionFieldSpecified;

		// Token: 0x04005AD1 RID: 23249
		private int majorBuildNumberField;

		// Token: 0x04005AD2 RID: 23250
		private bool majorBuildNumberFieldSpecified;

		// Token: 0x04005AD3 RID: 23251
		private int minorBuildNumberField;

		// Token: 0x04005AD4 RID: 23252
		private bool minorBuildNumberFieldSpecified;

		// Token: 0x04005AD5 RID: 23253
		private string versionField;
	}
}
