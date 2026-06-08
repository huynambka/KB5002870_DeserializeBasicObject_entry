using System.Text;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.SharePoint.WebControls;

internal class ColumnMergedDataSource : SingleDataSource
{
	public ColumnMergedDataSource(IDataSource dataSource)
		: base(dataSource)
	{
	}

	public override XPathNavigator GetXPathNavigator()
	{
		if (_dataSource == null)
		{
			IDataSourceConsumer.ThrowGenericException();
		}
		SingleDataSource singleDataSource = new SingleDataSource(_dataSource);
		return new HierarchyXPathNavigator(singleDataSource.GetXPathNavigator());
	}

	protected override bool IsAggregateColumn(string columnName)
	{
		if (columnName.StartsWith(" Separator_"))
		{
			return true;
		}
		return false;
	}

	protected override string ReadOutSchema(XmlTextReader reader)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		do
		{
			if (reader.IsStartElement() && IsSeparatorName(reader.GetAttribute("name")))
			{
				stringBuilder.Append("<xs:complexType");
				if (num == 0)
				{
					stringBuilder.Append(" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\"");
				}
				stringBuilder.Append(">\n");
				stringBuilder.Append("<xs:choice minOccurs=\"0\" maxOccurs=\"unbounded\">\n");
				stringBuilder.Append("<xs:element name=\"");
				stringBuilder.Append(GetRealName(reader.GetAttribute("name")));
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
			else
			{
				if (IsSeparatorName(reader.GetAttribute("xpath")))
				{
					continue;
				}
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
					continue;
				}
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
		while (reader.Read());
		return stringBuilder.ToString();
	}
}
