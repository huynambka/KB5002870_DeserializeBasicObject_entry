using System;
using System.Collections.Generic;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMessageUserInfo : SPMobileMessageServiceResponse
{
	private string m_ReplyPhone;

	private string m_SmtpAddress;

	private SPMobileMessageDeliveryCode m_DeliveryCode = SPMobileMessageDeliveryCode.UnknownError;

	public string ReplyPhone => m_ReplyPhone;

	public string SmtpAddress => m_SmtpAddress;

	public SPMobileMessageDeliveryCode DeliveryCode => m_DeliveryCode;

	public static string BuildUserInfoRequest(string userId, SecureString password)
	{
		if (userId == null || password == null)
		{
			throw new ArgumentException("Null userId or password!");
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter output = new StringWriter(stringBuilder))
		{
			using XmlWriter xmlWriter = XmlWriter.Create(output);
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("xmsUser", "http://schemas.microsoft.com/office/Outlook/2006/OMS");
			xmlWriter.WriteAttributeString("client", "Microsoft SharePoint");
			xmlWriter.WriteElementString("userId", userId);
			xmlWriter.WriteElementString("password", SPSecureString.ToString(password));
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return stringBuilder.ToString();
	}

	public SPMobileMessageUserInfo(string responseXml)
		: base(responseXml)
	{
	}

	public SPMobileMessageUserInfo(Exception e)
		: base(e)
	{
	}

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
					m_Namespace = xmlReader.NamespaceURI;
					stack.Push("userInfo");
				}
			}
			else if (xmlReader.IsStartElement() && stack.Peek() == "userInfo")
			{
				if (xmlReader.IsStartElement("replyPhone"))
				{
					m_ReplyPhone = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement("smtpAddress"))
				{
					m_SmtpAddress = xmlReader.ReadString();
				}
				else
				{
					if (!xmlReader.IsStartElement("error"))
					{
						continue;
					}
					while (xmlReader.MoveToNextAttribute())
					{
						if (xmlReader.LocalName == "code")
						{
							m_DeliveryCode = DecodeDeliveryCode(xmlReader.Value);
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

	protected internal override bool Validate()
	{
		if (!string.IsNullOrEmpty(m_Namespace) && m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS" && m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS/userInfo")
		{
			return false;
		}
		return true;
	}

	private SPMobileMessageDeliveryCode DecodeDeliveryCode(string strCode)
	{
		SPMobileMessageDeliveryCode sPMobileMessageDeliveryCode = OmsWebServiceSpec.DecodeDeliveryCode(strCode);
		if (sPMobileMessageDeliveryCode != SPMobileMessageDeliveryCode.Succeeded && sPMobileMessageDeliveryCode != SPMobileMessageDeliveryCode.InvalidUser && sPMobileMessageDeliveryCode != SPMobileMessageDeliveryCode.UnregisteredUser && sPMobileMessageDeliveryCode != SPMobileMessageDeliveryCode.ExpiredUser)
		{
			sPMobileMessageDeliveryCode = SPMobileMessageDeliveryCode.UnknownError;
		}
		return sPMobileMessageDeliveryCode;
	}
}
