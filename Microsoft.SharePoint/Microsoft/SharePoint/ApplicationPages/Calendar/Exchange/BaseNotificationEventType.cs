using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E68 RID: 3688
	[DesignerCategory("code")]
	[XmlInclude(typeof(BaseObjectChangedEventType))]
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	[XmlInclude(typeof(MovedCopiedEventType))]
	[XmlInclude(typeof(ModifiedEventType))]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[Serializable]
	public class BaseNotificationEventType
	{
		// Token: 0x17002F5E RID: 12126
		// (get) Token: 0x06009BAD RID: 39853 RVA: 0x0040B084 File Offset: 0x00409284
		// (set) Token: 0x06009BAE RID: 39854 RVA: 0x0040B08C File Offset: 0x0040928C
		[XmlElement(Order = 0)]
		public string Watermark
		{
			get
			{
				return this.watermarkField;
			}
			set
			{
				this.watermarkField = value;
			}
		}

		// Token: 0x04005910 RID: 22800
		private string watermarkField;
	}
}
