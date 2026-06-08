using System;

namespace Microsoft.Office.Audit.Common
{
	// Token: 0x02000282 RID: 642
	public interface IDisposableImpl : IDisposable
	{
		// Token: 0x06002035 RID: 8245
		IDisposable InternalGetDisposeTracker();

		// Token: 0x06002036 RID: 8246
		void InternalDispose(bool calledFromDispose);
	}
}
