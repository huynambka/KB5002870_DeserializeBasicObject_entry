using System.IO;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class EcmDocumentRouterPropagatedProperties
{
	private string propertyXml;

	private string userLoginName;

	private string sourceUrl;

	private string recordRouting;

	private RecordsRepositoryProperty[] properties;

	internal string UserLoginName
	{
		get
		{
			if (string.IsNullOrEmpty(userLoginName))
			{
				Init();
			}
			return userLoginName;
		}
	}

	internal string RecordRouting
	{
		get
		{
			if (string.IsNullOrEmpty(recordRouting))
			{
				Init();
			}
			return recordRouting;
		}
	}

	internal string SourceUrl
	{
		get
		{
			if (string.IsNullOrEmpty(sourceUrl))
			{
				Init();
			}
			return sourceUrl;
		}
	}

	internal RecordsRepositoryProperty[] Properties
	{
		get
		{
			if (properties == null)
			{
				Init();
			}
			return properties;
		}
	}

	internal EcmDocumentRouterPropagatedProperties(string propertyXml)
	{
		this.propertyXml = propertyXml;
	}

	private void Init()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(propertyXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("/RecordsRepositorySubmission/RecordRouting[1]");
		XmlNode xmlNode2 = xmlDocument.SelectSingleNode("/RecordsRepositorySubmission/SourceUrl[1]");
		XmlNode xmlNode3 = xmlDocument.SelectSingleNode("/RecordsRepositorySubmission/UserLoginName[1]");
		XmlNode xmlNode4 = xmlDocument.SelectSingleNode("/RecordsRepositorySubmission/Properties[1]");
		if (xmlNode != null)
		{
			recordRouting = xmlNode.InnerText;
		}
		if (xmlNode2 != null)
		{
			sourceUrl = xmlNode2.InnerText;
		}
		if (xmlNode3 != null)
		{
			userLoginName = xmlNode3.InnerText;
		}
		if (xmlNode4 == null)
		{
			return;
		}
		XmlNodeList childNodes = xmlNode4.ChildNodes;
		properties = (RecordsRepositoryProperty[])(object)new RecordsRepositoryProperty[childNodes.Count];
		for (int i = 0; i < childNodes.Count; i++)
		{
			XmlNode xmlNode5 = childNodes[i];
			RecordsRepositoryProperty val = new RecordsRepositoryProperty();
			XmlNode xmlNode6 = xmlNode5.SelectSingleNode("Name[1]");
			if (xmlNode6 != null)
			{
				val.Name = xmlNode6.InnerText;
			}
			XmlNode xmlNode7 = xmlNode5.SelectSingleNode("Type[1]");
			if (xmlNode7 != null)
			{
				val.Type = xmlNode7.InnerText;
			}
			XmlNode xmlNode8 = xmlNode5.SelectSingleNode("Value[1]");
			if (xmlNode8 != null)
			{
				val.Value = xmlNode8.InnerText;
			}
			XmlNode xmlNode9 = xmlNode5.SelectSingleNode("Other[1]");
			if (xmlNode9 != null)
			{
				val.Other = xmlNode9.InnerText;
			}
			properties[i] = val;
		}
	}
}
