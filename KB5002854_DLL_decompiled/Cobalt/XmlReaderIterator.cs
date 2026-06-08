using System;
using System.IO;
using System.Linq;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public class XmlReaderIterator
{
	public XmlReader Reader { get; private set; }

	public string Name => Reader.Name;

	public bool HaveReadChildren => Reader.NodeType == XmlNodeType.EndElement;

	public int Depth { get; private set; }

	public bool AtEnd => Reader.NodeType == XmlNodeType.None;

	public XmlReaderIterator(string content)
	{
		XmlReader xmlReader = XmlReader.Create(new StringReader(content));
		xmlReader.MoveToContent();
		Reader = xmlReader;
	}

	public XmlReaderIterator(XmlReader reader)
	{
		if (reader.NodeType != XmlNodeType.Element)
		{
			throw new ArgumentException("Reader must be positioned on an element node");
		}
		Reader = reader;
	}

	public bool IsElement(string name)
	{
		if (Reader.NodeType == XmlNodeType.Element || Reader.NodeType == XmlNodeType.EndElement)
		{
			return Reader.Name.Equals(name, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public XmlAttributeCache GetElementAttributes(bool ignoreNullValues = true)
	{
		if (Reader.NodeType != XmlNodeType.Element)
		{
			throw new InvalidOperationException();
		}
		return new XmlAttributeCache(Reader, ignoreNullValues);
	}

	public bool GoFirstChild()
	{
		if (HaveReadChildren)
		{
			throw new InvalidOperationException("Children have already been visited");
		}
		checked
		{
			if (!Reader.IsEmptyElement)
			{
				do
				{
					if (!Reader.Read())
					{
						throw new ErrorExceptionTag(18993826u, ErrorValue.InvalidXml);
					}
				}
				while (Reader.NodeType != XmlNodeType.EndElement && Reader.NodeType != XmlNodeType.Element);
				if (Reader.NodeType == XmlNodeType.Element)
				{
					Depth++;
					return true;
				}
			}
			return false;
		}
	}

	public bool GoNextChildOrPop()
	{
		EnsureAtElementEnd();
		checked
		{
			switch (MoveToNodeType(XmlNodeType.Element, XmlNodeType.EndElement, XmlNodeType.None))
			{
			case XmlNodeType.Element:
				return true;
			case XmlNodeType.None:
				Depth--;
				return false;
			default:
				Depth--;
				return false;
			}
		}
	}

	public bool PopToParent()
	{
		EnsureAtElementEnd();
		if (Depth < 0)
		{
			return false;
		}
		int depth = Depth;
		do
		{
			GoNextChildOrPop();
		}
		while (Depth >= depth);
		return true;
	}

	public bool GoChild(params string[] elementNames)
	{
		if (elementNames.Length == 0)
		{
			throw new ArgumentException("Must specify at least one element name");
		}
		if (!GoFirstChild())
		{
			return false;
		}
		return FindChildOrPop(elementNames);
	}

	public void ForEachChild(Action action, params string[] elementNames)
	{
		if (!GoFirstChild())
		{
			return;
		}
		do
		{
			if (elementNames.Length == 0 || elementNames.Any((string name) => Reader.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
			{
				action();
			}
		}
		while (GoNextChildOrPop());
	}

	public bool FindChildOrPop(params string[] elementNames)
	{
		do
		{
			if (elementNames.Any((string name) => Reader.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
			{
				return true;
			}
		}
		while (GoNextChildOrPop());
		return false;
	}

	public bool ReadBinaryContentAndGoNextChildOrPop(out Atom data)
	{
		data = XmlUtils.CopyXmlContentToAtom(Reader);
		checked
		{
			while (Reader.NodeType != XmlNodeType.Element && Reader.NodeType != XmlNodeType.EndElement)
			{
				if (!Reader.Read())
				{
					Depth--;
					return false;
				}
			}
			if (Reader.NodeType == XmlNodeType.Element)
			{
				return true;
			}
			Depth--;
			return false;
		}
	}

	public void EnsureAtElementEnd()
	{
		if (Reader.NodeType == XmlNodeType.EndElement || Reader.IsEmptyElement)
		{
			return;
		}
		if (Reader.NodeType != XmlNodeType.Element)
		{
			throw new InvalidOperationException();
		}
		int num = 0;
		checked
		{
			while (Reader.Read())
			{
				switch (Reader.NodeType)
				{
				case XmlNodeType.Element:
					if (!Reader.IsEmptyElement)
					{
						num++;
					}
					break;
				case XmlNodeType.EndElement:
					num--;
					if (num < 0)
					{
						return;
					}
					break;
				}
			}
			throw new ErrorExceptionTag(18993827u, ErrorValue.InvalidXml);
		}
	}

	private XmlNodeType MoveToNodeType(params XmlNodeType[] types)
	{
		do
		{
			if (!Reader.Read())
			{
				if (types.Contains(XmlNodeType.None))
				{
					return XmlNodeType.None;
				}
				throw new ErrorExceptionTag(18993856u, ErrorValue.InvalidXml);
			}
		}
		while (!types.Contains(Reader.NodeType));
		return Reader.NodeType;
	}
}
