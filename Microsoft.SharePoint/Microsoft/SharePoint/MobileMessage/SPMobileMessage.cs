using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001568 RID: 5480
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileMessage
	{
		// Token: 0x17004498 RID: 17560
		// (get) Token: 0x0600E041 RID: 57409 RVA: 0x00589AFF File Offset: 0x00587CFF
		public SPMobileMessagingAccount Account
		{
			get
			{
				return this.m_Account;
			}
		}

		// Token: 0x17004499 RID: 17561
		// (get) Token: 0x0600E042 RID: 57410 RVA: 0x00589B07 File Offset: 0x00587D07
		public List<string> RecipientList
		{
			get
			{
				return this.m_RecipientList;
			}
		}

		// Token: 0x1700449A RID: 17562
		// (get) Token: 0x0600E043 RID: 57411 RVA: 0x00589B0F File Offset: 0x00587D0F
		public NameValueCollection CustomProperties
		{
			get
			{
				return this.m_CustomProperties;
			}
		}

		// Token: 0x1700449B RID: 17563
		// (get) Token: 0x0600E044 RID: 57412 RVA: 0x00589B17 File Offset: 0x00587D17
		// (set) Token: 0x0600E045 RID: 57413 RVA: 0x00589B1F File Offset: 0x00587D1F
		public string Subject
		{
			get
			{
				return this.m_Subject;
			}
			set
			{
				this.m_Subject = value;
			}
		}

		// Token: 0x1700449C RID: 17564
		// (get) Token: 0x0600E046 RID: 57414 RVA: 0x00589B28 File Offset: 0x00587D28
		// (set) Token: 0x0600E047 RID: 57415 RVA: 0x00589B30 File Offset: 0x00587D30
		public string SourceType
		{
			get
			{
				return this.m_SourceType;
			}
			set
			{
				this.m_SourceType = value;
			}
		}

		// Token: 0x1700449D RID: 17565
		// (get) Token: 0x0600E048 RID: 57416 RVA: 0x00589B39 File Offset: 0x00587D39
		// (set) Token: 0x0600E049 RID: 57417 RVA: 0x00589B41 File Offset: 0x00587D41
		public string ScheduledSendingTime
		{
			get
			{
				return this.m_Scheduled;
			}
			set
			{
				this.m_Scheduled = value;
			}
		}

		// Token: 0x1700449E RID: 17566
		// (get) Token: 0x0600E04A RID: 57418 RVA: 0x00589B4A File Offset: 0x00587D4A
		public List<SPMobileMessageContentPart> ContentParts
		{
			get
			{
				return this.m_Parts;
			}
		}

		// Token: 0x1700449F RID: 17567
		// (get) Token: 0x0600E04B RID: 57419 RVA: 0x00589B52 File Offset: 0x00587D52
		// (set) Token: 0x0600E04C RID: 57420 RVA: 0x00589B5A File Offset: 0x00587D5A
		public SPMobileMessageMmsPresentation Presentation
		{
			get
			{
				return this.m_Presentation;
			}
			set
			{
				this.m_Presentation = value;
			}
		}

		// Token: 0x170044A0 RID: 17568
		// (get) Token: 0x0600E04D RID: 57421 RVA: 0x00589B63 File Offset: 0x00587D63
		public bool HasContent
		{
			get
			{
				return this.ContentParts.Count > 0;
			}
		}

		// Token: 0x170044A1 RID: 17569
		// (get) Token: 0x0600E04E RID: 57422 RVA: 0x00589B73 File Offset: 0x00587D73
		// (set) Token: 0x0600E04F RID: 57423 RVA: 0x00589B7B File Offset: 0x00587D7B
		internal object AttachedData { get; set; }

		// Token: 0x0600E050 RID: 57424 RVA: 0x00589B84 File Offset: 0x00587D84
		public SPMobileMessage(SPMobileMessagingAccount account, SPMobileMessage.Format format, SPMobileMessage.RequiredService requiredService)
		{
			this.m_Account = account;
			this.m_Format = format;
			this.m_RequiredService = requiredService;
		}

		// Token: 0x0600E051 RID: 57425 RVA: 0x00589BD8 File Offset: 0x00587DD8
		public virtual bool AddRecipient(string recipient)
		{
			if (recipient == null)
			{
				throw new ArgumentException("Empty recipient!");
			}
			string text = recipient.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				this.RecipientList.Add(text);
				return true;
			}
			return false;
		}

		// Token: 0x0600E052 RID: 57426 RVA: 0x00589C14 File Offset: 0x00587E14
		public SPMobileMessageContentPart CreateTextContentPart(string textContent)
		{
			string text2;
			string text = this.GenerateContentId("txt", out text2);
			return new SPMobileMessageContentPart("text/plain", text, text2, textContent);
		}

		// Token: 0x0600E053 RID: 57427 RVA: 0x00589C3C File Offset: 0x00587E3C
		public SPMobileMessageContentPart CreateContentPart(string mimeType, string extension, Stream contentStream)
		{
			string text2;
			string text = this.GenerateContentId(extension, out text2);
			return new SPMobileMessageContentPart(mimeType, text, text2, contentStream);
		}

		// Token: 0x0600E054 RID: 57428 RVA: 0x00589C5C File Offset: 0x00587E5C
		public virtual long EstimateMessageSize()
		{
			long num = 0L;
			long num2 = 0L;
			if (this.Presentation != null)
			{
				num += 1000L;
				num2 = 100L;
			}
			foreach (SPMobileMessageContentPart spmobileMessageContentPart in this.ContentParts)
			{
				num += spmobileMessageContentPart.Size + num2;
			}
			if (this.Subject != null)
			{
				num += (long)(this.Subject.Length * 2);
			}
			return num;
		}

		// Token: 0x0600E055 RID: 57429 RVA: 0x00589CE8 File Offset: 0x00587EE8
		public virtual void BuildXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentException("Null XmlWriter object!");
			}
			writer.WriteStartDocument();
			this.BuildXmsData(writer);
			writer.WriteEndDocument();
			writer.Flush();
		}

		// Token: 0x0600E056 RID: 57430 RVA: 0x00589D14 File Offset: 0x00587F14
		internal virtual void BuildXmsData(XmlWriter writer)
		{
			writer.WriteStartElement("xmsData", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
			writer.WriteAttributeString("client", "Microsoft SharePoint");
			this.BuildUserInfoSegment(writer, this.Account);
			this.BuildHeaderSegment(writer);
			this.BuildBodySegment(writer);
			writer.WriteEndElement();
		}

		// Token: 0x0600E057 RID: 57431 RVA: 0x00589D64 File Offset: 0x00587F64
		internal virtual void BuildXmsData(XmlWriter writer, int messageId)
		{
			writer.WriteStartElement("xmsData", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
			writer.WriteAttributeString("Id", messageId.ToString());
			this.BuildUserInfoSegment(writer, this.Account);
			this.BuildHeaderSegment(writer);
			this.BuildBodySegment(writer);
			writer.WriteEndElement();
		}

		// Token: 0x0600E058 RID: 57432 RVA: 0x00589DB4 File Offset: 0x00587FB4
		internal void AddCustomProperty(NameValuePair pair)
		{
			this.CustomProperties.Add(pair.Name, pair.Value.ToString());
		}

		// Token: 0x0600E059 RID: 57433 RVA: 0x00589DD2 File Offset: 0x00587FD2
		internal void AddCustomProperties(NameValueCollection customProperties)
		{
			this.CustomProperties.Add(customProperties);
		}

		// Token: 0x0600E05A RID: 57434 RVA: 0x00589DE0 File Offset: 0x00587FE0
		protected virtual void BuildCustomPropertySegment(XmlWriter writer)
		{
			writer.WriteStartElement("customData");
			foreach (string text in this.CustomProperties.AllKeys)
			{
				if (text != null && this.CustomProperties[text] != null)
				{
					writer.WriteElementString(text, this.CustomProperties[text].ToString());
				}
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600E05B RID: 57435 RVA: 0x00589E48 File Offset: 0x00588048
		protected virtual void BuildUserInfoSegment(XmlWriter writer, SPMobileMessagingAccount account)
		{
			if (account == null || !account.IsValidAccount())
			{
				throw new ArgumentException("Invalid service account!");
			}
			writer.WriteStartElement("user");
			writer.WriteElementString("userId", account.UserId);
			writer.WriteElementString("password", SPSecureString.ToString(account.Password));
			if (account.UserInfo != null && !string.IsNullOrEmpty(account.UserInfo.ReplyPhone))
			{
				writer.WriteElementString("replyPhone", account.UserInfo.ReplyPhone);
			}
			this.BuildCustomPropertySegment(writer);
			writer.WriteEndElement();
		}

		// Token: 0x0600E05C RID: 57436 RVA: 0x00589EDC File Offset: 0x005880DC
		protected virtual void BuildHeaderSegment(XmlWriter writer)
		{
			writer.WriteStartElement("xmsHead");
			if (!string.IsNullOrEmpty(this.m_Scheduled))
			{
				writer.WriteElementString("scheduled", this.m_Scheduled);
			}
			writer.WriteElementString("requiredService", (this.m_RequiredService == SPMobileMessage.RequiredService.SMS_SENDER) ? "SMS_SENDER" : "MMS_SENDER");
			if (!string.IsNullOrEmpty(this.m_SourceType))
			{
				writer.WriteElementString("sourceType", this.m_SourceType);
			}
			writer.WriteStartElement("to");
			if (this.m_RecipientList.Count == 0)
			{
				throw new InvalidOperationException("No recipient available!");
			}
			for (int i = 0; i < this.RecipientList.Count; i++)
			{
				writer.WriteElementString("recipient", this.RecipientList[i]);
			}
			writer.WriteEndElement();
			if (!string.IsNullOrEmpty(this.Subject))
			{
				writer.WriteElementString("subject", this.Subject);
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600E05D RID: 57437 RVA: 0x00589FCC File Offset: 0x005881CC
		private void BuildBodySegment(XmlWriter writer)
		{
			writer.WriteStartElement("xmsBody");
			writer.WriteAttributeString("format", (this.m_Format == SPMobileMessage.Format.SMS) ? "SMS" : "MMS");
			if (this.Presentation != null)
			{
				if (!this.Presentation.Validate(this.ContentParts))
				{
					throw new InvalidOperationException("Invalid presentation data!");
				}
				this.Presentation.BuildXml(writer);
			}
			if (this.ContentParts.Count == 0)
			{
				throw new InvalidOperationException("No content part available in this message!");
			}
			foreach (SPMobileMessageContentPart spmobileMessageContentPart in this.ContentParts)
			{
				spmobileMessageContentPart.BuildXml(writer);
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600E05E RID: 57438 RVA: 0x0058A09C File Offset: 0x0058829C
		private string GenerateContentId(string extension, out string location)
		{
			location = "Att" + this.m_SerialNo++.ToString() + (string.IsNullOrEmpty(extension) ? "" : ("." + extension));
			return location + "@" + this.m_ContentId.ToString("N");
		}

		// Token: 0x04008D13 RID: 36115
		private SPMobileMessagingAccount m_Account;

		// Token: 0x04008D14 RID: 36116
		private SPMobileMessage.Format m_Format;

		// Token: 0x04008D15 RID: 36117
		private SPMobileMessage.RequiredService m_RequiredService;

		// Token: 0x04008D16 RID: 36118
		private List<string> m_RecipientList = new List<string>();

		// Token: 0x04008D17 RID: 36119
		private NameValueCollection m_CustomProperties = new NameValueCollection();

		// Token: 0x04008D18 RID: 36120
		private string m_Subject;

		// Token: 0x04008D19 RID: 36121
		private string m_SourceType;

		// Token: 0x04008D1A RID: 36122
		private string m_Scheduled;

		// Token: 0x04008D1B RID: 36123
		private int m_SerialNo;

		// Token: 0x04008D1C RID: 36124
		private List<SPMobileMessageContentPart> m_Parts = new List<SPMobileMessageContentPart>();

		// Token: 0x04008D1D RID: 36125
		private SPMobileMessageMmsPresentation m_Presentation;

		// Token: 0x04008D1E RID: 36126
		private Guid m_ContentId = Guid.NewGuid();

		// Token: 0x02001569 RID: 5481
		public enum Format
		{
			// Token: 0x04008D21 RID: 36129
			SMS,
			// Token: 0x04008D22 RID: 36130
			MMS
		}

		// Token: 0x0200156A RID: 5482
		public enum RequiredService
		{
			// Token: 0x04008D24 RID: 36132
			SMS_SENDER,
			// Token: 0x04008D25 RID: 36133
			MMS_SENDER
		}
	}
}
