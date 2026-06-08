using System;
using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D09 RID: 11529
	internal class ColumnMergedDataSource : SingleDataSource
	{
		// Token: 0x0601BE2B RID: 114219 RVA: 0x00979A7C File Offset: 0x00977C7C
		public ColumnMergedDataSource(IDataSource dataSource)
			: base(dataSource)
		{
		}

		// Token: 0x0601BE2C RID: 114220 RVA: 0x00979A88 File Offset: 0x00977C88
		public override XPathNavigator GetXPathNavigator()
		{
			if (this._dataSource == null)
			{
				IDataSourceConsumer.ThrowGenericException();
			}
			SingleDataSource singleDataSource = new SingleDataSource(this._dataSource);
			return new HierarchyXPathNavigator(singleDataSource.GetXPathNavigator());
		}

		// Token: 0x0601BE2D RID: 114221 RVA: 0x00979AB9 File Offset: 0x00977CB9
		protected override bool IsAggregateColumn(string columnName)
		{
			return columnName.StartsWith(" Separator_");
		}

		// Token: 0x0601BE2E RID: 114222 RVA: 0x00979ACC File Offset: 0x00977CCC
		protected override string ReadOutSchema(XmlTextReader reader)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			do
			{
				if (reader.IsStartElement() && base.IsSeparatorName(reader.GetAttribute("name")))
				{
					stringBuilder.Append("<xs:complexType");
					if (num == 0)
					{
						stringBuilder.Append(" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"");
					}
					stringBuilder.Append(">\n");
					stringBuilder.Append("<xs:choice minOccurs=\"0\" maxOccurs=\"unbounded\">\n");
					stringBuilder.Append("<xs:element name=\"");
					stringBuilder.Append(base.GetRealName(reader.GetAttribute("name")));
					stringBuilder.Append("\">\n<xs:complexType>");
					num++;
					if (!reader.IsEmptyElement)
					{
						do
						{
							reader.Read();
						}
						while (reader.LocalName != "attribute");
					}
				}
				else if (!base.IsSeparatorName(reader.GetAttribute("xpath")))
				{
					if (num > 0 && !reader.IsStartElement() && reader.LocalName == "complexType")
					{
						for (int i = 0; i < num; i++)
						{
							stringBuilder.Append("</xs:complexType>\n");
							stringBuilder.Append("</xs:element>\n");
							stringBuilder.Append("</xs:choice>\n");
							stringBuilder.Append("</xs:complexType>\n");
						}
						num = 0;
					}
					if (reader.IsEmptyElement)
					{
						stringBuilder.Append(reader.ReadOuterXml());
						stringBuilder.Append("\n");
					}
					else
					{
						if (reader.IsStartElement())
						{
							stringBuilder.Append("<");
						}
						else
						{
							stringBuilder.Append("</");
						}
						stringBuilder.Append(reader.Name);
						if (reader.MoveToFirstAttribute())
						{
							do
							{
								stringBuilder.Append(" ");
								stringBuilder.Append(reader.ReadOuterXml());
							}
							while (reader.MoveToNextAttribute());
							reader.MoveToElement();
						}
						stringBuilder.Append(">\n");
					}
				}
			}
			while (reader.Read());
			return stringBuilder.ToString();
		}
	}
}
