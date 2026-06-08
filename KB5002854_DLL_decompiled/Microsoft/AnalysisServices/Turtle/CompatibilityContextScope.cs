using System;

namespace Microsoft.AnalysisServices.Turtle;

public sealed class CompatibilityContextScope : IDisposable
{
	private CompatibilityContext currentContext;

	private bool isDisposed;

	public CompatibilityContextScope(CompatibilityContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		currentContext = CompatibilityContext.Current;
		CompatibilityContext.Current = context;
	}

	~CompatibilityContextScope()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		if (isDisposed)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (!isDisposed)
		{
			CompatibilityContext.Current = currentContext;
			isDisposed = true;
		}
	}
}
