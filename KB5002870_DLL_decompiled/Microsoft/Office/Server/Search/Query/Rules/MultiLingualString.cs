using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MultiLingualString<T> : IEnumerable<KeyValuePair<int, string>>, IEnumerable where T : IUpdateChecker
{
	[DataMember]
	private Dictionary<int, string> LanguageDictionary { get; set; }

	internal T Parent { get; set; }

	[DataMember]
	internal string ResourceStringName { get; set; }

	[DataMember]
	internal int MaximumStringLength { get; set; }

	[DataMember]
	public int DefaultLanguageLcid { get; internal set; }

	public string DefaultLanguageString
	{
		get
		{
			string localizedValue = null;
			TryGetValueForLCID(DefaultLanguageLcid, out localizedValue);
			return localizedValue;
		}
		set
		{
			OnPreChange();
			AddInternal(DefaultLanguageLcid, value);
			OnAfterChange();
		}
	}

	public string this[int lcid]
	{
		get
		{
			return LanguageDictionary[lcid];
		}
		set
		{
			OnPreChange();
			AddInternal(lcid, value);
			OnAfterChange();
		}
	}

	public bool IsReadOnly
	{
		get
		{
			if (Parent != null)
			{
				return Parent.IsReadOnly;
			}
			return false;
		}
	}

	internal MultiLingualString(int maxStringLength, int defaultLanguageLcid, T parent)
	{
		InitializeCommon(maxStringLength, defaultLanguageLcid, parent);
	}

	internal MultiLingualString(string resourceStringName, int maxStringLength, int defaultLanguageLcid, T parent)
		: this(maxStringLength, defaultLanguageLcid, parent)
	{
		ResourceStringName = resourceStringName;
		PopulateMultiLingualStringFromResource();
	}

	private MultiLingualString(MultiLingualString<T> source, T targetParent)
	{
		InitializeCommon(source.MaximumStringLength, source.DefaultLanguageLcid, targetParent, source.LanguageDictionary);
	}

	public bool TryGetValueForLCID(int lcid, out string localizedValue)
	{
		return LanguageDictionary.TryGetValue(lcid, out localizedValue);
	}

	public bool ContainsLCID(int lcid)
	{
		return LanguageDictionary.ContainsKey(lcid);
	}

	public void Add(int lcid, string languageString)
	{
		OnPreChange();
		AddInternal(lcid, languageString);
		OnAfterChange();
	}

	public bool Remove(int lcid)
	{
		OnPreChange();
		bool result = LanguageDictionary.Remove(lcid);
		OnAfterChange();
		return result;
	}

	internal MultiLingualString<T> Copy()
	{
		return Copy(Parent);
	}

	internal MultiLingualString<T> Copy(T targetParent)
	{
		return new MultiLingualString<T>(this, targetParent);
	}

	internal void CopyTo<P>(MultiLingualString<P> target) where P : IUpdateChecker
	{
		target.DefaultLanguageLcid = DefaultLanguageLcid;
		target.MaximumStringLength = MaximumStringLength;
		target.LanguageDictionary = new Dictionary<int, string>(LanguageDictionary);
	}

	private void AddInternal(int lcid, string languageString, bool shouldValidate = true)
	{
		if (shouldValidate)
		{
			ThrowIfInvalidLanguage(lcid);
			ThrowIfInvalidString(languageString);
		}
		LanguageDictionary[lcid] = languageString;
	}

	private void InitializeCommon(int maxStringLength, int defaultLanguageLcid, T parent, Dictionary<int, string> languageDictionary = null)
	{
		Parent = parent;
		MaximumStringLength = maxStringLength;
		DefaultLanguageLcid = defaultLanguageLcid;
		if (languageDictionary == null)
		{
			LanguageDictionary = new Dictionary<int, string>();
		}
		else
		{
			LanguageDictionary = new Dictionary<int, string>(languageDictionary);
		}
	}

	internal void PopulateMultiLingualStringFromResource()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(15);
		foreach (SPLanguage item in (SPBaseCollection)globalInstalledLanguages)
		{
			SPLanguage val = item;
			int lCID = val.LCID;
			CultureInfo ci = new CultureInfo(lCID);
			string stringByStringIdWithCultureInfo = StringResourceManager.GetStringByStringIdWithCultureInfo(ResourceStringName, ci);
			AddInternal(lCID, stringByStringIdWithCultureInfo);
		}
	}

	internal void PopulateMultiLingualStringFromDatabaseString(string databaseString)
	{
		StringReader input = new StringReader(databaseString);
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.None;
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.XmlResolver = null;
		using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
		while (xmlReader.Read())
		{
			if (!xmlReader.Name.Equals("LangugageString", StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string attribute = xmlReader.GetAttribute("lcid");
			if (string.IsNullOrWhiteSpace(attribute) || !int.TryParse(attribute, out var result))
			{
				continue;
			}
			bool flag = false;
			string attribute2 = xmlReader.GetAttribute("default");
			if (!string.IsNullOrWhiteSpace(attribute2))
			{
				flag = true;
			}
			string text = xmlReader.ReadString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				AddInternal(result, text);
				if (flag)
				{
					DefaultLanguageLcid = result;
				}
			}
		}
	}

	internal string ToDatabaseString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder))
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("LangugageStrings");
			foreach (int key in LanguageDictionary.Keys)
			{
				xmlWriter.WriteStartElement("LangugageString");
				xmlWriter.WriteAttributeString("lcid", key.ToString());
				if (key == DefaultLanguageLcid)
				{
					xmlWriter.WriteAttributeString("default", "true");
				}
				xmlWriter.WriteString(LanguageDictionary[key]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return stringBuilder.ToString();
	}

	private void ThrowIfInvalidString(string languageString)
	{
		DataVerification.ThrowIfInvalidString(languageString, "languageString", StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, MaximumStringLength);
	}

	private void ThrowIfInvalidLanguage(int lcid)
	{
	}

	private void OnPreChange()
	{
		if (Parent != null)
		{
			Parent.OnPreChange(GetType().Name);
		}
	}

	private void OnAfterChange()
	{
		if (Parent != null)
		{
			Parent.OnAfterChange();
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return LanguageDictionary.GetEnumerator();
	}

	IEnumerator<KeyValuePair<int, string>> IEnumerable<KeyValuePair<int, string>>.GetEnumerator()
	{
		return LanguageDictionary.GetEnumerator();
	}
}
