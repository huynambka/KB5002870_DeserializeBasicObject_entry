using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslLiteralElement : XslElement
{
	internal XslLiteralElement(XmlParsable parentNode)
		: base(parentNode)
	{
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		base.Name = XslParser.CreateQualifiedName(name, namespaceUri);
		return true;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		XslAttribute xslAttribute = new XslAttribute(this);
		xslAttribute.Name = XslParser.CreateQualifiedName(reader.LocalName, reader.NamespaceURI);
		XslText xslText = new XslText(xslAttribute);
		xslText.ParseChild(reader);
		xslAttribute.ChildInstructions.Add(xslText);
		base.ChildInstructions.Add(xslAttribute);
	}

	internal override void ParseChild(XmlReader reader)
	{
		XslInstruction xslInstruction = XslParser.ParseTemplate(reader, this);
		if (xslInstruction != null)
		{
			base.ChildInstructions.Add(xslInstruction);
		}
		else
		{
			base.ParseChild(reader);
		}
	}
}
