using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DB5 RID: 3509
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[Serializable]
	public class UserIdType
	{
		// Token: 0x17002D43 RID: 11587
		// (get) Token: 0x060096EC RID: 38636 RVA: 0x00408861 File Offset: 0x00406A61
		// (set) Token: 0x060096ED RID: 38637 RVA: 0x00408869 File Offset: 0x00406A69
		[XmlElement(Order = 0)]
		public string SID
		{
			get
			{
				return this.sIDField;
			}
			set
			{
				this.sIDField = value;
			}
		}

		// Token: 0x17002D44 RID: 11588
		// (get) Token: 0x060096EE RID: 38638 RVA: 0x00408872 File Offset: 0x00406A72
		// (set) Token: 0x060096EF RID: 38639 RVA: 0x0040887A File Offset: 0x00406A7A
		[XmlElement(Order = 1)]
		public string PrimarySmtpAddress
		{
			get
			{
				return this.primarySmtpAddressField;
			}
			set
			{
				this.primarySmtpAddressField = value;
			}
		}

		// Token: 0x17002D45 RID: 11589
		// (get) Token: 0x060096F0 RID: 38640 RVA: 0x00408883 File Offset: 0x00406A83
		// (set) Token: 0x060096F1 RID: 38641 RVA: 0x0040888B File Offset: 0x00406A8B
		[XmlElement(Order = 2)]
		public string DisplayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17002D46 RID: 11590
		// (get) Token: 0x060096F2 RID: 38642 RVA: 0x00408894 File Offset: 0x00406A94
		// (set) Token: 0x060096F3 RID: 38643 RVA: 0x0040889C File Offset: 0x00406A9C
		[XmlElement(Order = 3)]
		public DistinguishedUserType DistinguishedUser
		{
			get
			{
				return this.distinguishedUserField;
			}
			set
			{
				this.distinguishedUserField = value;
			}
		}

		// Token: 0x17002D47 RID: 11591
		// (get) Token: 0x060096F4 RID: 38644 RVA: 0x004088A5 File Offset: 0x00406AA5
		// (set) Token: 0x060096F5 RID: 38645 RVA: 0x004088AD File Offset: 0x00406AAD
		[XmlIgnore]
		public bool DistinguishedUserSpecified
		{
			get
			{
				return this.distinguishedUserFieldSpecified;
			}
			set
			{
				this.distinguishedUserFieldSpecified = value;
			}
		}

		// Token: 0x04005527 RID: 21799
		private string sIDField;

		// Token: 0x04005528 RID: 21800
		private string primarySmtpAddressField;

		// Token: 0x04005529 RID: 21801
		private string displayNameField;

		// Token: 0x0400552A RID: 21802
		private DistinguishedUserType distinguishedUserField;

		// Token: 0x0400552B RID: 21803
		private bool distinguishedUserFieldSpecified;
	}
}
