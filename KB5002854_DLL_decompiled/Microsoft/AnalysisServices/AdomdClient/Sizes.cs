using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class Sizes
{
	public int cbMaxToken;

	public int cbMaxSignature;

	public int cbBlockSize;

	public int cbSecurityTrailer;

	internal Sizes(IntPtr unmanagedAddress)
	{
		cbMaxToken = Marshal.ReadInt32(unmanagedAddress);
		cbMaxSignature = Marshal.ReadInt32(unmanagedAddress, 4);
		cbBlockSize = Marshal.ReadInt32(unmanagedAddress, 8);
		cbSecurityTrailer = Marshal.ReadInt32(unmanagedAddress, 12);
	}
}
