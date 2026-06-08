using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

[ComVisible(true)]
[Guid("a6b9cf40-1f81-404d-9be2-3d967d704cfb")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface ILinkFile
{
	string Database
	{
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	string Description
	{
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	bool IsDelegationAllowed
	{
		[return: MarshalAs(UnmanagedType.VariantBool)]
		get;
	}

	bool IsInFarm
	{
		[return: MarshalAs(UnmanagedType.VariantBool)]
		get;
	}

	bool IsFileMalformed
	{
		[return: MarshalAs(UnmanagedType.VariantBool)]
		get;
	}

	string Server
	{
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}
}
