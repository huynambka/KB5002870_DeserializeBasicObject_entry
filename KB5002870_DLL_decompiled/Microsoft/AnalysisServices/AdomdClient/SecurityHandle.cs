using System;

namespace Microsoft.AnalysisServices.AdomdClient;

internal struct SecurityHandle
{
	public IntPtr Lower;

	public IntPtr Upper;

	internal bool Initialized
	{
		get
		{
			if (Lower.ToInt64() == -1)
			{
				return Upper.ToInt64() != -1;
			}
			return true;
		}
	}

	internal void Reset()
	{
		Lower = new IntPtr(-1);
		Upper = new IntPtr(-1);
	}
}
