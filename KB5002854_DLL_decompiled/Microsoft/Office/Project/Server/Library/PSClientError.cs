using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public class PSClientError : ISerializable
{
	public const string ErrorColumnName = "ErrorIndex";

	private const string docTag = "errinfo";

	private const string dataSetTag = "dataset";

	private const string tableTag = "table";

	private const string rowTag = "row";

	private const string errorTag = "error";

	private const string arrayTag = "array";

	private const string itemTag = "item";

	private const string generalTag = "general";

	private const string classTag = "class";

	private const string nameAttrTag = "name";

	private const string idAttrTag = "id";

	private const string typeAttrTag = "type";

	private const string valueAttrTag = "value";

	private const string errorAttributesTag = "errorattributes";

	private const string attributeTag = "attribute";

	private const string descriptionAttrTag = "description";

	private const string uidAttrTag = "uid";

	private const string DB_NULL = "DB_NULL";

	private static readonly string SerializationKey = "errorxml";

	private XmlDocument errorInfoXml;

	private PSErrorID lastError;

	public PSErrorID LastError => lastError;

	public int Count
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
				return elementsByTagName.Count;
			}
			return 0;
		}
	}

	public bool HasErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
				return elementsByTagName.Count > 0;
			}
			return false;
		}
	}

	public bool HasDataSetErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("dataset");
				return elementsByTagName.Count > 0;
			}
			return false;
		}
	}

	public bool HasArrayErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("array");
				return elementsByTagName.Count > 0;
			}
			return false;
		}
	}

	public bool HasGeneralErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("general");
				return elementsByTagName.Count > 0;
			}
			return false;
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public virtual void GetObjectData(SerializationInfo s, StreamingContext c)
	{
		string allErrorsXmlString = GetAllErrorsXmlString();
		s?.AddValue(SerializationKey, allErrorsXmlString);
	}

	protected PSClientError(SerializationInfo s, StreamingContext c)
	{
		string data = s.GetString(SerializationKey);
		errorInfoXml = GeneralUtility.StringToXMLDoc(data);
	}

	public PSClientError(SoapException e)
	{
		errorInfoXml = new XmlDocument();
		XmlElement xmlElement = null;
		if (e != null && e.Detail != null)
		{
			xmlElement = (XmlElement)e.Detail.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNode newChild = errorInfoXml.ImportNode(xmlElement, deep: true);
				errorInfoXml.AppendChild(newChild);
			}
		}
	}

	public PSClientError(FaultException e)
	{
		errorInfoXml = new XmlDocument();
		if (e == null)
		{
			return;
		}
		MessageFault messageFault = e.CreateMessageFault();
		if (!messageFault.HasDetail)
		{
			return;
		}
		using XmlDictionaryReader reader = messageFault.GetReaderAtDetailContents();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlElement xmlElement = xmlDocument["ServerExecutionFault"];
		if (xmlElement == null)
		{
			return;
		}
		XmlElement xmlElement2 = xmlElement["ExceptionDetails"];
		if (xmlElement2 != null)
		{
			try
			{
				errorInfoXml = GeneralUtility.StringToXMLDoc(xmlElement2.InnerXml);
				return;
			}
			catch
			{
				return;
			}
		}
	}

	public PSClientError(string xmlString)
	{
		errorInfoXml = GeneralUtility.StringToXMLDoc(xmlString);
	}

	private string MungeGeneralErrorName(string name)
	{
		return name.Replace('\'', '_');
	}

	public string[] GetDataSetNames()
	{
		return GetErrorClassNames("dataset");
	}

	public DataSet GetErrorDataSet(string dataSetName)
	{
		return GetErrorDataSetInternal(dataSetName, null);
	}

	public DataSet GetErrorDataSet(string dataSetName, out List<PSErrorInfo[]> errInfoList)
	{
		errInfoList = new List<PSErrorInfo[]>();
		return GetErrorDataSetInternal(dataSetName, errInfoList);
	}

	public PSErrorInfo[] GetRowErrors(DataRow dr)
	{
		XmlElement xmlElement = FindRowElem(dr);
		if (xmlElement == null)
		{
			return null;
		}
		XmlNodeList errNodes = xmlElement.SelectNodes("error");
		return GetErrorInfoList(errNodes);
	}

	private DataSet GetErrorDataSetInternal(string dataSetName, List<PSErrorInfo[]> errInfoList)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']");
		if (xmlElement2 == null)
		{
			return null;
		}
		using DataSet dataSet = new DataSet(dataSetName);
		dataSet.Locale = CultureInfo.InvariantCulture;
		XmlNodeList xmlNodeList = xmlElement2.SelectNodes("table");
		for (int i = 0; i < xmlNodeList.Count; i++)
		{
			XmlElement xmlElement3 = (XmlElement)xmlNodeList[i];
			DataTable dataTable = dataSet.Tables.Add(xmlElement3.GetAttribute("name"));
			dataTable.Columns.Add("id", typeof(Guid));
			if (errInfoList != null)
			{
				dataTable.Columns.Add("ErrorIndex", typeof(int));
			}
			XmlNodeList xmlNodeList2 = xmlElement3.SelectNodes("row");
			for (int j = 0; j < xmlNodeList2.Count; j++)
			{
				XmlElement xmlElement4 = (XmlElement)xmlNodeList2[j];
				if (xmlElement4.Attributes.Count == 1)
				{
					DataRow dataRow = dataTable.NewRow();
					XmlAttribute xmlAttribute = xmlElement4.Attributes[0];
					dataRow[0] = ConvertStringToObject(xmlAttribute.Value, typeof(Guid));
					dataTable.Rows.Add(dataRow);
					if (errInfoList != null)
					{
						XmlNodeList errNodes = xmlElement4.SelectNodes("error");
						PSErrorInfo[] errorInfoList = GetErrorInfoList(errNodes);
						errInfoList.Add(errorInfoList);
						dataRow["ErrorIndex"] = errInfoList.IndexOf(errorInfoList);
					}
				}
			}
		}
		return dataSet;
	}

	private XmlElement FindRowElem(DataRow dr)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		string dataSetName = dr.Table.DataSet.DataSetName;
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']");
		if (xmlElement2 == null)
		{
			return null;
		}
		string tableName = dr.Table.TableName;
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("table[@name='" + tableName + "']");
		if (xmlElement3 == null)
		{
			return null;
		}
		return FindRowElem(dr, xmlElement3);
	}

	private XmlElement FindRowElem(DataRow dr, XmlNode tableNode)
	{
		StringBuilder stringBuilder = new StringBuilder("row");
		DataColumn[] array;
		if (dr.Table.PrimaryKey.Length > 0)
		{
			array = dr.Table.PrimaryKey;
		}
		else
		{
			array = new DataColumn[dr.Table.Columns.Count];
			for (int i = 0; i < dr.Table.Columns.Count; i++)
			{
				array[i] = dr.Table.Columns[i];
			}
		}
		foreach (DataColumn dataColumn in array)
		{
			stringBuilder.Append("[@");
			stringBuilder.Append(dataColumn.ColumnName);
			stringBuilder.Append("='");
			stringBuilder.Append(dr[dataColumn.ColumnName].ToString());
			stringBuilder.Append("']");
		}
		return (XmlElement)tableNode.SelectSingleNode(stringBuilder.ToString());
	}

	public string[] GetArrayNames()
	{
		return GetErrorClassNames("array");
	}

	public object[] GetErrorArray(string arrayName)
	{
		return GetErrorArrayInternal(arrayName, null);
	}

	public object[] GetErrorArray(string arrayName, out List<PSErrorInfo[]> errorInfoList)
	{
		errorInfoList = new List<PSErrorInfo[]>();
		return GetErrorArrayInternal(arrayName, errorInfoList);
	}

	internal XmlNode GetErrorArrayXml(string arrayName)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		return ((XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']"))?.Clone();
	}

	public PSErrorInfo[] GetArrayItemErrors(string arrayName, object item)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 == null)
		{
			return null;
		}
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("item[@value='" + ((item == null) ? string.Empty : item.ToString()) + "']");
		if (xmlElement3 == null)
		{
			return null;
		}
		XmlNodeList errNodes = xmlElement3.SelectNodes("error");
		return GetErrorInfoList(errNodes);
	}

	private object[] GetErrorArrayInternal(string arrayName, List<PSErrorInfo[]> errorInfoList)
	{
		Type itemType;
		return GetErrorArrayInternal(arrayName, out itemType, errorInfoList);
	}

	private object[] GetErrorArrayInternal(string arrayName, out Type itemType, List<PSErrorInfo[]> errorInfoList)
	{
		object[] array = null;
		itemType = typeof(object);
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 != null)
		{
			itemType = Type.GetType(xmlElement2.GetAttribute("type"));
			XmlNodeList xmlNodeList = xmlElement2.SelectNodes("item");
			array = new object[xmlNodeList.Count];
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				XmlElement xmlElement3 = (XmlElement)xmlNodeList[i];
				array[i] = ConvertStringToObject(xmlElement3.GetAttribute("value"), itemType);
				if (errorInfoList != null)
				{
					XmlNodeList errNodes = xmlElement3.SelectNodes("error");
					errorInfoList.Insert(i, GetErrorInfoList(errNodes));
				}
			}
		}
		return array;
	}

	internal string[] GetGeneralNames()
	{
		return GetErrorClassNames("class");
	}

	internal PSErrorInfo[] GetGeneralErrors(string name)
	{
		name = MungeGeneralErrorName(name);
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 == null)
		{
			return null;
		}
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("class[@name='" + name + "']");
		if (xmlElement3 == null)
		{
			return null;
		}
		XmlNodeList errNodes = xmlElement3.SelectNodes("error");
		return GetErrorInfoList(errNodes);
	}

	public PSErrorInfo[] GetAllGeneralErrors()
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 == null)
		{
			return null;
		}
		XmlNodeList elementsByTagName = xmlElement2.GetElementsByTagName("error");
		return GetErrorInfoList(elementsByTagName);
	}

	public PSErrorInfo[] GetAllErrors()
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		if (xmlElement == null)
		{
			return new PSErrorInfo[0];
		}
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
		return GetErrorInfoList(elementsByTagName);
	}

	internal XmlNode GetAllErrorsXml()
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		if (xmlElement == null)
		{
			return null;
		}
		XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
		if (elementsByTagName.Count == 0)
		{
			return null;
		}
		return xmlElement.Clone();
	}

	internal string GetAllErrorsXmlString()
	{
		using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		errorInfoXml.Save(stringWriter);
		return stringWriter.ToString();
	}

	private PSErrorInfo[] GetErrorInfoList(XmlNodeList errNodes)
	{
		int num = 0;
		if (errNodes != null)
		{
			num = errNodes.Count;
		}
		PSErrorInfo[] array = new PSErrorInfo[num];
		for (int i = 0; i < num; i++)
		{
			XmlElement xmlElement = (XmlElement)errNodes[i];
			PSErrorID errId = (PSErrorID)int.Parse(xmlElement.GetAttribute("id"), CultureInfo.InvariantCulture);
			Guid errUid = new Guid(xmlElement.GetAttribute("uid"));
			string attribute = xmlElement.GetAttribute("name");
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			if (xmlElement.Attributes.Count > 3)
			{
				for (int j = 0; j < xmlElement.Attributes.Count; j++)
				{
					XmlAttribute xmlAttribute = xmlElement.Attributes[j];
					if (xmlAttribute.Name != "id" && xmlAttribute.Name != "uid" && xmlAttribute.Name != "name")
					{
						list.Add(xmlAttribute.Name);
						list2.Add(xmlAttribute.Value);
					}
				}
			}
			array[i] = new PSErrorInfo(errId, errUid, attribute, list.ToArray(), list2.ToArray());
		}
		return array;
	}

	private string[] GetErrorClassNames(string containerTag)
	{
		string[] array = null;
		XmlNodeList elementsByTagName = errorInfoXml.GetElementsByTagName(containerTag);
		if (elementsByTagName.Count > 0)
		{
			array = new string[elementsByTagName.Count];
			for (int i = 0; i < elementsByTagName.Count; i++)
			{
				XmlElement xmlElement = (XmlElement)elementsByTagName[i];
				array[i] = xmlElement.GetAttribute("name");
			}
		}
		return array;
	}

	private object ConvertStringToObject(string str, Type objType)
	{
		if (objType == typeof(Guid))
		{
			return new Guid(str);
		}
		return Convert.ChangeType(str, objType, CultureInfo.InvariantCulture);
	}
}
