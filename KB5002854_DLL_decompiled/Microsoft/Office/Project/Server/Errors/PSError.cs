using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Errors;

[Serializable]
internal class PSError : ISerializable, IPSError, ITracer
{
	private class StdTraceInfo
	{
		public string PsiServiceName { get; set; }

		public string UserName { get; set; }

		public string EntryPoint { get; set; }

		public string CustomProperties { get; set; }
	}

	public const string ErrorColumnName = "ErrorIndex";

	private const string SerializationKey = "errorxml";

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

	private const string columnAttrTag = "column";

	private const string errorAttributesTag = "errorattributes";

	private const string attributeTag = "attribute";

	private const string descriptionAttrTag = "description";

	private const string uidAttrTag = "uid";

	private const string DB_NULL = "DB_NULL";

	private const string stdTraceInfoTag = "stdTraceInfo";

	private const string _eventErrorFmt = "{0} ({1})";

	private const string _traceColumn = "Column Name: {0}\n";

	private const string _traceEntryPoint = "PSI Entry Point: {0}\n";

	private const string _traceProjectUser = "Project User: {0}\n";

	private const string _traceCorrelationId = "Correlation Id: {0}\n";

	private const string _traceSiteUrl = "PWA Site URL: {0}\n";

	private const string _traceSharedApplication = "SA Name: {0}\n";

	private const string _traceError = "PSError: {0} ({1})";

	private IPlatformContext _context;

	private string _siteUrl;

	private StdTraceInfo _stdTraceInfo;

	private IErrorRouter _errorRouter;

	private static Dictionary<PSErrorID, ULSEvent> _errorIdToUlsEventMap = CreateErrorIdToUlsEventMap();

	private static Dictionary<PSUlsEventID, ULSEvent> _eventIdToUlsEventMap = CreateEventIdToUlsEventMap();

	private XmlDocument errorInfoXml;

	private PSErrorID lastError;

	private static string[] emptyStringArray = new string[0];

	private static object[] emptyObjectArray = new object[0];

	private static Hashtable eventAttributesTable = LoadULSMetaData(typeof(PSUlsEventID));

	private static Hashtable errorAttributesTable = LoadULSMetaData(typeof(PSErrorID));

	private bool openCorrelation;

	private Guid trackingID;

	private static string _eventUnknown = PSResourceManager.PSI.GetString("ERROR_EVENT_UNKNOWN");

	private static string _eventColumn = PSResourceManager.PSI.GetString("ERROR_EVENT_COLUMN");

	private static string _eventSuffix = PSResourceManager.PSI.GetString("ERROR_EVENT_SUFFIX");

	private static string separator = ", ";

	private static string none = "none";

	public IErrorRouter ErrorRouter
	{
		set
		{
			_errorRouter = value;
		}
	}

	public PSErrorID LastError => lastError;

