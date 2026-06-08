using System;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class FailComponentException : Exception
{
	public FailComponentException(string message)
		: base(message)
	{
	}
}
