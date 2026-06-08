using System;

namespace Microsoft.Xslt
{
	// Token: 0x02002F52 RID: 12114
	internal static class Token
	{
		// Token: 0x0601D5D9 RID: 120281 RVA: 0x00A10CA5 File Offset: 0x00A0EEA5
		public static int CreateToken(TokenType tokenType, int tokenNumber)
		{
			if ((tokenNumber & -1073741824) != 0)
			{
				throw new ArgumentOutOfRangeException("tokenNumber");
			}
			return (int)(((int)tokenType << 30) | (TokenType)tokenNumber);
		}

		// Token: 0x0601D5DA RID: 120282 RVA: 0x00A10CC1 File Offset: 0x00A0EEC1
		public static int GetNumber(int token)
		{
			return token & 1073741823;
		}

		// Token: 0x0601D5DB RID: 120283 RVA: 0x00A10CCA File Offset: 0x00A0EECA
		public static TokenType GetType(int token)
		{
			return (TokenType)((uint)token >> 30);
		}

		// Token: 0x0601D5DC RID: 120284 RVA: 0x00A10CD0 File Offset: 0x00A0EED0
		public static int Encode(int token)
		{
			return (token << 2) | (int)((uint)token >> 30);
		}

		// Token: 0x0601D5DD RID: 120285 RVA: 0x00A10CDA File Offset: 0x00A0EEDA
		public static int Decode(int encodedToken)
		{
			return (int)(((uint)encodedToken >> 2) | (uint)((uint)encodedToken << 30));
		}

		// Token: 0x04018A01 RID: 100865
		private const int TokenTypeMask = -1073741824;

		// Token: 0x04018A02 RID: 100866
		private const int TokenNumberMask = 1073741823;
	}
}
