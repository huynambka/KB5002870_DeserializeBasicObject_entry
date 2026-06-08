namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal sealed class SignalsToSignalStoreResult
{
	public int NumberOfSignalsSuccessful { get; set; }

	public int NumberOfSignalsFailed { get; set; }

	public int NumberOfEntriesFilteredOut { get; set; }

	public static SignalsToSignalStoreResult operator +(SignalsToSignalStoreResult c1, SignalsToSignalStoreResult c2)
	{
		SignalsToSignalStoreResult signalsToSignalStoreResult = new SignalsToSignalStoreResult();
		signalsToSignalStoreResult.NumberOfSignalsSuccessful = c1.NumberOfSignalsSuccessful + c2.NumberOfSignalsSuccessful;
		signalsToSignalStoreResult.NumberOfSignalsFailed = c1.NumberOfSignalsFailed + c2.NumberOfSignalsFailed;
		signalsToSignalStoreResult.NumberOfEntriesFilteredOut = c1.NumberOfEntriesFilteredOut + c2.NumberOfEntriesFilteredOut;
		return signalsToSignalStoreResult;
	}
}
