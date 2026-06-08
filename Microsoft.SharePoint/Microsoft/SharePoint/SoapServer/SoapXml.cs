using System;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer
{
	// Token: 0x02001EFF RID: 7935
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SoapXml
	{
		// Token: 0x06013AB4 RID: 80564 RVA: 0x007A070B File Offset: 0x0079E90B
		public static SoapXml.SoapXmlElement String2SoapXmlElement(string s)
		{
			return new SoapXml.SoapXmlElement(s);
		}

		// Token: 0x06013AB5 RID: 80565 RVA: 0x007A0714 File Offset: 0x0079E914
		public static string SoapXmlElement2String(SoapXml.SoapXmlElement elem)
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
			int num = outerXml.IndexOf(text, 0);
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
			int num2 = outerXml.IndexOf(c, num + 1 + text.Length);
			if (num2 < num)
			{
				return outerXml;
			}
			return outerXml.Remove(num, num2 - num + 1);
		}

		// Token: 0x02001F00 RID: 7936
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public abstract class SoapXmlObject : IDisposable
		{
			// Token: 0x17005F25 RID: 24357
			// (get) Token: 0x06013AB7 RID: 80567 RVA: 0x007A07B3 File Offset: 0x0079E9B3
			// (set) Token: 0x06013AB8 RID: 80568 RVA: 0x007A07F1 File Offset: 0x0079E9F1
			public string OuterXml
			{
				get
				{
					if (this.m_sb != null)
					{
						return this.m_sb.ToString();
					}
					if (this.m_stm != null)
					{
						return this.m_stm.ToString();
					}
					if (this.m_str != null)
					{
						return this.m_str;
					}
					return string.Empty;
				}
				set
				{
					if (this.m_sb != null)
					{
						this.m_sb.Dispose();
					}
					if (this.m_stm != null)
					{
						this.m_stm.Dispose();
					}
					this.m_stm = null;
					this.m_sb = null;
					this.m_str = value;
				}
			}

			// Token: 0x17005F26 RID: 24358
			// (get) Token: 0x06013AB9 RID: 80569 RVA: 0x007A082E File Offset: 0x0079EA2E
			public int Length
			{
				get
				{
					if (this.m_sb != null)
					{
						return this.m_sb.Length;
					}
					if (this.m_stm != null)
					{
						return (int)this.m_stm.Length;
					}
					if (this.m_str != null)
					{
						return this.m_str.Length;
					}
					return 0;
				}
			}

			// Token: 0x06013ABA RID: 80570 RVA: 0x007A086E File Offset: 0x0079EA6E
			protected SoapXmlObject()
			{
			}

			// Token: 0x06013ABB RID: 80571 RVA: 0x007A0876 File Offset: 0x0079EA76
			public SoapXmlObject(string s)
			{
				this.m_str = s;
			}

			// Token: 0x06013ABC RID: 80572 RVA: 0x007A0885 File Offset: 0x0079EA85
			internal SoapXmlObject(SPChunkedStream stm)
			{
				if (stm == null)
				{
					throw new ArgumentException();
				}
				this.m_stm = stm;
			}

			// Token: 0x06013ABD RID: 80573 RVA: 0x007A089D File Offset: 0x0079EA9D
			internal SoapXmlObject(SPChunkedStringBuffer sb)
			{
				if (sb == null)
				{
					throw new ArgumentException();
				}
				this.m_sb = sb;
			}

			// Token: 0x06013ABE RID: 80574 RVA: 0x007A08B5 File Offset: 0x0079EAB5
			public virtual void Dispose()
			{
				if (this.m_sb != null)
				{
					this.m_sb.Dispose();
				}
				if (this.m_stm != null)
				{
					this.m_stm.Dispose();
				}
				this.m_stm = null;
				this.m_sb = null;
				this.m_str = null;
			}

			// Token: 0x0400CCE8 RID: 52456
			internal SPChunkedStringBuffer m_sb;

			// Token: 0x0400CCE9 RID: 52457
			internal SPChunkedStream m_stm;

			// Token: 0x0400CCEA RID: 52458
			internal string m_str;
		}

		// Token: 0x02001F01 RID: 7937
		[XmlSchemaProvider("StringSchema")]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public class SoapXmlElement : SoapXml.SoapXmlObject, IXmlSerializable
		{
			// Token: 0x06013ABF RID: 80575 RVA: 0x007A08F2 File Offset: 0x0079EAF2
			public SoapXmlElement()
			{
			}

			// Token: 0x06013AC0 RID: 80576 RVA: 0x007A08FA File Offset: 0x0079EAFA
			public SoapXmlElement(string s)
				: base(s)
			{
			}

			// Token: 0x06013AC1 RID: 80577 RVA: 0x007A0903 File Offset: 0x0079EB03
			internal SoapXmlElement(SPChunkedStringBuffer buf)
				: base(buf)
			{
			}

			// Token: 0x06013AC2 RID: 80578 RVA: 0x007A090C File Offset: 0x0079EB0C
			public XmlSchema GetSchema()
			{
				return null;
			}

			// Token: 0x06013AC3 RID: 80579 RVA: 0x007A090F File Offset: 0x0079EB0F
			public void ReadXml(XmlReader reader)
			{
				base.OuterXml = reader.ReadInnerXml();
			}

			// Token: 0x06013AC4 RID: 80580 RVA: 0x007A0920 File Offset: 0x0079EB20
			public void WriteXml(XmlWriter writer)
			{
				if (this.m_sb != null)
				{
					this.m_sb.WriteRaw(writer);
				}
				else if (this.m_stm != null)
				{
					this.m_stm.WriteRaw(writer);
				}
				else if (this.m_str != null)
				{
					writer.WriteRaw(this.m_str);
				}
				writer.Flush();
				this.Dispose();
			}

			// Token: 0x06013AC5 RID: 80581 RVA: 0x007A097C File Offset: 0x0079EB7C
			internal XmlDocument GetXmlDoc()
			{
				if (this.m_sb != null)
				{
					return this.m_sb.CreateXmlDoc();
				}
				if (this.m_stm != null)
				{
					throw new InvalidOperationException();
				}
				if (this.m_str != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.m_str)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					return xmlDocument;
				}
				return null;
			}

			// Token: 0x06013AC6 RID: 80582 RVA: 0x007A09F8 File Offset: 0x0079EBF8
			public static XmlQualifiedName StringSchema(XmlSchemaSet xs)
			{
				return new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			}
		}

		// Token: 0x02001F02 RID: 7938
		[XmlSchemaProvider("StringSchema")]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public class SoapString : SoapXml.SoapXmlObject, IXmlSerializable
		{
			// Token: 0x06013AC7 RID: 80583 RVA: 0x007A0A09 File Offset: 0x0079EC09
			private SoapString()
			{
			}

			// Token: 0x06013AC8 RID: 80584 RVA: 0x007A0A11 File Offset: 0x0079EC11
			internal SoapString(SPChunkedStringBuffer buf)
				: base(buf)
			{
			}

			// Token: 0x06013AC9 RID: 80585 RVA: 0x007A0A1A File Offset: 0x0079EC1A
			public SoapString(string s)
				: base(s)
			{
			}

			// Token: 0x06013ACA RID: 80586 RVA: 0x007A0A23 File Offset: 0x0079EC23
			public XmlSchema GetSchema()
			{
				return null;
			}

			// Token: 0x06013ACB RID: 80587 RVA: 0x007A0A26 File Offset: 0x0079EC26
			internal void Insert(int index, string str)
			{
				if (this.m_sb != null)
				{
					this.m_sb.Insert(index, str);
					return;
				}
				if (this.m_stm != null)
				{
					throw new InvalidOperationException();
				}
				this.m_str.Insert(index, str);
			}

			// Token: 0x06013ACC RID: 80588 RVA: 0x007A0A5A File Offset: 0x0079EC5A
			internal void Append(string str)
			{
				if (this.m_sb != null)
				{
					this.m_sb.Append(str);
					return;
				}
				if (this.m_stm != null)
				{
					throw new InvalidOperationException();
				}
				this.m_str += str;
			}

			// Token: 0x06013ACD RID: 80589 RVA: 0x007A0A94 File Offset: 0x0079EC94
			public void WriteXml(XmlWriter writer)
			{
				if (this.m_sb != null)
				{
					this.m_sb.WriteString(writer);
				}
				else if (this.m_stm != null)
				{
					this.m_stm.WriteString(writer);
				}
				else if (this.m_str != null)
				{
					writer.WriteString(this.m_str);
				}
				writer.Flush();
				this.Dispose();
			}

			// Token: 0x06013ACE RID: 80590 RVA: 0x007A0AED File Offset: 0x0079ECED
			public void ReadXml(XmlReader reader)
			{
				base.OuterXml = reader.ReadElementContentAsString();
			}

			// Token: 0x06013ACF RID: 80591 RVA: 0x007A0AFB File Offset: 0x0079ECFB
			public static XmlQualifiedName StringSchema(XmlSchemaSet xs)
			{
				return new XmlQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			}
		}
	}
}
