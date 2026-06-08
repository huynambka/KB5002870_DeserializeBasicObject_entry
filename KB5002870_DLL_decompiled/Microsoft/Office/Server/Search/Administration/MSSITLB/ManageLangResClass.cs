using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ClassInterface(ClassInterfaceType.None)]
[ComImport]
[Guid("0FF1CE16-0023-0000-0000-000000000000")]
[TypeLibType(TypeLibTypeFlags.FCanCreate)]
public class ManageLangResClass : IManageLanguageResources, ManageLangRes
{
	[DispId(1610743819)]
	public virtual extern uint Locale
	{
		[DispId(1610743819)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		get;
	}

	[DispId(1610743820)]
	public virtual extern string Name
	{
		[DispId(1610743820)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743821)]
	public virtual extern string WBDll
	{
		[DispId(1610743821)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743822)]
	public virtual extern string WBClsid
	{
		[DispId(1610743822)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743823)]
	public virtual extern string WBProgid
	{
		[DispId(1610743823)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743824)]
	public virtual extern string StemDll
	{
		[DispId(1610743824)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743825)]
	public virtual extern string StemClsid
	{
		[DispId(1610743825)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743826)]
	public virtual extern string StemProgid
	{
		[DispId(1610743826)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743827)]
	public virtual extern string NoiseFile
	{
		[DispId(1610743827)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743828)]
	public virtual extern string TSFile
	{
		[DispId(1610743828)]
		[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
		[return: MarshalAs(UnmanagedType.BStr)]
		get;
	}

	[DispId(1610743808)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void GetOverrideProperties([MarshalAs(UnmanagedType.Struct)] out object varURIs, [MarshalAs(UnmanagedType.Struct)] out object varLcids);

	[DispId(1610743809)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterWordBreaker([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrClsid, [In][MarshalAs(UnmanagedType.BStr)] string bstrProgId);

	[DispId(1610743810)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterAppOverrideProperty([In][MarshalAs(UnmanagedType.BStr)] string bstrApplication, [In][MarshalAs(UnmanagedType.BStr)] string bstrUri, [In] uint lcid, [In] int fPropCompare);

	[DispId(1610743811)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterStemmer([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrClsid, [In][MarshalAs(UnmanagedType.BStr)] string bstrProgId);

	[DispId(1610743812)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterOverrideProperty([In][MarshalAs(UnmanagedType.BStr)] string bstrUri, [In] uint lcid);

	[DispId(1610743813)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterNoiseWordList([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743814)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterTsaurusFile([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrPath, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743815)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void DeleteOverrideSubKeyTree([MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743816)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern bool FindLanguage([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743817)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern bool FirstLanguage([In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743818)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern bool NextLanguage();

	[DispId(1610743829)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RemoveOverride([In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743830)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnRegisterWordBreaker([In] uint lcid);

	[DispId(1610743831)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnRegisterStemmer([In] uint lcid);

	[DispId(1610743832)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnRegisterNoiseWordList([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743833)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnRegisterTsaurusFile([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743834)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void RegisterLanguageParameter([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrParameter, [In][MarshalAs(UnmanagedType.BStr)] string bstrValue, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);

	[DispId(1610743835)]
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	public virtual extern void UnRegisterLanguageParameter([In] uint lcid, [In][MarshalAs(UnmanagedType.BStr)] string bstrParameter, [In][MarshalAs(UnmanagedType.BStr)] string bstrOverride);
}
