using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMessageServiceProvider : SPMobileMessageServiceResponse
{
	public enum AuthenticationTypes
	{
		Invalid,
		Normal,
		Passport,
		FullTrust,
		Other
	}

	public class SmsSenderInfo
	{
		private const int s_MaxRecipientsPerMessage_Min = 1;

		private const int s_MaxRecipientsPerMessage_Max = 255;

		private const int s_MaxRecipientsPerMessage_Default = 50;

		private const int s_MaxMessagesPerSend_Min = 1;

		private const int s_MaxMessagesPerSend_Max = 511;

		private const int s_MaxMessagesPerSend_Default = 20;

		private const int s_MaxSbcsPerMessage_Min = 32;

		private const int s_MaxSbcsPerMessage_Max = 65535;

		private const int s_MaxSbcsPerMessage_Default = 140;

		private const int s_MaxDbcsPerMessage_Min = 32;

		private const int s_MaxDbcsPerMessage_Max = 65535;

		private const int s_MaxDbcsPerMessage_Default = 70;

		public const string XmlTag = "SMS_SENDER";

		private const string SmsSenderLTag = "LONG_SMS_SENDER";

		private bool m_IsLongSMS;

		private int m_MaxRecipientsPerMessage;

		private int m_MaxMessagesPerSend;

		private int m_MaxSbcsPerMessage;

		private int m_MaxDbcsPerMessage;

		public bool IsLongSMS => m_IsLongSMS;

		public int MaxRecipientsPerMessage => m_MaxRecipientsPerMessage;

		public int MaxMessagesPerSend => m_MaxMessagesPerSend;

		public int MaxSbcsPerMessage => m_MaxSbcsPerMessage;

		public int MaxDbcsPerMessage => m_MaxDbcsPerMessage;

		internal SmsSenderInfo(XmlReader reader)
		{
			m_IsLongSMS = false;
			if (ParseXml(reader) && reader.ReadToDescendant("LONG_SMS_SENDER") && ParseXml(reader))
			{
				m_MaxSbcsPerMessage *= m_MaxMessagesPerSend;
				m_MaxDbcsPerMessage *= m_MaxMessagesPerSend;
				m_MaxMessagesPerSend = 1;
				m_IsLongSMS = true;
			}
		}

		private bool ParseXml(XmlReader reader)
		{
			if (reader.MoveToContent() != XmlNodeType.Element || !reader.HasAttributes)
			{
				return false;
			}
			string namespaceURI = reader.NamespaceURI;
			while (reader.MoveToNextAttribute())
			{
				if (string.IsNullOrEmpty(reader.NamespaceURI) || !(reader.NamespaceURI != namespaceURI))
				{
					if (reader.LocalName == "maxRecipientsPerMessage")
					{
						m_MaxRecipientsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 50, 1, 255);
					}
					else if (reader.LocalName == "maxMessagesPerSend")
					{
						m_MaxMessagesPerSend = SPOmsUtil.StringToInt32(reader.Value, 20, 1, 511);
					}
					else if (reader.LocalName == "maxSbcsPerMessage")
					{
						m_MaxSbcsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 140, 32, 65535);
					}
					else if (reader.LocalName == "maxDbcsPerMessage")
					{
						m_MaxDbcsPerMessage = SPOmsUtil.StringToInt32(reader.Value, 70, 32, 65535);
					}
				}
			}
			reader.MoveToContent();
			return true;
		}

		internal bool Validate()
		{
			if (m_MaxRecipientsPerMessage > 0 && m_MaxMessagesPerSend > 0 && m_MaxSbcsPerMessage >= m_MaxDbcsPerMessage)
			{
				return m_MaxDbcsPerMessage > 0;
			}
			return false;
		}
	}

	public class MmsSenderInfo
	{
		public const string XmlTag = "MMS_SENDER";

		private int m_MaxRecipientsPerMessage = 50;

		private int m_MaxSizePerMessage = 50000;

		private int m_MaxSlidesPerMessage = 10;

		private bool m_SupportSlide = true;

		public int MaxRecipientsPerMessage => m_MaxRecipientsPerMessage;

		public int MaxSizePerMessage => m_MaxSizePerMessage;

		public int MaxSlidesPerMessage => m_MaxSlidesPerMessage;

		public bool SupportSlide => m_SupportSlide;

		internal MmsSenderInfo(XmlReader reader)
		{
			if (reader.MoveToContent() != XmlNodeType.Element || !reader.HasAttributes)
			{
				return;
			}
			string namespaceURI = reader.NamespaceURI;
			while (reader.MoveToNextAttribute())
			{
				if (string.IsNullOrEmpty(reader.NamespaceURI) || !(reader.NamespaceURI != namespaceURI))
				{
					if (reader.LocalName == "maxRecipientsPerMessage")
					{
						m_MaxRecipientsPerMessage = SPOmsUtil.StringToInt32(reader.Value, m_MaxRecipientsPerMessage, 1, 255);
					}
					else if (reader.LocalName == "maxSizePerMessage")
					{
						m_MaxSizePerMessage = SPOmsUtil.StringToInt32(reader.Value, m_MaxSizePerMessage, 1, 65535);
					}
					else if (reader.LocalName == "maxSlidesPerMessage")
					{
						m_MaxSlidesPerMessage = SPOmsUtil.StringToInt32(reader.Value, m_MaxSlidesPerMessage, 1, 255);
					}
					else if (reader.LocalName == "supportSlide")
					{
						m_SupportSlide = Convert.ToBoolean(reader.Value);
					}
				}
			}
		}

		internal bool Validate()
		{
			if (m_MaxRecipientsPerMessage > 0 && m_MaxSizePerMessage > 0)
			{
				if (m_SupportSlide)
				{
					return m_MaxSlidesPerMessage > 0;
				}
				return true;
			}
			return false;
		}
	}

	private string m_Name;

	private string m_ServiceUrl;

	private string m_SignUpPage;

	private int m_TargetLocale;

	private string m_LocalName;

	private string m_EnglishName;

	private AuthenticationTypes m_AuthenticationType;

	private int m_BatchSize;

	private SmsSenderInfo m_SmsSender;

	private MmsSenderInfo m_MmsSender;

	public string Name => m_Name;

	public string ServiceUrl => m_ServiceUrl;

	public string SignUpPage => m_SignUpPage;

	public int TargetLocale => m_TargetLocale;

	public string LocalName => m_LocalName;

	public string EnglishName => m_EnglishName;

	public AuthenticationTypes AuthenticationType => m_AuthenticationType;

	public int BatchSize => m_BatchSize;

	public SmsSenderInfo SmsSender => m_SmsSender;

	public MmsSenderInfo MmsSender => m_MmsSender;

	public SPMobileMessageServiceProvider(string responseXml)
		: base(responseXml)
	{
	}

	public SPMobileMessageServiceProvider(Exception e)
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
				if (xmlReader.IsStartElement("serviceInfo"))
				{
					m_Namespace = xmlReader.NamespaceURI;
					stack.Push("serviceInfo");
				}
			}
			else if (xmlReader.IsStartElement() && stack.Peek() == "serviceInfo")
			{
				if (xmlReader.IsStartElement("serviceProvider"))
				{
					m_Name = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement("serviceUri"))
				{
					m_ServiceUrl = string.Empty;
					string serviceUrl = xmlReader.ReadString();
					if (SPOmsUtil.TryValidateServiceUrl(serviceUrl))
					{
						m_ServiceUrl = serviceUrl;
					}
				}
				else if (xmlReader.IsStartElement("signUpPage"))
				{
					m_SignUpPage = string.Empty;
					string text = xmlReader.ReadString();
					if (SPOmsUtil.TryValidateSignUpPageUrl(text))
					{
						m_SignUpPage = text;
					}
				}
				else if (xmlReader.IsStartElement("targetLocale"))
				{
					m_TargetLocale = SPOmsUtil.StringToInt32(xmlReader.ReadString(), 1033, 0, int.MaxValue);
				}
				else if (xmlReader.IsStartElement("localName"))
				{
					m_LocalName = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement("englishName"))
				{
					m_EnglishName = xmlReader.ReadString();
				}
				else if (xmlReader.IsStartElement("authenticationType"))
				{
					m_AuthenticationType = DecodeAuthenticationType(xmlReader.ReadString());
				}
				else if (xmlReader.IsStartElement("batchSize"))
				{
					m_BatchSize = SPOmsUtil.StringToInt32(xmlReader.ReadString(), 0, 0, 32767);
				}
				else if (xmlReader.IsStartElement("supportedService", m_Namespace))
				{
					stack.Push("supportedService");
				}
			}
			else if (xmlReader.IsStartElement() && stack.Peek() == "supportedService")
			{
				if (xmlReader.IsStartElement("SMS_SENDER", m_Namespace))
				{
					m_SmsSender = new SmsSenderInfo(xmlReader);
				}
				else if (xmlReader.IsStartElement("MMS_SENDER", m_Namespace))
				{
					m_MmsSender = new MmsSenderInfo(xmlReader);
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
		if (!string.IsNullOrEmpty(m_Namespace) && m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS" && m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS/serviceInfo")
		{
			return false;
		}
		if (!SPOmsUtil.TryValidateServiceUrl(m_ServiceUrl))
		{
			return false;
		}
		if (m_AuthenticationType == AuthenticationTypes.Invalid)
		{
			return false;
		}
		if ((m_SmsSender == null && m_MmsSender == null) || (m_SmsSender != null && !m_SmsSender.Validate()) || (m_MmsSender != null && !m_MmsSender.Validate()))
		{
			return false;
		}
		return true;
	}

	private AuthenticationTypes DecodeAuthenticationType(string auth)
	{
		AuthenticationTypes authenticationTypes = AuthenticationTypes.Invalid;
		return auth.ToLower() switch
		{
			"normal" => AuthenticationTypes.Normal, 
			"passport" => AuthenticationTypes.Passport, 
			"fulltrust" => AuthenticationTypes.FullTrust, 
			"other" => AuthenticationTypes.Other, 
			_ => AuthenticationTypes.Invalid, 
		};
	}
}
