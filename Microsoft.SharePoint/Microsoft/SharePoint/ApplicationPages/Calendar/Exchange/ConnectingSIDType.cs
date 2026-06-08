using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DAC RID: 3500
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class ConnectingSIDType
	{
		// Token: 0x17002D2F RID: 11567
		// (get) Token: 0x060096BD RID: 38589 RVA: 0x004086D5 File Offset: 0x004068D5
		// (set) Token: 0x060096BE RID: 38590 RVA: 0x004086DD File Offset: 0x004068DD
		[XmlElement(Order = 0)]
		public string PrincipalName
		{
			get
			{
				return this.principalNameField;
			}
			set
			{
				this.principalNameField = value;
			}
		}

		// Token: 0x17002D30 RID: 11568
		// (get) Token: 0x060096BF RID: 38591 RVA: 0x004086E6 File Offset: 0x004068E6
		// (set) Token: 0x060096C0 RID: 38592 RVA: 0x004086EE File Offset: 0x004068EE
		[XmlElement(Order = 1)]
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

		// Token: 0x17002D31 RID: 11569
		// (get) Token: 0x060096C1 RID: 38593 RVA: 0x004086F7 File Offset: 0x004068F7
		// (set) Token: 0x060096C2 RID: 38594 RVA: 0x004086FF File Offset: 0x004068FF
		[XmlElement(Order = 2)]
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

		// Token: 0x040053D3 RID: 21459
		private string principalNameField;

		// Token: 0x040053D4 RID: 21460
		private string sIDField;

		// Token: 0x040053D5 RID: 21461
		private string primarySmtpAddressField;
	}
}
