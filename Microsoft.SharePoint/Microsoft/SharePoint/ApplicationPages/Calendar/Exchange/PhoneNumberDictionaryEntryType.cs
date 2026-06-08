using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000DF0 RID: 3568
	[DesignerCategory("code")]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class PhoneNumberDictionaryEntryType
	{
		// Token: 0x17002E46 RID: 11846
		// (get) Token: 0x0600991F RID: 39199 RVA: 0x00409AFC File Offset: 0x00407CFC
		// (set) Token: 0x06009920 RID: 39200 RVA: 0x00409B04 File Offset: 0x00407D04
		[XmlAttribute]
		public PhoneNumberKeyType Key
		{
			get
			{
				return this.keyField;
			}
			set
			{
				this.keyField = value;
			}
		}

		// Token: 0x17002E47 RID: 11847
		// (get) Token: 0x06009921 RID: 39201 RVA: 0x00409B0D File Offset: 0x00407D0D
		// (set) Token: 0x06009922 RID: 39202 RVA: 0x00409B15 File Offset: 0x00407D15
		[XmlText]
		public string Value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x04005685 RID: 22149
		private PhoneNumberKeyType keyField;

		// Token: 0x04005686 RID: 22150
		private string valueField;
	}
}
