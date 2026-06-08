using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal abstract class TranslationPayload
{
	internal enum PayloadSubtype
	{
		ExportExplicit,
		ExportInfer,
		Import
	}

	protected const string RootXPath = "TranslationPayload/";

	private const string RootXml = "<TranslationPayload />";

	private const string SubtypeXmlName = "Subtype";

	private const string EmailContactsXmlName = "EmailContacts";

	private const string EmailXmlName = "Email";

	private const string TenantIdXmlName = "TenantId";

	private XmlDocument doc;

	internal abstract PayloadSubtype Subtype { get; }

	internal List<string> EmailContacts { get; private set; }

	internal Guid TenantId { get; private set; }

	protected string SubtypeXml => Enum.GetName(typeof(PayloadSubtype), Subtype);

	protected XmlDocument Doc
	{
		get
		{
			return doc;
		}
		set
		{
			doc = value;
		}
	}

	protected TranslationPayload()
	{
		EmailContacts = new List<string>();
	}

	protected TranslationPayload(List<string> emailContacts, Guid tenantId)
	{
		EmailContacts = new List<string>();
		if (emailContacts != null)
		{
			foreach (string emailContact in emailContacts)
			{
				if (!string.IsNullOrWhiteSpace(emailContact) && !EmailContacts.Contains(emailContact))
				{
					EmailContacts.Add(emailContact);
				}
			}
			EmailContacts.Sort();
		}
		TenantId = tenantId;
	}

	internal static TranslationPayload Create(string xml)
	{
		CommonUtilities.ConfirmNotNullOrEmptyString(xml, "xml");
		TranslationPayload translationPayload = null;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.XmlResolver = null;
			LoadXml(xml, xmlDocument);
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("TranslationPayload/Subtype");
			if (xmlNodeList.Count != 1)
			{
				throw new InvalidOperationException();
			}
			XmlNode xmlNode = xmlNodeList[0];
			if (xmlNode.InnerText == Enum.GetName(typeof(PayloadSubtype), PayloadSubtype.ExportExplicit))
			{
				ULS.SendTraceTag(1639370u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPayload.Create: Creating ExportExplicitPayload.");
				translationPayload = new ExportExplicitPayload();
			}
			else if (xmlNode.InnerText == Enum.GetName(typeof(PayloadSubtype), PayloadSubtype.ExportInfer))
			{
				ULS.SendTraceTag(1639371u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPayload.Create: Creating ExportInferPayload.");
				translationPayload = new ExportInferPayload();
			}
			else
			{
				if (!(xmlNode.InnerText == Enum.GetName(typeof(PayloadSubtype), PayloadSubtype.Import)))
				{
					ULS.SendTraceTag(1639373u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPayload.Create: Unrecognized payload type.");
					throw new ArgumentOutOfRangeException("xml");
				}
				ULS.SendTraceTag(1639372u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Medium, "TranslationPayload.Create: Creating ImportPayload.");
				translationPayload = new ImportPayload();
			}
			translationPayload.Doc = xmlDocument;
			translationPayload.Deserialize();
			translationPayload.EnsureValid();
			return translationPayload;
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(1639374u, ULSCat.msoulscat_SMS_Translation, ULSTraceLevel.Monitorable, "TranslationPayload.Create: Failed to deserialize and validate payload.");
			throw new ArgumentOutOfRangeException("xml");
		}
	}

	internal virtual string Serialize()
	{
		EnsureValid();
		Doc = new XmlDocument();
		Doc.XmlResolver = null;
		LoadXml("<TranslationPayload />", Doc);
		XmlNode xmlNode = Doc.DocumentElement;
		XmlElement xmlElement = Doc.CreateElement("Subtype");
		xmlElement.InnerText = SubtypeXml;
		xmlNode.AppendChild(xmlElement);
		if (EmailContacts.Count != 0)
		{
			xmlElement = Doc.CreateElement("EmailContacts");
			xmlNode.AppendChild(xmlElement);
			xmlNode = xmlElement;
			EmailContacts.Sort();
			foreach (string emailContact in EmailContacts)
			{
				xmlElement = Doc.CreateElement("Email");
				xmlElement.InnerText = emailContact;
				xmlNode.AppendChild(xmlElement);
			}
		}
		xmlElement = Doc.CreateElement("TenantId");
		xmlElement.InnerText = TenantId.ToString("B", CultureInfo.InvariantCulture);
		xmlNode.AppendChild(xmlElement);
		return Doc.InnerXml;
	}

	protected virtual void Deserialize()
	{
		if (Doc == null)
		{
			throw new InvalidOperationException();
		}
		XmlNodeList xmlNodeList = Doc.SelectNodes("TranslationPayload/EmailContacts");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode = xmlNodeList[0];
			xmlNodeList = xmlNode.SelectNodes("Email");
			foreach (XmlNode item in xmlNodeList)
			{
				string innerText = item.InnerText;
				if (!string.IsNullOrWhiteSpace(innerText) && !EmailContacts.Contains(innerText))
				{
					try
					{
						CommonUtilities.ValidateEmailAddresses(innerText);
						EmailContacts.Add(innerText);
					}
					catch (FormatException)
					{
					}
				}
			}
			EmailContacts.Sort();
		}
		xmlNodeList = Doc.SelectNodes("TranslationPayload/TenantId");
		if (xmlNodeList.Count > 1)
		{
			throw new InvalidOperationException();
		}
		if (xmlNodeList.Count == 1)
		{
			XmlNode xmlNode3 = xmlNodeList[0];
			string innerText2 = xmlNode3.InnerText;
			if (!string.IsNullOrWhiteSpace(innerText2) && Guid.TryParse(innerText2, out var result))
			{
				TenantId = result;
			}
		}
	}

	protected virtual void EnsureValid()
	{
		foreach (string emailContact in EmailContacts)
		{
			try
			{
				CommonUtilities.ValidateEmailAddresses(emailContact);
			}
			catch (FormatException)
			{
				throw new InvalidOperationException();
			}
		}
	}

	protected static void LoadXml(string xml, XmlDocument doc)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		using XmlReader reader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
		doc.Load(reader);
	}
}
