using System;
using System.Text;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F99 RID: 3993
	internal class CompatParserOutput
	{
		// Token: 0x0600A2BE RID: 41662 RVA: 0x0041DDBE File Offset: 0x0041BFBE
		internal CompatParserOutput(CompatibilityParser parser, int initialBuffer)
		{
			this._parser = parser;
			this._stringBuilder = new StringBuilder(initialBuffer);
		}

		// Token: 0x0600A2BF RID: 41663 RVA: 0x0041DDE8 File Offset: 0x0041BFE8
		internal void Write(CompatRecord compatRecord)
		{
			string text = compatRecord.GetText(this._parser);
			this.UpdateLineNumberInformation(text);
			this._stringBuilder.Append(text);
		}

		// Token: 0x0600A2C0 RID: 41664 RVA: 0x0041DE16 File Offset: 0x0041C016
		internal void Write(string text)
		{
			this.UpdateLineNumberInformation(text);
			this._stringBuilder.Append(text);
		}

		// Token: 0x17003194 RID: 12692
		// (get) Token: 0x0600A2C1 RID: 41665 RVA: 0x0041DE2C File Offset: 0x0041C02C
		internal int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17003195 RID: 12693
		// (get) Token: 0x0600A2C2 RID: 41666 RVA: 0x0041DE34 File Offset: 0x0041C034
		internal int LinePosition
		{
			get
			{
				return this._linePosition;
			}
		}

		// Token: 0x17003196 RID: 12694
		// (get) Token: 0x0600A2C3 RID: 41667 RVA: 0x0041DE3C File Offset: 0x0041C03C
		internal string Text
		{
			get
			{
				return this._stringBuilder.ToString();
			}
		}

		// Token: 0x0600A2C4 RID: 41668 RVA: 0x0041DE4C File Offset: 0x0041C04C
		private void UpdateLineNumberInformation(string text)
		{
			int num = -1;
			int num2 = 0;
			int length = text.Length;
			for (int i = 0; i < length; i++)
			{
				if (text[i] == '\n')
				{
					num = i;
					num2++;
				}
				else if (text[i] == '\r')
				{
					if (i + 1 < length && text[i + 1] == '\n')
					{
						i++;
					}
					num = i;
					num2++;
				}
			}
			if (num2 > 0)
			{
				this._lineNumber += num2;
				this._linePosition = length - num;
				return;
			}
			this._linePosition += length;
		}

		// Token: 0x04005D9A RID: 23962
		private StringBuilder _stringBuilder;

		// Token: 0x04005D9B RID: 23963
		private int _lineNumber = 1;

		// Token: 0x04005D9C RID: 23964
		private int _linePosition = 1;

		// Token: 0x04005D9D RID: 23965
		private CompatibilityParser _parser;
	}
}
