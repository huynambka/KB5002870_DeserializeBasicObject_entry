namespace Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;

internal sealed class Request
{
	private readonly int requestNr;

	private readonly Operation operation;

	internal Request(Operation op, int requestNr)
	{
		operation = op;
		this.requestNr = requestNr;
	}

	internal Operation GetOperation()
	{
		return operation;
	}

	internal int GetSourceJsonEntryIndex()
	{
		return requestNr;
	}
}
