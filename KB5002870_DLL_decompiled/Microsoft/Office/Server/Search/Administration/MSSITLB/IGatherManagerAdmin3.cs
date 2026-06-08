using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-013A-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface IGatherManagerAdmin3 : IGatherManagerAdmin2
{
	[DispId(1610743808)]
	new IGatherApplications GatherApplications
	{
		[DispId(1610743808)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743809)]
	new string DefaultApplicationsPath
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
	new int PerformanceLevel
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
	new string UserAgent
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
	new string From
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
	new string InstallationPath
	{
		[DispId(1610743817)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743818)]
	new string DataPath
	{
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743819)]
	new IGatherSiteHits Servers
	{
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743820)]
	new int ConnectTimeout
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
	new int DataTimeout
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
	new int RetryLimit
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
	new void SaveConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743827)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void LoadConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743828)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SaveApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743829)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void LoadApplicationConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743830)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SaveProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName);

	[DispId(1610743831)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void LoadProjectConfiguration([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath);

	[DispId(1610743832)]
	new string DefaultAccountName
	{
		[DispId(1610743832)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743833)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetDefaultAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743834)]
	new string DefaultPluginAccountName
	{
		[DispId(1610743834)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743835)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetDefaultPluginAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743836)]
	new short UseProxy
	{
		[DispId(1610743836)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743837)]
	new bool LocalByPassProxy
	{
		[DispId(1610743837)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743838)]
	new string ProxyName
	{
		[DispId(1610743838)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743839)]
	new int PortNumber
	{
		[DispId(1610743839)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743840)]
	new string ByPassList
	{
		[DispId(1610743840)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743841)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetProxy([In] short lUseProxy, [In] bool lLocalByPassProxy, [In] int lPortNumber, [In][MarshalAs(UnmanagedType.BStr)] string bstrProxyName, [In][MarshalAs(UnmanagedType.BStr)] string bstrByPassList, [In][MarshalAs(UnmanagedType.BStr)] string bstrUserName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610743842)]
	new ISearchAccessList AccessList
	{
		[DispId(1610743842)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610743843)]
	new bool IgnoreCertCNError
	{
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610743843)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610809344)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void LoadProjectConfiguration2([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrCatalogConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrStartAddressConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In] bool vfOriginalPaths);

	[DispId(1610809345)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SaveProjectConfiguration2([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrFileName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610809346)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void BackupProject([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In][MarshalAs(UnmanagedType.BStr)] string bstrBackupProvider);

	[DispId(1610809347)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void RestoreProject([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrCatalogConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrStartAddressConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In][MarshalAs(UnmanagedType.BStr)] string bstrBackupProvider, [In] bool vfOriginalPaths);

	[DispId(1610809348)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void AbortBackup([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName);

	[DispId(1610809349)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void GetBackupStatus([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, out int plBackupState, out int plLastError, out DateTime pdLastTime, out int plPercentCompleted);

	[DispId(1610809350)]
	new string LocalStoreAccountName
	{
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610809351)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	new void SetLocalStoreAccount([In][MarshalAs(UnmanagedType.BStr)] string bstrAccount, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610809352)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.IDispatch)]
	new object GetProtocolConfigHelper([In][MarshalAs(UnmanagedType.BStr)] string bstrProtocolClsid);

	[DispId(1610809353)]
	new string ExportPassword
	{
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		[param: MarshalAs(UnmanagedType.BStr)]
		set;
	}

	[DispId(1610874880)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void LoadProjectConfiguration3([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.IUnknown)] object pUnk, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrCatalogConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrStartAddressConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In] bool vfOriginalPaths);

	[DispId(1610874881)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SaveProjectConfiguration3([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.IUnknown)] object pUnk, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword);

	[DispId(1610874882)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void BackupProject2([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.IUnknown)] object pUnk, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In][MarshalAs(UnmanagedType.BStr)] string bstrBackupProvider);

	[DispId(1610874883)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RestoreProject2([In][MarshalAs(UnmanagedType.BStr)] string bstrProjectName, [In][MarshalAs(UnmanagedType.BStr)] string bstrApplicationName, [In][MarshalAs(UnmanagedType.IUnknown)] object pUnk, [In][MarshalAs(UnmanagedType.BStr)] string bstrProjectPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrCatalogConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrStartAddressConfigUrl, [In][MarshalAs(UnmanagedType.BStr)] string bstrPassword, [In][MarshalAs(UnmanagedType.BStr)] string bstrBackupProvider, [In] bool vfOriginalPaths);

	[DispId(1610874884)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void TerminateFilterDaemons();

	[DispId(1610874885)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void FlushLogsToDW();

	[DispId(1610874886)]
	IScheduler Scheduler
	{
		[DispId(1610874886)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.Interface)]
		get;
	}

	[DispId(1610874887)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void AcquireBackupPermission([In][MarshalAs(UnmanagedType.BStr)] string bstrProcessSignature, out int plStatus, [MarshalAs(UnmanagedType.BStr)] out string pbstrOwnerSignature, out DateTime pdAcquisitionTime);

	[DispId(1610874888)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void ReleaseBackupPermission([In][MarshalAs(UnmanagedType.BStr)] string bstrProcessSignature);

	[DispId(1610874889)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	double GetAvailableDisk();

	[DispId(1610874890)]
	int ConfigurationVersion
	{
		[DispId(1610874890)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
		[DispId(1610874890)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610874892)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.BStr)]
	string GetErrorDescription([In] int lErrorCode);

	[DispId(1610874893)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	[return: MarshalAs(UnmanagedType.Interface)]
	ICrawlerCache GetCrawlerCache();

	[DispId(1610874894)]
	bool IsSPF
	{
		[DispId(1610874894)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[param: In]
		set;
	}

	[DispId(1610874895)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void SetDefaultCrawlTarget([In][MarshalAs(UnmanagedType.BStr)] string bstrDefaultCrawlTarget, [In] bool vfUseSslWithDct, [In] bool vfUseDctForIntranet);
}
