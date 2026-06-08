using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Classification;

public sealed class DisposableList<T> : List<T>, IDisposable where T : IDisposable
{
	private bool isDisposed;

	~DisposableList()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (isDisposed)
		{
			return;
		}
		if (isDisposing)
		{
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Dispose();
			}
		}
		isDisposed = true;
	}
}
