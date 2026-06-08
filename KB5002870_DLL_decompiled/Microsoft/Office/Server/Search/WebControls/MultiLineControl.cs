using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[DefaultProperty("LineItemsXml")]
[ToolboxData("<{0}:MultiLineControl runat=server></{0}:MultiLineControl>")]
public class MultiLineControl : WebControl
{
	private const string OptionTemplate = "<option {0} value={1}>{2}</option>";

	private const string LineItemsXsd = "\r\n<xs:schema attributeFormDefault=\"unqualified\" elementFormDefault=\"qualified\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\">\r\n  <xs:element name=\"Lines\">\r\n    <xs:complexType>\r\n      <xs:sequence>\r\n        <xs:element minOccurs=\"0\" maxOccurs=\"unbounded\" name=\"Line\">\r\n          <xs:complexType mixed=\"true\">\r\n            <xs:sequence minOccurs=\"0\">\r\n              <xs:element minOccurs=\"0\" maxOccurs=\"unbounded\" name=\"attribute\">\r\n                <xs:complexType>\r\n                  <xs:simpleContent>\r\n                    <xs:extension base=\"xs:string\">\r\n                      <xs:attribute name=\"name\" type=\"xs:string\" use=\"required\" />\r\n                    </xs:extension>\r\n                  </xs:simpleContent>\r\n                </xs:complexType>\r\n              </xs:element>\r\n              <xs:element maxOccurs=\"unbounded\" name=\"item\">\r\n                <xs:complexType>\r\n                  <xs:simpleContent>\r\n                    <xs:extension base=\"xs:string\">\r\n                      <xs:attribute name=\"selected\" type=\"xs:string\" use=\"optional\" />\r\n                      <xs:attribute name=\"value\" type=\"xs:unsignedByte\" use=\"optional\" />\r\n                    </xs:extension>\r\n                  </xs:simpleContent>\r\n                </xs:complexType>\r\n              </xs:element>\r\n            </xs:sequence>\r\n            <xs:attribute name=\"heading\" type=\"xs:string\" use=\"required\" />\r\n            <xs:attribute name=\"headingclass\" type=\"xs:string\" use=\"optional\" />\r\n            <xs:attribute name=\"linetype\" type=\"linetype\" use=\"required\" />\r\n          </xs:complexType>\r\n        </xs:element>\r\n      </xs:sequence>\r\n    </xs:complexType>\r\n  </xs:element>\r\n  <xs:simpleType name=\"linetype\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"text\"/>\r\n      <xs:enumeration value=\"dropdownlist\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n</xs:schema>\r\n";

