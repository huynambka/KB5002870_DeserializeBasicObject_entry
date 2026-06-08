using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018BB RID: 6331
	internal static class XmlComparer
	{
		// Token: 0x0601005B RID: 65627 RVA: 0x00652C9C File Offset: 0x00650E9C
		public static bool CompareNodeAttributes(XmlNode node1, XmlNode node2)
		{
			string text = null;
			return XmlComparer.CompareNodeAttributes(node1, node2, StringComparison.Ordinal, null, false, ref text);
		}

		// Token: 0x0601005C RID: 65628 RVA: 0x00652CB8 File Offset: 0x00650EB8
		public static bool CompareNodeAttributes(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, bool properSubset, ref string difference)
		{
			if (node1.NodeType != node2.NodeType)
			{
				difference = string.Format(CultureInfo.InvariantCulture, "Node <{2}> types different: {0} and {1}", new object[]
				{
					node1.NodeType,
					node2.NodeType,
					XmlComparer.GetXPathFromNode(node1)
				});
				return false;
			}
			if (node1.NodeType != XmlNodeType.Element)
			{
				difference = string.Format(CultureInfo.InvariantCulture, "Node <{1}> is not Element, but {0}", new object[]
				{
					node1.NodeType,
					XmlComparer.GetXPathFromNode(node1)
				});
				return false;
			}
			string text = XmlComparer.InternalCompareAttributes(node1, node2, comparison, elementAttributeHandling, properSubset);
			if (text != null)
			{
				difference = text;
				return false;
			}
			return true;
		}

		// Token: 0x0601005D RID: 65629 RVA: 0x00652D68 File Offset: 0x00650F68
		private static string InternalCompareAttributes(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, bool properSubset)
		{
			if (node1.Attributes.Count == 0 && node2.Attributes.Count == 0)
			{
				return null;
			}
			bool flag;
			switch (comparison)
			{
			case StringComparison.CurrentCulture:
			case StringComparison.InvariantCulture:
			case StringComparison.Ordinal:
				flag = false;
				goto IL_0044;
			}
			flag = true;
			IL_0044:
			HybridDictionary hybridDictionary = new HybridDictionary(flag);
			HybridDictionary hybridDictionary2 = new HybridDictionary(flag);
			Dictionary<string, object> dictionary = XmlComparer.AttributeHandlingList(elementAttributeHandling, XmlComparer.Fqn(node1.LocalName, node1.NamespaceURI));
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
					if (XmlComparer.SpecialAttributeHandling(xmlAttribute, dictionary) == null)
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
								return string.Format(CultureInfo.InvariantCulture, "Attribute values do not match : node1 <{0}> has  @{1}='{2}' vs. '{3}'", new object[]
								{
									XmlComparer.GetXPathFromNode(node1),
									xmlAttribute.Name,
									xmlAttribute.Value,
									hybridDictionary2[text]
								});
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
					if (XmlComparer.SpecialAttributeHandling(xmlAttribute2, dictionary) == null)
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
								return string.Format(CultureInfo.InvariantCulture, "Attribute values do not match : node2 <{0}> has @{1}='{2}', vs. '{3}'", new object[]
								{
									XmlComparer.GetXPathFromNode(node2),
									xmlAttribute2.Name,
									xmlAttribute2.Value,
									hybridDictionary[text2]
								});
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
				return string.Format(CultureInfo.InvariantCulture, "node2 <{0}> does not have attribute @{1}", new object[]
				{
					XmlComparer.GetXPathFromNode(node2),
					XmlComparer.FirstFound(hybridDictionary)
				});
			}
			if (hybridDictionary2.Count != 0 && !properSubset)
			{
				return string.Format(CultureInfo.InvariantCulture, "node1 {0} does not have attribute @{1}", new object[]
				{
					XmlComparer.GetXPathFromNode(node1),
					XmlComparer.FirstFound(hybridDictionary2)
				});
			}
			return null;
		}

		// Token: 0x0601005E RID: 65630 RVA: 0x00653068 File Offset: 0x00651268
		private static string FirstFound(IDictionary dict)
		{
			if (dict == null)
			{
				return null;
			}
			using (IEnumerator enumerator = dict.Keys.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					return obj.ToString();
				}
			}
			return null;
		}

		// Token: 0x0601005F RID: 65631 RVA: 0x006530C8 File Offset: 0x006512C8
		private static string Fqn(string name, string nameSpace)
		{
			if (string.IsNullOrEmpty(nameSpace))
			{
				return name;
			}
			return nameSpace + ":" + name;
		}

		// Token: 0x06010060 RID: 65632 RVA: 0x006530E0 File Offset: 0x006512E0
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
			object obj;
			if (attributeHandlingList.TryGetValue(XmlComparer.Fqn(a.LocalName, a.NamespaceURI), out obj))
			{
				return obj;
			}
			return null;
		}

		// Token: 0x06010061 RID: 65633 RVA: 0x0065312C File Offset: 0x0065132C
		private static Dictionary<string, object> AttributeHandlingList(Dictionary<string, object> dictOfElements, string elementFQName)
		{
			if (dictOfElements == null)
			{
				return null;
			}
			object obj;
			if (dictOfElements.TryGetValue(elementFQName, out obj))
			{
				return obj as Dictionary<string, object>;
			}
			return null;
		}

		// Token: 0x06010062 RID: 65634 RVA: 0x00653154 File Offset: 0x00651354
		public static bool CompareElements(XmlNode node1, XmlNode node2)
		{
			string text = null;
			return XmlComparer.CompareElements(node1, node2, StringComparison.Ordinal, null, ref text);
		}

		// Token: 0x06010063 RID: 65635 RVA: 0x00653170 File Offset: 0x00651370
		public static bool CompareElements(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, ref string difference)
		{
			if (node1.NodeType != node2.NodeType)
			{
				difference = string.Format(CultureInfo.InvariantCulture, "Types do not match: <{0}> of type {1} vs. {2}", new object[]
				{
					XmlComparer.GetXPathFromNode(node1),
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
					difference = string.Format(CultureInfo.InvariantCulture, "values do not match:  <{0}> = '{1}' vs. '{2}'", new object[]
					{
						XmlComparer.GetXPathFromNode(node1),
						node1.Value,
						node2.Value
					});
					return false;
				}
				else
				{
					if (node1.NodeType == XmlNodeType.Whitespace || node1.NodeType == XmlNodeType.Comment)
					{
						return true;
					}
					difference = string.Format(CultureInfo.InvariantCulture, "unexpected type: node <{0}> of type {1}", new object[]
					{
						XmlComparer.GetXPathFromNode(node1),
						node1.NodeType
					});
					return false;
				}
			}
			else
			{
				if (!node1.LocalName.Equals(node2.LocalName, comparison) || !node1.NamespaceURI.Equals(node2.NamespaceURI, comparison))
				{
					difference = string.Format(CultureInfo.InvariantCulture, "Names do not match:  <{0}> vs <{1}>", new object[]
					{
						XmlComparer.GetXPathFromNode(node1),
						XmlComparer.Fqn(node2.LocalName, node2.NamespaceURI)
					});
					return false;
				}
				string text = XmlComparer.InternalCompareAttributes(node1, node2, comparison, elementAttributeHandling, false);
				if (text != null)
				{
					difference = text;
					return false;
				}
				text = XmlComparer.InternalCompareChildren(node1, node2, comparison, elementAttributeHandling);
				if (text != null)
				{
					difference = text;
					return false;
				}
				return true;
			}
		}

		// Token: 0x06010064 RID: 65636 RVA: 0x00653310 File Offset: 0x00651510
		public static bool CompareChildren(XmlNode node1, XmlNode node2)
		{
			string text = null;
			return XmlComparer.CompareChildren(node1, node2, StringComparison.Ordinal, null, ref text);
		}

		// Token: 0x06010065 RID: 65637 RVA: 0x0065332C File Offset: 0x0065152C
		public static bool CompareChildren(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling, ref string difference)
		{
			if (node1.NodeType != node2.NodeType)
			{
				difference = string.Format(CultureInfo.InvariantCulture, "node types do not match: node1 <{0}> is {1} vs. {2}", new object[]
				{
					XmlComparer.GetXPathFromNode(node1),
					node1.NodeType,
					node2.NodeType
				});
				return false;
			}
			if (node1.NodeType != XmlNodeType.Element)
			{
				difference = string.Format(CultureInfo.InvariantCulture, "Node types for<{0}> are not 'Element', but {1} ", new object[]
				{
					XmlComparer.GetXPathFromNode(node1),
					node1.NodeType
				});
				return false;
			}
			if (node1.ChildNodes.Count == 0 && node2.ChildNodes.Count == 0)
			{
				difference = null;
				return true;
			}
			string text = XmlComparer.InternalCompareChildren(node1, node2, comparison, elementAttributeHandling);
			if (text != null)
			{
				difference = text;
				return false;
			}
			difference = null;
			return true;
		}

		// Token: 0x06010066 RID: 65638 RVA: 0x006533FC File Offset: 0x006515FC
		private static string InternalCompareChildren(XmlNode node1, XmlNode node2, StringComparison comparison, Dictionary<string, object> elementAttributeHandling)
		{
			if (node1.ChildNodes.Count == 0 && node2.ChildNodes.Count == 0)
			{
				return null;
			}
			XmlNode xmlNode = node1.FirstChild;
			XmlNode xmlNode2 = node2.FirstChild;
			string text = null;
			while (xmlNode != null || xmlNode2 != null)
			{
				while (xmlNode != null)
				{
					if (xmlNode.NodeType != XmlNodeType.Comment)
					{
						break;
					}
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
				if (!XmlComparer.CompareElements(xmlNode, xmlNode2, comparison, elementAttributeHandling, ref text))
				{
					return text;
				}
				xmlNode = xmlNode.NextSibling;
				xmlNode2 = xmlNode2.NextSibling;
			}
			if (xmlNode != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, "Node1 <{1}> has extra child <{0}>", new object[]
				{
					xmlNode.Name,
					XmlComparer.GetXPathFromNode(node1)
				});
				return text;
			}
			if (xmlNode2 == null)
			{
				return null;
			}
			text = string.Format(CultureInfo.InvariantCulture, "Node2 <{1}> has extra child <{0}>", new object[]
			{
				xmlNode2.Name,
				XmlComparer.GetXPathFromNode(node2)
			});
			return text;
		}

		// Token: 0x06010067 RID: 65639 RVA: 0x006534EB File Offset: 0x006516EB
		private static string GetXPathFromNode(XmlNode baseNode)
		{
			return XmlComparer.GetQName(baseNode);
		}

		// Token: 0x06010068 RID: 65640 RVA: 0x006534F4 File Offset: 0x006516F4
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
					text = text + node.Prefix + ":" + node.LocalName;
				}
				else if (node.NodeType == XmlNodeType.Attribute)
				{
					text = string.Concat(new string[] { "@*[local-name() = '", node.LocalName, "'  and namespace-uri()='", node.NamespaceURI, "']" });
				}
				else
				{
					text = string.Concat(new string[] { "node()[local-name() = '", node.LocalName, "'  and namespace-uri()='", node.NamespaceURI, "']" });
				}
			}
			else if (node.NodeType == XmlNodeType.Attribute)
			{
				text = "@" + node.Name;
			}
			else
			{
				text = node.Name;
			}
			return text;
		}

		// Token: 0x020018BC RID: 6332
		public class ListOfSpecialCases
		{
			// Token: 0x06010069 RID: 65641 RVA: 0x006535F1 File Offset: 0x006517F1
			public ListOfSpecialCases(StringComparison comparison)
			{
				this.myComparison = comparison;
			}

			// Token: 0x0601006A RID: 65642 RVA: 0x00653607 File Offset: 0x00651807
			public ListOfSpecialCases()
			{
				this.myComparison = StringComparison.Ordinal;
			}

			// Token: 0x0601006B RID: 65643 RVA: 0x00653620 File Offset: 0x00651820
			public void Add(string elementFQName, string attributeFQName, object whatToDo)
			{
				IEqualityComparer<string> equalityComparer = StringComparer.Ordinal;
				switch (this.myComparison)
				{
				case StringComparison.CurrentCulture:
					equalityComparer = StringComparer.CurrentCulture;
					break;
				case StringComparison.CurrentCultureIgnoreCase:
					equalityComparer = StringComparer.CurrentCultureIgnoreCase;
					break;
				case StringComparison.InvariantCulture:
					equalityComparer = StringComparer.InvariantCulture;
					break;
				case StringComparison.InvariantCultureIgnoreCase:
					equalityComparer = StringComparer.InvariantCultureIgnoreCase;
					break;
				case StringComparison.Ordinal:
					equalityComparer = StringComparer.Ordinal;
					break;
				case StringComparison.OrdinalIgnoreCase:
					equalityComparer = StringComparer.OrdinalIgnoreCase;
					break;
				}
				if (this.dictOfElements == null)
				{
					this.dictOfElements = new Dictionary<string, object>(equalityComparer);
				}
				if (!this.dictOfElements.ContainsKey(elementFQName))
				{
					this.dictOfElements[elementFQName] = new Dictionary<string, object>(equalityComparer);
				}
				Dictionary<string, object> dictionary = this.dictOfElements[elementFQName] as Dictionary<string, object>;
				dictionary[attributeFQName] = whatToDo;
			}

			// Token: 0x0601006C RID: 65644 RVA: 0x006536D6 File Offset: 0x006518D6
			public Dictionary<string, object> GetSpecialHandlingDictionary()
			{
				return this.dictOfElements;
			}

			// Token: 0x0400A0F0 RID: 41200
			internal Dictionary<string, object> dictOfElements;

			// Token: 0x0400A0F1 RID: 41201
			private StringComparison myComparison = StringComparison.Ordinal;
		}
	}
}
