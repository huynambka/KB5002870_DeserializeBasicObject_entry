using System;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Publishing.Design;

internal class MarkupXmlWriter : XmlTextWriter
{
	private const string NameSpaceDeclaration = "Namespace=";

	private const string TagPrefixDeclaration = "TagPrefix=";

	private int indent;

	private bool insidePreview;

	private bool emitReturnCharOnNextContent;

	private bool indentNodes;

	private bool emitNamespaces;

	private bool emitNamespacesIfWebpart;

	private int webpartLevel = -1;

	public static string webPartTag = "webpart";

	private bool skipNameSpace;

	private bool inWebPart => webpartLevel >= 0;

	public MarkupXmlWriter(TextWriter writer, bool shouldIndent, bool shouldEmitNamespaces)
		: base(writer)
	{
		writer.NewLine = Environment.NewLine;
		indentNodes = shouldIndent;
		emitNamespaces = shouldEmitNamespaces;
		emitNamespacesIfWebpart = true;
	}

	public override void WriteComment(string text)
	{
		checked
		{
			if (text.StartsWith("ME:", StringComparison.OrdinalIgnoreCase))
			{
				indent--;
			}
			EmitIndentIfNotInPreview();
			base.WriteComment(text);
			if (text.StartsWith("PS:", StringComparison.OrdinalIgnoreCase))
			{
				insidePreview = true;
			}
			else if (text.StartsWith("MS:", StringComparison.OrdinalIgnoreCase))
			{
				indent++;
			}
			else if (text.StartsWith("PE:", StringComparison.OrdinalIgnoreCase))
			{
				insidePreview = false;
			}
			EmitReturnIfNotInPreview();
		}
	}

	public override void WriteDocType(string name, string pubid, string sysid, string subset)
	{
		EmitIndentIfNotInPreview();
		base.WriteDocType(name, pubid, sysid, subset);
		EmitReturnIfNotInPreview();
	}

	public override void WriteStartElement(string prefix, string localName, string ns)
	{
		EmitIndentIfNotInPreview();
		checked
		{
			if (inWebPart)
			{
				webpartLevel++;
			}
			else if (string.Compare(localName, webPartTag, StringComparison.OrdinalIgnoreCase) == 0)
			{
				webpartLevel = 0;
			}
			if ((emitNamespaces && (ns == null || (!ns.Equals("NET", StringComparison.OrdinalIgnoreCase) && !ns.StartsWith("Namespace=", StringComparison.OrdinalIgnoreCase) && !ns.StartsWith("TagPrefix=", StringComparison.OrdinalIgnoreCase)))) || (emitNamespacesIfWebpart && inWebPart && !string.IsNullOrEmpty(ns)))
			{
				base.WriteStartElement(prefix, localName, ns);
			}
			else if (!string.IsNullOrEmpty(prefix))
			{
				base.WriteStartElement((string)null, prefix + ":" + localName, (string)null);
			}
			else
			{
				base.WriteStartElement((string)null, localName, (string)null);
			}
			if (!insidePreview)
			{
				emitReturnCharOnNextContent = true;
			}
			AddToIndentIfNotInPreview();
		}
	}

	public override void WriteWhitespace(string ws)
	{
		if (!indentNodes)
		{
			base.WriteWhitespace(ws);
		}
	}

	public override void WriteFullEndElement()
	{
		DecreaseLevelIfInWebPart();
		RemoveToIndentIfNotInPreview();
		EmitIndentIfNotInPreview();
		base.WriteFullEndElement();
		EmitReturnIfNotInPreview();
	}

	public override void WriteEndElement()
	{
		DecreaseLevelIfInWebPart();
		RemoveToIndentIfNotInPreview();
		base.WriteEndElement();
		EmitReturnIfNotInPreview();
	}

	private void AddToIndentIfNotInPreview()
	{
		checked
		{
			if (!insidePreview)
			{
				indent++;
			}
		}
	}

	private void RemoveToIndentIfNotInPreview()
	{
		checked
		{
			if (!insidePreview)
			{
				indent--;
			}
		}
	}

	private void DecreaseLevelIfInWebPart()
	{
		checked
		{
			if (inWebPart)
			{
				webpartLevel--;
			}
		}
	}

	private void EmitIndentIfNotInPreview()
	{
		if (!insidePreview && indentNodes)
		{
			if (emitReturnCharOnNextContent)
			{
				WriteRaw("\r\n");
				emitReturnCharOnNextContent = false;
			}
			for (int i = 0; i < indent; i = checked(i + 1))
			{
				WriteRaw("    ");
			}
		}
	}

	private void EmitReturnIfNotInPreview()
	{
		if (!insidePreview && indentNodes)
		{
			WriteRaw("\r\n");
			emitReturnCharOnNextContent = false;
		}
	}

	public override void WriteStartAttribute(string prefix, string localName, string ns)
	{
		if (emitNamespacesIfWebpart && localName != null && string.Compare(localName, webPartTag, StringComparison.OrdinalIgnoreCase) == 0)
		{
			base.WriteStartAttribute(prefix, localName, ns);
		}
		else if (!emitNamespaces && ((prefix != null && string.Compare(prefix, "xmlns", StringComparison.OrdinalIgnoreCase) == 0) || (localName != null && string.Compare(localName, "xmlns", StringComparison.OrdinalIgnoreCase) == 0)))
		{
			skipNameSpace = true;
		}
		else if (!emitNamespaces && prefix != null && string.Compare(prefix, "xmlns-output", StringComparison.OrdinalIgnoreCase) == 0)
		{
			base.WriteStartAttribute("xmlns", localName, (string)null);
		}
		else
		{
			base.WriteStartAttribute(prefix, localName, ns);
		}
	}

	public override void WriteString(string text)
	{
		if ((!indentNodes || !string.IsNullOrWhiteSpace(text)) && !skipNameSpace)
		{
			base.WriteString(text);
		}
	}

	public override void WriteEndAttribute()
	{
		if (!skipNameSpace)
		{
			base.WriteEndAttribute();
		}
		skipNameSpace = false;
	}

	public override void WriteValue(string value)
	{
		base.WriteValue(value);
	}
}
