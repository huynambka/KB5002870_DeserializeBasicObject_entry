using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SoapXml
{
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SoapXmlObject : IDisposable
	{
		internal SPChunkedStringBuffer m_sb;

		internal SPChunkedStream m_stm;

		internal string m_str;

		public string OuterXml
		{
			get
			{
				if (m_sb != null)
				{
					return m_sb.ToString();
				}
				if (m_stm != null)
				{
					return m_stm.ToString();
				}
				if (m_str != null)
				{
					return m_str;
				}
				return string.Empty;
			}
			set
			{
				if (m_sb != null)
				{
					m_sb.Dispose();
				}
				if (m_stm != null)
				{
					m_stm.Dispose();
				}
				m_stm = null;
				m_sb = null;
				m_str = value;
			}
		}

		public int Length
		{
			get
			{
				if (m_sb != null)
				{
					return m_sb.Length;
				}
				if (m_stm != null)
				{
					return (int)m_stm.Length;
				}
				if (m_str != null)
				{
					return m_str.Length;
				}
				return 0;
			}
		}

		protected SoapXmlObject()
		{
		}

		public SoapXmlObject(string s)
		{
			m_str = s;
		}

		internal SoapXmlObject(SPChunkedStream stm)
		{
			if (stm == null)
			{
				throw new ArgumentException();
			}
			m_stm = stm;
		}

		internal SoapXmlObject(SPChunkedStringBuffer sb)
		{
			if (sb == null)
			{
				throw new ArgumentException();
			}
			m_sb = sb;
		}

		public virtual void Dispose()
		{
			if (m_sb != null)
			{
				m_sb.Dispose();
			}
			if (m_stm != null)
			{
				m_stm.Dispose();
			}
			m_stm = null;
			m_sb = null;
			m_str = null;
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[XmlSchemaProvider("StringSchema")]
	public class SoapXmlElement : SoapXmlObject, IXmlSerializable
	{
		public SoapXmlElement()
		{
		}

		public SoapXmlElement(string s)
			: base(s)
		{
		}

		internal SoapXmlElement(SPChunkedStringBuffer buf)
			: base(buf)
		{
		}

		public XmlSchema GetSchema()
		{
			return null;
		}

		public void ReadXml(XmlReader reader)
		{
			base.OuterXml = reader.ReadInnerXml();
		}

		public void WriteXml(XmlWriter writer)
		{
			if (m_sb != null)
			{
				m_sb.WriteRaw(writer);
			}
			else if (m_stm != null)
			{
				m_stm.WriteRaw(writer);
			}
			else if (m_str != null)
			{
				writer.WriteRaw(m_str);
			}
			writer.Flush();
			Dispose();
		}

		internal XmlDocument GetXmlDoc()
		{
			if (m_sb != null)
			{
				return m_sb.CreateXmlDoc();
			}
			if (m_stm != null)
			{
				throw new InvalidOperationException();
			}
			if (m_str != null)
			{
				XmlDocument xmlDocument = new XmlDocument();
				using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(m_str));
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
				return xmlDocument;
			}
			return null;
		}

		public static XmlQualifiedName StringSchema(XmlSchemaSet xs)
		{
			return new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
		}
	}

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[XmlSchemaProvider("StringSchema")]
	public class SoapString : SoapXmlObject, IXmlSerializable
	{
		private SoapString()
		{
		}

		internal SoapString(SPChunkedStringBuffer buf)
			: base(buf)
		{
		}

		public SoapString(string s)
			: base(s)
		{
		}

		public XmlSchema GetSchema()
		{
			return null;
		}

		internal void Insert(int index, string str)
		{
			if (m_sb != null)
			{
				m_sb.Insert(index, str);
				return;
			}
			if (m_stm != null)
			{
				throw new InvalidOperationException();
			}
			m_str.Insert(index, str);
		}

		internal void Append(string str)
		{
			if (m_sb != null)
			{
				m_sb.Append(str);
				return;
			}
			if (m_stm != null)
			{
				throw new InvalidOperationException();
			}
			m_str += str;
		}

		public void WriteXml(XmlWriter writer)
		{
			if (m_sb != null)
			{
				m_sb.WriteString(writer);
			}
			else if (m_stm != null)
			{
				m_stm.WriteString(writer);
			}
			else if (m_str != null)
			{
				writer.WriteString(m_str);
			}
			writer.Flush();
			Dispose();
		}

		public void ReadXml(XmlReader reader)
		{
			base.OuterXml = reader.ReadElementContentAsString();
		}

		public static XmlQualifiedName StringSchema(XmlSchemaSet xs)
		{
			return new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
		}
	}

	public static SoapXmlElement String2SoapXmlElement(string s)
	{
		return new SoapXmlElement(s);
	}

	public static string SoapXmlElement2String(SoapXmlElement elem)
	{
		if (elem == null)
		{
			return null;
		}
		string outerXml = elem.OuterXml;
		if (outerXml == string.Empty)
		{
			return outerXml;
		}
		string text = " xmlns=";
		int num = 0;
		int num2 = 0;
		num = outerXml.IndexOf(text, 0);
		if (num == -1)
		{
			return outerXml;
		}
		if (outerXml.IndexOf(">", 0) <= num)
		{
			return outerXml;
		}
		char c = outerXml[num + text.Length];
		if (c != '\'' && c != '"')
		{
			return outerXml;
		}
		num2 = outerXml.IndexOf(c, num + 1 + text.Length);
		if (num2 < num)
		{
			return outerXml;
		}
		return outerXml.Remove(num, num2 - num + 1);
	}
}
