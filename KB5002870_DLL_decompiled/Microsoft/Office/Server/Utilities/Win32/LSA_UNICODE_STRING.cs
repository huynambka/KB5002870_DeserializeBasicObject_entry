using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Utilities.Win32;

[StructLayout(LayoutKind.Sequential)]
internal class LSA_UNICODE_STRING
{
	public ushort Length;

	public ushort MaximumLength;

	[MarshalAs(UnmanagedType.LPWStr)]
	public string Buffer;

	public LSA_UNICODE_STRING()
		: this(string.Empty)
	{
	}

	public LSA_UNICODE_STRING(string buffer)
	{
		Buffer = buffer;
		if (buffer != null)
		{
			Length = checked((ushort)(Buffer.Length * 2));
			MaximumLength = Length;
		}
		else
		{
			Length = 0;
			MaximumLength = 0;
		}
	}

	public override string ToString()
	{
		return Buffer;
	}
}
