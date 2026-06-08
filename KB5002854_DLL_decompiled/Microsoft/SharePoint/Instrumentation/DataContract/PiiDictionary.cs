using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

internal class PiiDictionary
{
	public delegate bool IncludeFieldFilter(string Name);

	private enum PiiType
	{
		None,
		General,
		Email,
		Url,
		UserLogin
	}

	private Dictionary<string, string> dictAliasValue = new Dictionary<string, string>();

	private Dictionary<string, string> dictNameAlias = new Dictionary<string, string>();

	private Dictionary<string, object> dictNameObject = new Dictionary<string, object>();

	public string this[string name]
	{
		get
		{
			return dictAliasValue[dictNameAlias[name]];
		}
		set
		{
			string key = dictNameAlias[name];
			dictAliasValue[key] = value.ToString();
			dictNameObject[name] = value;
		}
	}

	public void Add(string name, GeneralPii value)
	{
		AddNameObjectPair(name, value);
	}

	public void Add(string name, string value)
	{
		AddNameObjectPair(name, value);
	}

	public bool ContainsKey(string name)
	{
		try
		{
			return !string.IsNullOrEmpty(name) && dictNameAlias.ContainsKey(name) && dictAliasValue.ContainsKey(dictNameAlias[name]);
		}
		catch
		{
			return false;
		}
	}

	public string SerializeToJson(IncludeFieldFilter fieldFilter = null)
	{
		DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
		dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
		Dictionary<string, string> dictionary;
		if (fieldFilter == null)
		{
			dictionary = dictAliasValue;
		}
		else
		{
			dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item in dictNameAlias)
			{
				if (fieldFilter(item.Key))
				{
					dictionary.Add(item.Value, dictAliasValue[item.Value]);
				}
			}
		}
		DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
		dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
		dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
		Type type = dictionary.GetType();
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, dataContractJsonSerializerSettings);
		string result = null;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			dataContractJsonSerializer.WriteObject(memoryStream, dictionary);
			if (memoryStream.Length > int.MaxValue)
			{
				char[] array = new char[1];
				char[] trimChars = array;
				result = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(trimChars);
			}
			else
			{
				result = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			}
		}
		return result;
	}

	public PiiDictionary DeserializeFromJson(string jsonData)
	{
		object obj = null;
		DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
		dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
		DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
		dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
		dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Dictionary<string, string>), dataContractJsonSerializerSettings);
		using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(jsonData)))
		{
			obj = dataContractJsonSerializer.ReadObject(stream);
		}
		dictAliasValue = (Dictionary<string, string>)obj;
		dictNameAlias.Clear();
		dictNameObject.Clear();
		foreach (string key in dictAliasValue.Keys)
		{
			KeyValuePair<string, object> nameObject = GetNameObject(key, dictAliasValue[key]);
			dictNameAlias.Add(nameObject.Key, key);
			dictNameObject.Add(nameObject.Key, nameObject.Value);
		}
		return this;
	}

	private void AddNameObjectPair(string name, object value)
	{
		string alias = GetAlias(name, value);
		if (dictAliasValue.ContainsKey(alias) || dictNameAlias.ContainsKey(name))
		{
			throw new ArgumentException(name);
		}
		dictAliasValue.Add(alias, value.ToString());
		dictNameAlias.Add(name, alias);
		dictNameObject.Add(name, value);
	}

	private KeyValuePair<string, object> GetNameObject(string alias, string valueString)
	{
		Dictionary<string, PiiType> dictionary = new Dictionary<string, PiiType>();
		dictionary.Add("<email:", PiiType.Email);
		dictionary.Add("<url:", PiiType.Url);
		dictionary.Add("<userlogin:", PiiType.UserLogin);
		PiiType piiType = PiiType.None;
		string key = alias;
		foreach (string key2 in dictionary.Keys)
		{
			if (alias.StartsWith(key2, StringComparison.OrdinalIgnoreCase))
			{
				key = alias.Substring(key2.Length, alias.Length - key2.Length - 1);
				piiType = dictionary[key2];
			}
		}
		if (alias.StartsWith("<", StringComparison.OrdinalIgnoreCase))
		{
			key = alias.Substring(1, alias.Length - 2);
			piiType = PiiType.General;
		}
		object obj = null;
		return new KeyValuePair<string, object>(key, piiType switch
		{
			PiiType.Email => new EmailPii(valueString), 
			PiiType.Url => new UrlPii(valueString), 
			PiiType.UserLogin => new UserLoginPii(valueString), 
			PiiType.General => new GeneralPii(valueString), 
			_ => valueString, 
		});
	}

	private string GetAlias(string name, object value)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (value == null)
		{
			return name;
		}
		if (value is UserLoginPii)
		{
			return stringBuilder.Append("<userlogin:").Append(name).Append('>')
				.ToString();
		}
		if (value is UrlPii)
		{
			return stringBuilder.Append("<url:").Append(name).Append('>')
				.ToString();
		}
		if (value is EmailPii)
		{
			return stringBuilder.Append("<email:").Append(name).Append('>')
				.ToString();
		}
		if (value is GeneralPii)
		{
			return stringBuilder.Append("<").Append(name).Append('>')
				.ToString();
		}
		return name;
	}
}
