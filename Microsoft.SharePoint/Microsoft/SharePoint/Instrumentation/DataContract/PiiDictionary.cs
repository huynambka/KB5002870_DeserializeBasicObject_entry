using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BB5 RID: 7093
	internal class PiiDictionary
	{
		// Token: 0x1700562C RID: 22060
		public string this[string name]
		{
			get
			{
				return this.dictAliasValue[this.dictNameAlias[name]];
			}
			set
			{
				string text = this.dictNameAlias[name];
				this.dictAliasValue[text] = value.ToString();
				this.dictNameObject[name] = value;
			}
		}

		// Token: 0x060119D9 RID: 72153 RVA: 0x006D371D File Offset: 0x006D191D
		public void Add(string name, GeneralPii value)
		{
			this.AddNameObjectPair(name, value);
		}

		// Token: 0x060119DA RID: 72154 RVA: 0x006D3727 File Offset: 0x006D1927
		public void Add(string name, string value)
		{
			this.AddNameObjectPair(name, value);
		}

		// Token: 0x060119DB RID: 72155 RVA: 0x006D3734 File Offset: 0x006D1934
		public bool ContainsKey(string name)
		{
			bool flag;
			try
			{
				flag = !string.IsNullOrEmpty(name) && this.dictNameAlias.ContainsKey(name) && this.dictAliasValue.ContainsKey(this.dictNameAlias[name]);
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060119DC RID: 72156 RVA: 0x006D378C File Offset: 0x006D198C
		public string SerializeToJson(PiiDictionary.IncludeFieldFilter fieldFilter = null)
		{
			DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
			dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
			Dictionary<string, string> dictionary;
			if (fieldFilter == null)
			{
				dictionary = this.dictAliasValue;
			}
			else
			{
				dictionary = new Dictionary<string, string>();
				foreach (KeyValuePair<string, string> keyValuePair in this.dictNameAlias)
				{
					if (fieldFilter(keyValuePair.Key))
					{
						dictionary.Add(keyValuePair.Value, this.dictAliasValue[keyValuePair.Value]);
					}
				}
			}
			DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
			dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
			dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
			Type type = dictionary.GetType();
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(type, dataContractJsonSerializerSettings);
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				dataContractJsonSerializer.WriteObject(memoryStream, dictionary);
				if (memoryStream.Length > 2147483647L)
				{
					char[] array = new char[1];
					char[] array2 = array;
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer()).TrimEnd(array2);
				}
				else
				{
					text = Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
				}
			}
			return text;
		}

		// Token: 0x060119DD RID: 72157 RVA: 0x006D38DC File Offset: 0x006D1ADC
		public PiiDictionary DeserializeFromJson(string jsonData)
		{
			object obj = null;
			DateTimeFormat dateTimeFormat = new DateTimeFormat("yyyyMMdd-HHmmss.fff", CultureInfo.InvariantCulture);
			dateTimeFormat.DateTimeStyles = DateTimeStyles.AdjustToUniversal;
			DataContractJsonSerializerSettings dataContractJsonSerializerSettings = new DataContractJsonSerializerSettings();
			dataContractJsonSerializerSettings.DateTimeFormat = dateTimeFormat;
			dataContractJsonSerializerSettings.UseSimpleDictionaryFormat = true;
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(Dictionary<string, string>), dataContractJsonSerializerSettings);
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonData)))
			{
				obj = dataContractJsonSerializer.ReadObject(memoryStream);
			}
			this.dictAliasValue = (Dictionary<string, string>)obj;
			this.dictNameAlias.Clear();
			this.dictNameObject.Clear();
			foreach (string text in this.dictAliasValue.Keys)
			{
				KeyValuePair<string, object> nameObject = this.GetNameObject(text, this.dictAliasValue[text]);
				this.dictNameAlias.Add(nameObject.Key, text);
				this.dictNameObject.Add(nameObject.Key, nameObject.Value);
			}
			return this;
		}

		// Token: 0x060119DE RID: 72158 RVA: 0x006D3A0C File Offset: 0x006D1C0C
		private void AddNameObjectPair(string name, object value)
		{
			string alias = this.GetAlias(name, value);
			if (this.dictAliasValue.ContainsKey(alias) || this.dictNameAlias.ContainsKey(name))
			{
				throw new ArgumentException(name);
			}
			this.dictAliasValue.Add(alias, value.ToString());
			this.dictNameAlias.Add(name, alias);
			this.dictNameObject.Add(name, value);
		}

		// Token: 0x060119DF RID: 72159 RVA: 0x006D3A74 File Offset: 0x006D1C74
		private KeyValuePair<string, object> GetNameObject(string alias, string valueString)
		{
			Dictionary<string, PiiDictionary.PiiType> dictionary = new Dictionary<string, PiiDictionary.PiiType>();
			dictionary.Add("<email:", PiiDictionary.PiiType.Email);
			dictionary.Add("<url:", PiiDictionary.PiiType.Url);
			dictionary.Add("<userlogin:", PiiDictionary.PiiType.UserLogin);
			PiiDictionary.PiiType piiType = PiiDictionary.PiiType.None;
			string text = alias;
			foreach (string text2 in dictionary.Keys)
			{
				if (alias.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					text = alias.Substring(text2.Length, alias.Length - text2.Length - 1);
					piiType = dictionary[text2];
				}
			}
			if (alias.StartsWith("<", StringComparison.OrdinalIgnoreCase))
			{
				text = alias.Substring(1, alias.Length - 2);
				piiType = PiiDictionary.PiiType.General;
			}
			object obj;
			switch (piiType)
			{
			case PiiDictionary.PiiType.General:
				obj = new GeneralPii(valueString);
				break;
			case PiiDictionary.PiiType.Email:
				obj = new EmailPii(valueString);
				break;
			case PiiDictionary.PiiType.Url:
				obj = new UrlPii(valueString);
				break;
			case PiiDictionary.PiiType.UserLogin:
				obj = new UserLoginPii(valueString);
				break;
			default:
				obj = valueString;
				break;
			}
			return new KeyValuePair<string, object>(text, obj);
		}

		// Token: 0x060119E0 RID: 72160 RVA: 0x006D3B94 File Offset: 0x006D1D94
		private string GetAlias(string name, object value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			if (value == null)
			{
				text = name;
			}
			else if (value is UserLoginPii)
			{
				text = stringBuilder.Append("<userlogin:").Append(name).Append('>')
					.ToString();
			}
			else if (value is UrlPii)
			{
				text = stringBuilder.Append("<url:").Append(name).Append('>')
					.ToString();
			}
			else if (value is EmailPii)
			{
				text = stringBuilder.Append("<email:").Append(name).Append('>')
					.ToString();
			}
			else if (value is GeneralPii)
			{
				text = stringBuilder.Append("<").Append(name).Append('>')
					.ToString();
			}
			else
			{
				text = name;
			}
			return text;
		}

		// Token: 0x0400B910 RID: 47376
		private Dictionary<string, string> dictAliasValue = new Dictionary<string, string>();

		// Token: 0x0400B911 RID: 47377
		private Dictionary<string, string> dictNameAlias = new Dictionary<string, string>();

		// Token: 0x0400B912 RID: 47378
		private Dictionary<string, object> dictNameObject = new Dictionary<string, object>();

		// Token: 0x02001BB6 RID: 7094
		// (Invoke) Token: 0x060119E2 RID: 72162
		public delegate bool IncludeFieldFilter(string Name);

		// Token: 0x02001BB7 RID: 7095
		private enum PiiType
		{
			// Token: 0x0400B914 RID: 47380
			None,
			// Token: 0x0400B915 RID: 47381
			General,
			// Token: 0x0400B916 RID: 47382
			Email,
			// Token: 0x0400B917 RID: 47383
			Url,
			// Token: 0x0400B918 RID: 47384
			UserLogin
		}
	}
}
