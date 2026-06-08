using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E6D RID: 3693
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[DebuggerStepThrough]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DesignerCategory("code")]
	[Serializable]
	public class GetEventsResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F66 RID: 12134
		// (get) Token: 0x06009BC1 RID: 39873 RVA: 0x0040B12C File Offset: 0x0040932C
		// (set) Token: 0x06009BC2 RID: 39874 RVA: 0x0040B134 File Offset: 0x00409334
		[XmlElement(Order = 0)]
		public NotificationType Notification
		{
			get
			{
				return this.notificationField;
			}
			set
			{
				this.notificationField = value;
			}
		}

		// Token: 0x04005920 RID: 22816
		private NotificationType notificationField;
	}
}
