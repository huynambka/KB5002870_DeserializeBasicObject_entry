using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
[KnownType(typeof(AccountAuthCredentials))]
[KnownType(typeof(CookieAuthData))]
[KnownType(typeof(FormsAuthCredentials))]
[KnownType(typeof(SecurableAuthData))]
[KnownType(typeof(SsoAuthData))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public abstract class AuthenticationData
{
	private class AuthDataXmlElements
	{
		internal const string AuthenticationDataElement = "AuthenticationData";

		internal const string TypeElement = "Type";

		internal const string NameValuePairsElement = "NameValuePairs";

		internal const string NameValuePairElement = "NameValuePair";

		internal const string NameElement = "Name";

		internal const string ValueElement = "Value";

		internal const string OtherDataElement = "OtherData";

		internal const string EncryptionType = "EncryptionType";
	}

	private SearchServiceApplication _SearchApp;

	[Obsolete("This property is deprecated.")]
	public SearchContext SearchContext
	{
		get
		{
			return SearchContext.GetContext(_SearchApp);
		}
		set
		{
			_SearchApp = value.SearchApplication;
		}
	}

	public SearchServiceApplication SearchApplication
	{
		get
		{
			return _SearchApp;
		}
		set
		{
			_SearchApp = value;
		}
	}

	internal virtual string SerializeForSQL()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlElement xmlElement = xmlDocument.CreateElement("AuthenticationData");
		XmlElement xmlElement2 = xmlDocument.CreateElement("Type");
		xmlElement2.InnerText = GetType().FullName;
		xmlElement.AppendChild(xmlElement2);
		XmlElement xmlElement3 = xmlDocument.CreateElement("EncryptionType");
		xmlElement3.InnerText = EncryptionType.AES.ToString();
		xmlElement.AppendChild(xmlElement3);
		IDictionary<string, string> nameValueData = GetNameValueData(EncryptionType.AES);
		if (nameValueData != null && nameValueData.Count > 0)
		{
			XmlElement xmlElement4 = xmlDocument.CreateElement("NameValuePairs");
			foreach (string key in nameValueData.Keys)
			{
				string text = nameValueData[key];
				if (text != null)
				{
					XmlElement xmlElement5 = xmlDocument.CreateElement("NameValuePair");
					XmlElement xmlElement6 = xmlDocument.CreateElement("Name");
					xmlElement6.InnerText = key;
					xmlElement5.AppendChild(xmlElement6);
					XmlElement xmlElement7 = xmlDocument.CreateElement("Value");
					xmlElement7.InnerText = text;
					xmlElement5.AppendChild(xmlElement7);
					xmlElement4.AppendChild(xmlElement5);
				}
			}
			xmlElement.AppendChild(xmlElement4);
		}
		string otherData = GetOtherData();
		if (!string.IsNullOrEmpty(otherData))
		{
			XmlElement xmlElement8 = xmlDocument.CreateElement("OtherData");
			xmlElement8.InnerText = otherData;
			xmlElement.AppendChild(xmlElement8);
		}
		xmlDocument.AppendChild(xmlElement);
		StringWriter stringWriter = new StringWriter();
		xmlDocument.Save(stringWriter);
		stringWriter.Flush();
		return stringWriter.ToString();
	}

	internal static AuthenticationData DeserializeFromSql(string serializedXml, SearchServiceApplication searchApp)
	{
		if (string.IsNullOrEmpty(serializedXml))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using XmlReader reader = XmlReader.Create(new StringReader(serializedXml), settings);
			xmlDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(1684825649u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while deserializing Authentication data from sql: {0}", ex.ToString());
			return null;
		}
		XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Type");
		if (elementsByTagName == null || elementsByTagName.Count != 1)
		{
			return null;
		}
		string innerText = elementsByTagName[0].InnerText;
		EncryptionType result = EncryptionType.DES;
		XmlNodeList elementsByTagName2 = xmlDocument.GetElementsByTagName("EncryptionType");
		if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && !Enum.TryParse<EncryptionType>(elementsByTagName2[0].InnerText, out result))
		{
			result = EncryptionType.AES;
		}
		XmlNodeList elementsByTagName3 = xmlDocument.GetElementsByTagName("NameValuePair");
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		if (elementsByTagName3 != null && elementsByTagName3.Count > 0)
		{
			foreach (XmlNode item in elementsByTagName3)
			{
				if (!item.HasChildNodes)
				{
					continue;
				}
				XmlElement xmlElement = (XmlElement)item;
				XmlNodeList elementsByTagName4 = xmlElement.GetElementsByTagName("Name");
				if (elementsByTagName4 != null && elementsByTagName4.Count == 1)
				{
					string innerText2 = elementsByTagName4[0].InnerText;
					XmlNodeList elementsByTagName5 = xmlElement.GetElementsByTagName("Value");
					if (elementsByTagName5 != null && elementsByTagName5.Count == 1)
					{
						string innerText3 = elementsByTagName5[0].InnerText;
						dictionary.Add(innerText2, innerText3);
					}
				}
			}
		}
		XmlNodeList elementsByTagName6 = xmlDocument.GetElementsByTagName("OtherData");
		string text = string.Empty;
		if (elementsByTagName6 != null && elementsByTagName6.Count > 0)
		{
			text = elementsByTagName6[0].InnerText;
		}
		Type type;
		Type type2;
		Type type3;
		Type type4;
		Type type5;
		try
		{
			type = Type.GetType(innerText);
			type2 = ((object)searchApp).GetType();
			type3 = dictionary.GetType();
			type4 = text.GetType();
			type5 = result.GetType();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1684825650u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while deserializing Authentication data from sql. Type could not be resolved: {0}", ex2.ToString());
			return null;
		}
		ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[4] { type2, type3, type4, type5 }, null);
		try
		{
			return constructor.Invoke(new object[4] { searchApp, dictionary, text, result }) as AuthenticationData;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1684825651u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Error while deserializing Authentication data from sql. Type's constructor could not be invoked {0}", ex3.ToString());
			return null;
		}
	}

	internal IEncryptionUtility GetEncryptionUtility(EncryptionType encryptionType)
	{
		IEncryptionUtility encryptionUtility = null;
		return encryptionType switch
		{
			EncryptionType.AES => new AESEncryptionUtility(SearchApplication), 
			EncryptionType.DES => new DESEncryptionUtility(SearchApplication), 
			_ => throw new NotSupportedException("Encryption type is not supported"), 
		};
	}

	internal virtual IDictionary<string, string> GetNameValueData(EncryptionType encryptionType)
	{
		return null;
	}

	internal virtual string GetOtherData()
	{
		return string.Empty;
	}
}
