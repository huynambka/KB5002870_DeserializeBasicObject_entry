using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard
{
	// Token: 0x020034D5 RID: 13525
	internal interface ISimpleDateConverter
	{
		// Token: 0x0601F8A7 RID: 129191
		SimpleDate ConvertDateTime(DateTime date);

		// Token: 0x0601F8A8 RID: 129192
		DateTime ConvertSimpleDate(SimpleDate date);
	}
}
