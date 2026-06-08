using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D04 RID: 11524
	internal abstract class MergedDataSource : IDataSourceConsumer
	{
		// Token: 0x17009166 RID: 37222
		// (get) Token: 0x0601BE02 RID: 114178 RVA: 0x00977ED1 File Offset: 0x009760D1
		public int DataSourceCount
		{
			get
			{
				return this._dataSources.Count;
			}
		}

		// Token: 0x0601BE03 RID: 114179 RVA: 0x00977EDE File Offset: 0x009760DE
		public void AddDataSource(IDataSourceConsumer dataSource)
		{
			this._dataSources.Add(dataSource);
		}

		// Token: 0x0601BE04 RID: 114180 RVA: 0x00977EED File Offset: 0x009760ED
		public IDataSourceConsumer GetDataSource(int index)
		{
			if (index >= this._dataSources.Count || index < 0)
			{
				IDataSourceConsumer.ThrowGenericException();
			}
			return (IDataSourceConsumer)this._dataSources[index];
		}

		// Token: 0x17009167 RID: 37223
		// (get) Token: 0x0601BE05 RID: 114181 RVA: 0x00977F17 File Offset: 0x00976117
		// (set) Token: 0x0601BE06 RID: 114182 RVA: 0x00977F1C File Offset: 0x0097611C
		public override bool ShowSampleData
		{
			get
			{
				return false;
			}
			set
			{
				for (int i = 0; i < this.DataSourceCount; i++)
				{
					ISampleData dataSource = this.GetDataSource(i);
					if (dataSource != null)
					{
						dataSource.ShowSampleData = value;
					}
				}
			}
		}

		// Token: 0x0601BE07 RID: 114183 RVA: 0x00977F4C File Offset: 0x0097614C
		protected XmlDocument GetXmlDomSkeleton(ResultContentType eQueryType)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (eQueryType != ResultContentType.DataOnly)
			{
				stringBuilder.Append("<dsQueryResponse status=\"success\">\n");
				stringBuilder.Append("<xs:schema xmlns:xs=\"http://www.w3.org/2001/XMLSchema\" ");
				stringBuilder.Append("xmlns:msdata=\"urn:schemas-microsoft-com:xml-msdata\"/>");
			}
			else
			{
				stringBuilder.Append("<dsQueryResponse status=\"success\">\n");
			}
			stringBuilder.Append("</dsQueryResponse>");
			StringReader stringReader = new StringReader(stringBuilder.ToString());
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlTextReader);
			return xmlDocument;
		}

		// Token: 0x0601BE08 RID: 114184 RVA: 0x00977FC4 File Offset: 0x009761C4
		protected XmlDocument MergeXmlDocument(ResultContentType eQueryType)
		{
			XmlDocument xmlDomSkeleton = this.GetXmlDomSkeleton(eQueryType);
			XmlNode documentElement = xmlDomSkeleton.DocumentElement;
			XmlNode xmlNode = ((eQueryType != ResultContentType.DataOnly) ? xmlDomSkeleton.DocumentElement.FirstChild : null);
			if (eQueryType != ResultContentType.SchemaOnly)
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlReader xmlReader = XmlReader.Create(base.GetXMLMemoryStream());
				xmlDocument.Load(xmlReader);
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode2 = (XmlNode)obj;
					XmlNode xmlNode3 = xmlDomSkeleton.ImportNode(xmlNode2, true);
					documentElement.AppendChild(xmlNode3);
				}
			}
			if (eQueryType != ResultContentType.DataOnly && xmlNode != null)
			{
				for (int i = 0; i < this.DataSourceCount; i++)
				{
					XmlDocument nthXmlDocument = this.GetNthXmlDocument(i, ResultContentType.SchemaOnly);
					if (nthXmlDocument != null && nthXmlDocument.DocumentElement != null && nthXmlDocument.DocumentElement.FirstChild != null && !(nthXmlDocument.DocumentElement.FirstChild.LocalName != "schema"))
					{
						XmlNode xmlNode4 = xmlNode;
						if (base.HasSeparateRoot)
						{
							XmlNode xmlNode5 = xmlDomSkeleton.CreateNode(XmlNodeType.Element, "x", "element", "http://www.w3.org/2001/XMLSchema");
							xmlNode4 = xmlNode4.AppendChild(xmlNode5);
							XmlAttribute xmlAttribute = xmlDomSkeleton.CreateAttribute("name");
							xmlAttribute.Value = this.GetDataSource(i).SourceName;
							xmlNode4.Attributes.SetNamedItem(xmlAttribute);
							XmlNode xmlNode6 = xmlDomSkeleton.CreateNode(XmlNodeType.Element, "x", "complexType", "http://www.w3.org/2001/XMLSchema");
							xmlNode4 = xmlNode4.AppendChild(xmlNode6);
							XmlNode xmlNode7 = xmlDomSkeleton.CreateNode(XmlNodeType.Element, "x", "sequence", "http://www.w3.org/2001/XMLSchema");
							xmlNode4 = xmlNode4.AppendChild(xmlNode7);
						}
						foreach (object obj2 in nthXmlDocument.DocumentElement.FirstChild.ChildNodes)
						{
							XmlNode xmlNode8 = (XmlNode)obj2;
							XmlNode xmlNode9 = xmlDomSkeleton.ImportNode(xmlNode8, true);
							xmlNode4.AppendChild(xmlNode9);
						}
					}
				}
			}
			return xmlDomSkeleton;
		}

		// Token: 0x0601BE09 RID: 114185
		protected abstract XmlDocument GetNthXmlDocument(int nIndex, ResultContentType eQueryType);

		// Token: 0x17009168 RID: 37224
		// (get) Token: 0x0601BE0A RID: 114186 RVA: 0x00978200 File Offset: 0x00976400
		protected AggregateXPathNavigator AggregateNavigator
		{
			get
			{
				if (this._aggregateNavigator == null)
				{
					if (this.DataSourceCount <= 1)
					{
						IDataSourceConsumer.ThrowGenericException();
					}
					string[] array = new string[this.DataSourceCount];
					for (int i = 0; i < this.DataSourceCount; i++)
					{
						array[i] = this.GetDataSource(i).SourceName;
					}
					this._aggregateNavigator = new AggregateXPathNavigator("source", array, base.HasSeparateRoot);
				}
				return this._aggregateNavigator;
			}
		}

		// Token: 0x0401752E RID: 95534
		protected ArrayList _dataSources = new ArrayList();

		// Token: 0x0401752F RID: 95535
		protected MergeType _mergeType;

		// Token: 0x04017530 RID: 95536
		protected AggregateXPathNavigator _aggregateNavigator;
	}
}
