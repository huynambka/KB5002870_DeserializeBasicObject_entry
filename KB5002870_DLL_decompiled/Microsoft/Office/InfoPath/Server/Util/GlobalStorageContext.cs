using System;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class GlobalStorageContext : IDisposable
{
	internal GlobalStorageContext(string formId)
	{
		GlobalStorage.Enter(formId);
	}

	void IDisposable.Dispose()
	{
		GlobalStorage.Leave();
	}
}
