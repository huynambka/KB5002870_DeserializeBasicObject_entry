using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartNameTable : XmlNameTable
{
	public class StringEntry
	{
		public readonly ushort _predefinedConstant;

		public readonly string _s;

		public StringEntry(string s)
		{
			_s = s;
			_predefinedConstant = ushort.MaxValue;
		}

		public StringEntry(string s, ushort predefinedConstant)
			: this(s)
		{
			_predefinedConstant = predefinedConstant;
		}
	}

	private static string[] predefinedStrings;

	private static Hashtable _table;

	private static WebPartNameTable _nameTable;

	public static WebPartNameTable GlobalNameTable()
	{
		return _nameTable;
	}

	private static void AddPredefinedString(ushort us, string s)
	{
		if (s != null)
		{
			predefinedStrings[us] = s;
			_table[s] = new StringEntry(s, us);
		}
	}

	static WebPartNameTable()
	{
		FieldInfo[] fields = typeof(XmlSchema).GetFields();
		ULS.ShipAssertTag(963078201u, ULSCat.msoulscat_WSS_WebParts, fields.Length < 65535);
		predefinedStrings = new string[fields.Length];
		_nameTable = new WebPartNameTable();
		_table = new Hashtable();
		for (ushort num = 0; num < fields.Length; num++)
		{
			FieldInfo fieldInfo = fields[num];
			string text = (string)fieldInfo.GetValue(null);
			if (string.Empty == text)
			{
				text = string.Empty;
			}
			AddPredefinedString(num, text);
		}
	}

	public string LookupPredefinedString(ushort us)
	{
		return predefinedStrings[us];
	}

	public static ushort LookupPredefinedStringConstant(string s)
	{
		ushort result = ushort.MaxValue;
		StringEntry stringEntry = (StringEntry)_table[s];
		if (stringEntry != null)
		{
			result = stringEntry._predefinedConstant;
		}
		return result;
	}

	public override string Add(string array)
	{
		string text = Get(array);
		if (text == null)
		{
			lock (_table)
			{
				text = Get(array);
				if (text == null)
				{
					_table[array] = new StringEntry(array);
					text = array;
				}
			}
		}
		return text;
	}

	public override string Add(char[] array, int offset, int length)
	{
		return Add(new string(array, offset, length));
	}

	public override string Get(string array)
	{
		return ((StringEntry)_table[array])?._s;
	}

	public override string Get(char[] array, int offset, int length)
	{
		return Get(new string(array, offset, length));
	}

	[Conditional("DEBUG")]
	private static void DebugCheckXmlNodeTypes()
	{
	}

	[Conditional("DEBUG")]
	private static void DebugCheckPredefinedStrings()
	{
	}
}
