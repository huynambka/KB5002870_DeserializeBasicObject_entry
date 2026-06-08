using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Security.Principal;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.Encryption;

public static class Encryptor
{
	private const string XmlWrapperElementName = "EncryptedContentWrapper";

	private const string XmlContentElementName = "Content";

	private const string VersionElementName = "EncryptorVersion";

	private const string TargetElementName = "Target";

	private const string EncryptedKeyBlockName = "EncryptedKeyBlock";

	private const string EncryptedKeyName = "EncryptedKey";

	private const string EncryptedContentName = "EncryptedContent";

	private const string XmlStructureName = "XmlStructure";

	private const string SymmetricEncryptionKeyName = "SymmetricEncryptionKey";

	private const int CurrentEncryptorFormatVersion = 1;

	private static readonly Guid CertificateSyncRetriesKillswitch = new Guid("2FA7E860-163E-4980-91FC-F364AB56E46A");

	private static readonly string CertificateSyncRetriesKillswitchModifiedDate = "2017/4/30";

	private static readonly string CertificateSyncRetriesKillswitchDescription = "CertificateSyncRetriesKillswitch";

	public static string EncryptString(string encryptMe, IEnumerable<X509Certificate2> certificates)
	{
		XmlDocument xmlDocument = CreateXmlDocument(encryptMe);
		EncryptXmlDocument(xmlDocument, "Content", certificates);
		return BuildStringFromEncryptedXml(xmlDocument);
	}

