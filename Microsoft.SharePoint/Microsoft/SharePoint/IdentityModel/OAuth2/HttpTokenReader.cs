using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D41 RID: 7489
	internal sealed class HttpTokenReader
	{
		// Token: 0x06012898 RID: 75928 RVA: 0x0071B884 File Offset: 0x00719A84
		public HttpTokenReader(string content)
		{
			this._value = content;
			if (!string.IsNullOrEmpty(this._value))
			{
				this._index = 0;
				this._c = this._value[0];
			}
		}

		// Token: 0x06012899 RID: 75929 RVA: 0x0071B8BC File Offset: 0x00719ABC
		public void SkipLinearWhiteSpace(bool optional)
		{
			if (!this.EndOfContent)
			{
				if (this._c == '\r')
				{
					this.InternalMoveNext();
				}
				if (this._c == '\n')
				{
					this.InternalMoveNext();
				}
			}
			if (!optional)
			{
				this.ValidatePosition();
				if (this._c != ' ' && this._c != '\t')
				{
					throw new FormatException("Missing required whitespace.");
				}
				this.InternalMoveNext();
			}
			while ((!this.EndOfContent && this._c == ' ') || this._c == '\t')
			{
				this.InternalMoveNext();
			}
		}

		// Token: 0x0601289A RID: 75930 RVA: 0x0071B944 File Offset: 0x00719B44
		public void SkipChar(char c)
		{
			this.ValidatePosition();
			if (c != this._c)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, "The current character does not match the required value '{0}'.", new object[] { c }));
			}
			this.InternalMoveNext();
		}

		// Token: 0x0601289B RID: 75931 RVA: 0x0071B98C File Offset: 0x00719B8C
		public char PeekChar()
		{
			this.ValidatePosition();
			return this._c;
		}

		// Token: 0x0601289C RID: 75932 RVA: 0x0071B99C File Offset: 0x00719B9C
		public string ReadTokenOrQuotedString(bool optional)
		{
			if (optional)
			{
				if (this.EndOfContent || (this._c != '"' && this.IsSeparatorChar))
				{
					return string.Empty;
				}
			}
			else
			{
				this.ValidatePosition();
			}
			if (this._c == '"')
			{
				return this.ReadQuotedString();
			}
			return this.ReadToken();
		}

		// Token: 0x0601289D RID: 75933 RVA: 0x0071B9EC File Offset: 0x00719BEC
		public string ReadToken()
		{
			this.ValidatePosition();
			if (!this.IsTokenChar)
			{
				throw new FormatException("Missing required token.");
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this._c);
			this.InternalMoveNext();
			while (!this.EndOfContent && this.IsTokenChar)
			{
				stringBuilder.Append(this._c);
				this.InternalMoveNext();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601289E RID: 75934 RVA: 0x0071BA58 File Offset: 0x00719C58
		public string ReadQuotedString()
		{
			this.SkipChar('"');
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			while (!this.EndOfContent)
			{
				if (flag && this.IsChar)
				{
					stringBuilder.Append(this._c);
					flag = false;
				}
				else if (this._c == '\\')
				{
					flag = true;
				}
				else
				{
					if (!this.IsTextChar || this._c == '"')
					{
						break;
					}
					stringBuilder.Append(this._c);
				}
				this.InternalMoveNext();
			}
			this.SkipChar('"');
			return stringBuilder.ToString();
		}

		// Token: 0x17005A01 RID: 23041
		// (get) Token: 0x0601289F RID: 75935 RVA: 0x0071BADC File Offset: 0x00719CDC
		public bool EndOfContent
		{
			get
			{
				return this._value == null || this._index >= this._value.Length;
			}
		}

		// Token: 0x17005A02 RID: 23042
		// (get) Token: 0x060128A0 RID: 75936 RVA: 0x0071BB00 File Offset: 0x00719D00
		private bool IsSeparatorChar
		{
			get
			{
				return !this.EndOfContent && (this._c == '(' || this._c == ')' || this._c == '<' || this._c == '>' || this._c == '@' || this._c == ',' || this._c == ';' || this._c == ':' || this._c == '\\' || this._c == '"' || this._c == '/' || this._c == '[' || this._c == ']' || this._c == '?' || this._c == '=' || this._c == '{' || this._c == '}' || this._c == ' ' || this._c == '\t');
			}
		}

		// Token: 0x17005A03 RID: 23043
		// (get) Token: 0x060128A1 RID: 75937 RVA: 0x0071BBEC File Offset: 0x00719DEC
		private bool IsTokenChar
		{
			get
			{
				return !this.EndOfContent && this._c > '\u001f' && this._c < '\u007f' && !this.IsSeparatorChar;
			}
		}

		// Token: 0x17005A04 RID: 23044
		// (get) Token: 0x060128A2 RID: 75938 RVA: 0x0071BC15 File Offset: 0x00719E15
		private bool IsTextChar
		{
			get
			{
				return !this.EndOfContent && this._c > '\u001f' && this._c < 'Ā' && this._c != '\u007f';
			}
		}

		// Token: 0x17005A05 RID: 23045
		// (get) Token: 0x060128A3 RID: 75939 RVA: 0x0071BC45 File Offset: 0x00719E45
		private bool IsChar
		{
			get
			{
				return !this.EndOfContent && this._c >= '\0' && this._c <= '\u007f';
			}
		}

		// Token: 0x060128A4 RID: 75940 RVA: 0x0071BC67 File Offset: 0x00719E67
		private void ValidatePosition()
		{
			if (this.EndOfContent)
			{
				throw new FormatException("Unexpected end of content.");
			}
		}

		// Token: 0x060128A5 RID: 75941 RVA: 0x0071BC7C File Offset: 0x00719E7C
		private void InternalMoveNext()
		{
			if (this.EndOfContent)
			{
				throw new InvalidOperationException("Internal parser error.");
			}
			this._index++;
			if (!this.EndOfContent)
			{
				this._c = this._value[this._index];
				return;
			}
			this._c = '\0';
		}

		// Token: 0x0400C36C RID: 50028
		private string _value;

		// Token: 0x0400C36D RID: 50029
		private char _c;

		// Token: 0x0400C36E RID: 50030
		private int _index;
	}
}
