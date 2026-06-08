using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;

namespace AbsBlobStore;

public static class Serialization
{
	private const int BufferSize = 4096;

	private static readonly byte[] _entropy = new byte[5] { 9, 8, 7, 6, 5 };

	private static List<HashTableItem> ConvertToList(Hashtable hashTable)
	{
		List<HashTableItem> list = new List<HashTableItem>();
		foreach (DictionaryEntry item in hashTable)
		{
			list.Add(new HashTableItem((string)item.Key, (string)item.Value));
		}
		return list;
	}

	private static Hashtable ConvertToHashTable(IEnumerable<HashTableItem> list)
	{
		Hashtable hashtable = new Hashtable();
		foreach (HashTableItem item in list)
		{
			hashtable.Add(item.Key, item.Value);
		}
		return hashtable;
	}

	public static string Serialize(Hashtable config)
	{
		return Serialize(config, encryptValue: false);
	}

	public static string Serialize(Hashtable config, bool encryptValue)
	{
		Hashtable hashtable = config;
		if (encryptValue)
		{
			hashtable = new Hashtable();
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			foreach (DictionaryEntry item in config)
			{
				byte[] bytes = unicodeEncoding.GetBytes(item.Value.ToString());
				byte[] inArray = ProtectedData.Protect(bytes, _entropy, DataProtectionScope.LocalMachine);
				hashtable.Add(item.Key, Convert.ToBase64String(inArray));
			}
		}
		StringWriter stringWriter = new StringWriter();
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<HashTableItem>));
		xmlSerializer.Serialize(stringWriter, ConvertToList(hashtable));
		return stringWriter.ToString();
	}

	public static Hashtable Deserialize(string hashStr)
	{
		return Deserialize(hashStr, decryptValue: false);
	}

	public static Hashtable Deserialize(string hashStr, bool decryptValue)
	{
		if (hashStr == null)
		{
			return new Hashtable();
		}
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<HashTableItem>));
		Hashtable hashtable = ConvertToHashTable((List<HashTableItem>)xmlSerializer.Deserialize(new StringReader(hashStr)));
		Hashtable hashtable2 = hashtable;
		if (decryptValue)
		{
			hashtable2 = new Hashtable();
			UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
			foreach (DictionaryEntry item in hashtable)
			{
				byte[] encryptedData = Convert.FromBase64String(item.Value.ToString());
				byte[] bytes = ProtectedData.Unprotect(encryptedData, _entropy, DataProtectionScope.LocalMachine);
				hashtable2.Add(item.Key, unicodeEncoding.GetString(bytes));
			}
		}
		return hashtable2;
	}

	public static TElement ReadElement<TElement>(Stream stream, ulong offset = 0uL) where TElement : SerializationElement, new()
	{
		checked
		{
			if (stream.Position != (long)offset)
			{
				stream.Position = (long)offset;
			}
			AbsBinaryReader reader = new AbsBinaryReader(new BufferedStream(stream, 4096));
			TElement result = new TElement();
			result.Read(reader);
			return result;
		}
	}
}
