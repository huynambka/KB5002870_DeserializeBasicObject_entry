using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPMobileMessageBuilder
{
	private SPMobileMessage m_Message;

	public SPMobileMessage Message => m_Message;

	public string SourceType
	{
		set
		{
			m_Message.SourceType = value;
		}
	}

	public DateTime ScheduledSendingTime
	{
		get
		{
			return XmlConvert.ToDateTime(m_Message.ScheduledSendingTime, XmlDateTimeSerializationMode.Utc);
		}
		set
		{
			m_Message.ScheduledSendingTime = XmlConvert.ToString(value.ToUniversalTime(), XmlDateTimeSerializationMode.Utc);
		}
	}

	public SPMobileMessageBuilder(SPMobileMessage message)
	{
		m_Message = message;
	}

	public void AddCustomProperties(NameValueCollection properties)
	{
		Message.AddCustomProperties(properties);
	}

	public string GetMessageXml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (StringWriter output = new StringWriter(stringBuilder))
		{
			Message.BuildXml(XmlWriter.Create(output));
		}
		return stringBuilder.ToString();
	}
}
