using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class StreamSizes
{
	public int cbHeader { get; private set; }

	public int cbTrailer { get; private set; }

	public int cbMaxMessage { get; private set; }

	public int cBuffers { get; private set; }

	public int cbBlockSz { get; private set; }

	internal StreamSizes(IntPtr unmanagedAddress)
	{
		int num = 0;
		num = Marshal.ReadInt32(unmanagedAddress, 0);
		cbHeader = num;
		num = Marshal.ReadInt32(unmanagedAddress, 4);
		cbTrailer = num;
		num = Marshal.ReadInt32(unmanagedAddress, 8);
		cbMaxMessage = num;
		num = Marshal.ReadInt32(unmanagedAddress, 12);
		cBuffers = num;
		num = Marshal.ReadInt32(unmanagedAddress, 16);
		cbBlockSz = num;
	}
}
