using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B3 RID: 6067
	internal class MetaInfoHandler
	{
		// Token: 0x0600FC12 RID: 64530 RVA: 0x00633DC8 File Offset: 0x00631FC8
		public MetaInfoHandler()
		{
			this.m_MetaCollection = new Dictionary<string, MetaInfoProperty>();
		}

		// Token: 0x0600FC13 RID: 64531 RVA: 0x00633DDB File Offset: 0x00631FDB
		public MetaInfoHandler(object propertyArray)
			: this()
		{
			this.Parse((byte[])propertyArray);
		}

		// Token: 0x17004D7F RID: 19839
		// (get) Token: 0x0600FC14 RID: 64532 RVA: 0x00633DEF File Offset: 0x00631FEF
		internal Dictionary<string, MetaInfoProperty> MetaCollection
		{
			get
			{
				return this.m_MetaCollection;
			}
		}

		// Token: 0x0600FC15 RID: 64533 RVA: 0x00633DF8 File Offset: 0x00631FF8
		public void Parse(byte[] propertyBytes)
		{
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			char[] chars = utf8Encoding.GetChars(propertyBytes);
			int i = 0;
			int num = chars.Length;
			while (i < num)
			{
				MetaInfoProperty metaInfoProperty = new MetaInfoProperty();
				metaInfoProperty.Name = MetaInfoHandler.GetPropertyName(chars, num, ref i);
				i++;
				if (metaInfoProperty.Name.Length > 0)
				{
					MetaInfoHandler.SetMetaInfoTypeAndAccess(chars, ref i, ref metaInfoProperty);
					metaInfoProperty.Value = this.GetPropertyValue(chars, ref i);
					if (metaInfoProperty.Value != null)
					{
						this.m_MetaCollection.Add(metaInfoProperty.Name, metaInfoProperty);
					}
				}
			}
		}

		// Token: 0x0600FC16 RID: 64534 RVA: 0x00633E80 File Offset: 0x00632080
		private static void SetMetaInfoTypeAndAccess(char[] propertyChars, ref int currentPosition, ref MetaInfoProperty metaInfo)
		{
			metaInfo.Type = MetaInfoValueType.Empty;
			metaInfo.Access = MetaInfoAccess.ReadWrite;
			if (currentPosition + 2 < propertyChars.Length)
			{
				if (propertyChars[currentPosition + 2] != '|')
				{
					ULS.SendTraceTag(7357013U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "SetMetaInfoTypeAndAccess hit an unexpected legacy case with no access and type.");
					return;
				}
				metaInfo.Type = MetaInfoHandler.ConvertCharToType(propertyChars[currentPosition++]);
				metaInfo.Access = MetaInfoHandler.ConvertCharToAccess(propertyChars[currentPosition++]);
				if (propertyChars[currentPosition++] != '|')
				{
					ULS.SendTraceTag(7357014U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "SetMetaInfoTypeAndAccess failed. '|' expected but found '{0}'", new object[] { propertyChars[currentPosition - 1] });
				}
			}
		}

		// Token: 0x0600FC17 RID: 64535 RVA: 0x00633F34 File Offset: 0x00632134
		private static string GetPropertyName(char[] propertyChars, int end, ref int currentPosition)
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (currentPosition < end)
			{
				char c = propertyChars[currentPosition];
				if (c == ':')
				{
					break;
				}
				if (c == '\\')
				{
					MetaInfoHandler.Unescape(propertyChars, end, ref stringBuilder, ref currentPosition);
				}
				else
				{
					stringBuilder.Append(c);
				}
				currentPosition++;
			}
			ULS.SendTraceTag(7357015U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "GetPropertyName successful. Found property with length : {0}", new object[] { stringBuilder.Length });
			return stringBuilder.ToString();
		}

		// Token: 0x0600FC18 RID: 64536 RVA: 0x00633FAC File Offset: 0x006321AC
		private string GetPropertyValue(char[] propertyChars, ref int currentPosition)
		{
			string text = null;
			StringBuilder stringBuilder = new StringBuilder();
			int num = propertyChars.Length;
			if (currentPosition < num)
			{
				while (currentPosition < num)
				{
					char c = propertyChars[currentPosition];
					if (MetaInfoHandler.FindAndSkipEOL(propertyChars, num, c, ref currentPosition))
					{
						break;
					}
					if (c == '\\')
					{
						MetaInfoHandler.Unescape(propertyChars, num, ref stringBuilder, ref currentPosition);
					}
					else
					{
						stringBuilder.Append(c);
					}
					currentPosition++;
				}
				if (stringBuilder.Length > 0)
				{
					text = stringBuilder.ToString();
					ULS.SendTraceTag(7357016U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Found property with value : {0}", new object[] { text });
				}
			}
			return text;
		}

		// Token: 0x0600FC19 RID: 64537 RVA: 0x00634036 File Offset: 0x00632236
		private static bool FindAndSkipEOL(char[] propertyChars, int end, char currentChar, ref int currentPosition)
		{
			if (currentChar != '\r')
			{
				if (currentChar != '\n')
				{
					return false;
				}
			}
			while (currentPosition < end && (propertyChars[currentPosition] == '\r' || propertyChars[currentPosition] == '\n'))
			{
				currentPosition++;
			}
			return true;
		}

		// Token: 0x0600FC1A RID: 64538 RVA: 0x00634064 File Offset: 0x00632264
		private static void Unescape(char[] propertyChars, int end, ref StringBuilder entityStringBuilder, ref int currentPosition)
		{
			if (currentPosition + 1 >= end)
			{
				ULS.SendTraceTag(7357018U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Unescape failed. '' cannot be the last character.");
				return;
			}
			char c = propertyChars[currentPosition + 1];
			if (c == '\\' || c == ':')
			{
				entityStringBuilder.Append(c);
				currentPosition++;
				return;
			}
			if (c == 'r')
			{
				entityStringBuilder.Append('\r');
				currentPosition++;
				return;
			}
			if (c == 'n')
			{
				entityStringBuilder.Append('\n');
				currentPosition++;
				return;
			}
			ULS.SendTraceTag(7357017U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Unescape failure. '' was followed by an illegal character '{0}'", new object[] { c });
			entityStringBuilder.Append('\0');
			currentPosition++;
		}

		// Token: 0x0600FC1B RID: 64539 RVA: 0x0063411C File Offset: 0x0063231C
		private static void Escape(StringBuilder sb, string s)
		{
			int num = 0;
			int num2 = s.IndexOfAny(MetaInfoHandler.s_rgcEscapeDelimiters);
			while (num2 != -1)
			{
				sb.Append(s, num, num2 - num);
				char c = s[num2];
				if (c <= '\r')
				{
					if (c != '\n')
					{
						if (c != '\r')
						{
							goto IL_007C;
						}
						sb.Append("\\r");
					}
					else
					{
						sb.Append("\\n");
					}
				}
				else if (c != ':')
				{
					if (c != '\\')
					{
						goto IL_007C;
					}
					sb.Append("\\\\");
				}
				else
				{
					sb.Append("\\:");
				}
				IL_00A0:
				num = num2 + 1;
				num2 = s.IndexOfAny(MetaInfoHandler.s_rgcEscapeDelimiters, num);
				continue;
				IL_007C:
				ULS.SendTraceTag(36316184U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "MetaInfoHandler.Escape has mismatch between s_rgcEscapeDelimiters and switch statement");
				sb.Append(s[num2]);
				goto IL_00A0;
			}
			sb.Append(s, num, s.Length - num);
		}

		// Token: 0x0600FC1C RID: 64540 RVA: 0x006341F2 File Offset: 0x006323F2
		public void Add(MetaInfoProperty property)
		{
			if (property == null || string.IsNullOrEmpty(property.Name))
			{
				return;
			}
			this.m_MetaCollection.Add(property.Name, property);
		}

		// Token: 0x0600FC1D RID: 64541 RVA: 0x00634218 File Offset: 0x00632418
		public override string ToString()
		{
			if (this.m_MetaCollection.Count == 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (!SPKillSwitch.IsActivated(new Guid("{535cfd50-fb94-426b-8c43-0731310f8b15}"), "2/27/2018", "SNAP_EscapeMetaDict"))
			{
				using (Dictionary<string, MetaInfoProperty>.ValueCollection.Enumerator enumerator = this.m_MetaCollection.Values.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MetaInfoProperty metaInfoProperty = enumerator.Current;
						MetaInfoHandler.Escape(stringBuilder, metaInfoProperty.Name);
						stringBuilder.Append(':');
						stringBuilder.Append(MetaInfoHandler.ConvertTypeToChar(metaInfoProperty.Type));
						stringBuilder.Append(MetaInfoHandler.ConvertAccessToChar(metaInfoProperty.Access));
						stringBuilder.Append('|');
						MetaInfoHandler.Escape(stringBuilder, metaInfoProperty.Value.ToString());
						stringBuilder.Append("\r\n");
					}
					goto IL_010D;
				}
			}
			foreach (KeyValuePair<string, MetaInfoProperty> keyValuePair in this.m_MetaCollection)
			{
				stringBuilder.Append(keyValuePair.Value.TheString);
			}
			IL_010D:
			return stringBuilder.ToString();
		}

		// Token: 0x0600FC1E RID: 64542 RVA: 0x00634354 File Offset: 0x00632554
		public Hashtable ToDictionary()
		{
			Hashtable hashtable = new Hashtable(this.m_MetaCollection.Count);
			foreach (KeyValuePair<string, MetaInfoProperty> keyValuePair in this.m_MetaCollection)
			{
				hashtable.Add(keyValuePair.Key, keyValuePair.Value);
			}
			return hashtable;
		}

		// Token: 0x0600FC1F RID: 64543 RVA: 0x006343C8 File Offset: 0x006325C8
		public bool Contains(string key)
		{
			return this.m_MetaCollection.ContainsKey(key);
		}

		// Token: 0x0600FC20 RID: 64544 RVA: 0x006343E3 File Offset: 0x006325E3
		public void ScrubClean()
		{
			this.Remove("vti_author");
			this.Remove("vti_modifiedby");
		}

		// Token: 0x0600FC21 RID: 64545 RVA: 0x006343FB File Offset: 0x006325FB
		public void Remove(string key)
		{
			if (this.Contains(key))
			{
				this.m_MetaCollection.Remove(key);
			}
		}

		// Token: 0x0600FC22 RID: 64546 RVA: 0x00634413 File Offset: 0x00632613
		public MetaInfoProperty GetObject(string key)
		{
			return this[key];
		}

		// Token: 0x17004D80 RID: 19840
		public MetaInfoProperty this[string key]
		{
			get
			{
				if (!this.Contains(key))
				{
					return null;
				}
				return this.m_MetaCollection[key];
			}
		}

		// Token: 0x0600FC24 RID: 64548 RVA: 0x00634438 File Offset: 0x00632638
		internal static MetaInfoValueType ConvertCharToType(char c)
		{
			switch (c)
			{
			case 'B':
				return MetaInfoValueType.Boolean;
			case 'C':
			case 'G':
			case 'H':
			case 'J':
			case 'K':
				break;
			case 'D':
				return MetaInfoValueType.Double;
			case 'E':
				return MetaInfoValueType.Empty;
			case 'F':
				return MetaInfoValueType.FileSystemTime;
			case 'I':
				return MetaInfoValueType.Integer;
			case 'L':
				return MetaInfoValueType.LongText;
			default:
				switch (c)
				{
				case 'T':
					return MetaInfoValueType.Time;
				case 'U':
					return MetaInfoValueType.IntegerVector;
				case 'V':
					return MetaInfoValueType.StringVector;
				}
				break;
			}
			return MetaInfoValueType.String;
		}

		// Token: 0x0600FC25 RID: 64549 RVA: 0x006344AC File Offset: 0x006326AC
		internal static char ConvertTypeToChar(MetaInfoValueType a)
		{
			switch (a)
			{
			case MetaInfoValueType.Integer:
				return 'I';
			case MetaInfoValueType.Time:
				return 'T';
			case MetaInfoValueType.StringVector:
				return 'V';
			case MetaInfoValueType.Boolean:
				return 'B';
			case MetaInfoValueType.FileSystemTime:
				return 'F';
			case MetaInfoValueType.IntegerVector:
				return 'U';
			case MetaInfoValueType.Double:
				return 'D';
			case MetaInfoValueType.LongText:
				return 'L';
			case MetaInfoValueType.Empty:
				return 'E';
			}
			return 'S';
		}

		// Token: 0x0600FC26 RID: 64550 RVA: 0x0063450A File Offset: 0x0063270A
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

		// Token: 0x0600FC27 RID: 64551 RVA: 0x00634548 File Offset: 0x00632748
		internal static MetaInfoAccess ConvertCharToAccess(char c)
		{
			if (c != 'R')
			{
				switch (c)
				{
				case 'X':
					return MetaInfoAccess.NoAccess;
				}
				return MetaInfoAccess.ReadWrite;
			}
			return MetaInfoAccess.ReadOnly;
		}

		// Token: 0x0600FC28 RID: 64552 RVA: 0x00634574 File Offset: 0x00632774
		internal static char ConvertAccessToChar(MetaInfoAccess a)
		{
			switch (a)
			{
			case MetaInfoAccess.ReadOnly:
				return 'R';
			case MetaInfoAccess.NoAccess:
				return 'X';
			}
			return 'W';
		}

		// Token: 0x04009B85 RID: 39813
		private Dictionary<string, MetaInfoProperty> m_MetaCollection;

		// Token: 0x04009B86 RID: 39814
		private static char[] s_rgcEscapeDelimiters = new char[] { ':', '\\', '\r', '\n' };
	}
}
