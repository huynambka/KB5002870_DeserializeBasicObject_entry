using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment;

internal class MetaInfoHandler
{
	private Dictionary<string, MetaInfoProperty> m_MetaCollection;

	private static char[] s_rgcEscapeDelimiters = new char[4] { ':', '\\', '\r', '\n' };

	internal Dictionary<string, MetaInfoProperty> MetaCollection => m_MetaCollection;

	public MetaInfoProperty this[string key]
	{
		get
		{
			if (!Contains(key))
			{
				return null;
			}
			return m_MetaCollection[key];
		}
	}

	public MetaInfoHandler()
	{
		m_MetaCollection = new Dictionary<string, MetaInfoProperty>();
	}

	public MetaInfoHandler(object propertyArray)
		: this()
	{
		Parse((byte[])propertyArray);
	}

	public void Parse(byte[] propertyBytes)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		char[] chars = uTF8Encoding.GetChars(propertyBytes);
		int currentPosition = 0;
		int num = chars.Length;
		while (currentPosition < num)
		{
			MetaInfoProperty metaInfo = new MetaInfoProperty();
			metaInfo.Name = GetPropertyName(chars, num, ref currentPosition);
			currentPosition++;
			if (metaInfo.Name.Length > 0)
			{
				SetMetaInfoTypeAndAccess(chars, ref currentPosition, ref metaInfo);
				metaInfo.Value = GetPropertyValue(chars, ref currentPosition);
				if (metaInfo.Value != null)
				{
					m_MetaCollection.Add(metaInfo.Name, metaInfo);
				}
			}
		}
	}

	private static void SetMetaInfoTypeAndAccess(char[] propertyChars, ref int currentPosition, ref MetaInfoProperty metaInfo)
	{
		metaInfo.Type = MetaInfoValueType.Empty;
		metaInfo.Access = MetaInfoAccess.ReadWrite;
		if (currentPosition + 2 >= propertyChars.Length)
		{
			return;
		}
		if (propertyChars[currentPosition + 2] != '|')
		{
			ULS.SendTraceTag(7357013u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "SetMetaInfoTypeAndAccess hit an unexpected legacy case with no access and type.");
			return;
		}
		metaInfo.Type = ConvertCharToType(propertyChars[currentPosition++]);
		metaInfo.Access = ConvertCharToAccess(propertyChars[currentPosition++]);
		if (propertyChars[currentPosition++] != '|')
		{
			ULS.SendTraceTag(7357014u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "SetMetaInfoTypeAndAccess failed. '|' expected but found '{0}'", propertyChars[currentPosition - 1]);
		}
	}

	private static string GetPropertyName(char[] propertyChars, int end, ref int currentPosition)
	{
		StringBuilder entityStringBuilder = new StringBuilder();
		for (; currentPosition < end; currentPosition++)
		{
			char c = propertyChars[currentPosition];
			switch (c)
			{
			case '\\':
				Unescape(propertyChars, end, ref entityStringBuilder, ref currentPosition);
				continue;
			default:
				entityStringBuilder.Append(c);
				continue;
			case ':':
				break;
			}
			break;
		}
		ULS.SendTraceTag(7357015u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "GetPropertyName successful. Found property with length : {0}", entityStringBuilder.Length);
		return entityStringBuilder.ToString();
	}

	private string GetPropertyValue(char[] propertyChars, ref int currentPosition)
	{
		string text = null;
		StringBuilder entityStringBuilder = new StringBuilder();
		int num = propertyChars.Length;
		if (currentPosition < num)
		{
			while (currentPosition < num)
			{
				char c = propertyChars[currentPosition];
				if (FindAndSkipEOL(propertyChars, num, c, ref currentPosition))
				{
					break;
				}
				if (c == '\\')
				{
					Unescape(propertyChars, num, ref entityStringBuilder, ref currentPosition);
				}
				else
				{
					entityStringBuilder.Append(c);
				}
				currentPosition++;
			}
			if (entityStringBuilder.Length > 0)
			{
				text = entityStringBuilder.ToString();
				ULS.SendTraceTag(7357016u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Found property with value : {0}", text);
			}
		}
		return text;
	}

	private static bool FindAndSkipEOL(char[] propertyChars, int end, char currentChar, ref int currentPosition)
	{
		if (currentChar == '\r' || currentChar == '\n')
		{
			while (currentPosition < end && (propertyChars[currentPosition] == '\r' || propertyChars[currentPosition] == '\n'))
			{
				currentPosition++;
			}
			return true;
		}
		return false;
	}

	private static void Unescape(char[] propertyChars, int end, ref StringBuilder entityStringBuilder, ref int currentPosition)
	{
		if (currentPosition + 1 < end)
		{
			char c = propertyChars[currentPosition + 1];
			switch (c)
			{
			case ':':
			case '\\':
				entityStringBuilder.Append(c);
				currentPosition++;
				break;
			case 'r':
				entityStringBuilder.Append('\r');
				currentPosition++;
				break;
			case 'n':
				entityStringBuilder.Append('\n');
				currentPosition++;
				break;
			default:
				ULS.SendTraceTag(7357017u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Unescape failure. '' was followed by an illegal character '{0}'", c);
				entityStringBuilder.Append('\0');
				currentPosition++;
				break;
			}
		}
		else
		{
			ULS.SendTraceTag(7357018u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Unescape failed. '' cannot be the last character.");
		}
	}

	private static void Escape(StringBuilder sb, string s)
	{
		int num = 0;
		for (int num2 = s.IndexOfAny(s_rgcEscapeDelimiters); num2 != -1; num2 = s.IndexOfAny(s_rgcEscapeDelimiters, num))
		{
			sb.Append(s, num, num2 - num);
			switch (s[num2])
			{
			case ':':
				sb.Append("\\:");
				break;
			case '\\':
				sb.Append("\\\\");
				break;
			case '\r':
				sb.Append("\\r");
				break;
			case '\n':
				sb.Append("\\n");
				break;
			default:
				ULS.SendTraceTag(36316184u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "MetaInfoHandler.Escape has mismatch between s_rgcEscapeDelimiters and switch statement");
				sb.Append(s[num2]);
				break;
			}
			num = num2 + 1;
		}
		sb.Append(s, num, s.Length - num);
	}

	public void Add(MetaInfoProperty property)
	{
		if (property != null && !string.IsNullOrEmpty(property.Name))
		{
			m_MetaCollection.Add(property.Name, property);
		}
	}

	public override string ToString()
	{
		if (m_MetaCollection.Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (!SPKillSwitch.IsActivated(new Guid("{535cfd50-fb94-426b-8c43-0731310f8b15}"), "2/27/2018", "SNAP_EscapeMetaDict"))
		{
			foreach (MetaInfoProperty value in m_MetaCollection.Values)
			{
				Escape(stringBuilder, value.Name);
				stringBuilder.Append(':');
				stringBuilder.Append(ConvertTypeToChar(value.Type));
				stringBuilder.Append(ConvertAccessToChar(value.Access));
				stringBuilder.Append('|');
				Escape(stringBuilder, value.Value.ToString());
				stringBuilder.Append("\r\n");
			}
		}
		else
		{
			foreach (KeyValuePair<string, MetaInfoProperty> item in m_MetaCollection)
			{
				stringBuilder.Append(item.Value.TheString);
			}
		}
		return stringBuilder.ToString();
	}

	public Hashtable ToDictionary()
	{
		Hashtable hashtable = new Hashtable(m_MetaCollection.Count);
		foreach (KeyValuePair<string, MetaInfoProperty> item in m_MetaCollection)
		{
			hashtable.Add(item.Key, item.Value);
		}
		return hashtable;
	}

	public bool Contains(string key)
	{
		return m_MetaCollection.ContainsKey(key);
	}

	public void ScrubClean()
	{
		Remove("vti_author");
		Remove("vti_modifiedby");
	}

	public void Remove(string key)
	{
		if (Contains(key))
		{
			m_MetaCollection.Remove(key);
		}
	}

	public MetaInfoProperty GetObject(string key)
	{
		return this[key];
	}

	internal static MetaInfoValueType ConvertCharToType(char c)
	{
		return c switch
		{
			'I' => MetaInfoValueType.Integer, 
			'T' => MetaInfoValueType.Time, 
			'V' => MetaInfoValueType.StringVector, 
			'B' => MetaInfoValueType.Boolean, 
			'F' => MetaInfoValueType.FileSystemTime, 
			'U' => MetaInfoValueType.IntegerVector, 
			'D' => MetaInfoValueType.Double, 
			'L' => MetaInfoValueType.LongText, 
			'E' => MetaInfoValueType.Empty, 
			_ => MetaInfoValueType.String, 
		};
	}

	internal static char ConvertTypeToChar(MetaInfoValueType a)
	{
		return a switch
		{
			MetaInfoValueType.Integer => 'I', 
			MetaInfoValueType.Time => 'T', 
			MetaInfoValueType.StringVector => 'V', 
			MetaInfoValueType.Boolean => 'B', 
			MetaInfoValueType.FileSystemTime => 'F', 
			MetaInfoValueType.IntegerVector => 'U', 
			MetaInfoValueType.Double => 'D', 
			MetaInfoValueType.LongText => 'L', 
			MetaInfoValueType.Empty => 'E', 
			_ => 'S', 
		};
	}

	internal static MetaInfoValueType ConvertObjectTypeToMataInfoType(object value)
	{
		if (value is short || value is int || value is long)
		{
			return MetaInfoValueType.Integer;
		}
		if (value is DateTime)
		{
			return MetaInfoValueType.Time;
		}
		if (value is double)
		{
			return MetaInfoValueType.Double;
		}
		if (value is bool)
		{
			return MetaInfoValueType.Boolean;
		}
		return MetaInfoValueType.String;
	}

	internal static MetaInfoAccess ConvertCharToAccess(char c)
	{
		return c switch
		{
			'R' => MetaInfoAccess.ReadOnly, 
			'X' => MetaInfoAccess.NoAccess, 
			_ => MetaInfoAccess.ReadWrite, 
		};
	}

	internal static char ConvertAccessToChar(MetaInfoAccess a)
	{
		return a switch
		{
			MetaInfoAccess.ReadOnly => 'R', 
			MetaInfoAccess.NoAccess => 'X', 
			_ => 'W', 
		};
	}
}
