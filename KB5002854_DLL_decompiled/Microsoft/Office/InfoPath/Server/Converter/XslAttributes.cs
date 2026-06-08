using System;
using System.Collections.Generic;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslAttributes : List<XslAttribute>
{
	private XmlParsable _parentNode;

	internal XslAttribute this[string name, string namespaceUri]
	{
		get
		{
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					XslAttribute current = enumerator.Current;
					if (current.Name.Name == name && current.Name.Namespace == namespaceUri)
					{
						return current;
					}
				}
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	internal XslAttributes(XmlParsable parentNode)
	{
		_parentNode = parentNode;
	}

	internal void Add(string name, string namespaceUri, string value, ConverterLogLocation logLocation)
	{
		XslAttribute xslAttribute = new XslAttribute(_parentNode);
		xslAttribute.Name = XslParser.CreateQualifiedName(name, namespaceUri);
		XslText xslText = new XslText(xslAttribute);
		xslText.Value = value;
		xslText.LogLocation = logLocation;
		xslAttribute.ChildInstructions.Add(xslText);
		Add(xslAttribute);
	}

	internal bool Remove(string name, string namespaceUri)
	{
		if (Contains(name, namespaceUri))
		{
			return Remove(this[name, namespaceUri]);
		}
		return false;
	}

	internal bool Contains(string name, string namespaceUri)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				XslAttribute current = enumerator.Current;
				if (current.Name.Name == name && current.Name.Namespace == namespaceUri)
				{
					return true;
				}
			}
		}
		return false;
	}
}
