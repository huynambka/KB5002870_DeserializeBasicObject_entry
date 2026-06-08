using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class ExportPayload : TranslationPayload
{
	private const string CompletedPackagesXmlName = "CompletedPackages";

	private const string ManifestXmlName = "Manifest";

	private const string FolderIdXmlName = "FolderId";

	private const string PackageXmlName = "Package";

	private const string SourceLanguageXmlName = "SourceLanguage";

	private const string TargetLanguageXmlName = "TargetLanguage";

	private const string TranslatorTypeXmlName = "TranslatorType";

	private const string UserCredentialsXmlName = "UserCredentials";

	internal TranslationType TranslatorType { get; private set; }

	internal CultureInfo SourceLanguage { get; private set; }

	internal CultureInfo TargetLanguage { get; private set; }

	internal List<int> CompletedPackages { get; private set; }

	internal byte[] UserCredentials { get; private set; }

	internal int Manifest { get; set; }

	internal int FolderId { get; set; }

	private string SourceLanguageXml
	{
		get
		{
			if (SourceLanguage != null)
			{
				return SourceLanguage.Name;
			}
			return string.Empty;
		}
	}

	private string TargetLanguageXml
	{
		get
		{
			if (TargetLanguage != null)
			{
				return TargetLanguage.Name;
			}
			return string.Empty;
		}
	}

	private string TranslationTypeXml => Enum.GetName(typeof(TranslationType), TranslatorType);

	internal ExportPayload()
	{
		TranslatorType = TranslationType.Machine;
		SourceLanguage = null;
		TargetLanguage = null;
		UserCredentials = null;
		CompletedPackages = new List<int>();
		Manifest = 0;
		FolderId = -1;
	}

	internal ExportPayload(List<string> emailContacts, Guid tenantId, byte[] userCredentials, TranslationType translatorType, CultureInfo sourceLanguage, CultureInfo targetLanguage)
		: base(emailContacts, tenantId)
	{
		CommonUtilities.ConfirmNotNull((object)translatorType, "translationType");
		CommonUtilities.ConfirmNotNull((object)sourceLanguage, "sourceLanguage");
		CommonUtilities.ConfirmNotNull((object)targetLanguage, "targetLanguage");
		TranslatorType = translatorType;
		SourceLanguage = sourceLanguage;
		TargetLanguage = targetLanguage;
		CompletedPackages = new List<int>();
		UserCredentials = userCredentials;
		Manifest = 0;
		FolderId = -1;
	}

	internal override string Serialize()
	{
		base.Serialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNode documentElement = xmlDocument.DocumentElement;
		XmlElement xmlElement = xmlDocument.CreateElement("TranslatorType");
		xmlElement.InnerText = TranslationTypeXml;
		documentElement.AppendChild(xmlElement);
		xmlElement = xmlDocument.CreateElement("SourceLanguage");
		xmlElement.InnerText = SourceLanguageXml;
		documentElement.AppendChild(xmlElement);
		xmlElement = xmlDocument.CreateElement("TargetLanguage");
		xmlElement.InnerText = TargetLanguageXml;
		documentElement.AppendChild(xmlElement);
		if (UserCredentials != null)
		{
			string innerText = Convert.ToBase64String(UserCredentials);
			xmlElement = xmlDocument.CreateElement("UserCredentials");
			xmlElement.InnerText = innerText;
			documentElement.AppendChild(xmlElement);
		}
		if (Manifest >= 1)
		{
			xmlElement = xmlDocument.CreateElement("Manifest");
			xmlElement.InnerText = Manifest.ToString(CultureInfo.InvariantCulture);
			documentElement.AppendChild(xmlElement);
		}
		if (FolderId >= 0)
		{
			xmlElement = xmlDocument.CreateElement("FolderId");
			xmlElement.InnerText = FolderId.ToString(CultureInfo.InvariantCulture);
			documentElement.AppendChild(xmlElement);
		}
		if (CompletedPackages.Count > 0)
		{
			xmlElement = xmlDocument.CreateElement("CompletedPackages");
			documentElement.AppendChild(xmlElement);
			documentElement = xmlElement;
			CompletedPackages.Sort();
			foreach (int completedPackage in CompletedPackages)
			{
				xmlElement = xmlDocument.CreateElement("Package");
				xmlElement.InnerText = completedPackage.ToString(CultureInfo.InvariantCulture);
				documentElement.AppendChild(xmlElement);
			}
		}
		return xmlDocument.InnerXml;
	}

	protected override void Deserialize()
	{
		base.Deserialize();
		XmlDocument xmlDocument = base.Doc;
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/TranslatorType");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidOperationException();
		}
		XmlNode xmlNode = xmlNodeList[0];
		if (xmlNode.InnerText == Enum.GetName(typeof(TranslationType), TranslationType.Machine))
		{
			TranslatorType = TranslationType.Machine;
		}
		else
		{
			if (!(xmlNode.InnerText == Enum.GetName(typeof(TranslationType), TranslationType.Vendor)))
			{
				throw new InvalidOperationException();
			}
			TranslatorType = TranslationType.Vendor;
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/SourceLanguage");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidOperationException();
		}
		xmlNode = xmlNodeList[0];
		bool flag = string.IsNullOrEmpty(xmlNode.InnerText);
		try
		{
			if (!flag)
			{
				SourceLanguage = CultureInfo.GetCultureInfo(xmlNode.InnerText);
			}
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		if (flag)
		{
			throw new InvalidOperationException();
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/TargetLanguage");
		if (xmlNodeList.Count != 1)
		{
			throw new InvalidOperationException();
		}
		xmlNode = xmlNodeList[0];
		flag = string.IsNullOrEmpty(xmlNode.InnerText);
		try
		{
			if (!flag)
			{
				TargetLanguage = CultureInfo.GetCultureInfo(xmlNode.InnerText);
			}
		}
		catch (ArgumentException)
		{
			flag = true;
		}
		if (flag)
		{
			throw new InvalidOperationException();
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/Manifest");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			xmlNode = xmlNodeList[0];
			try
			{
				int num = int.Parse(xmlNode.InnerText, CultureInfo.InvariantCulture);
				if (num >= 1)
				{
					Manifest = num;
				}
			}
			catch
			{
				throw new InvalidOperationException();
			}
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/CompletedPackages");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			xmlNode = xmlNodeList[0];
			xmlNodeList = xmlNode.SelectNodes("Package");
			if (xmlNodeList.Count < 1)
			{
				throw new InvalidOperationException();
			}
			try
			{
				foreach (XmlNode item in xmlNodeList)
				{
					int num2 = int.Parse(item.InnerText, CultureInfo.InvariantCulture);
					if (num2 > 0 && !CompletedPackages.Contains(num2))
					{
						CompletedPackages.Add(num2);
					}
				}
				CompletedPackages.Sort();
			}
			catch
			{
				throw new InvalidOperationException();
			}
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/UserCredentials");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			xmlNode = xmlNodeList[0];
			try
			{
				using MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(xmlNode.InnerText));
				UserCredentials = memoryStream.ToArray();
			}
			catch
			{
				throw new InvalidOperationException();
			}
		}
		xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/FolderId");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count != 1)
		{
			return;
		}
		xmlNode = xmlNodeList[0];
		try
		{
			int num3 = int.Parse(xmlNode.InnerText, CultureInfo.InvariantCulture);
			if (num3 >= 0)
			{
				FolderId = num3;
			}
		}
		catch
		{
			throw new InvalidOperationException();
		}
	}

	protected override void EnsureValid()
	{
		if (SourceLanguage == null || string.IsNullOrEmpty(SourceLanguage.Name))
		{
			throw new InvalidOperationException();
		}
		if (TargetLanguage == null || string.IsNullOrEmpty(TargetLanguage.Name))
		{
			throw new InvalidOperationException();
		}
		foreach (int completedPackage in CompletedPackages)
		{
			if (completedPackage < 1)
			{
				throw new InvalidOperationException();
			}
		}
	}
}
