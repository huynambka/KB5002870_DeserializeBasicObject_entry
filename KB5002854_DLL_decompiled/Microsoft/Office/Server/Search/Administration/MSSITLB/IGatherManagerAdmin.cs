using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-0138-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface IGatherManagerAdmin
{
	[DispId(1610743808)]
	IGatherApplications GatherApplications
	{
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743809)]
	string DefaultApplicationsPath
	{
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(1610743811)]
	int PerformanceLevel
	{
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743813)]
	string UserAgent
	{
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(1610743813)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(1610743815)]
	string From
	{
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
		[DispId(1610743815)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(1610743817)]
	string InstallationPath
	{
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743818)]
	string DataPath
	{
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743819)]
	IGatherSiteHits Servers
	{
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743820)]
	int ConnectTimeout
	{
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743822)]
	int DataTimeout
	{
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743824)]
	int RetryLimit
	{
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743826)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SaveConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743827)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void LoadConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743828)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SaveApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743829)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void LoadApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743830)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SaveProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743831)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void LoadProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743832)]
	string DefaultAccountName
	{
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743833)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetDefaultAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743834)]
	string DefaultPluginAccountName
	{
		[DispId(1610743834)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743835)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetDefaultPluginAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743836)]
	short UseProxy
	{
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743837)]
	bool LocalByPassProxy
	{
		[DispId(1610743837)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743838)]
	string ProxyName
	{
		[DispId(1610743838)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743839)]
	int PortNumber
	{
		[DispId(1610743839)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743840)]
	string ByPassList
	{
		[DispId(1610743840)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743841)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetProxy([In] short lUseProxy, [In] bool lLocalByPassProxy, [In] int lPortNumber, [In][MarshalAs(UnmanagedType.BStr)] string bstrProxyName, [In][MarshalAs(UnmanagedType.BStr)] string bstrByPassList, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743842)]
	ISearchAccessList AccessList
	{
		[DispId(1610743842)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743843)]
	bool IgnoreCertCNError
	{
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}
}
