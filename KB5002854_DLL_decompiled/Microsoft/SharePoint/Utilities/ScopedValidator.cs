using System;

namespace Microsoft.SharePoint.Utilities;

internal class ScopedValidator : IDisposable
{
	private IValidatable validatable;

	private bool disposed;

	public ScopedValidator(IValidatable validatable)
	{
		this.validatable = validatable;
		this.validatable.Validate();
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			validatable.Validate();
		}
	}
}
