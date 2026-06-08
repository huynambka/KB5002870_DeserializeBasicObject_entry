using System;
using System.Globalization;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C18 RID: 7192
	public interface IFilterExpressionUtility
	{
		// Token: 0x170056F5 RID: 22261
		// (get) Token: 0x06011D5B RID: 73051
		GridField GridField { get; }

		// Token: 0x170056F6 RID: 22262
		// (get) Token: 0x06011D5C RID: 73052
		CultureInfo LocaleCulture { get; }
	}
}
