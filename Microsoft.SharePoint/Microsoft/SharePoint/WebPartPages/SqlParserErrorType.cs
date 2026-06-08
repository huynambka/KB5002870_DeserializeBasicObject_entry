using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F42 RID: 12098
	internal enum SqlParserErrorType
	{
		// Token: 0x040189C7 RID: 100807
		NoError,
		// Token: 0x040189C8 RID: 100808
		UnrecognizedToken,
		// Token: 0x040189C9 RID: 100809
		UnterminatedString,
		// Token: 0x040189CA RID: 100810
		InternalInconsistency,
		// Token: 0x040189CB RID: 100811
		RightBracketExpected,
		// Token: 0x040189CC RID: 100812
		RightParenExpected,
		// Token: 0x040189CD RID: 100813
		ColonColonExpected,
		// Token: 0x040189CE RID: 100814
		NameOrWildCardExpected,
		// Token: 0x040189CF RID: 100815
		LeftBracketExpected,
		// Token: 0x040189D0 RID: 100816
		OtherError
	}
}
