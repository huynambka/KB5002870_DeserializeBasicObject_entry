using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange
{
	// Token: 0x02000E66 RID: 3686
	[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
	[GeneratedCode("svcutil", "3.0.4506.648")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class SendNotificationResponseMessageType : ResponseMessageType
	{
		// Token: 0x17002F58 RID: 12120
		// (get) Token: 0x06009B9F RID: 39839 RVA: 0x0040B00E File Offset: 0x0040920E
		// (set) Token: 0x06009BA0 RID: 39840 RVA: 0x0040B016 File Offset: 0x00409216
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

		// Token: 0x0400590A RID: 22794
		private NotificationType notificationField;
	}
}
