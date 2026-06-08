using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001573 RID: 5491
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessageBatchPackage
	{
		// Token: 0x170044B2 RID: 17586
		// (get) Token: 0x0600E09B RID: 57499 RVA: 0x0058B1D9 File Offset: 0x005893D9
		public List<SPMobileMessage> Messages
		{
			get
			{
				return this.m_Messages;
			}
		}

		// Token: 0x0600E09D RID: 57501 RVA: 0x0058B1F4 File Offset: 0x005893F4
		public void AddMessage(SPMobileMessage message)
		{
			if (message == null)
			{
				throw new ArgumentException("message is a Null object!");
			}
			this.Messages.Add(message);
		}

		// Token: 0x0600E09E RID: 57502 RVA: 0x0058B210 File Offset: 0x00589410
		public void AddMessages(List<SPMobileMessage> messages)
		{
			if (messages == null)
			{
				throw new ArgumentException("messages is a Null object!");
			}
			this.Messages.AddRange(messages);
		}

		// Token: 0x170044B3 RID: 17587
		// (get) Token: 0x0600E09F RID: 57503 RVA: 0x0058B22C File Offset: 0x0058942C
		public string Xml
		{
			get
			{
				if (this.Messages.Count <= 0)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder();
				XmlWriter xmlWriter = XmlWriter.Create(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				xmlWriter.WriteStartDocument();
				xmlWriter.WriteStartElement("xmsBatch", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
				xmlWriter.WriteAttributeString("client", "Microsoft SharePoint");
				int num = 0;
				foreach (SPMobileMessage spmobileMessage in this.Messages)
				{
					spmobileMessage.BuildXmsData(xmlWriter, num++);
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndDocument();
				xmlWriter.Flush();
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0600E0A0 RID: 57504 RVA: 0x0058B2F0 File Offset: 0x005894F0
		public SPMobileMessage GetMessage(int messageId)
		{
			if (messageId >= this.Messages.Count)
			{
				throw new ArgumentOutOfRangeException("messageId");
			}
			return this.Messages[messageId];
		}

		// Token: 0x04008D44 RID: 36164
		private List<SPMobileMessage> m_Messages = new List<SPMobileMessage>();
	}
}
