using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment;

internal static class XmlComparer
{
	public class ListOfSpecialCases
	{
		internal Dictionary<string, object> dictOfElements;

		private StringComparison myComparison = StringComparison.Ordinal;

		public ListOfSpecialCases(StringComparison comparison)
		{
			myComparison = comparison;
		}

		public ListOfSpecialCases()
		{
			myComparison = StringComparison.Ordinal;
		}

		public void Add(string elementFQName, string attributeFQName, object whatToDo)
		{
			IEqualityComparer<string> comparer = StringComparer.Ordinal;
			switch (myComparison)
			{
			case StringComparison.CurrentCulture:
				comparer = StringComparer.CurrentCulture;
				break;
			case StringComparison.CurrentCultureIgnoreCase:
				comparer = StringComparer.CurrentCultureIgnoreCase;
				break;
			case StringComparison.InvariantCulture:
				comparer = StringComparer.InvariantCulture;
				break;
			case StringComparison.InvariantCultureIgnoreCase:
				comparer = StringComparer.InvariantCultureIgnoreCase;
				break;
			case StringComparison.Ordinal:
				comparer = StringComparer.Ordinal;
				break;
			case StringComparison.OrdinalIgnoreCase:
				comparer = StringComparer.OrdinalIgnoreCase;
				break;
			}
			if (dictOfElements == null)
			{
				dictOfElements = new Dictionary<string, object>(comparer);
			}
			if (!dictOfElements.ContainsKey(elementFQName))
			{
				dictOfElements[elementFQName] = new Dictionary<string, object>(comparer);
			}
			Dictionary<string, object> dictionary = dictOfElements[elementFQName] as Dictionary<string, object>;
			dictionary[attributeFQName] = whatToDo;
		}

		public Dictionary<string, object> GetSpecialHandlingDictionary()
		{
			return dictOfElements;
		}
	}

	public static bool CompareNodeAttributes(XmlNode node1, XmlNode node2)
	{
		string difference = null;
		return CompareNodeAttributes(node1, node2, StringComparison.Ordinal, null, properSubset: false, ref difference);
	}

	public static bool CompareNodeAttributes(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, bool properSubset, ref string difference)
	{
		if (node1.NodeType != node2.NodeType)
		{
			difference = string.Format(CultureInfo.InvariantCulture, "Node <{2}> types different: {0} and {1}", new object[3]
			{
				node1.NodeType,
				node2.NodeType,
				GetXPathFromNode(node1)
			});
			return false;
		}
		if (node1.NodeType != XmlNodeType.Element)
		{
			difference = string.Format(CultureInfo.InvariantCulture, "Node <{1}> is not Element, but {0}", new object[2]
			{
				node1.NodeType,
				GetXPathFromNode(node1)
			});
			return false;
		}
		string text = InternalCompareAttributes(node1, node2, comparison, elementAttributeHandling, properSubset);
		if (text != null)
		{
			difference = text;
			return false;
		}
		return true;
	}