	public string HeadingCssClass
	{
		get
		{
			string text = (string)ViewState["HeadingCssClass"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["HeadingCssClass"] = value;
		}
	}

	public string LineItemsXml
	{
		get
		{
			string text = (string)ViewState["LineItemsXml"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["LineItemsXml"] = value;
		}
	}

	public string LineValueCssClass
	{
		get
		{
			string text = (string)ViewState["TextCssClass"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["TextCssClass"] = value;
		}
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		List<Line> lines = null;
		ValidateAndParseLineItemsXml(LineItemsXml, out lines);
		if (lines == null && lines.Count <= 0)
		{
			base.RenderContents(output);
		}
		string text = (string.IsNullOrEmpty(CssClass) ? string.Empty : (" class=\"" + SPHttpUtility.HtmlEncode(CssClass) + "\""));
		output.Write("<table" + text + ">");
		foreach (Line item in lines)
		{
			if (item.LineType == LineType.Text)
			{
				RenderTextLine(output, item);
			}
			else if (item.LineType == LineType.DropDownList)
			{
				RenderDDLLine(output, item);
			}
		}
		output.Write("</table>");
		base.RenderContents(output);
	}

	private void RenderDDLLine(HtmlTextWriter output, Line line)
	{
		if (line == null || output == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(line.Heading))
		{
			string text = (string.IsNullOrEmpty(HeadingCssClass) ? string.Empty : (" class=\"" + SPHttpUtility.HtmlEncode(HeadingCssClass) + "\""));
			text = (string.IsNullOrEmpty(line.HeadingClass) ? text : (" class=\"" + SPHttpUtility.HtmlEncode(line.HeadingClass) + "\""));
			output.Write("<tr" + text + ">");
			output.Write("<td>");
			output.Write(SPHttpUtility.HtmlEncode(line.Heading));
			output.Write("</td>");
			output.Write("</tr>");
		}
		ListValue listValue = line.Value as ListValue;
		string value = " ";
		if (listValue == null || listValue.Items.Count <= 0)
		{
			return;
		}
		string text2 = (string.IsNullOrEmpty(LineValueCssClass) ? string.Empty : (" class=\"" + SPHttpUtility.HtmlEncode(LineValueCssClass) + "\""));
		output.Write("<tr" + text2 + ">");
		output.Write("<td>");
		output.Write("<select");
		foreach (ListAttribute attribute in listValue.Attributes)
		{
			if (attribute != null && !string.IsNullOrEmpty(attribute.Name))
			{
				output.Write(value);
				output.Write(SPHttpUtility.HtmlEncode(attribute.Name));
				if (!string.IsNullOrEmpty(attribute.Value))
				{
					output.Write("=\"");
					output.Write(SPHttpUtility.HtmlEncode(attribute.Value));
					output.Write("\"");
				}
			}
		}
		output.Write(">");
		foreach (LineItem item in listValue.Items)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			foreach (ItemAttribute attribute2 in item.Attributes)
			{
				if (attribute2 != null && !string.IsNullOrEmpty(attribute2.Name))
				{
					stringBuilder.Append(value);
					stringBuilder.Append(SPHttpUtility.HtmlEncode(attribute2.Name));
					if (!string.IsNullOrEmpty(attribute2.Value))
					{
						stringBuilder.Append("=\"");
						stringBuilder.Append(SPHttpUtility.HtmlEncode(attribute2.Value));
						stringBuilder.Append("\"");
					}
				}
			}
			string value2 = string.Format(CultureInfo.InvariantCulture, "<option {0} value={1}>{2}</option>", new object[3]
			{
				stringBuilder.ToString(),
				SPHttpUtility.HtmlEncode(item.Value),
				SPHttpUtility.HtmlEncode(item.Text)
			});
			output.Write(value2);
		}
		output.Write("</select>");
		output.Write("</td>");
		output.Write("</tr>");
	}

	private void RenderTextLine(HtmlTextWriter output, Line line)
	{
		if (line == null || output == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(line.Heading))
		{
			string text = (string.IsNullOrEmpty(HeadingCssClass) ? string.Empty : (" class=\"" + SPHttpUtility.HtmlEncode(HeadingCssClass) + "\""));
			text = (string.IsNullOrEmpty(line.HeadingClass) ? text : (" class=\"" + SPHttpUtility.HtmlEncode(line.HeadingClass) + "\""));
			output.Write("<tr" + text + ">");
			output.Write("<td>");
			output.Write(SPHttpUtility.HtmlEncode(line.Heading));
			output.Write("</td>");
			output.Write("</tr>");
		}
		if (!(line.Value is TextValue textValue) || string.IsNullOrEmpty(textValue.Text))
		{
			return;
		}
		string text2 = (string.IsNullOrEmpty(LineValueCssClass) ? string.Empty : (" class=\"" + SPHttpUtility.HtmlEncode(LineValueCssClass) + "\""));
		output.Write("<tr" + text2 + ">");
		output.Write("<td><span");
		string value = " ";
		foreach (LineAttribute attribute in textValue.Attributes)
		{
			if (attribute != null && !string.IsNullOrEmpty(attribute.Name))
			{
				output.Write(value);
				output.Write(SPHttpUtility.HtmlEncode(attribute.Name));
				if (!string.IsNullOrEmpty(attribute.Value))
				{
					output.Write("=\"");
					output.Write(SPHttpUtility.HtmlEncode(attribute.Value));
					output.Write("\"");
				}
			}
		}
		output.Write(">");
		output.Write(SPHttpUtility.HtmlEncode(textValue.Text));
		output.Write("</span></td>");
		output.Write("</tr>");
	}

	private void ValidateAndParseLineItemsXml(string lineItemsXml, out List<Line> lines)
	{
		lines = new List<Line>();
		if (string.IsNullOrEmpty(lineItemsXml))
		{
			return;
		}
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
		xmlSchemaSet.Add("", XmlReader.Create(new StringReader("\r\n<xs:schema attributeFormDefault=\"unqualified\" elementFormDefault=\"qualified\" xmlns:xs=\"http://www.w3.org/2001/XMLSchema\">\r\n  <xs:element name=\"Lines\">\r\n    <xs:complexType>\r\n      <xs:sequence>\r\n        <xs:element minOccurs=\"0\" maxOccurs=\"unbounded\" name=\"Line\">\r\n          <xs:complexType mixed=\"true\">\r\n            <xs:sequence minOccurs=\"0\">\r\n              <xs:element minOccurs=\"0\" maxOccurs=\"unbounded\" name=\"attribute\">\r\n                <xs:complexType>\r\n                  <xs:simpleContent>\r\n                    <xs:extension base=\"xs:string\">\r\n                      <xs:attribute name=\"name\" type=\"xs:string\" use=\"required\" />\r\n                    </xs:extension>\r\n                  </xs:simpleContent>\r\n                </xs:complexType>\r\n              </xs:element>\r\n              <xs:element maxOccurs=\"unbounded\" name=\"item\">\r\n                <xs:complexType>\r\n                  <xs:simpleContent>\r\n                    <xs:extension base=\"xs:string\">\r\n                      <xs:attribute name=\"selected\" type=\"xs:string\" use=\"optional\" />\r\n                      <xs:attribute name=\"value\" type=\"xs:unsignedByte\" use=\"optional\" />\r\n                    </xs:extension>\r\n                  </xs:simpleContent>\r\n                </xs:complexType>\r\n              </xs:element>\r\n            </xs:sequence>\r\n            <xs:attribute name=\"heading\" type=\"xs:string\" use=\"required\" />\r\n            <xs:attribute name=\"headingclass\" type=\"xs:string\" use=\"optional\" />\r\n            <xs:attribute name=\"linetype\" type=\"linetype\" use=\"required\" />\r\n          </xs:complexType>\r\n        </xs:element>\r\n      </xs:sequence>\r\n    </xs:complexType>\r\n  </xs:element>\r\n  <xs:simpleType name=\"linetype\">\r\n    <xs:restriction base=\"xs:string\">\r\n      <xs:enumeration value=\"text\"/>\r\n      <xs:enumeration value=\"dropdownlist\"/>\r\n    </xs:restriction>\r\n  </xs:simpleType>\r\n</xs:schema>\r\n")));
		StringReader input = new StringReader(lineItemsXml);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.ValidationEventHandler += ValidationCallBack;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.Schemas.Add(xmlSchemaSet);
		XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		while (xmlReader.Read())
		{
			if (!xmlReader.Name.Equals("Line", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = null;
			string headingClass = null;
			string text2 = null;
			LineValue lineValue = null;
			if (xmlReader.HasAttributes)
			{
				text = xmlReader.GetAttribute("heading");
				text2 = xmlReader.GetAttribute("linetype");
				headingClass = xmlReader.GetAttribute("headingclass");
			}
			if (text2.Equals(LineType.Text.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				XmlReader xmlReader2 = xmlReader.ReadSubtree();
				TextValue textValue = new TextValue();
				while (xmlReader2.Read())
				{
					if (xmlReader.Name.Equals("item", StringComparison.OrdinalIgnoreCase))
					{
						textValue.Text = xmlReader.ReadString();
					}
					else if (xmlReader.Name.Equals("attribute", StringComparison.OrdinalIgnoreCase))
					{
						string attribute = xmlReader.GetAttribute("name");
						string value = xmlReader.ReadString();
						if (!string.IsNullOrEmpty(attribute) || !string.IsNullOrEmpty(value))
						{
							LineAttribute lineAttribute = new LineAttribute();
							lineAttribute.Name = attribute;
							lineAttribute.Value = value;
							LineAttribute item = lineAttribute;
							textValue.Attributes.Add(item);
						}
					}
				}
				if (!string.IsNullOrEmpty(textValue.Text))
				{
					lineValue = textValue;
				}
			}
			else if (text2.Equals(LineType.DropDownList.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				XmlReader xmlReader3 = xmlReader.ReadSubtree();
				ListValue listValue = new ListValue();
				while (xmlReader3.Read())
				{
					if (xmlReader.Name.Equals("item", StringComparison.OrdinalIgnoreCase))
					{
						string attribute2 = xmlReader.GetAttribute("value");
						string attribute3 = xmlReader.GetAttribute("selected");
						LineItem lineItem = new LineItem();
						lineItem.Value = attribute2;
						LineItem lineItem2 = lineItem;
						if (!string.IsNullOrEmpty(attribute3))
						{
							ItemAttribute itemAttribute = new ItemAttribute();
							itemAttribute.Name = "selected";
							itemAttribute.Value = attribute3;
							ItemAttribute item2 = itemAttribute;
							lineItem2.Attributes.Add(item2);
						}
						lineItem2.Text = xmlReader.ReadString();
						if (!string.IsNullOrEmpty(lineItem2.Value) || !string.IsNullOrEmpty(lineItem2.Text))
						{
							listValue.Items.Add(lineItem2);
						}
					}
					else if (xmlReader.Name.Equals("attribute", StringComparison.OrdinalIgnoreCase))
					{
						string attribute4 = xmlReader.GetAttribute("name");
						string value2 = xmlReader.ReadString();
						if (!string.IsNullOrEmpty(attribute4) || !string.IsNullOrEmpty(value2))
						{
							ListAttribute listAttribute = new ListAttribute();
							listAttribute.Name = attribute4;
							listAttribute.Value = value2;
							ListAttribute item3 = listAttribute;
							listValue.Attributes.Add(item3);
						}
					}
				}
				lineValue = ((listValue == null || listValue.Items.Count <= 0) ? null : listValue);
			}
			if (!string.IsNullOrEmpty(text) || lineValue != null)
			{
				Line line = new Line();
				line.Heading = text;
				line.HeadingClass = headingClass;
				line.Value = lineValue;
				Line line2 = line;
				if (line2.Value is TextValue)
				{
					line2.LineType = LineType.Text;
				}
				else
				{
					line2.LineType = LineType.DropDownList;
				}
				lines.Add(line2);
			}
		}
	}

	private static void ValidationCallBack(object sender, ValidationEventArgs args)
	{
		throw args.Exception;
	}
}
