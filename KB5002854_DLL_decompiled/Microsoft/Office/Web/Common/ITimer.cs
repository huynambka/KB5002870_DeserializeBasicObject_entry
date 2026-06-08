using System;

namespace Microsoft.Office.Web.Common;

public interface ITimer : IDisposable
{
	void Change(int newDueTime, int newPeriod);
}
