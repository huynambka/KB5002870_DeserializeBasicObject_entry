using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessageBatchPackage
{
	private List<SPMobileMessage> m_Messages = new List<SPMobileMessage>();

	public List<SPMobileMessage> Messages => m_Messages;

	public string Xml
	{
		get
		{
			if (Messages.Count <= 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			XmlWriter xmlWriter = XmlWriter.Create(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("xmsBatch", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
			xmlWriter.WriteAttributeString("client", "Microsoft SharePoint");
			int num = 0;
			foreach (SPMobileMessage message in Messages)
			{
				message.BuildXmsData(xmlWriter, num++);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
			xmlWriter.Flush();
			return stringBuilder.ToString();
		}
	}

	public void AddMessage(SPMobileMessage message)
	{
		if (message == null)
		{
			throw new ArgumentException("message is a Null object!");
		}
		Messages.Add(message);
	}

	public void AddMessages(List<SPMobileMessage> messages)
	{
		if (messages == null)
		{
			throw new ArgumentException("messages is a Null object!");
		}
		Messages.AddRange(messages);
	}

	public SPMobileMessage GetMessage(int messageId)
	{
		if (messageId >= Messages.Count)
		{
			throw new ArgumentOutOfRangeException("messageId");
		}
		return Messages[messageId];
	}
}
