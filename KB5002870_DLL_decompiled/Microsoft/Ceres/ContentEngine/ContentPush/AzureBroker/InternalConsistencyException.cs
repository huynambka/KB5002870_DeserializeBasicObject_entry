namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class InternalConsistencyException : FailComponentException
{
	public InternalConsistencyException(string message)
		: base(message)
	{
	}
}
