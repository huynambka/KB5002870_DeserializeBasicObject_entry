using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D88 RID: 3464
	internal sealed class ParserStringWriter : StringWriter
	{
		// Token: 0x06009598 RID: 38296 RVA: 0x004025F4 File Offset: 0x004007F4
		public ParserStringWriter()
			: base(CultureInfo.CurrentCulture)
		{
		}

		// Token: 0x17002CF7 RID: 11511
		// (get) Token: 0x06009599 RID: 38297 RVA: 0x00402643 File Offset: 0x00400843
		public IDictionary<string, string> HiddenFields
		{
			get
			{
				return this._hiddenFields;
			}
		}

		// Token: 0x17002CF8 RID: 11512
		// (get) Token: 0x0600959A RID: 38298 RVA: 0x0040264B File Offset: 0x0040084B
		// (set) Token: 0x0600959B RID: 38299 RVA: 0x00402653 File Offset: 0x00400853
		public bool ParseWrites
		{
			get
			{
				return this._parseWrites;
			}
			set
			{
				this._parseWrites = value;
			}
		}

		// Token: 0x0600959C RID: 38300 RVA: 0x0040265C File Offset: 0x0040085C
		private void FlushPendingWrites()
		{
			if (this._pendingWrites.Count > 0)
			{
				foreach (string text in this._pendingWrites)
				{
					base.Write(text);
				}
				this._pendingWrites.Clear();
			}
		}

		// Token: 0x0600959D RID: 38301 RVA: 0x004026C8 File Offset: 0x004008C8
		private void ParseString(string s)
		{
			switch (this._parserState)
			{
			case ParserStringWriter.ParserState.Ready:
				if (s == "<input type=\"hidden\" name=\"" || s == "\r\n<input type=\"hidden\" name=\"")
				{
					this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldNameValue;
					this._pendingWrites.Add(s);
					return;
				}
				goto IL_027B;
			case ParserStringWriter.ParserState.ReadHiddenFieldNameValue:
				break;
			case ParserStringWriter.ParserState.ReadHiddenFieldIdAttribute:
				if (s == "\" id=\"")
				{
					this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldIdValue;
					this._pendingWrites.Add(s);
					this._secondTry = false;
					return;
				}
				if (this._secondTry)
				{
					this._parserState = ParserStringWriter.ParserState.Ready;
					goto IL_027B;
				}
				this._secondTry = true;
				break;
			case ParserStringWriter.ParserState.ReadHiddenFieldIdValue:
				goto IL_00C6;
			case ParserStringWriter.ParserState.ReadHiddenFieldValueAttribute:
				if (this._matchingHiddenFieldName == this._proposedHiddenFieldName && s == "\" value=\"")
				{
					this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldValueValue;
					this._pendingWrites.Add(s);
					this._secondTry = false;
					return;
				}
				if (this._matchingHiddenFieldName == this._proposedHiddenFieldName && s == "\" value=\"\" />")
				{
					this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldValueValue;
					this._secondTry = false;
					this._proposedHiddenFieldValue.Append("");
					this._pendingWrites.Clear();
					if (!this._hiddenFields.ContainsKey(this._proposedHiddenFieldName))
					{
						string text = SPEncode.HtmlDecode(this._proposedHiddenFieldValue.ToString());
						this._hiddenFields.Add(this._proposedHiddenFieldName, text);
					}
					this._proposedHiddenFieldName = string.Empty;
					this._matchingHiddenFieldName = string.Empty;
					this._proposedHiddenFieldValue = new StringBuilder();
					this._parserState = ParserStringWriter.ParserState.Ready;
					return;
				}
				if (!this._secondTry)
				{
					this._secondTry = true;
					goto IL_00C6;
				}
				this._parserState = ParserStringWriter.ParserState.Ready;
				goto IL_027B;
			case ParserStringWriter.ParserState.ReadHiddenFieldValueValue:
				if (s != "\" />")
				{
					this._proposedHiddenFieldValue.Append(s);
					return;
				}
				this._pendingWrites.Clear();
				if (!this._hiddenFields.ContainsKey(this._proposedHiddenFieldName))
				{
					string text2 = SPEncode.HtmlDecode(this._proposedHiddenFieldValue.ToString());
					this._hiddenFields.Add(this._proposedHiddenFieldName, text2);
				}
				this._proposedHiddenFieldName = string.Empty;
				this._matchingHiddenFieldName = string.Empty;
				this._proposedHiddenFieldValue = new StringBuilder();
				this._parserState = ParserStringWriter.ParserState.Ready;
				return;
			default:
				goto IL_027B;
			}
			this._proposedHiddenFieldName += s;
			this._pendingWrites.Add(s);
			this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldIdAttribute;
			return;
			IL_00C6:
			this._matchingHiddenFieldName += s;
			this._pendingWrites.Add(s);
			this._parserState = ParserStringWriter.ParserState.ReadHiddenFieldValueAttribute;
			return;
			IL_027B:
			this._secondTry = false;
			this.FlushPendingWrites();
			base.Write(s);
		}

		// Token: 0x0600959E RID: 38302 RVA: 0x00402964 File Offset: 0x00400B64
		public override void Write(string s)
		{
			if (!this.ParseWrites)
			{
				base.Write(s);
				return;
			}
			this.ParseString(s);
		}

		// Token: 0x0600959F RID: 38303 RVA: 0x0040297D File Offset: 0x00400B7D
		public override void Write(char c)
		{
			if (!this.ParseWrites)
			{
				base.Write(c);
				return;
			}
			this.ParseString(c.ToString());
		}

		// Token: 0x060095A0 RID: 38304 RVA: 0x0040299C File Offset: 0x00400B9C
		public override void WriteLine(string value)
		{
			if (!this.ParseWrites)
			{
				base.WriteLine(value);
				return;
			}
			this.ParseString(value);
			this.ParseString(this.NewLine);
		}

		// Token: 0x04005349 RID: 21321
		private bool _parseWrites;

		// Token: 0x0400534A RID: 21322
		private List<string> _pendingWrites = new List<string>();

		// Token: 0x0400534B RID: 21323
		private ParserStringWriter.ParserState _parserState;

		// Token: 0x0400534C RID: 21324
		private bool _secondTry;

		// Token: 0x0400534D RID: 21325
		private string _proposedHiddenFieldName = string.Empty;

		// Token: 0x0400534E RID: 21326
		private string _matchingHiddenFieldName = string.Empty;

		// Token: 0x0400534F RID: 21327
		private StringBuilder _proposedHiddenFieldValue = new StringBuilder();

		// Token: 0x04005350 RID: 21328
		private Dictionary<string, string> _hiddenFields = new Dictionary<string, string>();

		// Token: 0x02000D89 RID: 3465
		private enum ParserState
		{
			// Token: 0x04005352 RID: 21330
			Ready,
			// Token: 0x04005353 RID: 21331
			ReadHiddenFieldNameValue,
			// Token: 0x04005354 RID: 21332
			ReadHiddenFieldIdAttribute,
			// Token: 0x04005355 RID: 21333
			ReadHiddenFieldIdValue,
			// Token: 0x04005356 RID: 21334
			ReadHiddenFieldValueAttribute,
			// Token: 0x04005357 RID: 21335
			ReadHiddenFieldValueValue
		}
	}
}
