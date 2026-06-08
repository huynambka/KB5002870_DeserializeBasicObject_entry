using System;

namespace Microsoft.SharePoint.Utilities.ThemingParser
{
	// Token: 0x02002CAE RID: 11438
	internal interface IColorScan
	{
		// Token: 0x0601BBF7 RID: 113655
		void SetSource(string source, int offset);

		// Token: 0x0601BBF8 RID: 113656
		int GetNext(ref int state, out int start, out int end);
	}
}
