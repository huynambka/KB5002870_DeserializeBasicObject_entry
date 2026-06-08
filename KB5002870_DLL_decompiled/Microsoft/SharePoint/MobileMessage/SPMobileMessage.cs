using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMessage
{
	public enum Format
	{
		SMS,
		MMS
	}

	public enum RequiredService
	{
		SMS_SENDER,
		MMS_SENDER
	}

	private SPMobileMessagingAccount m_Account;

	private Format m_Format;

	private RequiredService m_RequiredService;

	private List<string> m_RecipientList = new List<string>();

	private NameValueCollection m_CustomProperties = new NameValueCollection();

	private string m_Subject;

	private string m_SourceType;

	private string m_Scheduled;

	private int m_SerialNo;

	private List<SPMobileMessageContentPart> m_Parts = new List<SPMobileMessageContentPart>();

	private SPMobileMessageMmsPresentation m_Presentation;

	private Guid m_ContentId = Guid.NewGuid();

	public SPMobileMessagingAccount Account => m_Account;

	public List<string> RecipientList => m_RecipientList;

	public NameValueCollection CustomProperties => m_CustomProperties;

	public string Subject
	{
		get
		{
			return m_Subject;
		}
		set
		{
			m_Subject = value;
		}
	}

	public string SourceType
	{
		get
		{
			return m_SourceType;
		}
		set
		{
			m_SourceType = value;
		}
	}

	public string ScheduledSendingTime
	{
		get
		{
			return m_Scheduled;
		}
		set
		{
			m_Scheduled = value;
		}
	}

	public List<SPMobileMessageContentPart> ContentParts => m_Parts;

	public SPMobileMessageMmsPresentation Presentation
	{
		get
		{
			return m_Presentation;
		}
		set
		{
			m_Presentation = value;
		}
	}

	public bool HasContent => ContentParts.Count > 0;

	internal object AttachedData { get; set; }

	public SPMobileMessage(SPMobileMessagingAccount account, Format format, RequiredService requiredService)
	{
		m_Account = account;
		m_Format = format;
		m_RequiredService = requiredService;
	}

	public virtual bool AddRecipient(string recipient)
	{
		if (recipient == null)
		{
			throw new ArgumentException("Empty recipient!");
		}
		string text = recipient.Trim();
		if (!string.IsNullOrEmpty(text))
		{
			RecipientList.Add(text);
			return true;
		}
		return false;
	}

	public SPMobileMessageContentPart CreateTextContentPart(string textContent)
	{
		string location;
		string id = GenerateContentId("txt", out location);
		return new SPMobileMessageContentPart("text/plain", id, location, textContent);
	}

	public SPMobileMessageContentPart CreateContentPart(string mimeType, string extension, Stream contentStream)
	{
		string location;
		string id = GenerateContentId(extension, out location);
		return new SPMobileMessageContentPart(mimeType, id, location, contentStream);
	}

	public virtual long EstimateMessageSize()
	{
		long num = 0L;
		long num2 = 0L;
		if (Presentation != null)
		{
			num += 1000;
			num2 = 100L;
		}
		foreach (SPMobileMessageContentPart contentPart in ContentParts)
		{
			num += contentPart.Size + num2;
		}
		if (Subject != null)
		{
			num += Subject.Length * 2;
		}
		return num;
	}

	public virtual void BuildXml(XmlWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException("Null XmlWriter object!");
		}
		writer.WriteStartDocument();
		BuildXmsData(writer);
		writer.WriteEndDocument();
		writer.Flush();
	}

	internal virtual void BuildXmsData(XmlWriter writer)
	{
		writer.WriteStartElement("xmsData", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
		writer.WriteAttributeString("client", "Microsoft SharePoint");
		BuildUserInfoSegment(writer, Account);
		BuildHeaderSegment(writer);
		BuildBodySegment(writer);
		writer.WriteEndElement();
	}

	internal virtual void BuildXmsData(XmlWriter writer, int messageId)
	{
		writer.WriteStartElement("xmsData", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
		writer.WriteAttributeString("Id", messageId.ToString());
		BuildUserInfoSegment(writer, Account);
		BuildHeaderSegment(writer);
		BuildBodySegment(writer);
		writer.WriteEndElement();
	}

	internal void AddCustomProperty(NameValuePair pair)
	{
		CustomProperties.Add(pair.Name, pair.Value.ToString());
	}

	internal void AddCustomProperties(NameValueCollection customProperties)
	{
		CustomProperties.Add(customProperties);
	}

	protected virtual void BuildCustomPropertySegment(XmlWriter writer)
	{
		writer.WriteStartElement("customData");
		string[] allKeys = CustomProperties.AllKeys;
		foreach (string text in allKeys)
		{
			if (text != null && CustomProperties[text] != null)
			{
				writer.WriteElementString(text, CustomProperties[text].ToString());
			}
		}
		writer.WriteEndElement();
	}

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
		BuildCustomPropertySegment(writer);
		writer.WriteEndElement();
	}

	protected virtual void BuildHeaderSegment(XmlWriter writer)
	{
		writer.WriteStartElement("xmsHead");
		if (!string.IsNullOrEmpty(m_Scheduled))
		{
			writer.WriteElementString("scheduled", m_Scheduled);
		}
		writer.WriteElementString("requiredService", (m_RequiredService == RequiredService.SMS_SENDER) ? "SMS_SENDER" : "MMS_SENDER");
		if (!string.IsNullOrEmpty(m_SourceType))
		{
			writer.WriteElementString("sourceType", m_SourceType);
		}
		writer.WriteStartElement("to");
		if (m_RecipientList.Count == 0)
		{
			throw new InvalidOperationException("No recipient available!");
		}
		for (int i = 0; i < RecipientList.Count; i++)
		{
			writer.WriteElementString("recipient", RecipientList[i]);
		}
		writer.WriteEndElement();
		if (!string.IsNullOrEmpty(Subject))
		{
			writer.WriteElementString("subject", Subject);
		}
		writer.WriteEndElement();
	}

	private void BuildBodySegment(XmlWriter writer)
	{
		writer.WriteStartElement("xmsBody");
		writer.WriteAttributeString("format", (m_Format == Format.SMS) ? "SMS" : "MMS");
		if (Presentation != null)
		{
			if (!Presentation.Validate(ContentParts))
			{
				throw new InvalidOperationException("Invalid presentation data!");
			}
			Presentation.BuildXml(writer);
		}
		if (ContentParts.Count == 0)
		{
			throw new InvalidOperationException("No content part available in this message!");
		}
		foreach (SPMobileMessageContentPart contentPart in ContentParts)
		{
			contentPart.BuildXml(writer);
		}
		writer.WriteEndElement();
	}

	private string GenerateContentId(string extension, out string location)
	{
		location = "Att" + m_SerialNo++ + (string.IsNullOrEmpty(extension) ? "" : ("." + extension));
		return location + "@" + m_ContentId.ToString("N");
	}
}
