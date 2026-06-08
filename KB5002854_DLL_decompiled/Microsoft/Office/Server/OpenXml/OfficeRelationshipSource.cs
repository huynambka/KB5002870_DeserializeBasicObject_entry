using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;
using Microsoft.Office.Server.Diagnostics;
using Mso;
using Mso.OpenXml;

namespace Microsoft.Office.Server.OpenXml;

internal abstract class OfficeRelationshipSource
{
	public abstract OfficePackage Package { get; }

	public abstract bool IsPackage
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get;
	}

	public unsafe string AddRelationship(string strTarget, string strType, [MarshalAs(UnmanagedType.U1)] bool fExternal)
	{
		//IL_0085: Expected I, but got I8
		//IL_0085: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00c2: Expected I, but got I8
		//IL_0113: Expected I, but got I8
		//IL_0113: Expected I, but got I8
		//IL_00fe: Expected I, but got I8
		//IL_014c: Expected I, but got I8
		//IL_014c: Expected I, but got I8
		//IL_0176: Expected I, but got I8
		//IL_0176: Expected I, but got I8
		if (string.IsNullOrEmpty(strTarget))
		{
			throw new ArgumentNullException("strTarget");
		}
		if (string.IsNullOrEmpty(strType))
		{
			throw new ArgumentNullException("strType");
		}
		object[] array = new object[3] { strTarget, strType, null };
		string text = ((!fExternal) ? bool.FalseString : bool.TrueString);
		array[2] = text;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.Verbose, "OfficeRelationshipSource::AddRelationship(target={0}, contenttype={1}, external={2})", array);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		string result;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
			try
			{
				ref byte reference = ref *(byte*)strTarget;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					ref byte reference2 = ref *(byte*)strType;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
					{
						reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
					}
					fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
					{
						if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
						{
							global::_003CModule_003E.CrashWithRecovery(22156186u, null);
						}
						long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
						Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, char*, char*, int, IRelationship**, int>)(*(ulong*)(*(long*)num + 24)))((nint)num, null, ptr2, ptr, fExternal ? 1 : 0, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)));
						uint num2 = 255u;
						if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) == 0L)
						{
							global::_003CModule_003E.CrashWithRecovery(22156186u, null);
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out _0024ArrayType_0024_0024_0024BY0PP_0040_W _0024ArrayType_0024_0024_0024BY0PP_0040_W);
						Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, uint*, int>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)) + 88)))((nint)(*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)), (char*)(&_0024ArrayType_0024_0024_0024BY0PP_0040_W), &num2));
						result = new string((char*)(&_0024ArrayType_0024_0024_0024BY0PP_0040_W));
					}
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) != 0L)
			{
				long num3 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num4 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num4 + 16)))((nint)num4);
		}
		return result;
	}

	public string AddRelationship(string strTarget, string strType)
	{
		return AddRelationship(strTarget, strType, fExternal: false);
	}

	public string AddRelationship(OfficePart part, string strType)
	{
		return AddRelationship(part.Name, strType, fExternal: false);
	}

	public unsafe void DeleteRelationship(string strRelId)
	{
		//IL_0053: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		//IL_008b: Expected I, but got I8
		//IL_008b: Expected I, but got I8
		//IL_0079: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		if (string.IsNullOrEmpty(strRelId))
		{
			throw new ArgumentNullException("strRelId");
		}
		ULS.SendTraceTag(data: new object[1] { strRelId }, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficeRelationshipSource::DeleteRelationship(relId={0})");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			ref byte reference = ref *(byte*)strRelId;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
				{
					global::_003CModule_003E.CrashWithRecovery(22156186u, null);
				}
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, int>)(*(ulong*)(*(long*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E)) + 48)))((nint)(*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E)), ptr));
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num + 16)))((nint)num);
		}
	}

	public unsafe OfficeRelationship GetRelationship(string strRelId)
	{
		//IL_0053: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_0099: Expected I, but got I8
		//IL_00a7: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		//IL_00d4: Expected I, but got I8
		//IL_00fe: Expected I, but got I8
		//IL_00fe: Expected I, but got I8
		if (string.IsNullOrEmpty(strRelId))
		{
			throw new ArgumentNullException("strRelId");
		}
		ULS.SendTraceTag(data: new object[1] { strRelId }, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficeRelationshipSource::GetRelationship(relId={0})");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		OfficeRelationship result;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
			try
			{
				ref byte reference = ref *(byte*)strRelId;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
					{
						global::_003CModule_003E.CrashWithRecovery(22156186u, null);
					}
					long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, IRelationship**, int>)(*(ulong*)(*(long*)num + 72)))((nint)num, ptr, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)));
					result = new OfficeRelationship(this, (IRelationship*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) != 0L)
			{
				long num2 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationship_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num3 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3);
		}
		return result;
	}

	public unsafe IOfficeRelationshipEnumerator GetRelationships()
	{
		//IL_0022: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_0055: Expected I, but got I8
		//IL_0063: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		//IL_00b9: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		IOfficeRelationshipEnumerator result;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
			try
			{
				if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
				{
					global::_003CModule_003E.CrashWithRecovery(22156186u, null);
				}
				long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationshipEnumerator**, int>)(*(ulong*)(*(long*)num + 104)))((nint)num, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
				result = new OfficeRelationshipEnum(this, (IRelationshipEnumerator*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) != 0L)
			{
				long num2 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num3 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3);
		}
		return result;
	}

	internal unsafe IOfficeRelationshipEnumerator GetRelationshipsByType(MetroPartType partType)
	{
		//IL_0022: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		//IL_0056: Expected I, but got I8
		//IL_0064: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_00ba: Expected I, but got I8
		//IL_00ba: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		IOfficeRelationshipEnumerator result;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
			try
			{
				if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
				{
					global::_003CModule_003E.CrashWithRecovery(22156186u, null);
				}
				long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MetroPartType, IRelationshipEnumerator**, int>)(*(ulong*)(*(long*)num + 88)))((nint)num, partType, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
				result = new OfficeRelationshipEnum(this, (IRelationshipEnumerator*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) != 0L)
			{
				long num2 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num3 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3);
		}
		return result;
	}

	public unsafe IOfficeRelationshipEnumerator GetRelationshipsByType(string strType)
	{
		//IL_0035: Expected I, but got I8
		//IL_0035: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		//IL_0061: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00b5: Expected I, but got I8
		//IL_00df: Expected I, but got I8
		//IL_00df: Expected I, but got I8
		if (string.IsNullOrEmpty(strType))
		{
			throw new ArgumentNullException("strType");
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
		IOfficeRelationshipEnumerator result;
		try
		{
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IRelationships**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 72)))((nint)relationshipSource, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E), null));
			System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
			try
			{
				ref byte reference = ref *(byte*)strType;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) == 0L)
					{
						global::_003CModule_003E.CrashWithRecovery(22156186u, null);
					}
					long num = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
					Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, IRelationshipEnumerator**, int>)(*(ulong*)(*(long*)num + 96)))((nint)num, ptr, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
					result = new OfficeRelationshipEnum(this, (IRelationshipEnumerator*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E)));
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				throw;
			}
			if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) != 0L)
			{
				long num2 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E);
				*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationshipEnumerator_003E) = 0L;
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num2 + 16)))((nint)num2);
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			throw;
		}
		if (*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) != 0L)
		{
			long num3 = *(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E);
			*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIRelationships_003E) = 0L;
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)num3 + 16)))((nint)num3);
		}
		return result;
	}

	internal unsafe OfficePart AddRelatedPart(MetroPartType partType, MetroContentType contentType, out string strRelId)
	{
		//IL_005c: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_007a: Expected I, but got I8
		//IL_00b0: Expected I, but got I8
		//IL_00b0: Expected I, but got I8
		ULS.SendTraceTag(data: new object[2]
		{
			(int)partType,
			(int)contentType
		}, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficeRelationshipSource::AddRelatedPart(parttype={0}, contenttype={1})");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		OfficePart result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out RelatedPartParams relatedPartParams);
			global::_003CModule_003E.Mso_002EOpenXml_002ERelatedPartParams_002E_007Bctor_007D(&relatedPartParams, partType, contentType);
			IRelationshipSource* relationshipSource = GetRelationshipSource();
			Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, RelatedPartParams*, IRelationship**, IPart**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 80)))((nint)relationshipSource, &relatedPartParams, null, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E), null));
			char* value = global::_003CModule_003E.MetroRelId_002EGet((MetroRelId*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 24)));
			strRelId = new string(value);
			IPart* piprt = (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E));
			result = new OfficePart(Package, piprt);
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

	internal unsafe void DeleteRelatedPart(MetroPartType partType, MetroContentType contentType, string strRelId)
	{
		//IL_0089: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		ULS.SendTraceTag(data: new object[2]
		{
			(int)partType,
			(int)contentType
		}, tagID: 0u, categoryID: ULSCat.msoulscat_OSRV_OpenXml, level: ULSTraceLevel.Verbose, output: "OfficeRelationshipSource::DeleteRelatedPart(parttype={0}, contenttype={1})");
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		try
		{
			ref byte reference = ref *(byte*)strRelId;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out RelatedPartParams relatedPartParams);
				global::_003CModule_003E.Mso_002EOpenXml_002ERelatedPartParams_002E_007Bctor_007D(&relatedPartParams, partType, contentType);
				if (!string.IsNullOrEmpty(strRelId) && global::_003CModule_003E.MetroRelId_002EFSet((MetroRelId*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 24)), ptr, (uint)strRelId.Length) == 0)
				{
					throw new ArgumentException("strRelId");
				}
				IRelationshipSource* relationshipSource = GetRelationshipSource();
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, RelatedPartParams*, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 96)))((nint)relationshipSource, &relatedPartParams, null));
				return;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E*, void>)(&global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002E_007Bdtor_007D), &tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
			throw;
		}
	}

	internal OfficePart EnsureRelatedPart(MetroPartType partType, MetroContentType contentType, out string strRelId)
	{
		strRelId = null;
		return GetRelatedPartCore(fEnsure: true, partType, contentType, ref strRelId);
	}

	internal OfficePart GetRelatedPart(MetroPartType partType, MetroContentType contentType, string strRelId)
	{
		return GetRelatedPartCore(fEnsure: false, partType, contentType, ref strRelId);
	}

	private unsafe OfficePart GetRelatedPartCore([MarshalAs(UnmanagedType.U1)] bool fEnsure, MetroPartType partType, MetroContentType contentType, ref string strRelId)
	{
		//Discarded unreachable code: IL_0136
		//IL_00da: Expected I, but got I8
		//IL_00da: Expected I, but got I8
		//IL_00da: Expected I, but got I8
		//IL_00fa: Expected I, but got I8
		//IL_0132: Expected I, but got I8
		//IL_0132: Expected I, but got I8
		if (fEnsure && !string.IsNullOrEmpty(strRelId))
		{
			throw new ArgumentException("fEnsure cannot be used in conjunction w/strRelId");
		}
		object[] array = new object[3];
		string text = ((!fEnsure) ? bool.FalseString : bool.TrueString);
		array[0] = text;
		array[1] = (int)partType;
		array[2] = (int)contentType;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_OSRV_OpenXml, ULSTraceLevel.Verbose, "OfficeRelationshipSource::GetRelatedPart(ensure={0}, parttype={1}, contenttype={2})", array);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E);
		*(long*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E) = 0L;
		OfficePart result;
		try
		{
			ref byte reference = ref *(byte*)strRelId;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out RelatedPartParams relatedPartParams);
				global::_003CModule_003E.Mso_002EOpenXml_002ERelatedPartParams_002E_007Bctor_007D(&relatedPartParams, partType, contentType);
				if (!string.IsNullOrEmpty(strRelId) && global::_003CModule_003E.MetroRelId_002EFSet((MetroRelId*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 24)), ptr, (uint)strRelId.Length) == 0)
				{
					throw new ArgumentException("strRelId");
				}
				System.Runtime.CompilerServices.Unsafe.As<RelatedPartParams, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 20)) = (sbyte)(fEnsure ? 1 : System.Runtime.CompilerServices.Unsafe.As<RelatedPartParams, sbyte>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 20)));
				IRelationshipSource* relationshipSource = GetRelationshipSource();
				Marshal.ThrowExceptionForHR(((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, RelatedPartParams*, IRelationship**, IPart**, IMetroProgress*, int>)(*(ulong*)(*(long*)relationshipSource + 88)))((nint)relationshipSource, &relatedPartParams, null, global::_003CModule_003E.Mso_002ETCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E_002EAddress(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E), null));
				char* value = global::_003CModule_003E.MetroRelId_002EGet((MetroRelId*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref relatedPartParams, 24)));
				strRelId = new string(value);
				IPart* piprt = (IPart*)(*(ulong*)(&tCntPtr_003CMso_003A_003AOpenXml_003A_003AIPart_003E));
				result = new OfficePart(Package, piprt);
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

	internal unsafe abstract IRelationshipSource* GetRelationshipSource();
}