	private static string InternalCompareAttributes(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, bool properSubset)
	{
		if (node1.Attributes.Count == 0 && node2.Attributes.Count == 0)
		{
			return null;
		}
		bool flag = false;
		switch (comparison)
		{
		case StringComparison.CurrentCulture:
		case StringComparison.InvariantCulture:
		case StringComparison.Ordinal:
			flag = false;
			break;
		default:
			flag = true;
			break;
		}
		HybridDictionary hybridDictionary = new HybridDictionary(flag);
		HybridDictionary hybridDictionary2 = new HybridDictionary(flag);
		Dictionary<string, object> attributeHandlingList = AttributeHandlingList(elementAttributeHandling, Fqn(node1.LocalName, node1.NamespaceURI));
		XmlAttributeCollection attributes = node1.Attributes;
		XmlAttributeCollection attributes2 = node2.Attributes;
		IEnumerator enumerator = attributes.GetEnumerator();
		IEnumerator enumerator2 = attributes2.GetEnumerator();
		enumerator.Reset();
		enumerator2.Reset();
		bool flag2 = enumerator.MoveNext();
		bool flag3 = enumerator2.MoveNext();
		while (flag2 || flag3)
		{
			if (flag2)
			{
				XmlAttribute xmlAttribute = enumerator.Current as XmlAttribute;
				if (SpecialAttributeHandling(xmlAttribute, attributeHandlingList) == null)
				{
					string text = xmlAttribute.LocalName;
					if (!string.IsNullOrEmpty(xmlAttribute.NamespaceURI))
					{
						text = xmlAttribute.NamespaceURI + ":" + text;
					}
					if (hybridDictionary2[text] != null)
					{
						if (!xmlAttribute.Value.Equals(hybridDictionary2[text] as string, comparison))
						{
							return string.Format(CultureInfo.InvariantCulture, "Attribute values do not match : node1 <{0}> has  @{1}='{2}' vs. '{3}'", GetXPathFromNode(node1), xmlAttribute.Name, xmlAttribute.Value, hybridDictionary2[text]);
						}
						hybridDictionary2.Remove(text);
					}
					else
					{
						hybridDictionary.Add(text, xmlAttribute.Value);
					}
				}
			}
			if (flag3)
			{
				XmlAttribute xmlAttribute2 = enumerator2.Current as XmlAttribute;
				if (SpecialAttributeHandling(xmlAttribute2, attributeHandlingList) == null)
				{
					string text2 = xmlAttribute2.LocalName;
					if (!string.IsNullOrEmpty(xmlAttribute2.NamespaceURI))
					{
						text2 = xmlAttribute2.NamespaceURI + ":" + text2;
					}
					if (hybridDictionary[text2] != null)
					{
						if (!xmlAttribute2.Value.Equals(hybridDictionary[text2] as string, comparison))
						{
							return string.Format(CultureInfo.InvariantCulture, "Attribute values do not match : node2 <{0}> has @{1}='{2}', vs. '{3}'", GetXPathFromNode(node2), xmlAttribute2.Name, xmlAttribute2.Value, hybridDictionary[text2]);
						}
						hybridDictionary.Remove(text2);
					}
					else
					{
						hybridDictionary2.Add(text2, xmlAttribute2.Value);
					}
				}
			}
			if (flag2)
			{
				flag2 = enumerator.MoveNext();
			}
			if (flag3)
			{
				flag3 = enumerator2.MoveNext();
			}
		}
		if (hybridDictionary.Count != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "node2 <{0}> does not have attribute @{1}", new object[2]
			{
				GetXPathFromNode(node2),
				FirstFound(hybridDictionary)
			});
		}
		if (hybridDictionary2.Count != 0 && !properSubset)
		{
			return string.Format(CultureInfo.InvariantCulture, "node1 {0} does not have attribute @{1}", new object[2]
			{
				GetXPathFromNode(node1),
				FirstFound(hybridDictionary2)
			});
		}
		return null;
	}

	private static string FirstFound(IDictionary dict)
	{
		if (dict == null)
		{
			return null;
		}
		IEnumerator enumerator = dict.Keys.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				return current.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return null;
	}

	private static string Fqn(string name, string nameSpace)
	{
		if (string.IsNullOrEmpty(nameSpace))
		{
			return name;
		}
		return nameSpace + ":" + name;
	}

	private static object SpecialAttributeHandling(XmlAttribute a, Dictionary<string, object> attributeHandlingList)
	{
		if (a.Prefix == "xmlns")
		{
			return 0;
		}
		if (attributeHandlingList == null)
		{
			return null;
		}
		if (attributeHandlingList.TryGetValue(Fqn(a.LocalName, a.NamespaceURI), out var value))
		{
			return value;
		}
		return null;
	}

	private static Dictionary<string, object> AttributeHandlingList(Dictionary<string, object> dictOfElements, string elementFQName)
	{
		if (dictOfElements == null)
		{
			return null;
		}
		if (dictOfElements.TryGetValue(elementFQName, out var value))
		{
			return value as Dictionary<string, object>;
		}
		return null;
	}

	public static bool CompareElements(XmlNode node1, XmlNode node2)
	{
		string difference = null;
		return CompareElements(node1, node2, StringComparison.Ordinal, null, ref difference);
	}

	public static bool CompareElements(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, ref string difference)
	{
		if (node1.NodeType != node2.NodeType)
		{
			difference = string.Format(CultureInfo.InvariantCulture, "Types do not match: <{0}> of type {1} vs. {2}", new object[3]
			{
				GetXPathFromNode(node1),
				node1.NodeType,
				node2.NodeType
			});
			return false;
		}
		if (node1.NodeType != XmlNodeType.Element)
		{
			if (node1.NodeType == XmlNodeType.Text || node1.NodeType == XmlNodeType.CDATA)
			{
				if (node1.Value.Equals(node2.Value, comparison))
				{
					return true;
				}
				difference = string.Format(CultureInfo.InvariantCulture, "values do not match:  <{0}> = '{1}' vs. '{2}'", new object[3]
				{
					GetXPathFromNode(node1),
					node1.Value,
					node2.Value
				});
				return false;
			}
			if (node1.NodeType == XmlNodeType.Whitespace || node1.NodeType == XmlNodeType.Comment)
			{
				return true;
			}
			difference = string.Format(CultureInfo.InvariantCulture, "unexpected type: node <{0}> of type {1}", new object[2]
			{
				GetXPathFromNode(node1),
				node1.NodeType
			});
			return false;
		}
		if (!node1.LocalName.Equals(node2.LocalName, comparison) || !node1.NamespaceURI.Equals(node2.NamespaceURI, comparison))
		{
			difference = string.Format(CultureInfo.InvariantCulture, "Names do not match:  <{0}> vs <{1}>", new object[2]
			{
				GetXPathFromNode(node1),
				Fqn(node2.LocalName, node2.NamespaceURI)
			});
			return false;
		}
		string text = null;
		text = InternalCompareAttributes(node1, node2, comparison, elementAttributeHandling, properSubset: false);
		if (text != null)
		{
			difference = text;
			return false;
		}
		text = InternalCompareChildren(node1, node2, comparison, elementAttributeHandling);
		if (text != null)
		{
			difference = text;
			return false;
		}
		return true;
	}

	public static bool CompareChildren(XmlNode node1, XmlNode node2)
	{
		string difference = null;
		return CompareChildren(node1, node2, StringComparison.Ordinal, null, ref difference);
	}

	public static bool CompareChildren(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, ref string difference)
	{
		if (node1.NodeType != node2.NodeType)
		{
			difference = string.Format(CultureInfo.InvariantCulture, "node types do not match: node1 <{0}> is {1} vs. {2}", new object[3]
			{
				GetXPathFromNode(node1),
				node1.NodeType,
				node2.NodeType
			});
			return false;
		}
		if (node1.NodeType != XmlNodeType.Element)
		{
			difference = string.Format(CultureInfo.InvariantCulture, "Node types for<{0}> are not 'Element', but {1} ", new object[2]
			{
				GetXPathFromNode(node1),
				node1.NodeType
			});
			return false;
		}
		if (node1.ChildNodes.Count == 0 && node2.ChildNodes.Count == 0)
		{
			difference = null;
			return true;
		}
		string text = InternalCompareChildren(node1, node2, comparison, elementAttributeHandling);
		if (text != null)
		{
			difference = text;
			return false;
		}
		difference = null;
		return true;
	}

	private static string InternalCompareChildren(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling)
	{
		if (node1.ChildNodes.Count == 0 && node2.ChildNodes.Count == 0)
		{
			return null;
		}
		XmlNode xmlNode = node1.FirstChild;
		XmlNode xmlNode2 = node2.FirstChild;
		string difference = null;
		while (xmlNode != null || xmlNode2 != null)
		{
			while (xmlNode != null && xmlNode.NodeType == XmlNodeType.Comment)
			{
				xmlNode = xmlNode.NextSibling;
			}
			while (xmlNode2 != null && xmlNode2.NodeType == XmlNodeType.Comment)
			{
				xmlNode2 = xmlNode2.NextSibling;
			}
			if (xmlNode == null || xmlNode2 == null)
			{
				break;
			}
			if (!CompareElements(xmlNode, xmlNode2, comparison, elementAttributeHandling, ref difference))
			{
				return difference;
			}
			xmlNode = xmlNode.NextSibling;
			xmlNode2 = xmlNode2.NextSibling;
		}
		if (xmlNode == null)
		{
			if (xmlNode2 == null)
			{
				return null;
			}
			return string.Format(CultureInfo.InvariantCulture, "Node2 <{1}> has extra child <{0}>", new object[2]
			{
				xmlNode2.Name,
				GetXPathFromNode(node2)
			});
		}
		return string.Format(CultureInfo.InvariantCulture, "Node1 <{1}> has extra child <{0}>", new object[2]
		{
			xmlNode.Name,
			GetXPathFromNode(node1)
		});
	}

	private static string GetXPathFromNode(XmlNode baseNode)
	{
		return GetQName(baseNode);
	}

	private static string GetQName(XmlNode node)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(node.NamespaceURI))
		{
			if (!string.IsNullOrEmpty(node.Prefix))
			{
				if (node.NodeType == XmlNodeType.Attribute)
				{
					text = "@";
				}
				return text + node.Prefix + ":" + node.LocalName;
			}
			if (node.NodeType == XmlNodeType.Attribute)
			{
				return "@*[local-name() = '" + node.LocalName + "'  and namespace-uri()='" + node.NamespaceURI + "']";
			}
			return "node()[local-name() = '" + node.LocalName + "'  and namespace-uri()='" + node.NamespaceURI + "']";
		}
		if (node.NodeType == XmlNodeType.Attribute)
		{
			return "@" + node.Name;
		}
		return node.Name;
	}
}