	public int Count
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
			return elementsByTagName.Count;
		}
	}

	public bool HasErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("error");
			return elementsByTagName.Count > 0;
		}
	}

	public bool HasDataSetErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("dataset");
			return elementsByTagName.Count > 0;
		}
	}

	public bool HasArrayErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("array");
			return elementsByTagName.Count > 0;
		}
	}

	public bool HasGeneralErrors
	{
		get
		{
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlNodeList elementsByTagName = xmlElement.GetElementsByTagName("general");
			return elementsByTagName.Count > 0;
		}
	}

	public Guid TrackingID => trackingID;

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public virtual void GetObjectData(SerializationInfo s, StreamingContext c)
	{
		string allErrorsXmlString = GetAllErrorsXmlString();
		if (s != null)
		{
			s.AddValue("errorxml", allErrorsXmlString);
			InitStdTraceInfoStringsFromContext();
			if (_stdTraceInfo != null)
			{
				s.AddValue("PsiServiceName", _stdTraceInfo.PsiServiceName);
				s.AddValue("UserName", _stdTraceInfo.UserName);
				s.AddValue("EntryPoint", _stdTraceInfo.EntryPoint);
				s.AddValue("CustomProperties", _stdTraceInfo.CustomProperties);
			}
		}
	}

	private PSError(SerializationInfo s, StreamingContext c)
	{
		InternalInit();
		string s2 = s.GetString("errorxml");
		errorInfoXml = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(s2)))
		{
			errorInfoXml.Load(reader);
		}
		try
		{
			_stdTraceInfo = new StdTraceInfo();
			_stdTraceInfo.PsiServiceName = s.GetString("PsiServiceName");
			_stdTraceInfo.UserName = s.GetString("UserName");
			_stdTraceInfo.EntryPoint = s.GetString("EntryPoint");
			_stdTraceInfo.CustomProperties = s.GetString("CustomProperties");
		}
		catch (SerializationException)
		{
			_stdTraceInfo = null;
		}
	}

	private static Dictionary<PSErrorID, ULSEvent> CreateErrorIdToUlsEventMap()
	{
		int length = Enum.GetValues(typeof(PSErrorID)).Length;
		int length2 = Enum.GetValues(typeof(PSUlsEventID)).Length;
		Dictionary<PSErrorID, ULSEvent> dictionary = new Dictionary<PSErrorID, ULSEvent>(length);
		Dictionary<string, ULSEvent> dictionary2 = new Dictionary<string, ULSEvent>(length + length2);
		PropertyInfo[] properties = typeof(ULSEvent).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string name = propertyInfo.Name;
			if (name.StartsWith("eventPs", StringComparison.OrdinalIgnoreCase))
			{
				dictionary2[name] = propertyInfo.GetValue(null, null) as ULSEvent;
			}
		}
		foreach (PSErrorID value2 in Enum.GetValues(typeof(PSErrorID)))
		{
			string key = "eventPs" + Enum.GetName(typeof(PSErrorID), value2);
			if (dictionary2.TryGetValue(key, out var value))
			{
				dictionary[value2] = value;
			}
		}
		return dictionary;
	}

	private static Dictionary<PSUlsEventID, ULSEvent> CreateEventIdToUlsEventMap()
	{
		int length = Enum.GetValues(typeof(PSErrorID)).Length;
		int length2 = Enum.GetValues(typeof(PSUlsEventID)).Length;
		Dictionary<PSUlsEventID, ULSEvent> dictionary = new Dictionary<PSUlsEventID, ULSEvent>(length2);
		Dictionary<string, ULSEvent> dictionary2 = new Dictionary<string, ULSEvent>(length + length2);
		PropertyInfo[] properties = typeof(ULSEvent).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			string name = propertyInfo.Name;
			if (name.StartsWith("eventPs", StringComparison.OrdinalIgnoreCase))
			{
				dictionary2[name] = propertyInfo.GetValue(null, null) as ULSEvent;
			}
		}
		foreach (PSUlsEventID value2 in Enum.GetValues(typeof(PSUlsEventID)))
		{
			string key = "eventPs" + Enum.GetName(typeof(PSUlsEventID), value2);
			if (dictionary2.TryGetValue(key, out var _))
			{
				dictionary[value2] = dictionary2[key];
			}
		}
		return dictionary;
	}

	public static void CreatePSErrorInPlatformContext(IPlatformContext context)
	{
		context.Error = new PSError(context);
	}

	private PSError(IPlatformContext context)
	{
		ClearAllErrors();
		InternalInit();
		_context = context;
		if (_context != null)
		{
			_siteUrl = _context.Site.Url;
		}
		else
		{
			_siteUrl = _eventUnknown;
		}
	}

	public PSError()
	{
		InternalInit();
		ClearAllErrors();
	}

	public PSError(string xmlString)
	{
		InternalInit();
		errorInfoXml = new XmlDocument();
		using XmlReader reader = XmlReader.Create(new StringReader(xmlString));
		errorInfoXml.Load(reader);
	}

	public IPSError Clone()
	{
		PSError pSError = new PSError();
		pSError._context = _context;
		pSError._siteUrl = _siteUrl;
		XmlNode allErrorsXml = GetAllErrorsXml();
		if (allErrorsXml != null)
		{
			pSError.errorInfoXml.RemoveAll();
			pSError.errorInfoXml.AppendChild(pSError.errorInfoXml.ImportNode(allErrorsXml, deep: true));
		}
		pSError.ErrorRouter = _errorRouter;
		pSError.InitStdTraceInfoStringsFromContext();
		return pSError;
	}

	public void CopyErrorInfo(IPSError source)
	{
		if (source != null)
		{
			XmlNode allErrorsXml = source.GetAllErrorsXml();
			if (allErrorsXml != null)
			{
				errorInfoXml.RemoveAll();
				errorInfoXml.AppendChild(errorInfoXml.ImportNode(allErrorsXml, deep: true));
			}
		}
	}

	private void InitStdTraceInfoStringsFromContext()
	{
		if (_context != null)
		{
			_stdTraceInfo = new StdTraceInfo();
			_stdTraceInfo.PsiServiceName = ((SPPersistedObject)_context.SharedApplication).Name;
			_stdTraceInfo.UserName = _context.UserName;
			_stdTraceInfo.EntryPoint = _context.EntryPoint;
			_stdTraceInfo.CustomProperties = ((_context.CustomProperties.Length <= 0) ? string.Empty : (", Custom properties:" + _context.PropertyBagToString));
		}
	}

	private void InternalInit()
	{
		_errorRouter = new PSErrorRouter();
	}

	public void ClearAllErrors()
	{
		errorInfoXml = new XmlDocument();
		XmlElement newChild = errorInfoXml.CreateElement("errinfo");
		errorInfoXml.AppendChild(newChild);
	}

	private static string MungeGeneralErrorName(string name)
	{
		return name.Replace('\'', '_');
	}

	public Guid AddRowErrorTag(uint ulsID, ULSCat catID, DataRow dr, string columnName, PSErrorID errorNum, params object[] attributeValues)
	{
		if (attributeValues == null)
		{
			attributeValues = emptyObjectArray;
		}
		Guid guid = PSUtility.NewSequentialUid();
		try
		{
			ULSEvent uLSEventForProjError = GetULSEventForProjError(errorNum);
			if (uLSEventForProjError != null)
			{
				ULS.SendMappedEventTag(ulsID, uLSEventForProjError, MergeParamList(attributeValues, GetEventSuffix(columnName, errorNum)));
			}
			else if (KillSwitch.AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (attributeValues.Length > 0)
				{
					stringBuilder.AppendLine("Attributes:");
					object[] array = attributeValues;
					foreach (object obj in array)
					{
						stringBuilder.AppendLine((obj == null) ? "<null>" : obj.ToString());
					}
				}
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Medium, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), stringBuilder.ToString(), GetTraceSuffix(columnName, errorNum));
			}
			else
			{
				string customerDataScrubbedAttributesStringForULS = GetCustomerDataScrubbedAttributesStringForULS(errorNum, attributeValues);
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Medium, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), customerDataScrubbedAttributesStringForULS, GetTraceSuffix(columnName, errorNum));
			}
			AddRowErrorToXml(dr, columnName, errorNum, attributeValues, guid);
		}
		catch (Exception)
		{
		}
		return guid;
	}

	private static string GetCustomerDataScrubbedAttributesStringForULS(PSErrorID errorNum, object[] attributeValues)
	{
		bool[] customerDataInfo = null;
		if (errorAttributesTable.ContainsKey((int)errorNum))
		{
			ULSMetaData uLSMetaData = (ULSMetaData)errorAttributesTable[(int)errorNum];
			customerDataInfo = uLSMetaData.CustomerDataInfo;
		}
		return GetCustomerDataScrubbedAttributesStringForULS(attributeValues, customerDataInfo);
	}

	private static string GetCustomerDataScrubbedAttributesStringForULS(PSUlsEventID eventNum, object[] attributeValues)
	{
		bool[] customerDataInfo = null;
		if (eventAttributesTable.ContainsKey((int)eventNum))
		{
			ULSMetaData uLSMetaData = (ULSMetaData)eventAttributesTable[(int)eventNum];
			customerDataInfo = uLSMetaData.CustomerDataInfo;
		}
		return GetCustomerDataScrubbedAttributesStringForULS(attributeValues, customerDataInfo);
	}

	private static string GetCustomerDataScrubbedAttributesStringForULS(object[] attributeValues, bool[] customerDataInfo)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (attributeValues.Length > 0)
		{
			stringBuilder.AppendLine("Attributes:");
			for (int i = 0; i < attributeValues.Length; i++)
			{
				object obj = attributeValues[i];
				if (obj is Exception)
				{
					Exception ex = (Exception)obj;
					stringBuilder.AppendLine(ex.GetStringForULS());
					continue;
				}
				string text = ((obj == null) ? "<null>" : obj.ToString());
				if (customerDataInfo != null && customerDataInfo.Length > i && customerDataInfo[i])
				{
					text = PIIUtility.FormatForPIIScrub(text);
				}
				stringBuilder.AppendLine(text);
			}
		}
		return stringBuilder.ToString();
	}

	public Guid SendTraceAndAddRowErrorTag(uint ulsId, ULSCat catId, ULSTraceLevel traceLevel, PSErrorID errorId, DataRow dataRow, string formatString, params object[] attributeValues)
	{
		Guid guid = PSUtility.NewSequentialUid();
		ULS.SendTraceTag(ulsId, catId, traceLevel, formatString, attributeValues);
		AddRowErrorToXml(dataRow, string.Empty, errorId, attributeValues, guid);
		return guid;
	}

	private void AddRowErrorToXml(DataRow dr, string columnName, PSErrorID errorNum, object[] attributeValues, Guid uid)
	{
		bool flag = dr.RowState == DataRowState.Deleted;
		bool enforceConstraints = dr.Table.DataSet != null && dr.Table.DataSet.EnforceConstraints;
		if (flag)
		{
			if (dr.Table.DataSet != null)
			{
				dr.Table.DataSet.EnforceConstraints = false;
			}
			dr.RejectChanges();
		}
		lastError = errorNum;
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		string text = ((dr.Table.DataSet != null) ? dr.Table.DataSet.DataSetName : "DataSet1");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + text + "']");
		if (xmlElement2 == null)
		{
			xmlElement2 = errorInfoXml.CreateElement("dataset");
			xmlElement2.SetAttribute("name", text);
			xmlElement.AppendChild(xmlElement2);
		}
		string tableName = dr.Table.TableName;
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("table[@name='" + tableName + "']");
		if (xmlElement3 == null)
		{
			xmlElement3 = errorInfoXml.CreateElement("table");
			xmlElement3.SetAttribute("name", tableName);
			xmlElement2.AppendChild(xmlElement3);
		}
		XmlElement xmlElement4 = FindRowElem(dr, xmlElement3);
		if (xmlElement4 == null)
		{
			xmlElement4 = errorInfoXml.CreateElement("row");
			DataColumn[] primaryKey = dr.Table.PrimaryKey;
			foreach (DataColumn dataColumn in primaryKey)
			{
				if (!dr.IsNull(dataColumn.ColumnName))
				{
					xmlElement4.SetAttribute(dataColumn.ColumnName, dr[dataColumn.ColumnName].ToString());
				}
			}
			xmlElement3.AppendChild(xmlElement4);
		}
		XmlElement newChild = CreateErrorElement(errorNum, uid, columnName, attributeValues);
		xmlElement4.AppendChild(newChild);
		if (flag)
		{
			dr.Delete();
			if (dr.Table.DataSet != null)
			{
				dr.Table.DataSet.EnforceConstraints = enforceConstraints;
			}
		}
	}

	public Guid AddRowErrorTag(uint ulsID, ULSCat catID, DataRow dr, PSErrorID errorNum, params object[] attributeValues)
	{
		return AddRowErrorTag(ulsID, catID, dr, string.Empty, errorNum, attributeValues);
	}

	public string[] GetDataSetNames()
	{
		return GetErrorClassNames("dataset");
	}

	public void ClearRowError(DataRow dr, PSErrorID errorNum)
	{
		ClearRowError(dr, errorNum, Guid.Empty);
	}

	public void ClearRowError(DataRow dr, PSErrorID errorNum, Guid errorUid)
	{
		XmlElement xmlElement = FindRowElem(dr);
		if (xmlElement != null)
		{
			RemoveErrorElements(xmlElement, errorNum, errorUid);
		}
	}

	public void ClearRowErrors(DataRow dr)
	{
		XmlElement xmlElement = FindRowElem(dr);
		if (xmlElement != null)
		{
			XmlNode parentNode = xmlElement.ParentNode;
			parentNode.RemoveChild(xmlElement);
			CleanupParent(parentNode);
		}
	}

	public void ClearDataSetErrors(string dataSetName)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']");
		if (xmlElement2 != null)
		{
			XmlNode parentNode = xmlElement2.ParentNode;
			parentNode.RemoveChild(xmlElement2);
			CleanupParent(parentNode);
		}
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

	public XmlNode GetErrorDataSetXml(string dataSetName)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		return ((XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']"))?.Clone();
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

	public XmlNode GetRowErrorsXml(DataRow dr)
	{
		return FindRowElem(dr)?.Clone();
	}

	public XmlNode GetRowErrorsXml(DataTable dt)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		if (dt == null || dt.DataSet == null)
		{
			return null;
		}
		string dataSetName = dt.DataSet.DataSetName;
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']");
		if (xmlElement2 == null)
		{
			return null;
		}
		string tableName = dt.TableName;
		return ((XmlElement)xmlElement2.SelectSingleNode("table[@name='" + tableName + "']"))?.Clone();
	}

	private DataSet GetErrorDataSetInternal(string dataSetName, List<PSErrorInfo[]> errInfoList)
	{
		DataSet dataSet = null;
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("dataset[@name='" + dataSetName + "']");
		if (xmlElement2 != null)
		{
			dataSet = new DataSet(dataSetName);
			dataSet.Locale = CultureInfo.InvariantCulture;
			XmlNodeList xmlNodeList = xmlElement2.SelectNodes("table");
			for (int i = 0; i < xmlNodeList.Count; i++)
			{
				XmlElement xmlElement3 = (XmlElement)xmlNodeList[i];
				DataTable dataTable = dataSet.Tables.Add(xmlElement3.GetAttribute("name"));
				for (int j = 0; j < xmlElement3.Attributes.Count; j++)
				{
					XmlAttribute xmlAttribute = xmlElement3.Attributes[j];
					if (xmlAttribute.Name != "name")
					{
						dataTable.Columns.Add(xmlAttribute.Name, Type.GetType(xmlAttribute.Value));
					}
				}
				if (errInfoList != null)
				{
					dataTable.Columns.Add("ErrorIndex", typeof(int));
				}
				XmlNodeList xmlNodeList2 = xmlElement3.SelectNodes("row");
				for (int k = 0; k < xmlNodeList2.Count; k++)
				{
					XmlElement xmlElement4 = (XmlElement)xmlNodeList2[k];
					DataRow dataRow = dataTable.NewRow();
					for (int l = 0; l < xmlElement4.Attributes.Count; l++)
					{
						XmlAttribute xmlAttribute2 = xmlElement4.Attributes[l];
						if (dataRow.Table.Columns.Contains(xmlAttribute2.Name))
						{
							_ = dataRow.Table.Columns[xmlAttribute2.Name];
						}
						else
						{
							dataRow.Table.Columns.Add(xmlAttribute2.Name);
						}
						dataRow[xmlAttribute2.Name] = xmlAttribute2.Value;
					}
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

	private static XmlElement FindRowElem(DataRow dr, XmlNode tableNode)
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

	public Guid AddArrayItemErrorTag(uint ulsID, ULSCat catID, object item, string arrayName, PSErrorID errorNum, params object[] attributeValues)
	{
		if (attributeValues == null)
		{
			attributeValues = emptyObjectArray;
		}
		Guid guid = PSUtility.NewSequentialUid();
		try
		{
			ULSEvent uLSEventForProjError = GetULSEventForProjError(errorNum);
			if (uLSEventForProjError != null)
			{
				ULS.SendMappedEventTag(ulsID, uLSEventForProjError, MergeParamList(attributeValues, GetEventSuffix(string.Empty, errorNum)));
			}
			else if (KillSwitch.AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (attributeValues.Length > 0)
				{
					stringBuilder.AppendLine("Attributes:");
					object[] array = attributeValues;
					foreach (object obj in array)
					{
						stringBuilder.AppendLine((obj == null) ? "<null>" : obj.ToString());
					}
				}
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Medium, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), stringBuilder.ToString(), GetTraceSuffix(string.Empty, errorNum));
			}
			else
			{
				string customerDataScrubbedAttributesStringForULS = GetCustomerDataScrubbedAttributesStringForULS(errorNum, attributeValues);
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Medium, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), customerDataScrubbedAttributesStringForULS, GetTraceSuffix(string.Empty, errorNum));
			}
			lastError = errorNum;
			XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
			XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
			if (xmlElement2 == null)
			{
				xmlElement2 = errorInfoXml.CreateElement("array");
				xmlElement2.SetAttribute("name", arrayName);
				xmlElement2.SetAttribute("type", item.GetType().ToString());
				xmlElement.AppendChild(xmlElement2);
			}
			XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("item[@value=" + QuoteXPath((item == null) ? string.Empty : item.ToString()) + "]");
			if (xmlElement3 == null)
			{
				xmlElement3 = errorInfoXml.CreateElement("item");
				xmlElement3.SetAttribute("value", (item == null) ? string.Empty : item.ToString());
				xmlElement2.AppendChild(xmlElement3);
			}
			XmlElement newChild = CreateErrorElement(errorNum, guid, string.Empty, attributeValues);
			xmlElement3.AppendChild(newChild);
		}
		catch (Exception)
		{
		}
		return guid;
	}

	private static string QuoteXPath(string s)
	{
		if (!string.IsNullOrEmpty(s))
		{
			if (!s.Contains("'"))
			{
				return "'" + s + "'";
			}
			return "concat('" + string.Join("', \"'\", '", s.Split('\'')) + "')";
		}
		return "''";
	}

	public string[] GetArrayNames()
	{
		return GetErrorClassNames("array");
	}

	public void ClearArrayItemError(object item, string arrayName, PSErrorID errorNum)
	{
		ClearArrayItemError(item, arrayName, errorNum, Guid.Empty);
	}

	public void ClearArrayItemError(object item, string arrayName, PSErrorID errorNum, Guid errorUid)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 != null)
		{
			XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("item[@value='" + ((item == null) ? string.Empty : item.ToString()) + "']");
			if (xmlElement3 != null)
			{
				RemoveErrorElements(xmlElement3, errorNum, errorUid);
			}
		}
	}

	public void ClearArrayItemErrors(object item, string arrayName)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 != null)
		{
			XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("item[@value='" + ((item == null) ? string.Empty : item.ToString()) + "']");
			if (xmlElement3 != null)
			{
				XmlNode parentNode = xmlElement3.ParentNode;
				parentNode.RemoveChild(xmlElement3);
				CleanupParent(parentNode);
			}
		}
	}

	public void ClearArrayErrors(string arrayName)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 != null)
		{
			XmlNode parentNode = xmlElement2.ParentNode;
			parentNode.RemoveChild(xmlElement2);
			CleanupParent(parentNode);
		}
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

	public object[] GetErrorArray(string arrayName, out Type originalArrayType, out List<PSErrorInfo[]> errorInfoList)
	{
		errorInfoList = new List<PSErrorInfo[]>();
		return GetErrorArrayInternal(arrayName, out originalArrayType, errorInfoList);
	}

	public XmlNode GetErrorArrayXml(string arrayName)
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

	public XmlNode GetArrayItemErrorsXml(string arrayName, object item)
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("array[@name='" + arrayName + "']");
		if (xmlElement2 == null)
		{
			return null;
		}
		return ((XmlElement)xmlElement2.SelectSingleNode("item[@value='" + ((item == null) ? string.Empty : item.ToString()) + "']"))?.Clone();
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

	private object[] GetErrorArrayInternal(string arrayName, List<PSErrorInfo[]> errorInfoList)
	{
		Type itemType;
		return GetErrorArrayInternal(arrayName, out itemType, errorInfoList);
	}

	public Guid AddGeneralErrorTag(uint ulsID, ULSCat catID, string name, PSErrorID errorNum, params object[] attributeValues)
	{
		if (attributeValues == null)
		{
			attributeValues = emptyObjectArray;
		}
		Guid guid = PSUtility.NewSequentialUid();
		try
		{
			name = MungeGeneralErrorName(name);
			ULSEvent uLSEventForProjError = GetULSEventForProjError(errorNum);
			ErrorRouterInfo errorRouterInfo = _errorRouter.GetErrorRouterInfo(uLSEventForProjError);
			if (errorRouterInfo.SendEvent)
			{
				ULS.SendMappedEventTag(ulsID, uLSEventForProjError, MergeParamList(attributeValues, GetEventSuffix(string.Empty, errorNum)));
			}
			if (errorRouterInfo.SendTrace)
			{
				if (KillSwitch.AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated)
				{
					ULS.SendTraceTag(ulsID, catID, errorRouterInfo.ULSTraceLevel, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), name + " " + GenerateAttributeObjectsText(attributeValues), GetTraceSuffix(string.Empty, errorNum));
				}
				else
				{
					ULS.SendTraceTag(ulsID, catID, errorRouterInfo.ULSTraceLevel, "Error is: {0}. Details: {1}. Standard Information: {2}", errorNum.ToString(), name + " " + GetCustomerDataScrubbedAttributesStringForULS(errorNum, attributeValues), GetTraceSuffix(string.Empty, errorNum));
				}
			}
			UpdateErrorContainerAndLastError(errorNum, guid, name, errorNum, attributeValues);
		}
		catch (Exception)
		{
		}
		return guid;
	}

	private void UpdateErrorContainerAndLastError(PSErrorID errorId, Guid errorUid, string name, PSErrorID errorNum, object[] attributeValues)
	{
		lastError = errorId;
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 == null)
		{
			xmlElement2 = errorInfoXml.CreateElement("general");
			xmlElement.AppendChild(xmlElement2);
		}
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("class[@name='" + name + "']");
		if (xmlElement3 == null)
		{
			xmlElement3 = errorInfoXml.CreateElement("class");
			xmlElement3.SetAttribute("name", name);
			xmlElement2.AppendChild(xmlElement3);
		}
		XmlElement newChild = CreateErrorElement(errorNum, errorUid, string.Empty, attributeValues);
		xmlElement3.AppendChild(newChild);
	}

	public string[] GetGeneralNames()
	{
		return GetErrorClassNames("class");
	}

	public void ClearGeneralError(string name, PSErrorID errorNum)
	{
		ClearGeneralError(name, errorNum, Guid.Empty);
	}

	public void ClearGeneralError(string name, PSErrorID errorNum, Guid errorUid)
	{
		name = MungeGeneralErrorName(name);
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 != null)
		{
			XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("class[@name='" + name + "']");
			if (xmlElement3 != null)
			{
				RemoveErrorElements(xmlElement3, errorNum, errorUid);
			}
		}
	}

	public void ClearGeneralErrors(string name)
	{
		name = MungeGeneralErrorName(name);
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 != null)
		{
			XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("class[@name='" + name + "']");
			if (xmlElement3 != null)
			{
				XmlNode parentNode = xmlElement3.ParentNode;
				parentNode.RemoveChild(xmlElement3);
				CleanupParent(parentNode);
			}
		}
	}

	public void ClearAllGeneralErrors()
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 != null)
		{
			XmlNode parentNode = xmlElement2.ParentNode;
			parentNode.RemoveChild(xmlElement2);
			CleanupParent(parentNode);
		}
	}

	public PSErrorInfo[] GetGeneralErrors(string name)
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

	public bool HasGeneralError(string name)
	{
		name = MungeGeneralErrorName(name);
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		XmlElement xmlElement2 = (XmlElement)xmlElement.SelectSingleNode("general");
		if (xmlElement2 == null)
		{
			return false;
		}
		XmlElement xmlElement3 = (XmlElement)xmlElement2.SelectSingleNode("class[@name='" + name + "']");
		if (xmlElement3 == null)
		{
			return false;
		}
		return true;
	}

	public XmlNode GetGeneralErrorsXml(string name)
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
		XmlElement xmlElement4 = errorInfoXml.CreateElement("general");
		xmlElement4.AppendChild(xmlElement3.Clone());
		return xmlElement4;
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

	public XmlNode GetAllGeneralErrorsXml()
	{
		XmlElement xmlElement = (XmlElement)errorInfoXml.SelectSingleNode("errinfo");
		return ((XmlElement)xmlElement.SelectSingleNode("general"))?.Clone();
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

	public PSErrorInfo GetProjectPublishFailureError()
	{
		PSErrorInfo result = null;
		PSErrorInfo[] allGeneralErrors = GetAllGeneralErrors();
		if (allGeneralErrors != null)
		{
			PSErrorInfo[] array = allGeneralErrors;
			foreach (PSErrorInfo pSErrorInfo in array)
			{
				if (pSErrorInfo.ErrName == "ProjectPublishFailure")
				{
					result = pSErrorInfo;
					break;
				}
			}
		}
		return result;
	}

	public Guid GetProjectUidFromProjectPublishFailure()
	{
		Guid result = Guid.Empty;
		PSErrorInfo projectPublishFailureError = GetProjectPublishFailureError();
		if (projectPublishFailureError != null)
		{
			string[] array = projectPublishFailureError.ErrorAttributeNames();
			string[] errorAttributes = projectPublishFailureError.ErrorAttributes;
			for (int i = 0; i < array.Length; i++)
			{
				if (string.Equals(array[i], "projectuid") && i < errorAttributes.Length)
				{
					Guid.TryParse(errorAttributes[i], out result);
					break;
				}
			}
		}
		return result;
	}

	public XmlNode GetAllErrorsXml()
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

	public string GetAllErrorsXmlString()
	{
		using StringWriter stringWriter = new StringWriter();
		errorInfoXml.Save(stringWriter);
		return stringWriter.ToString();
	}

	public XmlDocument GetAllErrorsXmlStripped()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode allErrorsXml = GetAllErrorsXml();
		if (allErrorsXml != null)
		{
			XmlNode newChild = xmlDocument.ImportNode(allErrorsXml, deep: true);
			xmlDocument.AppendChild(newChild);
			XmlElement xmlElement = (XmlElement)xmlDocument.SelectSingleNode("errinfo");
			if (xmlElement != null)
			{
				XmlNodeList nodes = xmlElement.SelectNodes("//error");
				StripHiddenAttributes(nodes);
			}
		}
		return xmlDocument;
	}

	public string GetAllErrorsXmlStringStripped()
	{
		using StringWriter stringWriter = new StringWriter();
		GetAllErrorsXmlStripped().Save(stringWriter);
		return stringWriter.ToString();
	}

	public SoapException GetSoapException()
	{
		Uri contextUri = SPAlternateUrl.ContextUri;
		string actor = ((!(contextUri == null)) ? contextUri.AbsoluteUri : string.Empty);
		XmlDocument xmlDocument = new XmlDocument();
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, SoapException.DetailElementName.Namespace);
		XmlNode allErrorsXml = GetAllErrorsXml();
		ULS.SendTraceTag(1647342199u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, GetTraceSuffix(string.Empty, PSErrorID.NoError) + "\nXML: " + PIIUtility.FormatForPIIScrub(allErrorsXml.OuterXml));
		XmlNodeList nodes = allErrorsXml.SelectNodes("//error");
		StripHiddenAttributes(nodes);
		if (allErrorsXml != null)
		{
			XmlNode newChild = xmlDocument.ImportNode(allErrorsXml, deep: true);
			xmlNode.AppendChild(newChild);
		}
		return new SoapException("ProjectServerError(s) LastError=" + LastError.ToString() + " Instructions: Pass this into PSClientError constructor to access all error information", SoapException.ServerFaultCode, actor, xmlNode);
	}

	public void SendTraceTag(uint ulsID, ULSCat catID, ULSTraceLevel traceLevel, string formatStr, params object[] attributeValues)
	{
		ULS.SendTraceTag(ulsID, GetValidULSCat(catID), traceLevel, GetStdTraceInfo() + formatStr, attributeValues);
	}

	internal bool TryGetMinimumULSServerTraceLevel(ULSCat catID, out ULSTraceLevel level)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		level = (ULSTraceLevel)0;
		foreach (SPDiagnosticsServiceBase allDiagnosticsService in GetAllDiagnosticsServices(SPFarm.Local))
		{
			SPDiagnosticsArea val = allDiagnosticsService.Areas["Project Server"];
			if (val != null)
			{
				SPDiagnosticsCategory val2 = val.Categories[catID.Id];
				if (val2 != null)
				{
					level = (ULSTraceLevel)val2.TraceSeverity;
					return true;
				}
			}
		}
		return false;
	}

	public void SendAnalyticsTag(uint ulsID, ULSTraceLevel traceLevel, string message, params AnalyticParameters[] analyticValues)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectServerAnalytics, traceLevel))
		{
			if (message.Contains("{"))
			{
				message = message.Replace('{', '[').Replace('}', ']');
			}
			ULS.SendTraceTag(ulsID, ULSCat.msoulscat_PS_ProjectServerAnalytics, traceLevel, message + GetAnalyticsTraceInfo(analyticValues));
		}
	}

	private string GetAnalyticsTraceInfo(AnalyticParameters[] analyticValues)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_context != null)
		{
			if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
			{
				stringBuilder.AppendFormat("{{\"SiteID\":\"{0}\",\"SiteUrl\":\"{1}\",\"ServiceApp\":\"{2}\"", _context.Site.ID, _siteUrl, GetStdTraceServiceName());
			}
			else
			{
				stringBuilder.AppendFormat("{{\"SiteID\":\"{0}\",\"SiteUrl\":\"{1}\",\"UserLogin\":\"{2}\",\"ServiceApp\":\"{3}\"", _context.Site.ID, _siteUrl, GetStdTraceUserName(), GetStdTraceServiceName());
			}
			stringBuilder.Append("," + string.Join(",", (IEnumerable<AnalyticParameters>)analyticValues) + "}");
		}
		return stringBuilder.ToString();
	}

	internal static IEnumerable<SPDiagnosticsServiceBase> GetAllDiagnosticsServices(SPFarm farm)
	{
		foreach (SPService service in (SPPersistedObjectCollection<SPService>)(object)farm.Services)
		{
			SPDiagnosticsServiceBase diagnosticsService = (SPDiagnosticsServiceBase)(object)((service is SPDiagnosticsServiceBase) ? service : null);
			if ((SPPersistedObject)(object)diagnosticsService != (SPPersistedObject)null)
			{
				yield return diagnosticsService;
			}
		}
	}

	internal string GetErrorListString()
	{
		PSErrorInfo[] allErrors = GetAllErrors();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		PSErrorInfo[] array = allErrors;
		foreach (PSErrorInfo pSErrorInfo in array)
		{
			if (!flag)
			{
				stringBuilder.Append(", ");
			}
			else
			{
				flag = false;
			}
			stringBuilder.Append(pSErrorInfo.ErrId.ToString());
		}
		return stringBuilder.ToString();
	}

	private static void StripHiddenAttributes(XmlNodeList nodes)
	{
		foreach (XmlNode node in nodes)
		{
			XmlAttributeCollection attributes = node.Attributes;
			int num = 0;
			while (num < attributes.Count)
			{
				if (attributes.Item(num).Name[0] == '_')
				{
					attributes.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}
	}

	private static string GenerateAttributeObjectsText(object[] attributeObjects)
	{
		if (attributeObjects == null || attributeObjects.Length < 1)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Attributes:");
		foreach (object obj in attributeObjects)
		{
			stringBuilder.AppendLine((obj == null) ? "<null>" : obj.ToString());
		}
		return stringBuilder.ToString();
	}

	public void FailIfFalseTag(uint ulsID, ULSCat catID, bool testCase, string description)
	{
		if (!testCase)
		{
			ULS.ShipAssertTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, testCase, "{0}:{1}:" + description, ulsID, GetValidULSCat(catID).Id);
			throw new InconsistentInternalStateException(description);
		}
	}

	public void FailIfFalseTag(uint ulsID, ULSCat catID, bool testCase)
	{
		if (!testCase)
		{
			ULS.ShipAssertTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, testCase, "{0}:{1}:FailIfFalse", ulsID, GetValidULSCat(catID));
			throw new InconsistentInternalStateException();
		}
	}

	public void FailNowTag(uint ulsID, ULSCat catID)
	{
		ULS.ShipAssertTag(0u, ULSCat.msoulscat_PS_ProjectServerGeneral, false, "{0}:{1}:FailNow", ulsID, GetValidULSCat(catID));
		throw new InconsistentInternalStateException();
	}

	public void SendExceptionTag(uint ulsID, ULSCat catID, Exception exception)
	{
		SendExceptionTag(ulsID, catID, exception, null);
	}

	public void SendExceptionTag(uint ulsID, ULSCat catID, Exception exception, string message, params object[] args)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(message))
			{
				ULS.SendExceptionTag(ulsID, GetValidULSCat(catID), exception);
			}
			else
			{
				ULS.SendExceptionTag(ulsID, GetValidULSCat(catID), exception, message, args);
			}
		}
		catch (Exception)
		{
		}
	}

	[Obsolete("This method is restricted to only be used in the PSI/PWA/Workflow proxies. Please do not call it in business object code because the logging output will not have a unique ULS tagID!")]
	public void HandleTopLevelException(ULSCat catID, Exception exception, string methodName)
	{
		if (string.IsNullOrWhiteSpace(methodName))
		{
			throw new ArgumentException("methodName argument must have a value");
		}
		if (exception is SqlException || exception.InnerException is SqlException)
		{
			SendTraceTag(4793175u, catID, ULSTraceLevel.High, "SQLException occured in method '{0}'.  Exception: {1}", methodName, exception);
		}
		else if (exception is TimeoutException)
		{
			SendTraceTag(2102019u, catID, ULSTraceLevel.High, "TimeoutException occured in method '{0}'.  Exception: {1}", methodName, exception);
			AddGeneralErrorTag(2102020u, catID, string.Format(CultureInfo.InvariantCulture, "Unhandled TimeoutException in '{0}'", new object[1] { methodName }), PSErrorID.GeneralUnhandledException, exception);
		}
		else
		{
			GeneralExceptionHandler.SendExceptionTag(1054241u, catID, exception, "Exception occured in method '{0}'", methodName);
			AddGeneralErrorTag(1054242u, catID, string.Format(CultureInfo.InvariantCulture, "General Unhandled Exception in '{0}'", new object[1] { methodName }), PSErrorID.GeneralUnhandledException, exception);
		}
	}

	private XmlElement CreateErrorElement(PSErrorID errorNum, Guid uid, string columnName, params object[] attributeValues)
	{
		if (attributeValues == null || (attributeValues.Length == 1 && attributeValues[0] == null))
		{
			attributeValues = emptyObjectArray;
		}
		XmlElement xmlElement = errorInfoXml.CreateElement("error");
		int num = (int)errorNum;
		xmlElement.SetAttribute("id", num.ToString());
		xmlElement.SetAttribute("name", errorNum.ToString());
		xmlElement.SetAttribute("uid", uid.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (!string.IsNullOrEmpty(columnName))
		{
			xmlElement.SetAttribute("column", columnName);
		}
		ULSMetaData uLSMetaData = (ULSMetaData)errorAttributesTable[(int)errorNum];
		string[] array = ((uLSMetaData != null) ? uLSMetaData.Parameters : emptyStringArray);
		TraceUnmatchedErrorAttributes(errorNum, attributeValues);
		for (int i = 0; i < Math.Min(array.Length, attributeValues.Length); i++)
		{
			if (attributeValues[i] != null)
			{
				xmlElement.SetAttribute(array[i], attributeValues[i].ToString());
			}
		}
		return xmlElement;
	}

	public object[] ExtractAttributeValues(XmlElement errorElem)
	{
		if (errorElem == null || errorElem.Attributes == null || errorElem.Attributes.Count <= 2)
		{
			return null;
		}
		object[] array = new object[errorElem.Attributes.Count - 2];
		int num = 0;
		foreach (XmlAttribute attribute in errorElem.Attributes)
		{
			if ("id" != attribute.Name && "uid" != attribute.Name)
			{
				array[num++] = attribute.Value;
			}
		}
		return array;
	}

	private static PSErrorInfo[] GetErrorInfoList(XmlNodeList errNodes)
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
			PSErrorID errId = (PSErrorID)int.Parse(xmlElement.GetAttribute("id"));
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

	private void CleanupParent(XmlNode node)
	{
		if (node.ChildNodes.Count == 0 && node.Name != "errinfo")
		{
			XmlNode parentNode = node.ParentNode;
			parentNode.RemoveChild(node);
			CleanupParent(parentNode);
		}
	}

	private void RemoveErrorElements(XmlElement elem, PSErrorID errorNum, Guid errorUid)
	{
		StringBuilder stringBuilder = new StringBuilder("error");
		stringBuilder.Append("[@");
		stringBuilder.Append("id");
		stringBuilder.Append("='");
		int num = (int)errorNum;
		stringBuilder.Append(num.ToString());
		stringBuilder.Append("']");
		if (errorUid != Guid.Empty)
		{
			stringBuilder.Append("[@");
			stringBuilder.Append("uid");
			stringBuilder.Append("='");
			stringBuilder.Append(errorUid.ToString(string.Empty, CultureInfo.InvariantCulture));
			stringBuilder.Append("']");
		}
		XmlNodeList xmlNodeList = elem.SelectNodes(stringBuilder.ToString());
		for (int i = 0; i < xmlNodeList.Count; i++)
		{
			elem.RemoveChild(xmlNodeList[i]);
		}
		CleanupParent(elem);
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

	private static object ConvertStringToObject(string str, Type objType)
	{
		if (objType == typeof(Guid))
		{
			return new Guid(str);
		}
		return System.Convert.ChangeType(str, objType);
	}

	private static Hashtable LoadULSMetaData(Type enumType)
	{
		Hashtable hashtable = new Hashtable();
		FieldInfo[] fields = enumType.GetFields();
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (fieldInfo.FieldType != enumType)
			{
				continue;
			}
			object rawConstantValue = fieldInfo.GetRawConstantValue();
			if ((int)rawConstantValue != 0)
			{
				ULSCat msoulscat_PS_ProjectServerGeneral = ULSCat.msoulscat_PS_ProjectServerGeneral;
				object[] array2 = null;
				array2 = fieldInfo.GetCustomAttributes(typeof(ULSParameterAttribute), inherit: false);
				string[] array3 = new string[array2.Length];
				bool[] array4 = new bool[array2.Length];
				object[] array5 = array2;
				for (int j = 0; j < array5.Length; j++)
				{
					ULSParameterAttribute uLSParameterAttribute = (ULSParameterAttribute)array5[j];
					array3[uLSParameterAttribute.Order] = uLSParameterAttribute.ParamName;
					array4[uLSParameterAttribute.Order] = uLSParameterAttribute.IsCustomerData;
				}
				hashtable.Add(rawConstantValue, new ULSMetaData(msoulscat_PS_ProjectServerGeneral, array3, array4));
			}
		}
		return hashtable;
	}

	[Conditional("DEBUG")]
	public static void DumpErrorAttributes(string file, Hashtable table)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("errorattributes");
		xmlDocument.AppendChild(xmlElement);
		foreach (object key in table.Keys)
		{
			string[] array = (string[])table[key];
			XmlElement xmlElement2 = xmlDocument.CreateElement("error");
			xmlElement2.SetAttribute("id", ((int)key).ToString());
			xmlElement2.SetAttribute("name", key.ToString());
			xmlElement.AppendChild(xmlElement2);
			string[] array2 = array;
			foreach (string value in array2)
			{
				XmlElement xmlElement3 = xmlDocument.CreateElement("attribute");
				xmlElement3.SetAttribute("name", value);
				xmlElement2.AppendChild(xmlElement3);
			}
		}
		XmlTextWriter xmlTextWriter = new XmlTextWriter(file, null);
		xmlTextWriter.Formatting = Formatting.Indented;
		xmlDocument.Save(xmlTextWriter);
	}

	[Conditional("DEBUG")]
	public void Dump(string file)
	{
		XmlTextWriter xmlTextWriter = new XmlTextWriter(file, null);
		xmlTextWriter.Formatting = Formatting.Indented;
		errorInfoXml.Save(xmlTextWriter);
	}

	public void BeginCorrelation()
	{
		BeginCorrelation((_context == null) ? PSUtility.NewSequentialUid() : _context.TrackingId);
	}

	public void BeginCorrelation(Guid trackingID)
	{
		if (openCorrelation)
		{
			EndCorrelation();
		}
		openCorrelation = true;
		this.trackingID = trackingID;
		ULS.CorrelationStart(trackingID);
	}

	public void EndCorrelation()
	{
		ULS.CorrelationEnd();
		openCorrelation = false;
	}

	private string GetEventSuffix(string columnName, PSErrorID err)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(columnName))
		{
			stringBuilder.AppendFormat(_eventColumn, columnName);
		}
		if (_context == null)
		{
			stringBuilder.AppendFormat(_eventSuffix, _eventUnknown, _eventUnknown, _eventUnknown, _siteUrl, _eventUnknown, _eventUnknown);
		}
		else
		{
			stringBuilder.AppendFormat(_eventSuffix, _context.EntryPoint, _context.UserName, _context.TrackingId, _siteUrl, ((SPPersistedObject)_context.SharedApplication).Name, $"{err} ({(int)err})");
		}
		return stringBuilder.ToString();
	}

	private string GetTraceSuffix(string columnName, PSErrorID err)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(columnName))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Column Name: {0}\n", new object[1] { columnName });
		}
		if (_context != null)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "PSI Entry Point: {0}\n", new object[1] { _context.EntryPoint });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Project User: {0}\n", new object[1] { _context.ResId });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Correlation Id: {0}\n", new object[1] { _context.TrackingId });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "PWA Site URL: {0}\n", new object[1] { _siteUrl });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "SA Name: {0}\n", new object[1] { ((SPPersistedObject)_context.SharedApplication).Name });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "PSError: {0} ({1})", new object[2]
			{
				err,
				(int)err
			});
		}
		return stringBuilder.ToString();
	}

	private string GetStdTraceInfo()
	{
		if (!KillSwitch.RemoveUserNameLoggingKillSwitch_IsActivated)
		{
			return $"PWA:{_siteUrl}, ServiceApp:{GetStdTraceServiceName()}, PSI: {GetStdTraceEntryPoint()}{GetStdTraceCustomProperties()}";
		}
		return $"PWA:{_siteUrl}, ServiceApp:{GetStdTraceServiceName()}, User:{GetStdTraceUserName()}, PSI: {GetStdTraceEntryPoint()}{GetStdTraceCustomProperties()}";
	}

	private string GetStdTraceServiceName()
	{
		if (_context == null)
		{
			if (_stdTraceInfo != null)
			{
				return _stdTraceInfo.PsiServiceName;
			}
			return "Unknown";
		}
		return ((SPPersistedObject)_context.SharedApplication).Name;
	}

	private string GetStdTraceUserName()
	{
		if (_context == null)
		{
			if (_stdTraceInfo != null)
			{
				return _stdTraceInfo.UserName;
			}
			return "Unknown";
		}
		return _context.UserName;
	}

	private string GetStdTraceEntryPoint()
	{
		if (_context == null)
		{
			if (_stdTraceInfo != null)
			{
				return _stdTraceInfo.EntryPoint;
			}
			return "Unknown";
		}
		return _context.EntryPoint;
	}

	private string GetStdTraceCustomProperties()
	{
		if (_context == null)
		{
			if (_stdTraceInfo != null)
			{
				return _stdTraceInfo.CustomProperties;
			}
			return "Unknown";
		}
		if (_context.CustomProperties.Length > 0)
		{
			return ", Custom properties:" + _context.PropertyBagToString;
		}
		return string.Empty;
	}

	private static ULSEvent GetULSEventForProjError(PSErrorID psid)
	{
		if (_errorIdToUlsEventMap.TryGetValue(psid, out var value))
		{
			return value;
		}
		return null;
	}

	private static ULSEvent GetULSEventForProjEvent(PSUlsEventID psid)
	{
		if (_eventIdToUlsEventMap.TryGetValue(psid, out var value))
		{
			return value;
		}
		return null;
	}

	public void SendEventWithExceptionTag(uint ulsID, ULSCat catID, PSUlsEventID ulsEvent, ULSTraceLevel traceLevel, params object[] attributeValues)
	{
		if (attributeValues == null)
		{
			attributeValues = emptyObjectArray;
		}
		try
		{
			Exception ex = null;
			for (int i = 0; i < attributeValues.Length; i++)
			{
				ex = attributeValues[i] as Exception;
				if (ex != null)
				{
					attributeValues[i] = ex.Message;
					break;
				}
			}
			SendEventTag(ulsID, catID, ulsEvent, attributeValues);
			if (ex != null)
			{
				SendTraceTag(ulsID, catID, traceLevel, $"ULS Event: {ulsEvent.ToString()}, tag {ulsID} was associated with exception: {ex.ToString()}");
			}
		}
		catch (Exception)
		{
		}
	}

	public void SendEventTag(uint ulsID, ULSCat catID, PSUlsEventID ulsEvent, params object[] attributeValues)
	{
		if (attributeValues == null)
		{
			attributeValues = emptyObjectArray;
		}
		try
		{
			TraceUnmatchedEventAttributes(ulsEvent, attributeValues);
			ULSEvent uLSEventForProjEvent = GetULSEventForProjEvent(ulsEvent);
			if (uLSEventForProjEvent != null)
			{
				ULS.SendMappedEventTag(ulsID, uLSEventForProjEvent, MergeParamList(attributeValues, GetEventSuffix(string.Empty, PSErrorID.NoError)));
			}
			else if (KillSwitch.AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (attributeValues.Length > 0)
				{
					stringBuilder.AppendLine("Attributes:");
					object[] array = attributeValues;
					foreach (object obj in array)
					{
						stringBuilder.AppendLine((obj == null) ? "<null>" : obj.ToString());
					}
				}
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Verbose, "Event is: {0}. Details: {1}. Standard Information: {2}", ulsEvent.ToString(), stringBuilder.ToString(), GetTraceSuffix(string.Empty, PSErrorID.NoError));
			}
			else
			{
				string customerDataScrubbedAttributesStringForULS = GetCustomerDataScrubbedAttributesStringForULS(ulsEvent, attributeValues);
				ULS.SendTraceTag(ulsID, catID, ULSTraceLevel.Verbose, "Event is: {0}. Details: {1}. Standard Information: {2}", ulsEvent.ToString(), customerDataScrubbedAttributesStringForULS, GetTraceSuffix(string.Empty, PSErrorID.NoError));
			}
		}
		catch (Exception)
		{
		}
	}

	private static object[] MergeParamList(object[] paramList, string eventSuffix)
	{
		if (paramList == null)
		{
			paramList = emptyObjectArray;
		}
		object[] array = new object[paramList.Length + 1];
		array[0] = eventSuffix;
		for (int i = 0; i < paramList.Length; i++)
		{
			array[i + 1] = paramList[i];
		}
		return array;
	}

	private static string TraceUnmatchedAttributes(Hashtable table, int key, object[] attributeValues)
	{
		ULSMetaData uLSMetaData = (ULSMetaData)table[key];
		string[] array = ((uLSMetaData != null) ? uLSMetaData.Parameters : emptyStringArray);
		object[] array2 = ((attributeValues != null) ? attributeValues : emptyObjectArray);
		if (array.Length == array2.Length)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array;
		foreach (string text in array3)
		{
			stringBuilder.Append(text + separator);
		}
		string text2 = stringBuilder.ToString();
		text2 = ((!string.IsNullOrEmpty(text2)) ? text2.Substring(0, text2.Length - separator.Length) : none);
		stringBuilder = new StringBuilder();
		object[] array4 = array2;
		foreach (object obj in array4)
		{
			if (KillSwitch.AttributeBasedULSCustomerDataScrubKillSwitch_IsActivated)
			{
				stringBuilder.Append(obj.ToString() + separator);
			}
			else if (obj is Exception)
			{
				stringBuilder.Append(((Exception)obj).GetStringForULS() + separator);
			}
			else
			{
				stringBuilder.Append(PIIUtility.FormatForPIIScrub(obj.ToString()) + separator);
			}
		}
		string text3 = stringBuilder.ToString();
		text3 = ((!string.IsNullOrEmpty(text3)) ? text3.Substring(0, text3.Length - separator.Length) : none);
		return $"List of defined attributes: {text2}. List of provided values: {text3}.";
	}

	private void TraceUnmatchedEventAttributes(PSUlsEventID eventID, object[] attributeValues)
	{
		string text = TraceUnmatchedAttributes(eventAttributesTable, (int)eventID, attributeValues);
		if (!string.IsNullOrEmpty(text))
		{
			SendTraceTag(1647342200u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, "[ProjectServerError] Mismatched Attributes for PSUlsEventID {0}. {1}", eventID.ToString("G"), text);
		}
	}

	private void TraceUnmatchedErrorAttributes(PSErrorID errorID, object[] attributeValues)
	{
		string text = TraceUnmatchedAttributes(errorAttributesTable, (int)errorID, attributeValues);
		if (!string.IsNullOrEmpty(text))
		{
			SendTraceTag(1647342201u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Medium, "[ProjectServerError] Mismatched Attributes for PSErrorID {0}. {1}", errorID.ToString("G"), text);
		}
	}

	private static ULSCat GetValidULSCat(ULSCat cat)
	{
		if (cat.Id == ULSCat.msoulscat_PS_ActiveCache.Id || cat.Id == ULSCat.msoulscat_PS_ActiveCacheEntResLoad.Id || cat.Id == ULSCat.msoulscat_PS_ActiveCacheLoad.Id || cat.Id == ULSCat.msoulscat_PS_ActiveCacheSave.Id || cat.Id == ULSCat.msoulscat_PS_ADSync.Id || cat.Id == ULSCat.msoulscat_PS_ProjectArchiveRestore.Id || cat.Id == ULSCat.msoulscat_PS_ProjectCalendars.Id || cat.Id == ULSCat.msoulscat_PS_ProjectCubeBuilding.Id || cat.Id == ULSCat.msoulscat_PS_Engagements.Id || cat.Id == ULSCat.msoulscat_PS_ProjectGlobal.Id || cat.Id == ULSCat.msoulscat_PS_ProjectNotifications.Id || cat.Id == ULSCat.msoulscat_PS_ProjectOperations.Id || cat.Id == ULSCat.msoulscat_PS_ProjectReporting.Id || cat.Id == ULSCat.msoulscat_PS_ProjectResource.Id || cat.Id == ULSCat.msoulscat_PS_ProjectSecurity.Id || cat.Id == ULSCat.msoulscat_PS_ProjectServerGeneral.Id || cat.Id == ULSCat.msoulscat_PS_ProjectServerProvisioning.Id || cat.Id == ULSCat.msoulscat_PS_ProjectServerQueue.Id || cat.Id == ULSCat.msoulscat_PS_ProjectServerSideEvents.Id || cat.Id == ULSCat.msoulscat_PS_ProjectSharepointIntegration.Id || cat.Id == ULSCat.msoulscat_PS_ProjectStatus.Id || cat.Id == ULSCat.msoulscat_PS_ProjectStatusReports.Id || cat.Id == ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments.Id || cat.Id == ULSCat.msoulscat_PS_ProjectTimesheet.Id || cat.Id == ULSCat.msoulscat_PS_ActiveCacheEntResLoad.Id || cat.Id == ULSCat.msoulscat_PS_ProjectWebAccess.Id || cat.Id == ULSCat.msoulscat_PS_ServerBI.Id || cat.Id == ULSCat.msoulscat_PS_PWAWorkflow.Id || cat.Id == ULSCat.msoulscat_PS_PortfolioStrategyOptimizer.Id || cat.Id == ULSCat.msoulscat_PS_PortfolioStrategyPlanner.Id || cat.Id == ULSCat.msoulscat_PS_PortfolioStrategyDrivers.Id || cat.Id == ULSCat.msoulscat_PS_ProjectExchangeSync.Id || cat.Id == ULSCat.msoulscat_PS_ServerCache.Id || cat.Id == ULSCat.msoulscat_PS_OData.Id || cat.Id == ULSCat.msoulscat_PS_Administration.Id || cat.Id == ULSCat.msoulscat_PS_ProjectCalcService.Id || cat.Id == ULSCat.msoulscat_PS_ProjectServerTimeline.Id || cat.Id == ULSCat.msoulscat_PS_QueueJobHandler.Id)
		{
			return cat;
		}
		return ULSCat.msoulscat_PS_ProjectServerGeneral;
	}
}
