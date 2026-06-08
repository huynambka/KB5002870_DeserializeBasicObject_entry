using System;
using System.Collections;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F45 RID: 12101
	internal class ParseContext
	{
		// Token: 0x0601D59A RID: 120218 RVA: 0x00A0EA04 File Offset: 0x00A0CC04
		internal ParseContext(SubString text)
		{
			this.tokStr = new TokenStr(text);
			this._errTok = TokenType.Null;
			this.parentDoc = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<root xmlns:ot=\"http://schemas.microsoft.com/frontpage/sqlparse/outputtag\"/>")))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				this.parentDoc.Load(xmlTextReader);
			}
			this.parentStack = new Stack();
			this.parentStack.Push(this.parentDoc.DocumentElement);
		}

		// Token: 0x17009775 RID: 38773
		// (get) Token: 0x0601D59B RID: 120219 RVA: 0x00A0EA98 File Offset: 0x00A0CC98
		// (set) Token: 0x0601D59C RID: 120220 RVA: 0x00A0EAA0 File Offset: 0x00A0CCA0
		internal TokenStr TokStr
		{
			get
			{
				return this.tokStr;
			}
			set
			{
				this.tokStr = value;
			}
		}

		// Token: 0x17009776 RID: 38774
		// (get) Token: 0x0601D59D RID: 120221 RVA: 0x00A0EAA9 File Offset: 0x00A0CCA9
		internal Stack ParentStack
		{
			get
			{
				return this.parentStack;
			}
		}

		// Token: 0x17009777 RID: 38775
		// (get) Token: 0x0601D59E RID: 120222 RVA: 0x00A0EAB1 File Offset: 0x00A0CCB1
		// (set) Token: 0x0601D59F RID: 120223 RVA: 0x00A0EAB9 File Offset: 0x00A0CCB9
		internal XmlDocument ParentDoc
		{
			get
			{
				return this.parentDoc;
			}
			set
			{
				this.parentDoc = value;
			}
		}

		// Token: 0x0601D5A0 RID: 120224 RVA: 0x00A0EAC2 File Offset: 0x00A0CCC2
		internal void logErrTokenExpected(TokenType tok)
		{
			this._errTok = tok;
		}

		// Token: 0x0601D5A1 RID: 120225 RVA: 0x00A0EACB File Offset: 0x00A0CCCB
		internal bool errorLogged()
		{
			return this._errTok != TokenType.Null;
		}

		// Token: 0x0601D5A2 RID: 120226 RVA: 0x00A0EAD9 File Offset: 0x00A0CCD9
		internal TokenType errorToken()
		{
			return this._errTok;
		}

		// Token: 0x040189D6 RID: 100822
		private TokenStr tokStr;

		// Token: 0x040189D7 RID: 100823
		private Stack parentStack;

		// Token: 0x040189D8 RID: 100824
		private XmlDocument parentDoc;

		// Token: 0x040189D9 RID: 100825
		private TokenType _errTok;
	}
}
