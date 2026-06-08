using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class SignatureHashHelper
{
	private HashAlgorithm _hashAlgorithm;

	internal HashAlgorithm Hash => _hashAlgorithm;

	internal byte[] ComputeHash(XmlDocument xmlDocument, SignedXml signedXml)
	{
		string name = "http://www.w3.org/2000/09/xmldsig#rsa-sha1";
		SignatureDescription signatureDescription = CryptoConfig.CreateFromName(name) as SignatureDescription;
		_hashAlgorithm = signatureDescription.CreateDigest();
		string baseURI = xmlDocument.BaseURI;
		XmlResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), baseURI);
		XmlDocument xmlDocument2 = PreProcessElementInput(signedXml.SignedInfo.GetXml(), xmlResolver, baseURI);
		CanonicalXmlNodeList propagatedAttributes = GetPropagatedAttributes(xmlDocument.DocumentElement);
		AddNamespaces(xmlDocument2.DocumentElement, propagatedAttributes);
		Transform canonicalizationMethodObject = signedXml.SignedInfo.CanonicalizationMethodObject;
		canonicalizationMethodObject.Resolver = xmlResolver;
		canonicalizationMethodObject.LoadInput(xmlDocument2);
		return canonicalizationMethodObject.GetDigestedOutput(_hashAlgorithm);
	}

	internal static bool IsCommittedNamespace(XmlElement element, string prefix, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		string name = ((prefix.Length > 0) ? ("xmlns:" + prefix) : "xmlns");
		if (element.HasAttribute(name) && element.GetAttribute(name) == value)
		{
			return true;
		}
		return false;
	}

	internal static bool IsRedundantNamespace(XmlElement element, string prefix, string value)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		for (XmlNode parentNode = element.ParentNode; parentNode != null; parentNode = parentNode.ParentNode)
		{
			if (parentNode is XmlElement element2 && HasNamespace(element2, prefix, value))
			{
				return true;
			}
		}
		return false;
	}

	internal static XmlDocument PreProcessElementInput(XmlElement elem, XmlResolver xmlResolver, string baseUri)
	{
		if (elem == null)
		{
			throw new ArgumentNullException("elem");
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using StringReader input = new StringReader(elem.OuterXml);
		using XmlTextReader xmlTextReader = new XmlTextReader(baseUri, input);
		xmlTextReader.Normalization = true;
		xmlTextReader.XmlResolver = xmlResolver;
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		using XmlReader reader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	internal static CanonicalXmlNodeList GetPropagatedAttributes(XmlElement xmlElement)
	{
		if (xmlElement == null)
		{
			return null;
		}
		CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
		XmlNode xmlNode = xmlElement;
		if (xmlNode == null)
		{
			return null;
		}
		bool flag = true;
		while (xmlNode != null)
		{
			if (!(xmlNode is XmlElement xmlElement2))
			{
				xmlNode = xmlNode.ParentNode;
				continue;
			}
			if (!IsCommittedNamespace(xmlElement2, xmlElement2.Prefix, xmlElement2.NamespaceURI) && IsRedundantNamespace(xmlElement2, xmlElement2.Prefix, xmlElement2.NamespaceURI))
			{
				string name = ((xmlElement2.Prefix.Length > 0) ? ("xmlns:" + xmlElement2.Prefix) : "xmlns");
				XmlAttribute xmlAttribute = xmlElement.OwnerDocument.CreateAttribute(name);
				xmlAttribute.Value = xmlElement2.NamespaceURI;
				canonicalXmlNodeList.Add(xmlAttribute);
			}
			if (xmlElement2.HasAttributes)
			{
				XmlAttributeCollection attributes = xmlElement2.Attributes;
				foreach (XmlAttribute item in attributes)
				{
					if (flag && item.LocalName == "xmlns")
					{
						XmlAttribute xmlAttribute3 = xmlElement.OwnerDocument.CreateAttribute("xmlns");
						xmlAttribute3.Value = item.Value;
						canonicalXmlNodeList.Add(xmlAttribute3);
						flag = false;
					}
					else if (item.Prefix == "xmlns" || item.Prefix == "xml")
					{
						canonicalXmlNodeList.Add(item);
					}
					else if (IsCommittedNamespace(xmlElement2, item.Prefix, item.NamespaceURI) && IsRedundantNamespace(xmlElement2, item.Prefix, item.NamespaceURI))
					{
						string name2 = ((item.Prefix.Length > 0) ? ("xmlns:" + item.Prefix) : "xmlns");
						XmlAttribute xmlAttribute4 = xmlElement.OwnerDocument.CreateAttribute(name2);
						xmlAttribute4.Value = item.NamespaceURI;
						canonicalXmlNodeList.Add(xmlAttribute4);
					}
				}
			}
			xmlNode = xmlNode.ParentNode;
		}
		return canonicalXmlNodeList;
	}

	internal static void AddNamespaces(XmlElement elem, Hashtable namespaces)
	{
		if (namespaces == null)
		{
			return;
		}
		foreach (string key in namespaces.Keys)
		{
			if (!elem.HasAttribute(key))
			{
				XmlAttribute xmlAttribute = elem.OwnerDocument.CreateAttribute(key);
				xmlAttribute.Value = namespaces[key] as string;
				elem.SetAttributeNode(xmlAttribute);
			}
		}
	}

	internal static void AddNamespaces(XmlElement elem, CanonicalXmlNodeList namespaces)
	{
		if (namespaces == null)
		{
			return;
		}
		foreach (XmlNode @namespace in namespaces)
		{
			string name = ((@namespace.Prefix.Length > 0) ? (@namespace.Prefix + ":" + @namespace.LocalName) : @namespace.LocalName);
			if (!elem.HasAttribute(name))
			{
				XmlAttribute xmlAttribute = elem.OwnerDocument.CreateAttribute(name);
				xmlAttribute.Value = @namespace.Value;
				elem.SetAttributeNode(xmlAttribute);
			}
		}
	}

	private static bool HasNamespace(XmlElement element, string prefix, string value)
	{
		if (IsCommittedNamespace(element, prefix, value))
		{
			return true;
		}
		if (element.Prefix == prefix && element.NamespaceURI == value)
		{
			return true;
		}
		return false;
	}
}
