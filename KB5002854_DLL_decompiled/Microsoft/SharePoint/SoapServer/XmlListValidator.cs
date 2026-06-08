using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Xml;

namespace Microsoft.SharePoint.SoapServer;

internal class XmlListValidator
{
	private XmlTextReader m_reader;

	private ArrayList m_idList;

	protected XmlListValidator(string xmlFrag)
	{
		Init(xmlFrag);
	}

	protected void Init(string xmlFrag)
	{
		m_idList = new ArrayList(10);
		NameTable nameTable = new NameTable();
		XmlNamespaceManager nsMgr = new XmlNamespaceManager(nameTable);
		XmlParserContext context = new XmlParserContext(null, nsMgr, null, XmlSpace.None);
		m_reader = new XmlTextReader(xmlFrag, XmlNodeType.Element, context);
		m_reader.DtdProcessing = DtdProcessing.Prohibit;
		m_reader.WhitespaceHandling = WhitespaceHandling.Significant;
	}

	protected virtual void CheckMethodChild()
	{
		if (!m_reader.IsStartElement() || m_reader.Name != "Field")
		{
			throw new ArgumentException();
		}
		m_reader.Skip();
	}

	protected void CheckMethods()
	{
		while (m_reader.Name == "Method")
		{
			CheckMethod();
		}
	}

	protected void CheckMethod()
	{
		ReadStartElement("Method");
		FindIdAttr();
		CheckMethodChild();
		m_reader.ReadEndElement();
	}

	protected bool ReadStartElement(string elemName)
	{
		return m_reader.IsStartElement(elemName);
	}

	protected void FindIdAttr()
	{
		bool flag = false;
		if (m_reader.HasAttributes)
		{
			while (m_reader.MoveToNextAttribute())
			{
				if (m_reader.Name == "ID")
				{
					AddID(m_reader.Value);
					flag = true;
				}
			}
		}
		if (!flag)
		{
			ErrorCodeAndString errorInfo = SoapErrors.GetErrorInfo((SoapErrorsEnum)3);
			string errorString = errorInfo.ErrorString;
			throw new COMException(errorString, errorInfo.ErrorCode);
		}
		m_reader.Read();
	}

	protected void AddID(string idVal)
	{
		m_idList.Add(idVal);
	}

	protected void Debug()
	{
		Console.WriteLine(m_reader.Name);
	}

	protected void CheckIds()
	{
		m_idList.Sort();
		IEnumerator enumerator = m_idList.GetEnumerator();
		string text = "";
		if (enumerator.MoveNext())
		{
			text = (string)enumerator.Current;
		}
		while (enumerator.MoveNext())
		{
			string text2 = (string)enumerator.Current;
			if (text2 == text)
			{
				ErrorCodeAndString errorInfo = SoapErrors.GetErrorInfo((SoapErrorsEnum)4);
				string message = string.Format(errorInfo.ErrorString, new object[1] { text2 });
				throw new COMException(message, errorInfo.ErrorCode);
			}
			text = text2;
		}
	}

	protected void SyntaxCorrect()
	{
		m_reader.ReadStartElement();
		CheckMethods();
		m_reader.ReadEndElement();
		CheckIds();
	}

	public static void SyntaxCorrect(string[] xmlStrings)
	{
		foreach (string text in xmlStrings)
		{
			if (text != null && text != "")
			{
				XmlListValidator xmlListValidator = new XmlListValidator(text);
				xmlListValidator.SyntaxCorrect();
			}
		}
	}
}
