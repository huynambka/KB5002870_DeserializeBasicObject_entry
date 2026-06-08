using System;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.BackEnd;

internal class AutoTimer : IDisposable
{
	private Stopwatch _sw;

	public AutoTimer(Stopwatch sw)
	{
		_sw = sw;
		_sw.Start();
	}

	public void Dispose()
	{
		_sw.Stop();
	}
}
