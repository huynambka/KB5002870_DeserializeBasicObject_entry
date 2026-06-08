using System;

namespace Microsoft.Office.Web.Common;

public interface IExclusiveLockProvider
{
	IDisposable GetLock();
}
