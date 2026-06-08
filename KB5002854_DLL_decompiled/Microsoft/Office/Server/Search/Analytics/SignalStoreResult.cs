using System.Collections.Generic;
using Microsoft.Office.Server.Search.Analytics.SignalStore;

namespace Microsoft.Office.Server.Search.Analytics;

public class SignalStoreResult
{
	internal List<SignalStoreCountResult> NumberOfInsertedSignals { get; private set; }

	public SignalStoreResult()
	{
		NumberOfInsertedSignals = new List<SignalStoreCountResult>();
	}
}
