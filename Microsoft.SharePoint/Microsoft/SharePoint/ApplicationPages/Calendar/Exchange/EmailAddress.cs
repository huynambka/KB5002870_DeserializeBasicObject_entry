using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000EBD RID: 3773
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[Serializable]
	public class EmailAddress
	{
		// Token: 0x17003008 RID: 12296
		// (get) Token: 0x06009D50 RID: 40272 RVA: 0x0040BE46 File Offset: 0x0040A046
		// (set) Token: 0x06009D51 RID: 40273 RVA: 0x0040BE4E File Offset: 0x0040A04E
		[XmlElement(Order = 0)]
		public string Name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17003009 RID: 12297
		// (get) Token: 0x06009D52 RID: 40274 RVA: 0x0040BE57 File Offset: 0x0040A057
		// (set) Token: 0x06009D53 RID: 40275 RVA: 0x0040BE5F File Offset: 0x0040A05F
		[XmlElement(Order = 1)]
		public string Address
		{
			get
			{
				return this.addressField;
			}
			set
			{
				this.addressField = value;
			}
		}

		// Token: 0x1700300A RID: 12298
		// (get) Token: 0x06009D54 RID: 40276 RVA: 0x0040BE68 File Offset: 0x0040A068
		// (set) Token: 0x06009D55 RID: 40277 RVA: 0x0040BE70 File Offset: 0x0040A070
		[XmlElement(Order = 2)]
		public string RoutingType
		{
			get
			{
				return this.routingTypeField;
			}
			set
			{
				this.routingTypeField = value;
			}
		}

		// Token: 0x040059F3 RID: 23027
		private string nameField;

		// Token: 0x040059F4 RID: 23028
		private string addressField;

		// Token: 0x040059F5 RID: 23029
		private string routingTypeField;
	}
}
