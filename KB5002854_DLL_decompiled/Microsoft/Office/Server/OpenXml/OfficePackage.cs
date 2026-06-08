using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal class OfficePackage : OfficeRelationshipSource, IDisposable
{
	public static readonly string OfficeRelationshipsNS = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

	private OfficeApplication m_appType;

	private unsafe IPackage* m_pipkg;

	public override OfficePackage Package => this;

	public override bool IsPackage
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return true;
		}
	}

	internal unsafe OfficePackage(OfficeApplication appType, IByteStream* pibs)
	{
		//IL_000f: Expected I, but got I8
		//IL_0033: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_0054: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		m_appType = appType;
		m_pipkg = null;
		base._002Ector();
		if (pibs == null)
		{
			throw new ArgumentNullException("pibs");
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E) = 0L;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out OpenPkgParams openPkgParams);
			global::_003CModule_003E.Mso_002EOpenXml_002EOpenPkgParams_002E_007Bctor_007D(&openPkgParams, (MetroApp)appType, pibs, null);
			System.Runtime.CompilerServices.Unsafe.As<OpenPkgParams, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref openPkgParams, 40)) = 1;
			Marshal.ThrowExceptionForHR(global::_003CModule_003E.MsoHrOpenPackage(&openPkgParams, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E), null));
			IPackage* pipkg = (IPackage*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E));
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E) = 0L;
			m_pipkg = pipkg;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPackage_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
	}

	private void _007EOfficePackage()
	{
		DisposeCore();
	}

	private void _0021OfficePackage()
	{
		DisposeCore();
	}

	protected unsafe virtual void DisposeCore()
	{
		//IL_0017: Expected I, but got I8
		//IL_0020: Expected I, but got I8
		IPackage* pipkg = m_pipkg;
		if (pipkg != null)
		{
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)pipkg + 16)))((nint)pipkg);
			m_pipkg = null;
		}
	}

	public unsafe virtual void Save()
	{
		//IL_002c: Expected I, but got I8
		//IL_002c: Expected I, but got I8
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.Medium, "OfficePackage::Save()");
		IPackage* pipkg = m_pipkg;
		if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, FLM, IMetroProgress*, int>)(*(ulong*)(*(long*)pipkg + 176)))((nint)pipkg, (FLM)0, null) < 0)
		{
			throw new IOException("Unable to save package.");
		}
	}

	public unsafe OfficePart AddPart(string strName, string strContentType, [MarshalAs(UnmanagedType.U1)] bool fCompress)
	{
		//IL_00b8: Expected I, but got I8
		//IL_00c6: Expected I, but got I8
		//IL_00f1: Expected I, but got I8
		//IL_00f1: Expected I, but got I8
		if (string.IsNullOrEmpty(strName))
		{
			throw new ArgumentNullException("strName");
		}
		if (string.IsNullOrEmpty(strContentType))
		{
			throw new ArgumentNullException("strContentType");
		}
		object[] array = new object[3] { strName, strContentType, null };
		string text = ((!fCompress) ? bool.FalseString : bool.TrueString);
		array[2] = text;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.Verbose, "OfficePackage::AddPart(name={0}, contenttype={1}, compress={2})", array);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		OfficePart result;
		try
		{
			ref byte reference = ref *(byte*)strName;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				ref byte reference2 = ref *(byte*)strContentType;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
				{
					reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
				}
				fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
				{
					DCM dCM = (fCompress ? ((DCM)1u) : ((DCM)0u));
					IPackage* pipkg = m_pipkg;
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, char*, DCM, ushort, uint, IPart**, int>)(*(ulong*)(*(long*)pipkg + 128)))((nint)pipkg, ptr, ptr2, dCM, 0, 0u, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
					result = new OfficePart(this, (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
				}
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	public OfficePart AddPart(string strName, string strContentType)
	{
		return AddPart(strName, strContentType, fCompress: true);
	}

	public unsafe OfficePart GetPart(string strName)
	{
		//IL_0067: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		//IL_009f: Expected I, but got I8
		if (string.IsNullOrEmpty(strName))
		{
			throw new ArgumentNullException("strName");
		}
		ULS.SendTraceTag(data: new object[1] { strName }, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficePackage::GetPart(name={0})");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		OfficePart result;
		try
		{
			ref byte reference = ref *(byte*)strName;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				IPackage* pipkg = m_pipkg;
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, IPart**, int>)(*(ulong*)(*(long*)pipkg + 152)))((nint)pipkg, ptr, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
				result = new OfficePart(this, (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E)));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	public unsafe IOfficePartEnumerator GetParts()
	{
		//IL_0023: Expected I, but got I8
		//IL_0031: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E) = 0L;
		IOfficePartEnumerator result;
		try
		{
			IPackage* pipkg = m_pipkg;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IPartEnumerator**, int>)(*(ulong*)(*(long*)pipkg + 168)))((nint)pipkg, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E)));
			result = new OfficePartEnum(this, (IPartEnumerator*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E)));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPartEnumerator_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
		return result;
	}

	public unsafe void DeletePart(string strName)
	{
		//IL_0059: Expected I, but got I8
		if (string.IsNullOrEmpty(strName))
		{
			throw new ArgumentNullException("strName");
		}
		ULS.SendTraceTag(data: new object[1] { strName }, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficePackage::DeletePart(name={0})");
		ref byte reference = ref *(byte*)strName;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
		{
			reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
		}
		fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
		{
			IPackage* pipkg = m_pipkg;
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, int>)(*(ulong*)(*(long*)pipkg + 136)))((nint)pipkg, ptr));
		}
	}

	internal unsafe IPackage* GetPackage()
	{
		return m_pipkg;
	}

	internal unsafe override IRelationshipSource* GetRelationshipSource()
	{
		return (IRelationshipSource*)m_pipkg;
	}

	[HandleProcessCorruptedStateExceptions]
	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007EOfficePackage();
			return;
		}
		try
		{
			_0021OfficePackage();
		}
		finally
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}

	~OfficePackage()
	{
		Dispose(A_0: false);
	}
}
