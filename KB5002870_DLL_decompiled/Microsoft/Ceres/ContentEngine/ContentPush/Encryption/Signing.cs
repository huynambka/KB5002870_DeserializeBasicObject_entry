using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.Encryption;

public static class Signing
{
	private const string VersionElementName = "SigningVersion";

	private const string XmlWrapperElementName = "SignedContentWrapper";

	private const string XmlContentElementName = "ContentData";

	private const string XmlSignaturesWrapperElementName = "Signatures";

	private const string FormatedStringContentData = "ContentData";

	private const string FormatedStringXmlStructureName = "XmlStructure";

	private const string FormatedStringSignatures = "Signatures";

	private const int CurrentSigningFormatVersion = 1;

	public static string SignString(string signMe, IEnumerable<X509Certificate2> certificates)
	{
		if (string.IsNullOrEmpty(signMe))
		{
			throw new ArgumentException("String that should be signed is empty");
		}
		XmlDocument xmlDocument = CreateXmlDocument(signMe);
		XmlDocument signaturesXmlDoc = SignXmlDocument(xmlDocument, certificates);
		return BuildFormatedStringWithSignatures(signMe, xmlDocument, signaturesXmlDoc);
	}

	public static string CheckSignatureAndExtractData(string formatedString, X509Store keystore)
	{
		if (string.IsNullOrEmpty(formatedString))
		{
			throw new ArgumentException("String that should check signature for is empty");
		}
		int num = int.Parse(ExtractValueByKey(formatedString, "SigningVersion", null));
		if (num != 1)
		{
			throw new ArgumentException("The supplied string does not have a known format");
		}
		XmlDocument xmlDocSignatures;
		string contentData;
		XmlDocument xmlDocument = BuildXmlDocumentFromString(formatedString, out xmlDocSignatures, out contentData);
		if (!CheckSignatureInXmlFile(xmlDocument, xmlDocSignatures, keystore))
		{
			throw new ArgumentException("Signature is incorrect");
		}
		return contentData;
	}