	private static XmlDocument CreateXmlDocument(string encryptMe)
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("EncryptedContentWrapper");
		xmlDocument.AppendChild(xmlElement);
		XmlElement xmlElement2 = xmlDocument.CreateElement("Content");
		xmlElement.AppendChild(xmlElement2);
		XmlText newChild = xmlDocument.CreateTextNode(encryptMe);
		xmlElement2.AppendChild(newChild);
		return xmlDocument;
	}

	public static string DecryptString(string formatedString, X509Store keystore)
	{
		int encryptorFormatVersion = GetEncryptorFormatVersion(formatedString);
		if (encryptorFormatVersion != 1)
		{
			throw new ArgumentException("The supplied string does not have a known format");
		}
		XmlDocument xmlDocument = BuildXmlDocumentFromString(formatedString);
		DecryptXmlDocument(xmlDocument, keystore);
		XmlNode xmlNode = xmlDocument.GetElementsByTagName("Content")[0];
		return xmlNode.InnerText;
	}

	public static bool EncryptXmlDocument(XmlDocument xmlDoc, string elementNameToEncrypt, IEnumerable<X509Certificate2> certificates)
	{
		if (certificates == null || !certificates.Any())
		{
			throw new ArgumentException("No certificates specified.");
		}
		if (string.IsNullOrEmpty(elementNameToEncrypt))
		{
			throw new ArgumentException("elementNameToEncrypt not specified.");
		}
		XmlElement xmlElement = (XmlElement)xmlDoc.GetElementsByTagName(elementNameToEncrypt)[0];
		if (xmlElement == null)
		{
			throw new ArgumentException("xmlDoc does not contain an element with name " + elementNameToEncrypt);
		}
		AesCryptoServiceProvider sessionKey = new AesCryptoServiceProvider();
		EncryptedData encryptedData = SymmetricEncryptContent(xmlElement, "SymmetricEncryptionKey", sessionKey);
		AddEncryptedKeys(certificates, sessionKey, "SymmetricEncryptionKey", encryptedData);
		EncryptedXml.ReplaceElement(xmlElement, encryptedData, content: false);
		return true;
	}

	private static EncryptedData SymmetricEncryptContent(XmlElement elementToEncrypt, string sessKeyName, SymmetricAlgorithm sessionKey)
	{
		EncryptedXml encryptedXml = new EncryptedXml();
		EncryptedData encryptedData = new EncryptedData();
		encryptedData.Type = "http://www.w3.org/2001/04/xmlenc#Element";
		encryptedData.EncryptionMethod = new EncryptionMethod("http://www.w3.org/2001/04/xmlenc#aes256-cbc");
		encryptedData.KeyInfo = new KeyInfo();
		encryptedData.CipherData.CipherValue = encryptedXml.EncryptData(elementToEncrypt, sessionKey, content: false);
		EncryptedData encryptedData2 = encryptedData;
		encryptedData2.KeyInfo.AddClause(new KeyInfoName(sessKeyName));
		return encryptedData2;
	}

	private static void AddEncryptedKeys(IEnumerable<X509Certificate2> certificates, SymmetricAlgorithm sessionKey, string sessKeyName, EncryptedData encryptedElement)
	{
		foreach (X509Certificate2 certificate in certificates)
		{
			EncryptedKey encryptedKey = new EncryptedKey();
			encryptedKey.CipherData = new CipherData(EncryptedXml.EncryptKey(sessionKey.Key, (RSA)certificate.PublicKey.Key, useOAEP: false));
			encryptedKey.EncryptionMethod = new EncryptionMethod("http://www.w3.org/2001/04/xmlenc#rsa-1_5");
			encryptedKey.Recipient = string.Format(certificate.Subject);
			encryptedKey.CarriedKeyName = sessKeyName;
			EncryptedKey encryptedKey2 = encryptedKey;
			encryptedKey2.KeyInfo.AddClause(new KeyInfoName(encryptedKey2.Recipient));
			encryptedKey2.KeyInfo.AddClause(new KeyInfoX509Data(certificate));
			encryptedElement.KeyInfo.AddClause(new KeyInfoEncryptedKey(encryptedKey2));
		}
	}

	public static void DecryptXmlDocument(XmlDocument xmlDoc, X509Store keystore)
	{
		X509Certificate2 x509Certificate = null;
		bool foundWithMissingPrivateKey = false;
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName("KeyName");
		string text = null;
		foreach (XmlNode item in elementsByTagName)
		{
			if (!"SymmetricEncryptionKey".Equals(item.InnerText))
			{
				text = item.InnerText;
				x509Certificate = FindCertificateWithSubject(text, keystore, ref foundWithMissingPrivateKey);
				if (x509Certificate != null)
				{
					break;
				}
			}
		}
		if (text == null)
		{
			throw new ArgumentException("The given document doesn't specify which certificate is used for encryption");
		}
		if (x509Certificate == null)
		{
			if (foundWithMissingPrivateKey)
			{
				throw new CryptographicException("Certificate with subject '{0}' does not have private key available to use for decryption", text);
			}
			throw new CertificateNotSyncedException($"Certificate with subject '{text}' not synced to this machine yet");
		}
		EncryptedXml encryptedXml = new EncryptedXml(xmlDoc);
		encryptedXml.AddKeyNameMapping(x509Certificate.Subject, x509Certificate.PrivateKey);
		encryptedXml.Recipient = x509Certificate.Subject;
		encryptedXml.DecryptDocument();
	}

	private static X509Certificate2 FindCertificateWithSubject(string subject, X509Store keystore, ref bool foundWithMissingPrivateKey)
	{
		if (string.IsNullOrEmpty(subject))
		{
			throw new ArgumentException("Missing subject", "subject");
		}
		int num = (KillSwitch.IsActivated(CertificateSyncRetriesKillswitch, CertificateSyncRetriesKillswitchModifiedDate, CertificateSyncRetriesKillswitchDescription) ? 1 : 5);
		int num2 = 5;
		for (int i = 1; i <= num; i++)
		{
			keystore.Open(OpenFlags.ReadOnly);
			try
			{
				X509Certificate2Enumerator enumerator = keystore.Certificates.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509Certificate2 current = enumerator.Current;
					if (!SubjectsEquals(subject, current.Subject))
					{
						continue;
					}
					try
					{
						if (current.PrivateKey != null)
						{
							if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
							{
								ULS.SendTraceTag(7124120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Found certificate for decryption of '{0}' for user '{1}'", new object[2]
								{
									subject,
									GetCurrentUser()
								});
							}
							return current;
						}
						foundWithMissingPrivateKey = true;
					}
					catch (CryptographicException ex)
					{
						foundWithMissingPrivateKey = true;
						ULS.SendTraceTag(7419728u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Failed to read private key of certificate '{0}' for user '{1}': {2}", new object[3]
						{
							current.Subject,
							GetCurrentUser(),
							ex.Message
						});
					}
				}
			}
			finally
			{
				keystore.Close();
			}
			int num3 = ((i < num) ? (num2 * i) : 0);
			ULS.SendTraceTag(22836561u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker: Did not find certificate for decryption of '{0}' for user '{1}' in attempt {2} out of {3}. Idling for {4} seconds.", new object[5]
			{
				subject,
				GetCurrentUser(),
				i,
				num,
				num3
			});
			if (num3 > 0)
			{
				Thread.Sleep(TimeSpan.FromSeconds(num3));
			}
		}
		return null;
	}

	private static string GetCurrentUser()
	{
		string arg = string.Empty;
		if (ServiceSecurityContext.Current != null && ServiceSecurityContext.Current.WindowsIdentity != null && ServiceSecurityContext.Current.WindowsIdentity.Name != null)
		{
			arg = ServiceSecurityContext.Current.WindowsIdentity.Name;
		}
		string arg2 = string.Empty;
		if (WindowsIdentity.GetCurrent() != null && WindowsIdentity.GetCurrent().Name != null)
		{
			arg2 = WindowsIdentity.GetCurrent().Name;
		}
		string arg3 = string.Empty;
		if (Thread.CurrentPrincipal != null && Thread.CurrentPrincipal.Identity != null && Thread.CurrentPrincipal.Identity.Name != null)
		{
			arg3 = Thread.CurrentPrincipal.Identity.Name;
		}
		return $"[{arg}][{arg2}][{arg3}]";
	}

	public static bool SubjectsEquals(string subject1, string subject2)
	{
		if (string.IsNullOrEmpty(subject1) || string.IsNullOrEmpty(subject2))
		{
			return false;
		}
		string a = subject1.Replace(" ", "").ToLowerInvariant();
		string b = subject2.Replace(" ", "").ToLowerInvariant();
		return string.Equals(a, b);
	}

	private static string BuildStringFromEncryptedXml(XmlDocument xmlDocument)
	{
		StringBuilder stringBuilder = new StringBuilder(2048);
		AppendEncryptorFormatVersion(stringBuilder);
		AppendEncryptedKeys(stringBuilder, xmlDocument);
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("CipherValue");
		XmlNode xmlNode = elementsByTagName[elementsByTagName.Count - 1];
		stringBuilder.Append("{EncryptedContent:");
		stringBuilder.Append(xmlNode.InnerText);
		stringBuilder.Append("}{XmlStructure:");
		for (XmlNode xmlNode2 = xmlDocument.GetElementsByTagName("EncryptedKey")[0]; xmlNode2 != null; xmlNode2 = xmlDocument.GetElementsByTagName("EncryptedKey")[0])
		{
			xmlNode2.ParentNode.RemoveChild(xmlNode2);
		}
		XmlNode xmlNode3 = xmlDocument.GetElementsByTagName("CipherValue")[0];
		xmlNode3.RemoveChild(xmlNode3.FirstChild);
		stringBuilder.Append(Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.OuterXml)));
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	private static int GetEncryptorFormatVersion(string formatedString)
	{
		int num = formatedString.IndexOf("EncryptorVersion");
		num += "EncryptorVersion".Length + 1;
		int num2 = formatedString.IndexOf("}", num);
		string value = formatedString.Substring(num, num2 - num);
		return Convert.ToInt32(value);
	}

	private static void AppendEncryptorFormatVersion(StringBuilder sBuilder)
	{
		sBuilder.Append("{EncryptorVersion:" + 1 + "}");
	}

	private static XmlDocument BuildXmlDocumentFromString(string formatedString)
	{
		XmlDocument xmlDocument = ExtractXmlDocument(formatedString);
		int highWaterMark = ExtractKeyInfoXml(formatedString, xmlDocument);
		ExtractEncryptedContent(formatedString, highWaterMark, xmlDocument);
		return xmlDocument;
	}

	private static XmlDocument ExtractXmlDocument(string formatedString)
	{
		int num = formatedString.IndexOf("XmlStructure");
		num += "XmlStructure".Length + 1;
		int num2 = formatedString.IndexOf("}", num);
		string s = formatedString.Substring(num, num2 - num);
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(Encoding.UTF8.GetString(Convert.FromBase64String(s)));
		return xmlDocument;
	}

	private static void ExtractEncryptedContent(string formatedString, int highWaterMark, XmlDocument xmlDoc)
	{
		int num = formatedString.IndexOf("EncryptedContent", highWaterMark);
		num += "EncryptedContent".Length + 1;
		int num2 = formatedString.IndexOf("}", num);
		XmlNodeList elementsByTagName = xmlDoc.GetElementsByTagName("CipherValue");
		XmlElement xmlElement = (XmlElement)elementsByTagName[elementsByTagName.Count - 1];
		XmlText newChild = xmlDoc.CreateTextNode(formatedString.Substring(num, num2 - num));
		xmlElement.AppendChild(newChild);
	}

	private static int ExtractKeyInfoXml(string formatedString, XmlDocument xmlDoc)
	{
		int num = formatedString.IndexOf('[' + "EncryptedKeyBlock") + "EncryptedKeyBlock".Length;
		int num2 = formatedString.IndexOf(']');
		int num3 = formatedString.IndexOf("EncryptedKey", num, num2 - num);
		XmlNode xmlNode = xmlDoc.GetElementsByTagName("KeyInfo")[0];
		while (num3 != -1)
		{
			num3 = num3 + "EncryptedKey".Length + 1;
			int num4 = formatedString.IndexOf("}", num3, num2 - num3);
			string s = formatedString.Substring(num3, num4 - num3);
			MemoryStream stream = new MemoryStream(Convert.FromBase64String(s));
			StreamReader input = new StreamReader(stream);
			xmlNode.AppendChild(xmlDoc.ReadNode(XmlReader.Create(input)));
			num3 = formatedString.IndexOf("EncryptedKey", num4, num2 - num4);
		}
		return num2;
	}

	private static void AppendEncryptedKeys(StringBuilder sBuilder, XmlDocument xmlDocument)
	{
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("EncryptedKey");
		sBuilder.Append("[EncryptedKeyBlock:");
		foreach (XmlElement item in elementsByTagName)
		{
			sBuilder.Append("{Target:");
			XmlAttribute xmlAttribute = item.Attributes[0];
			sBuilder.Append(xmlAttribute.Value);
			sBuilder.Append(",EncryptedKey:");
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			});
			new XmlSerializer(typeof(XmlElement)).Serialize(xmlWriter, item, null);
			sBuilder.Append(Convert.ToBase64String(memoryStream.ToArray()));
			sBuilder.Append("}");
		}
		sBuilder.Append("]");
	}
}
