using System.IO;
using System.Xml;

namespace Microsoft.Web.CommandUI;

public class XMLToJSONConverter
{
	public static void Write(XmlDocument document, TextWriter writer)
	{
		WriteNode(document.DocumentElement, writer);
	}

	internal static void WriteNode(XmlNode node, TextWriter writer)
	{
		writer.Write("{");
		writer.Write("\"name\" : \"");
		Utility.JSONAttributeEncode(node.Name, writer);
		writer.Write("\",");
		writer.Write("\"attrs\": {");
		if (node.Attributes != null && node.Attributes.Count > 0)
		{
			bool flag = true;
			foreach (XmlAttribute attribute in node.Attributes)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(",");
				}
				writer.Write("\"");
				Utility.JSONAttributeEncode(attribute.Name, writer);
				writer.Write("\"");
				writer.Write(":\"");
				Utility.JSONAttributeEncode(attribute.Value, writer);
				writer.Write("\"");
			}
		}
		writer.Write("}");
		if (node.HasChildNodes)
		{
			writer.Write(",");
			writer.Write("\"children\":[");
			if (node.ChildNodes != null && node.ChildNodes.Count > 0)
			{
				bool flag2 = true;
				foreach (XmlNode childNode in node.ChildNodes)
				{
					if (childNode.NodeType != XmlNodeType.Comment)
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							writer.Write(",");
						}
						WriteNode(childNode, writer);
					}
				}
			}
			writer.Write("]");
		}
		writer.Write("}");
	}

	internal static void WriteNode(DataNode node, TextWriter writer)
	{
		writer.Write("{");
		writer.Write("\"name\" : \"");
		Utility.JSONAttributeEncode(node.Name, writer);
		writer.Write("\",");
		writer.Write("\"attrs\": {");
		if (node.Attributes != null && node.Attributes.Count > 0)
		{
			bool flag = true;
			foreach (XmlAttribute attribute in node.Attributes)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					writer.Write(",");
				}
				writer.Write("\"");
				Utility.JSONAttributeEncode(attribute.Name, writer);
				writer.Write("\"");
				writer.Write(":\"");
				Utility.JSONAttributeEncode(attribute.Value, writer);
				writer.Write("\"");
			}
		}
		writer.Write("}");
		if (node.HasChildNodes)
		{
			writer.Write(",");
			writer.Write("\"children\":[");
			if (node.ChildNodes != null && node.ChildNodes.Count > 0)
			{
				bool flag2 = true;
				foreach (DataNode childNode in node.ChildNodes)
				{
					if (childNode.Node.NodeType != XmlNodeType.Comment)
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							writer.Write(",");
						}
						WriteNode(childNode, writer);
					}
				}
			}
			writer.Write("]");
		}
		writer.Write("}");
	}
}
