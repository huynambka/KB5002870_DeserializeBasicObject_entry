using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.MobileMessage;

public class SPMobileMessageDeliveryReportItem
{
	private SPMobileMessageDeliveryCode m_DeliveryCode = SPMobileMessageDeliveryCode.UnknownError;

	private SPMobileMessageSeverity m_Severity;

	private string m_Content;

	private List<string> m_RecipientList;

	public SPMobileMessageDeliveryCode DeliveryCode => m_DeliveryCode;

	public SPMobileMessageSeverity Severity => m_Severity;

	public string Content => m_Content;

	public IList<string> RecipientList => m_RecipientList;

	internal SPMobileMessageDeliveryReportItem()
	{
	}

	internal bool Parse(XmlReader reader)
	{
		bool result = false;
		if (reader.IsStartElement("error"))
		{
			while (reader.MoveToNextAttribute())
			{
				if (reader.LocalName == "code")
				{
					m_DeliveryCode = OmsWebServiceSpec.DecodeDeliveryCode(reader.Value);
					result = true;
				}
				else if (reader.LocalName == "severity" && reader.Value.ToUpper(CultureInfo.InvariantCulture) == "FAILURE")
				{
					m_Severity = SPMobileMessageSeverity.Failure;
				}
			}
			while (reader.Read())
			{
				if (reader.IsStartElement("content"))
				{
					m_Content = reader.ReadString();
				}
				else if (reader.IsStartElement("recipientList"))
				{
					m_RecipientList = ParseRecipientList(reader.ReadString());
				}
			}
		}
		return result;
	}

	private List<string> ParseRecipientList(string strList)
	{
		List<string> result = null;
		if (!string.IsNullOrEmpty(strList))
		{
			string[] array = strList.Split(';');
			if (array.Length > 0)
			{
				result = new List<string>(array);
			}
		}
		return result;
	}
}
