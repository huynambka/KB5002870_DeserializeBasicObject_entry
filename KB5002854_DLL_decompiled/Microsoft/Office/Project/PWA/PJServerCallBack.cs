using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.PWA;

internal class PJServerCallBack
{
	private XmlDocument m_oXmlInputData;

	private XmlDocument m_oXmlOutputData;

	private int _Error;

	private string _ErrorList = string.Empty;

	private bool _accessDeniedError;

	protected PJContext PjContext => PJContext.Current;

	protected bool HasInputData => m_oXmlInputData != null;

	protected int Error
	{
		get
		{
			return _Error;
		}
		set
		{
			_Error = value;
			SetData("idError", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	protected bool HasErrors
	{
		get
		{
			if (_ErrorList.Length <= 0)
			{
				return _Error != 0;
			}
			return true;
		}
	}

	protected string Message
	{
		set
		{
			SetData("idMessage", value);
		}
	}

	protected PJServerCallBack()
	{
		m_oXmlOutputData = new XmlDocument();
		using XmlReader reader = XmlReader.Create(new StringReader("<PWARETURN><DATA ID=\"idError\">0</DATA><DATA ID=\"idMessage\">Success</DATA></PWARETURN>"));
		m_oXmlOutputData = new XmlDocument();
		m_oXmlOutputData.Load(reader);
	}

	public string GetInputAsString(string inputName)
	{
		return GetInputAsString(inputName, trim: false);
	}

	public string GetInputAsString(string inputName, bool trim)
	{
		if (m_oXmlInputData == null)
		{
			return null;
		}
		string xpath = "/PWACALLBACK/INPUT[@NAME='" + inputName + "']";
		XmlNode xmlNode = m_oXmlInputData.DocumentElement.SelectSingleNode(xpath);
		if (xmlNode == null)
		{
			return null;
		}
		if (trim)
		{
			return xmlNode.InnerText.Trim();
		}
		return xmlNode.InnerText;
	}

	public byte GetInputAsByte(string inputName)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return 0;
		}
		return byte.Parse(inputAsString, Thread.CurrentThread.CurrentCulture);
	}

	public int GetInputAsInt(string inputName)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return int.MinValue;
		}
		return int.Parse(inputAsString, Thread.CurrentThread.CurrentCulture);
	}

	public double GetInputAsDouble(string inputName)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return double.MinValue;
		}
		return double.Parse(inputAsString, Thread.CurrentThread.CurrentCulture);
	}

	public DateTime GetInputAsLocalizedDateTime(string inputName, TextConverter textConverter)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return DateTime.MinValue;
		}
		return textConverter.Date.Parse(inputAsString);
	}

	public Guid? GetInputAsNullableGuid(string inputName)
	{
		Guid? guid = null;
		try
		{
			guid = GetInputAsGuid(inputName);
			guid = ((guid == Guid.Empty) ? ((Guid?)null) : guid);
		}
		catch (FormatException)
		{
			guid = Guid.Empty;
		}
		catch (OverflowException)
		{
			guid = Guid.Empty;
		}
		return guid;
	}

	public Guid GetInputAsGuid(string inputName)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return Guid.Empty;
		}
		return new Guid(inputAsString);
	}

	public bool GetInputAsBoolean(string inputName)
	{
		string inputAsString = GetInputAsString(inputName);
		if (string.IsNullOrEmpty(inputAsString))
		{
			return false;
		}
		return bool.Parse(inputAsString);
	}

	protected void SetData(string idName, string data)
	{
		XmlNode xmlNode = m_oXmlOutputData.DocumentElement.SelectSingleNode("/PWARETURN/DATA[@ID='" + idName + "']");
		if (xmlNode == null)
		{
			xmlNode = m_oXmlOutputData.CreateElement("DATA");
			XmlAttribute xmlAttribute = m_oXmlOutputData.CreateAttribute("ID");
			xmlAttribute.Value = idName;
			xmlNode.Attributes.Append(xmlAttribute);
			m_oXmlOutputData.DocumentElement.AppendChild(xmlNode);
		}
		xmlNode.InnerText = ((data == null) ? "" : data);
	}

	protected void AppendErrorList(string errorStr)
	{
		AppendErrorList(new List<string>(errorStr.Split(',')));
	}

	protected void AppendErrorList(List<string> errors)
	{
		if (!_accessDeniedError)
		{
			foreach (string error in errors)
			{
				if (error == 20010.ToString(CultureInfo.InvariantCulture))
				{
					_ErrorList = error;
					_accessDeniedError = true;
					break;
				}
				if (error != 0.ToString(CultureInfo.InvariantCulture) && !string.IsNullOrEmpty(error))
				{
					_ErrorList = _ErrorList + ((_ErrorList.Length > 0) ? "," : "") + error;
				}
			}
		}
		SetData("ErrorList", _ErrorList);
	}

	protected void AppendErrorList(PSErrorInfo[] errors)
	{
		List<string> list = new List<string>();
		foreach (PSErrorInfo pSErrorInfo in errors)
		{
			list.Add(((int)pSErrorInfo.ErrId).ToString(CultureInfo.InvariantCulture));
		}
		AppendErrorList(list);
	}

	protected void SetExtendedErrorInfo(PSErrorInfo[] errors)
	{
		foreach (PSErrorInfo pSErrorInfo in errors)
		{
			SetErrorElement(pSErrorInfo.ErrId, pSErrorInfo.ErrorAttributes);
		}
		AppendErrorList(errors);
	}

	private void SetErrorElement(PSErrorID psErrorId, params string[] errorAttributes)
	{
		XmlElement xmlElement = (XmlElement)m_oXmlOutputData.DocumentElement.SelectSingleNode("ExtendedErrors");
		if (xmlElement == null)
		{
			xmlElement = m_oXmlOutputData.CreateElement("ExtendedErrors");
			m_oXmlOutputData.DocumentElement.AppendChild(xmlElement);
		}
		XmlElement xmlElement2 = m_oXmlOutputData.CreateElement("PSError");
		int num = (int)psErrorId;
		xmlElement2.SetAttribute("Id", num.ToString(CultureInfo.InvariantCulture));
		xmlElement.AppendChild(xmlElement2);
		foreach (string innerText in errorAttributes)
		{
			XmlElement xmlElement3 = m_oXmlOutputData.CreateElement("Attribute");
			xmlElement3.InnerText = innerText;
			xmlElement2.AppendChild(xmlElement3);
		}
	}

	protected virtual void ProcessRequest()
	{
	}

	public string ProcessCallBack(string sCallBackInputXml)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		XmlReaderSettings settings = xmlReaderSettings;
		using XmlReader reader = XmlReader.Create(new StringReader(sCallBackInputXml), settings);
		if (sCallBackInputXml != null)
		{
			m_oXmlInputData = new XmlDocument();
			m_oXmlInputData.Load(reader);
		}
		ProcessRequest();
		return m_oXmlOutputData.InnerXml;
	}
}
