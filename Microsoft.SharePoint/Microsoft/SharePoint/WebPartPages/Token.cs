using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F41 RID: 12097
	internal class Token
	{
		// Token: 0x0601D589 RID: 120201 RVA: 0x00A0E06C File Offset: 0x00A0C26C
		internal Token()
		{
			this._ttype = TokenType.Null;
			this._str = new SubString();
		}

		// Token: 0x0601D58A RID: 120202 RVA: 0x00A0E086 File Offset: 0x00A0C286
		internal void Assign(Token rhs)
		{
			if (rhs == null || rhs._str == null)
			{
				return;
			}
			this._str = rhs._str.Copy();
			this._ttype = rhs.SqlTokenType;
		}

		// Token: 0x17009772 RID: 38770
		// (get) Token: 0x0601D58B RID: 120203 RVA: 0x00A0E0B1 File Offset: 0x00A0C2B1
		// (set) Token: 0x0601D58C RID: 120204 RVA: 0x00A0E0B9 File Offset: 0x00A0C2B9
		internal TokenType SqlTokenType
		{
			get
			{
				return this._ttype;
			}
			set
			{
				this._ttype = value;
			}
		}

		// Token: 0x17009773 RID: 38771
		// (get) Token: 0x0601D58D RID: 120205 RVA: 0x00A0E0C2 File Offset: 0x00A0C2C2
		// (set) Token: 0x0601D58E RID: 120206 RVA: 0x00A0E0CA File Offset: 0x00A0C2CA
		internal SubString Text
		{
			get
			{
				return this._str;
			}
			set
			{
				this._str = value;
			}
		}

		// Token: 0x040189C4 RID: 100804
		private SubString _str;

		// Token: 0x040189C5 RID: 100805
		private TokenType _ttype;
	}
}