	private static XmlDocument SignXmlDocument(XmlDocument doc, IEnumerable<X509Certificate2> certificates)
	{
		if (certificates == null || !certificates.Any())
		{
			throw new ArgumentException("No certificates specified.");
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement newChild = xmlDocument.CreateElement("Signatures");
		xmlDocument.AppendChild(newChild);
		SignedXml signedXml = new SignedXml(doc);
		Reference reference = new Reference("");
		reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
		signedXml.AddReference(reference);
		bool flag = false;
		foreach (X509Certificate2 certificate in certificates)
		{
			try
			{
				if (!certificate.HasPrivateKey)
				{
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(8177121u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Certificate '{0}' doesn't have private key. Not using certificate for signing", new object[1] { certificate.Subject });
					}
				}
				else
				{
					signedXml.KeyInfo = new KeyInfo();
					signedXml.KeyInfo.AddClause(new KeyInfoName(certificate.Thumbprint));
					signedXml.SigningKey = certificate.PrivateKey;
					signedXml.ComputeSignature();
					xmlDocument.DocumentElement.AppendChild(xmlDocument.ImportNode(signedXml.GetXml(), deep: true));
					flag = true;
				}
			}
			catch (CryptographicException ex)
			{
				ULS.SendTraceTag(8177122u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Failed to read private key of certificate '{0}': {1}", new object[2] { certificate.Subject, ex.Message });
			}
		}
		if (!flag)
		{
			throw new InvalidOperationException("Couldn't sign document with provided certificates");
		}
		return xmlDocument;
	}

	private static XmlDocument CreateXmlDocument(string signMe)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("SignedContentWrapper");
		xmlDocument.AppendChild(xmlElement);
		XmlElement xmlElement2 = xmlDocument.CreateElement("ContentData");
		xmlElement.AppendChild(xmlElement2);
		XmlText newChild = xmlDocument.CreateTextNode(signMe);
		xmlElement2.AppendChild(newChild);
		return xmlDocument;
	}

	private static void AppendKeyValuePair(StringBuilder sBuilder, string key, string value)
	{
		sBuilder.Append("{");
		sBuilder.Append(key);
		sBuilder.Append(":");
		sBuilder.Append(value);
		sBuilder.Append("}");
	}

	internal static string BuildFormatedStringWithSignatures(string signMe, XmlDocument xmlDocument, XmlDocument signaturesXmlDoc)
	{
		XmlNode xmlNode = xmlDocument.GetElementsByTagName("ContentData")[0];
		xmlNode.RemoveChild(xmlNode.FirstChild);
		StringBuilder stringBuilder = new StringBuilder(2048);
		AppendKeyValuePair(stringBuilder, "SigningVersion", 1.ToString());
		AppendKeyValuePair(stringBuilder, "ContentData", signMe);
		string value = Convert.ToBase64String(Encoding.UTF8.GetBytes(signaturesXmlDoc.OuterXml));
		AppendKeyValuePair(stringBuilder, "Signatures", value);
		string value2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.OuterXml));
		AppendKeyValuePair(stringBuilder, "XmlStructure", value2);
		return stringBuilder.ToString();
	}

	private static XmlDocument BuildXmlDocumentFromString(string formatedString, out XmlDocument xmlDocSignatures, out string contentData)
	{
		string s = ExtractValueByKey(formatedString, "XmlStructure", null);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(Encoding.UTF8.GetString(Convert.FromBase64String(s)))))
		{
			xmlDocument.Load(reader);
		}
		contentData = ExtractValueByKey(formatedString, "ContentData", "Signatures");
		XmlNode xmlNode = xmlDocument.GetElementsByTagName("ContentData")[0];
		XmlText newChild = xmlDocument.CreateTextNode(contentData);
		xmlNode.AppendChild(newChild);
		string s2 = ExtractValueByKey(formatedString, "Signatures", null);
		xmlDocSignatures = new XmlDocument();
		using XmlReader reader2 = XmlReader.Create(new StringReader(Encoding.UTF8.GetString(Convert.FromBase64String(s2))));
		xmlDocSignatures.Load(reader2);
		return xmlDocument;
	}

	private static string ExtractValueByKey(string formatedString, string key, string endIndexHint)
	{
		int num = formatedString.IndexOf(key);
		if (num == -1)
		{
			throw new ArgumentException("Formated string is in wrong format");
		}
		num += key.Length + 1;
		int num2 = 0;
		if (!string.IsNullOrEmpty(endIndexHint))
		{
			int startIndex = formatedString.IndexOf("{" + endIndexHint, num);
			num2 = formatedString.LastIndexOf("}", startIndex);
		}
		else
		{
			num2 = formatedString.IndexOf("}", num);
		}
		if (num2 == -1)
		{
			throw new ArgumentException("Formated string is in wrong format");
		}
		return formatedString.Substring(num, num2 - num);
	}

	private static bool CheckSignatureInXmlFile(XmlDocument xmlDocument, XmlDocument xmlDocSignatures, X509Store keystore)
	{
		SignedXml signedXml = new SignedXml(xmlDocument);
		XmlNodeList elementsByTagName = xmlDocSignatures.GetElementsByTagName("Signature");
		if (elementsByTagName.Count == 0)
		{
			throw new ArgumentException("No signatures found for document");
		}
		keystore.Open(OpenFlags.ReadOnly);
		bool flag = false;
		try
		{
			foreach (XmlElement item in elementsByTagName)
			{
				string innerText = item.GetElementsByTagName("KeyName")[0].InnerText;
				X509Certificate2 x509Certificate = null;
				X509Certificate2Enumerator enumerator2 = keystore.Certificates.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					X509Certificate2 current = enumerator2.Current;
					if (string.Equals(current.Thumbprint, innerText))
					{
						x509Certificate = current;
						break;
					}
				}
				if (x509Certificate != null)
				{
					signedXml.LoadXml(item);
					flag = signedXml.CheckSignature(x509Certificate, verifySignatureOnly: true);
					if (flag && ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(8177123u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Verified signature using certficate with thumbprint '{0}'", new object[1] { innerText });
					}
					break;
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(8177152u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Couldn't find certificate in local store with thumbprint '{0}'", new object[1] { innerText });
				}
			}
		}
		finally
		{
			keystore.Close();
		}
		if (!flag)
		{
			ULS.SendTraceTag(8177153u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: The signature or data was incorrect");
		}
		return flag;
	}
}
