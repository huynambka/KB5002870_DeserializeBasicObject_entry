using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DEB RID: 3563
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class CompleteNameType
	{
		// Token: 0x17002E34 RID: 11828
		// (get) Token: 0x060098F8 RID: 39160 RVA: 0x004099B2 File Offset: 0x00407BB2
		// (set) Token: 0x060098F9 RID: 39161 RVA: 0x004099BA File Offset: 0x00407BBA
		[XmlElement(Order = 0)]
		public string Title
		{
			get
			{
				return this.titleField;
			}
			set
			{
				this.titleField = value;
			}
		}

		// Token: 0x17002E35 RID: 11829
		// (get) Token: 0x060098FA RID: 39162 RVA: 0x004099C3 File Offset: 0x00407BC3
		// (set) Token: 0x060098FB RID: 39163 RVA: 0x004099CB File Offset: 0x00407BCB
		[XmlElement(Order = 1)]
		public string FirstName
		{
			get
			{
				return this.firstNameField;
			}
			set
			{
				this.firstNameField = value;
			}
		}

		// Token: 0x17002E36 RID: 11830
		// (get) Token: 0x060098FC RID: 39164 RVA: 0x004099D4 File Offset: 0x00407BD4
		// (set) Token: 0x060098FD RID: 39165 RVA: 0x004099DC File Offset: 0x00407BDC
		[XmlElement(Order = 2)]
		public string MiddleName
		{
			get
			{
				return this.middleNameField;
			}
			set
			{
				this.middleNameField = value;
			}
		}

		// Token: 0x17002E37 RID: 11831
		// (get) Token: 0x060098FE RID: 39166 RVA: 0x004099E5 File Offset: 0x00407BE5
		// (set) Token: 0x060098FF RID: 39167 RVA: 0x004099ED File Offset: 0x00407BED
		[XmlElement(Order = 3)]
		public string LastName
		{
			get
			{
				return this.lastNameField;
			}
			set
			{
				this.lastNameField = value;
			}
		}

		// Token: 0x17002E38 RID: 11832
		// (get) Token: 0x06009900 RID: 39168 RVA: 0x004099F6 File Offset: 0x00407BF6
		// (set) Token: 0x06009901 RID: 39169 RVA: 0x004099FE File Offset: 0x00407BFE
		[XmlElement(Order = 4)]
		public string Suffix
		{
			get
			{
				return this.suffixField;
			}
			set
			{
				this.suffixField = value;
			}
		}

		// Token: 0x17002E39 RID: 11833
		// (get) Token: 0x06009902 RID: 39170 RVA: 0x00409A07 File Offset: 0x00407C07
		// (set) Token: 0x06009903 RID: 39171 RVA: 0x00409A0F File Offset: 0x00407C0F
		[XmlElement(Order = 5)]
		public string Initials
		{
			get
			{
				return this.initialsField;
			}
			set
			{
				this.initialsField = value;
			}
		}

		// Token: 0x17002E3A RID: 11834
		// (get) Token: 0x06009904 RID: 39172 RVA: 0x00409A18 File Offset: 0x00407C18
		// (set) Token: 0x06009905 RID: 39173 RVA: 0x00409A20 File Offset: 0x00407C20
		[XmlElement(Order = 6)]
		public string FullName
		{
			get
			{
				return this.fullNameField;
			}
			set
			{
				this.fullNameField = value;
			}
		}

		// Token: 0x17002E3B RID: 11835
		// (get) Token: 0x06009906 RID: 39174 RVA: 0x00409A29 File Offset: 0x00407C29
		// (set) Token: 0x06009907 RID: 39175 RVA: 0x00409A31 File Offset: 0x00407C31
		[XmlElement(Order = 7)]
		public string Nickname
		{
			get
			{
				return this.nicknameField;
			}
			set
			{
				this.nicknameField = value;
			}
		}

		// Token: 0x17002E3C RID: 11836
		// (get) Token: 0x06009908 RID: 39176 RVA: 0x00409A3A File Offset: 0x00407C3A
		// (set) Token: 0x06009909 RID: 39177 RVA: 0x00409A42 File Offset: 0x00407C42
		[XmlElement(Order = 8)]
		public string YomiFirstName
		{
			get
			{
				return this.yomiFirstNameField;
			}
			set
			{
				this.yomiFirstNameField = value;
			}
		}

		// Token: 0x17002E3D RID: 11837
		// (get) Token: 0x0600990A RID: 39178 RVA: 0x00409A4B File Offset: 0x00407C4B
		// (set) Token: 0x0600990B RID: 39179 RVA: 0x00409A53 File Offset: 0x00407C53
		[XmlElement(Order = 9)]
		public string YomiLastName
		{
			get
			{
				return this.yomiLastNameField;
			}
			set
			{
				this.yomiLastNameField = value;
			}
		}

		// Token: 0x0400566B RID: 22123
		private string titleField;

		// Token: 0x0400566C RID: 22124
		private string firstNameField;

		// Token: 0x0400566D RID: 22125
		private string middleNameField;

		// Token: 0x0400566E RID: 22126
		private string lastNameField;

		// Token: 0x0400566F RID: 22127
		private string suffixField;

		// Token: 0x04005670 RID: 22128
		private string initialsField;

		// Token: 0x04005671 RID: 22129
		private string fullNameField;

		// Token: 0x04005672 RID: 22130
		private string nicknameField;

		// Token: 0x04005673 RID: 22131
		private string yomiFirstNameField;

		// Token: 0x04005674 RID: 22132
		private string yomiLastNameField;
	}
}
