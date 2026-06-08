using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("0FF1CE16-0035-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
public class CEGatheringManagerClass : IGatherManagerAdmin, CEGatheringManager, ISupportErrorInfo
{
	[DispId(1610743808)]
	public virtual extern IGatherApplications GatherApplications
	{
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743809)]
	public virtual extern string DefaultApplicationsPath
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
	public virtual extern int PerformanceLevel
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
	public virtual extern string UserAgent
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
	public virtual extern string From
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
	public virtual extern string InstallationPath
	{
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743818)]
	public virtual extern string DataPath
	{
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743819)]
	public virtual extern IGatherSiteHits Servers
	{
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743820)]
	public virtual extern int ConnectTimeout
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
	public virtual extern int DataTimeout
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
	public virtual extern int RetryLimit
	{
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743832)]
	public virtual extern string DefaultAccountName
	{
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743834)]
	public virtual extern string DefaultPluginAccountName
	{
		[DispId(1610743834)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743836)]
	public virtual extern short UseProxy
	{
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743837)]
	public virtual extern bool LocalByPassProxy
	{
		[DispId(1610743837)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743838)]
	public virtual extern string ProxyName
	{
		[DispId(1610743838)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743839)]
	public virtual extern int PortNumber
	{
		[DispId(1610743839)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743840)]
	public virtual extern string ByPassList
	{
		[DispId(1610743840)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743842)]
	public virtual extern ISearchAccessList AccessList
	{
		[DispId(1610743842)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743843)]
	public virtual extern bool IgnoreCertCNError
	{
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610743826)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SaveConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743827)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void LoadConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743828)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SaveApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743829)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void LoadApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743830)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SaveProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743831)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void LoadProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743833)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SetDefaultAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743835)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SetDefaultPluginAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743841)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void SetProxy([In] short lUseProxy, [In] bool lLocalByPassProxy, [In] int lPortNumber, [In][MarshalAs(UnmanagedType.BStr)] string bstrProxyName, [In][MarshalAs(UnmanagedType.BStr)] string bstrByPassList, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void InterfaceSupportsErrorInfo([In] ref Guid riid);
}
