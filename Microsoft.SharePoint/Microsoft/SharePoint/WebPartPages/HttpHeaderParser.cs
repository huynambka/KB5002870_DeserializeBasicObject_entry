using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F86 RID: 12166
	internal class HttpHeaderParser
	{
		// Token: 0x0601D7DC RID: 120796 RVA: 0x00A277C9 File Offset: 0x00A259C9
		internal HttpHeaderParser(string header)
		{
			if (header == null)
			{
				this._header = string.Empty;
			}
			else
			{
				this._header = header;
			}
			this._nameStartOffset = -1;
			this._valueStartOffset = -1;
		}

		// Token: 0x0601D7DD RID: 120797 RVA: 0x00A277F8 File Offset: 0x00A259F8
		internal bool Next()
		{
			this._nameStartOffset = -1;
			this._valueStartOffset = -1;
			if (this._nextTokenOffset < 0)
			{
				return false;
			}
			this._nextTokenOffset = HttpHeaderParser.SkipWhiteSpace(this._header, this._nextTokenOffset);
			this._nameStartOffset = this._nextTokenOffset;
			this._nextTokenOffset = HttpHeaderParser.ReadTokenName(this._header, this._nextTokenOffset, true);
			this._nameLength = this._nextTokenOffset - this._nameStartOffset;
			this._nextTokenOffset = HttpHeaderParser.SkipWhiteSpace(this._header, this._nextTokenOffset);
			bool flag;
			this._nextTokenOffset = HttpHeaderParser.SkipSeparatorChar(this._header, this._nextTokenOffset, true, out flag);
			if (flag)
			{
				this._nextTokenOffset = HttpHeaderParser.SkipWhiteSpace(this._header, this._nextTokenOffset);
				this._valueStartOffset = this._nextTokenOffset;
				this._nextTokenOffset = HttpHeaderParser.ReadTokenName(this._header, this._nextTokenOffset, false);
				this._valueLength = this._nextTokenOffset - this._valueStartOffset;
				this._nextTokenOffset = HttpHeaderParser.SkipWhiteSpace(this._header, this._nextTokenOffset);
				this._nextTokenOffset = HttpHeaderParser.SkipSeparatorChar(this._header, this._nextTokenOffset, false, out flag);
			}
			return this._nameStartOffset >= 0;
		}

		// Token: 0x170097C7 RID: 38855
		// (get) Token: 0x0601D7DE RID: 120798 RVA: 0x00A2792B File Offset: 0x00A25B2B
		internal string Name
		{
			get
			{
				if (this._nameStartOffset >= 0)
				{
					return this._header.Substring(this._nameStartOffset, this._nameLength);
				}
				return null;
			}
		}

		// Token: 0x170097C8 RID: 38856
		// (get) Token: 0x0601D7DF RID: 120799 RVA: 0x00A2794F File Offset: 0x00A25B4F
		internal string Value
		{
			get
			{
				if (this._valueStartOffset >= 0)
				{
					return this._header.Substring(this._valueStartOffset, this._valueLength);
				}
				return null;
			}
		}

		// Token: 0x0601D7E0 RID: 120800 RVA: 0x00A27974 File Offset: 0x00A25B74
		private static int SkipSeparatorChar(string tokenString, int startOffset, bool valueSeparatorAllowed, out bool valueSeparator)
		{
			valueSeparator = false;
			if (startOffset < 0 || startOffset >= tokenString.Length)
			{
				return -1;
			}
			char c = tokenString[startOffset];
			int num;
			if (valueSeparatorAllowed && '=' == c)
			{
				valueSeparator = true;
				num = startOffset + 1;
			}
			else if (';' == c)
			{
				num = startOffset + 1;
			}
			else
			{
				num = -1;
			}
			if (num >= tokenString.Length)
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x0601D7E1 RID: 120801 RVA: 0x00A279C8 File Offset: 0x00A25BC8
		private static int SkipWhiteSpace(string tokenString, int startOffset)
		{
			if (startOffset < 0 || startOffset >= tokenString.Length)
			{
				return -1;
			}
			int length = tokenString.Length;
			int i = startOffset;
			int num = -1;
			while (i < length)
			{
				char c = tokenString[i];
				if (!char.IsWhiteSpace(c))
				{
					num = i;
					break;
				}
				i++;
			}
			return num;
		}

		// Token: 0x0601D7E2 RID: 120802 RVA: 0x00A27A10 File Offset: 0x00A25C10
		private static int ReadTokenName(string tokenString, int startOffset, bool checkEquals)
		{
			if (startOffset < 0 || startOffset >= tokenString.Length)
			{
				return -1;
			}
			int length = tokenString.Length;
			int i;
			for (i = startOffset; i < length; i++)
			{
				char c = tokenString[i];
				if ((checkEquals && '=' == c) || ';' == c || char.IsWhiteSpace(c))
				{
					break;
				}
			}
			return i;
		}

		// Token: 0x04018B24 RID: 101156
		private int _nextTokenOffset;

		// Token: 0x04018B25 RID: 101157
		private int _nameStartOffset;

		// Token: 0x04018B26 RID: 101158
		private int _nameLength;

		// Token: 0x04018B27 RID: 101159
		private int _valueStartOffset;

		// Token: 0x04018B28 RID: 101160
		private int _valueLength;

		// Token: 0x04018B29 RID: 101161
		private string _header;
	}
}
