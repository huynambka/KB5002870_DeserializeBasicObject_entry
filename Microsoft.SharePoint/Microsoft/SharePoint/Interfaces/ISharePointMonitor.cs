using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC6 RID: 7110
	internal interface ISharePointMonitor : IDisposable
	{
		// Token: 0x06011A12 RID: 72210
		void Success(Dictionary<string, object> properties = null);

		// Token: 0x06011A13 RID: 72211
		void ExpectedFailure(uint tag, string message, Dictionary<string, object> properties = null);

		// Token: 0x06011A14 RID: 72212
		void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null);

		// Token: 0x06011A15 RID: 72213
		void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null);

		// Token: 0x06011A16 RID: 72214
		void WriteUsageTag(uint tag, string devCommentIgnored, Dictionary<string, object> props);
	}
}
