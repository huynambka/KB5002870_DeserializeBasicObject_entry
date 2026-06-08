using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001562 RID: 5474
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPMobileMessageBuilder
	{
		// Token: 0x17004491 RID: 17553
		// (get) Token: 0x0600E01E RID: 57374 RVA: 0x005892F0 File Offset: 0x005874F0
		public SPMobileMessage Message
		{
			get
			{
				return this.m_Message;
			}
		}

		// Token: 0x17004492 RID: 17554
		// (set) Token: 0x0600E01F RID: 57375 RVA: 0x005892F8 File Offset: 0x005874F8
		public string SourceType
		{
			set
			{
				this.m_Message.SourceType = value;
			}
		}

		// Token: 0x17004493 RID: 17555
		// (get) Token: 0x0600E020 RID: 57376 RVA: 0x00589306 File Offset: 0x00587506
		// (set) Token: 0x0600E021 RID: 57377 RVA: 0x00589319 File Offset: 0x00587519
		public DateTime ScheduledSendingTime
		{
			get
			{
				return XmlConvert.ToDateTime(this.m_Message.ScheduledSendingTime, XmlDateTimeSerializationMode.Utc);
			}
			set
			{
				this.m_Message.ScheduledSendingTime = XmlConvert.ToString(value.ToUniversalTime(), XmlDateTimeSerializationMode.Utc);
			}
		}

		// Token: 0x0600E022 RID: 57378 RVA: 0x00589333 File Offset: 0x00587533
		public SPMobileMessageBuilder(SPMobileMessage message)
		{
			this.m_Message = message;
		}

		// Token: 0x0600E023 RID: 57379 RVA: 0x00589342 File Offset: 0x00587542
		public void AddCustomProperties(NameValueCollection properties)
		{
			this.Message.AddCustomProperties(properties);
		}

		// Token: 0x0600E024 RID: 57380 RVA: 0x00589350 File Offset: 0x00587550
		public string GetMessageXml()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter stringWriter = new StringWriter(stringBuilder))
			{
				this.Message.BuildXml(XmlWriter.Create(stringWriter));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04008D00 RID: 36096
		private SPMobileMessage m_Message;
	}
}
