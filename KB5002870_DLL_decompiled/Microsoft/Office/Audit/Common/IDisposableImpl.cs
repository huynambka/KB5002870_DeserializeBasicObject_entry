using System;

namespace Microsoft.Office.Audit.Common;

public interface IDisposableImpl : IDisposable
{
	IDisposable InternalGetDisposeTracker();

	void InternalDispose(bool calledFromDispose);
}
