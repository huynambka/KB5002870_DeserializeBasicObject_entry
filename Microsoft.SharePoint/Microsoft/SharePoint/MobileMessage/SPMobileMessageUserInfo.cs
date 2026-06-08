using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001598 RID: 5528
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileMessageUserInfo : SPMobileMessageServiceResponse
	{
		// Token: 0x170044E9 RID: 17641
		// (get) Token: 0x0600E1BD RID: 57789 RVA: 0x0058EA92 File Offset: 0x0058CC92
		public string ReplyPhone
		{
			get
			{
				return this.m_ReplyPhone;
			}
		}

		// Token: 0x170044EA RID: 17642
		// (get) Token: 0x0600E1BE RID: 57790 RVA: 0x0058EA9A File Offset: 0x0058CC9A
		public string SmtpAddress
		{
			get
			{
				return this.m_SmtpAddress;
			}
		}

		// Token: 0x170044EB RID: 17643
		// (get) Token: 0x0600E1BF RID: 57791 RVA: 0x0058EAA2 File Offset: 0x0058CCA2
		public SPMobileMessageDeliveryCode DeliveryCode
		{
			get
			{
				return this.m_DeliveryCode;
			}
		}

		// Token: 0x0600E1C0 RID: 57792 RVA: 0x0058EAAC File Offset: 0x0058CCAC
		public static string BuildUserInfoRequest(string userId, SecureString password)
		{
			if (userId == null || password == null)
			{
				throw new ArgumentException("Null userId or password!");
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter stringWriter = new StringWriter(stringBuilder))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stringWriter))
				{
					xmlWriter.WriteStartDocument();
					xmlWriter.WriteStartElement("xmsUser", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
					xmlWriter.WriteAttributeString("client", "Microsoft SharePoint");
					xmlWriter.WriteElementString("userId", userId);
					xmlWriter.WriteElementString("password", SPSecureString.ToString(password));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndDocument();
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600E1C1 RID: 57793 RVA: 0x0058EB68 File Offset: 0x0058CD68
		public SPMobileMessageUserInfo(string responseXml)
			: base(responseXml)
		{
		}

		// Token: 0x0600E1C2 RID: 57794 RVA: 0x0058EB79 File Offset: 0x0058CD79
		public SPMobileMessageUserInfo(Exception e)
			: base(e)
		{
		}

		// Token: 0x0600E1C3 RID: 57795 RVA: 0x0058EB8C File Offset: 0x0058CD8C
		protected internal override void ParseWorker(string responseXml)
		{
			Stack<string> stack = new Stack<string>();
			XmlReader xmlReader = XmlReader.Create(new StringReader(responseXml));
			while (xmlReader.Read())
			{
				if (stack.Count == 0)
				{
					if (xmlReader.IsStartElement() && xmlReader.LocalName == "userInfo")
					{
						this.m_Namespace = xmlReader.NamespaceURI;
						stack.Push("userInfo");
					}
				}
				else if (xmlReader.IsStartElement() && stack.Peek() == "userInfo")
				{
					if (xmlReader.IsStartElement("replyPhone"))
					{
						this.m_ReplyPhone = xmlReader.ReadString();
					}
					else if (xmlReader.IsStartElement("smtpAddress"))
					{
						this.m_SmtpAddress = xmlReader.ReadString();
					}
					else if (xmlReader.IsStartElement("error"))
					{
						while (xmlReader.MoveToNextAttribute())
						{
							if (xmlReader.LocalName == "code")
							{
								this.m_DeliveryCode = this.DecodeDeliveryCode(xmlReader.Value);
								break;
							}
						}
					}
				}
				else if (xmlReader.NodeType == XmlNodeType.EndElement && stack.Peek() == xmlReader.LocalName)
				{
					stack.Pop();
				}
			}
		}

		// Token: 0x0600E1C4 RID: 57796 RVA: 0x0058ECB5 File Offset: 0x0058CEB5
		protected internal override bool Validate()
		{
			return string.IsNullOrEmpty(this.m_Namespace) || !(this.m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS") || !(this.m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS/userInfo");
		}

		// Token: 0x0600E1C5 RID: 57797 RVA: 0x0058ECEC File Offset: 0x0058CEEC
		private SPMobileMessageDeliveryCode DecodeDeliveryCode(string strCode)
		{
			SPMobileMessageDeliveryCode spmobileMessageDeliveryCode = OmsWebServiceSpec.DecodeDeliveryCode(strCode);
			if (spmobileMessageDeliveryCode != SPMobileMessageDeliveryCode.Succeeded && spmobileMessageDeliveryCode != SPMobileMessageDeliveryCode.InvalidUser && spmobileMessageDeliveryCode != SPMobileMessageDeliveryCode.UnregisteredUser && spmobileMessageDeliveryCode != SPMobileMessageDeliveryCode.ExpiredUser)
			{
				spmobileMessageDeliveryCode = SPMobileMessageDeliveryCode.UnknownError;
			}
			return spmobileMessageDeliveryCode;
		}

		// Token: 0x04008DF4 RID: 36340
		private string m_ReplyPhone;

		// Token: 0x04008DF5 RID: 36341
		private string m_SmtpAddress;

		// Token: 0x04008DF6 RID: 36342
		private SPMobileMessageDeliveryCode m_DeliveryCode = SPMobileMessageDeliveryCode.UnknownError;
	}
}
