using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class WebServiceRedirectionBase
{
	protected const string SoapHeader = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body>";

	protected const string SoapFooter = "</soap:Body></soap:Envelope>";

	protected abstract string SoapResponseStart { get; }

	protected abstract string SoapResponseEnd { get; }

	protected abstract XmlNamespaceManager InputDOMNamespaceManager { get; }

	internal abstract XmlDocument Execute();

	protected static XmlDocument SerializeData(object data)
	{
		XmlDocument xmlDocument = null;
		if (data != null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(data.GetType());
			using StringWriter output = new StringWriter(CultureInfo.InvariantCulture);
			using MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = XmlWriter.Create(output);
			xmlSerializer.Serialize(xmlWriter, data);
			xmlSerializer.Serialize(memoryStream, data);
			memoryStream.Seek(0L, SeekOrigin.Begin);
			XmlTextReader xmlTextReader = new XmlTextReader(memoryStream);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlTextReader);
		}
		return xmlDocument;
	}

	protected XmlDocument ConstructFakeSoapResponse(string value)
	{
		XmlDocument xmlDocument = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body>");
		stringBuilder.Append(SoapResponseStart);
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(value);
		}
		stringBuilder.Append(SoapResponseEnd);
		stringBuilder.Append("</soap:Body></soap:Envelope>");
		return LoadXmlFromString(stringBuilder.ToString());
	}

	protected static XmlDocument LoadXmlFromString(string xmlContent)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(xmlContent);
		return safeXmlDocument;
	}

	protected XmlDocument ConstructFakeSoapResponse(bool value)
	{
		return ConstructFakeSoapResponse(value.ToString().ToLowerInvariant());
	}

	protected XmlDocument ConstructFakeSoapResponse(XmlNodeList nodeList)
	{
		XmlDocument xmlDocument = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body>");
		stringBuilder.Append(SoapResponseStart);
		if (nodeList != null)
		{
			foreach (XmlNode node in nodeList)
			{
				if (node != null)
				{
					stringBuilder.Append(node.OuterXml);
				}
			}
		}
		stringBuilder.Append(SoapResponseEnd);
		stringBuilder.Append("</soap:Body></soap:Envelope>");
		return LoadXmlFromString(stringBuilder.ToString());
	}
}
