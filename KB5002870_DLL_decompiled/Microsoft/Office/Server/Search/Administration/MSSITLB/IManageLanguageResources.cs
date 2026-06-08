using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("0FF1CE16-0145-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FDual | TypeLibTypeFlags.FDispatchable)]
public interface IManageLanguageResources
{
	[DispId(1610743808)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void GetOverrideProperties([MarshalAs(UnmanagedType.Struct)] out object varURIs, [MarshalAs(UnmanagedType.Struct)] out object varLcids);

	[DispId(1610743809)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterWordBreaker([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrClsid, [In][MarshalAs(UnmanagedType.BStr)] string bstrProgId);

	[DispId(1610743810)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterAppOverrideProperty([In][MarshalAs(UnmanagedType.BStr)] string bstrApplication, [In][MarshalAs(UnmanagedType.BStr)] string bstrUri, [In] uint lcid, [In] int fPropCompare);

	[DispId(1610743811)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterStemmer([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrClsid, [In][MarshalAs(UnmanagedType.BStr)] string bstrProgId);

	[DispId(1610743812)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterOverrideProperty([In][MarshalAs(UnmanagedType.BStr)] string bstrUri, [In] uint lcid);

	[DispId(1610743813)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterNoiseWordList([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743814)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterTsaurusFile([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743815)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void DeleteOverrideSubKeyTree([MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743816)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	bool FindLanguage([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743817)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	bool FirstLanguage([In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743818)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	bool NextLanguage();

	[DispId(1610743819)]
	uint Locale
	{
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743820)]
	string Name
	{
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743821)]
	string WBDll
	{
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743822)]
	string WBClsid
	{
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743823)]
	string WBProgid
	{
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743824)]
	string StemDll
	{
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743825)]
	string StemClsid
	{
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743826)]
	string StemProgid
	{
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743827)]
	string NoiseFile
	{
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743828)]
	string TSFile
	{
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743829)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RemoveOverride([In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743830)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UnRegisterWordBreaker([In] uint lcid);

	[DispId(1610743831)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UnRegisterStemmer([In] uint lcid);

	[DispId(1610743832)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UnRegisterNoiseWordList([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743833)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UnRegisterTsaurusFile([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743834)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void RegisterLanguageParameter([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrParameter, [In][MarshalAs(UnmanagedType.BStr)] string bstrValue, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743835)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void UnRegisterLanguageParameter([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrParameter, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);
}
