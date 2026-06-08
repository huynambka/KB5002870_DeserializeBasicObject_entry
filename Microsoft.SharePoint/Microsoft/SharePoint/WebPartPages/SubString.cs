using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F40 RID: 12096
	internal class SubString
	{
		// Token: 0x0601D575 RID: 120181 RVA: 0x00A0DE61 File Offset: 0x00A0C061
		internal SubString()
		{
			this.MakeNull();
		}

		// Token: 0x0601D576 RID: 120182 RVA: 0x00A0DE6F File Offset: 0x00A0C06F
		internal SubString(SubString s)
		{
			if (s == null)
			{
				return;
			}
			this._text = s._text;
			this._startIndex = s._startIndex;
			this._length = s._length;
		}

		// Token: 0x0601D577 RID: 120183 RVA: 0x00A0DE9F File Offset: 0x00A0C09F
		internal SubString(string s)
		{
			this._text = s;
			this._length = s.Length;
		}

		// Token: 0x0601D578 RID: 120184 RVA: 0x00A0DEBA File Offset: 0x00A0C0BA
		internal SubString(string s, int startIndex)
		{
			this._text = s;
			this._startIndex = startIndex;
			this._length = s.Length - startIndex;
		}

		// Token: 0x0601D579 RID: 120185 RVA: 0x00A0DEDE File Offset: 0x00A0C0DE
		internal SubString(string s, int startIndex, int length)
		{
			this._text = s;
			this._startIndex = startIndex;
			this._length = length - startIndex;
		}

		// Token: 0x1700976F RID: 38767
		// (get) Token: 0x0601D57A RID: 120186 RVA: 0x00A0DEFD File Offset: 0x00A0C0FD
		// (set) Token: 0x0601D57B RID: 120187 RVA: 0x00A0DF05 File Offset: 0x00A0C105
		internal int StartIndex
		{
			get
			{
				return this._startIndex;
			}
			set
			{
				this._startIndex = value;
			}
		}

		// Token: 0x17009770 RID: 38768
		// (get) Token: 0x0601D57C RID: 120188 RVA: 0x00A0DF0E File Offset: 0x00A0C10E
		// (set) Token: 0x0601D57D RID: 120189 RVA: 0x00A0DF16 File Offset: 0x00A0C116
		internal int Length
		{
			get
			{
				return this._length;
			}
			set
			{
				this._length = value;
			}
		}

		// Token: 0x0601D57E RID: 120190 RVA: 0x00A0DF1F File Offset: 0x00A0C11F
		public static SubString operator ++(SubString st)
		{
			if (st == null)
			{
				return st;
			}
			st._startIndex++;
			st._length--;
			return st;
		}

		// Token: 0x0601D57F RID: 120191 RVA: 0x00A0DF43 File Offset: 0x00A0C143
		internal static SubString Increment(SubString st)
		{
			SubString subString = st;
			st = SubString.op_Increment(subString);
			return subString;
		}

		// Token: 0x0601D580 RID: 120192 RVA: 0x00A0DF4E File Offset: 0x00A0C14E
		internal void MakeNull()
		{
			this._text = null;
			this.Length = 0;
			this._startIndex = 0;
		}

		// Token: 0x0601D581 RID: 120193 RVA: 0x00A0DF65 File Offset: 0x00A0C165
		internal char star()
		{
			if (this.Length > 0)
			{
				return this._text[this._startIndex];
			}
			return '\0';
		}

		// Token: 0x0601D582 RID: 120194 RVA: 0x00A0DF83 File Offset: 0x00A0C183
		internal string ProperSubstring()
		{
			return this._text.Substring(this._startIndex, this._length);
		}

		// Token: 0x0601D583 RID: 120195 RVA: 0x00A0DF9C File Offset: 0x00A0C19C
		internal void Assign(SubString st, int length)
		{
			if (st == null)
			{
				return;
			}
			this._text = st._text;
			this._startIndex = st.StartIndex;
			this.Length = length;
		}

		// Token: 0x17009771 RID: 38769
		internal char this[int index]
		{
			get
			{
				if (index >= this.Length)
				{
					return '\0';
				}
				return this._text[this._startIndex + index];
			}
		}

		// Token: 0x0601D585 RID: 120197 RVA: 0x00A0DFE1 File Offset: 0x00A0C1E1
		internal bool isEqual(string str)
		{
			return this.Length >= 1 && str != null && this.Length == str.Length && string.Compare(str, 0, this._text, this._startIndex, this.Length) == 0;
		}

		// Token: 0x0601D586 RID: 120198 RVA: 0x00A0E01D File Offset: 0x00A0C21D
		internal bool isEqual(string str, int length)
		{
			return this.Length >= 1 && string.Compare(str, 0, this._text, this._startIndex, length) == 0;
		}

		// Token: 0x0601D587 RID: 120199 RVA: 0x00A0E041 File Offset: 0x00A0C241
		internal SubString Copy()
		{
			return new SubString(this);
		}

		// Token: 0x0601D588 RID: 120200 RVA: 0x00A0E049 File Offset: 0x00A0C249
		internal static void AdvancePastWhitespace(SubString ptr)
		{
			if (ptr == null)
			{
				return;
			}
			while (ptr.star() != '\0' && SqlCharacter.isWhitespace(ptr.star()))
			{
				ptr = SubString.op_Increment(ptr);
			}
		}

		// Token: 0x040189C1 RID: 100801
		private string _text;

		// Token: 0x040189C2 RID: 100802
		private int _startIndex;

		// Token: 0x040189C3 RID: 100803
		private int _length;
	}
}
