using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMessageDeliveryReport : SPMobileMessageServiceResponse
{
	private List<SPMobileMessageDeliveryReportItem> m_Items = new List<SPMobileMessageDeliveryReportItem>();

	private DateTime m_ServiceUpdateTime = OmsWebServiceSpec.InitialServiceUpdateTime;

	private int m_MessageId;

	public ReadOnlyCollection<SPMobileMessageDeliveryReportItem> Items => new ReadOnlyCollection<SPMobileMessageDeliveryReportItem>(m_Items);

	public DateTime ServiceUpdateTime => m_ServiceUpdateTime;

	public int MessageId
	{
		get
		{
			return m_MessageId;
		}
		private set
		{
			m_MessageId = value;
		}
	}

	public SPMobileMessageDeliveryReport(string responseXml)
		: base(responseXml)
	{
	}

	public SPMobileMessageDeliveryReport(Exception e)
		: base(e)
	{
		if (e is SoapException)
		{
			m_ServiceUpdateTime = DateTime.Now;
		}
	}

	public SPMobileMessageDeliveryCode GetDeliveryCode()
	{
		if (base.ErrorCode != SPMobileMessageServiceErrorCode.Success)
		{
			throw new SPException("GetDeliveryCode can only be called if ErrorCode is 'Success'.");
		}
		foreach (SPMobileMessageDeliveryReportItem item in m_Items)
		{
			if (item.DeliveryCode != SPMobileMessageDeliveryCode.Succeeded)
			{
				return item.DeliveryCode;
			}
		}
		if (m_Items.Count == 0)
		{
			return SPMobileMessageDeliveryCode.UnknownError;
		}
		return m_Items[0].DeliveryCode;
	}

	protected internal override void ParseWorker(string responseXml)
	{
		XmlReader xmlReader = XmlReader.Create(new StringReader(responseXml));
		Stack<string> stack = new Stack<string>();
		while (!xmlReader.EOF)
		{
			if (stack.Count == 0)
			{
				if (xmlReader.IsStartElement("xmsResponse"))
				{
					m_Namespace = xmlReader.NamespaceURI;
					stack.Push(xmlReader.LocalName);
					string attribute = xmlReader.GetAttribute("Id");
					if (!string.IsNullOrEmpty(attribute))
					{
						MessageId = SPOmsUtil.StringToInt32(attribute, 0, 0, int.MaxValue);
					}
				}
			}
			else if (xmlReader.IsStartElement("error") && stack.Peek() == "xmsResponse")
			{
				SPMobileMessageDeliveryReportItem sPMobileMessageDeliveryReportItem = new SPMobileMessageDeliveryReportItem();
				if (sPMobileMessageDeliveryReportItem.Parse(xmlReader.ReadSubtree()))
				{
					if (sPMobileMessageDeliveryReportItem.DeliveryCode == SPMobileMessageDeliveryCode.ServiceUpdated)
					{
						m_ServiceUpdateTime = XmlConvert.ToDateTime(sPMobileMessageDeliveryReportItem.Content, XmlDateTimeSerializationMode.Utc);
					}
					else
					{
						m_Items.Add(sPMobileMessageDeliveryReportItem);
					}
				}
			}
			xmlReader.Read();
		}
		if (m_Items.Count == 0)
		{
			m_Items.Add(new SPMobileMessageDeliveryReportItem());
		}
	}

	protected internal override bool Validate()
	{
		if (!string.IsNullOrEmpty(m_Namespace) && m_Namespace != "http://schemas.microsoft.com/office/Outlook/2006/OMS")
		{
			return false;
		}
		return true;
	}
}
