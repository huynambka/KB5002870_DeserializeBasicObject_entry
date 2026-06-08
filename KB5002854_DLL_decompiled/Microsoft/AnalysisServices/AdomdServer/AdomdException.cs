using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.AdomdServer;

[Serializable]
[SuppressMessage("Microsoft.Design", "CA1058:TypesShouldNotExtendCertainBaseTypes")]
public sealed class AdomdException : ApplicationException, ISerializable, IDisposable
{
	internal struct NameAndTag
	{
		public string Name;

		public string Tag;
	}

	private unsafe static string ErrorCodeSerializationName = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040FDJMIAME_0040_003F_0024AAH_003F_0024AAR_003F_0024AAE_003F_0024AAS_003F_0024AAU_003F_0024AAL_003F_0024AAT_003F_0024AA_003F_0024AA_0040));

	private unsafe static string TagCountSerializationName = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040CMFJAONL_0040_003F_0024AAT_003F_0024AAa_003F_0024AAg_003F_0024AAC_003F_0024AAo_003F_0024AAu_003F_0024AAn_003F_0024AAt_003F_0024AA_003F_0024AA_0040));

	private unsafe static string NameSerializationPrefix = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040NALILGIN_0040_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));

	private unsafe static string TagSerializationPrefix = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19FAIIBEC_0040_003F_0024AAT_003F_0024AAa_003F_0024AAg_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));

	private unsafe static string NativeErrorCountSerializationName = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CC_0040NCOMPJJD_0040_003F_0024AAN_003F_0024AAa_003F_0024AAt_003F_0024AAi_003F_0024AAv_003F_0024AAe_003F_0024AAE_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AAC_003F_0024AAo_003F_0024AAu_003F_0024AAn_003F_0024AAt_003F_0024AA_003F_0024AA_0040));

	private unsafe static string NativeErrorPointerSerializationPrefix = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040FDOGNIEK_0040_003F_0024AAN_003F_0024AAa_003F_0024AAt_003F_0024AAi_003F_0024AAv_003F_0024AAe_003F_0024AAE_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));

	private unsafe static string GenericMessageFormat = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1EG_0040IEEHNBBE_0040_003F_0024AAA_003F_0024AAd_003F_0024AAo_003F_0024AAm_003F_0024AAd_003F_0024AAE_003F_0024AAx_003F_0024AAc_003F_0024AAe_003F_0024AAp_003F_0024AAt_003F_0024AAi_003F_0024AAo_003F_0024AAn_003F_0024AA_003F5_003F_0024AAw_003F_0024AAi_003F_0024AAt_003F_0024AAh_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAc_003F_0024AAo_003F_0024AAd_003F_0024AAe_003F_0024AA_003F5_003F_0024AA_003F_0024HL_0040));

	private int m_hr;

	private List<NameAndTag> mp_NamesAndTags;

	private List<IntPtr> mp_NativeErrors;

	internal ICollection<NameAndTag> Notes => mp_NamesAndTags;

	public int HR => m_hr;

	private unsafe AdomdException(SerializationInfo info, StreamingContext context)
	{
		//IL_0008: Expected I8, but got I
		//IL_0145: Expected I, but got I8
		//IL_0104: Expected I, but got I8
		//IL_0104: Expected I, but got I8
		//IL_0114: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(info, context);
		m_hr = -1056964608;
		try
		{
			InitializeMembers();
			m_hr = info.GetInt32(ErrorCodeSerializationName);
			int @int = info.GetInt32(TagCountSerializationName);
			for (int i = 0; i < @int; i++)
			{
				NameAndTag item = default(NameAndTag);
				int num2 = i;
				item.Name = info.GetString(NameSerializationPrefix + num2);
				int num3 = i;
				item.Tag = info.GetString(TagSerializationPrefix + num3);
				mp_NamesAndTags.Add(item);
			}
			int int2 = info.GetInt32(NativeErrorCountSerializationName);
			for (int j = 0; j < int2; j++)
			{
				int num4 = j;
				IntPtr item2 = new IntPtr(info.GetInt64(NativeErrorPointerSerializationPrefix + num4));
				mp_NativeErrors.Add(item2);
			}
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num5 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num5 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num5 != 0;
				}).Invoke())
				{
				}
				if (num5 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num5);
			}
		}
	}

	internal unsafe AdomdException(int hr, Exception innerException)
	{
		//IL_0008: Expected I8, but got I
		//IL_0085: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_0054: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(string.Format(GenericMessageFormat, hr), innerException);
		m_hr = hr;
		try
		{
			InitializeMembers();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	internal unsafe AdomdException(int hr, long revertToErrorCount)
	{
		//IL_0008: Expected I8, but got I
		//IL_00f2: Expected I, but got I8
		//IL_00b1: Expected I, but got I8
		//IL_00b1: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(ConstructErrorText(hr, revertToErrorCount));
		m_hr = hr;
		try
		{
			InitializeMembers();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIErrorInfo_003E pFComPtr_003CPFIErrorInfo_003E);
			while (global::_003CModule_003E.PFGetErrorsCount() > revertToErrorCount)
			{
				global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bctor_007D(&pFComPtr_003CPFIErrorInfo_003E);
				try
				{
					if (0 == global::_003CModule_003E.PFExportLastError(global::_003CModule_003E.PFComPtrWithParent_003CPFIErrorInfo_003E_002E_0026((PFComPtrWithParent_003CPFIErrorInfo_003E*)(&pFComPtr_003CPFIErrorInfo_003E)), global::_003CModule_003E.PFGetGlobalContext()))
					{
						goto IL_0062;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIErrorInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIErrorInfo_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIErrorInfo_003E);
				break;
				IL_0062:
				try
				{
					IntPtr item = new IntPtr((void*)(*(ulong*)(&pFComPtr_003CPFIErrorInfo_003E)));
					mp_NativeErrors.Add(item);
					global::_003CModule_003E.PFComPtrWithParent_003CPFIErrorInfo_003E_002EDetach((PFComPtrWithParent_003CPFIErrorInfo_003E*)(&pFComPtr_003CPFIErrorInfo_003E));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIErrorInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIErrorInfo_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIErrorInfo_003E);
			}
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	public unsafe AdomdException(int hr)
	{
		//IL_0008: Expected I8, but got I
		//IL_0084: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_0053: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(string.Format(GenericMessageFormat, hr));
		m_hr = hr;
		try
		{
			InitializeMembers();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	public unsafe AdomdException(string message, Exception innerException)
	{
		//IL_0008: Expected I8, but got I
		//IL_007a: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(message, innerException);
		m_hr = -1056964608;
		try
		{
			InitializeMembers();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	public unsafe AdomdException(string message)
	{
		//IL_0008: Expected I8, but got I
		//IL_0079: Expected I, but got I8
		//IL_0038: Expected I, but got I8
		//IL_0038: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(message);
		m_hr = -1056964608;
		try
		{
			InitializeMembers();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	public unsafe AdomdException()
	{
		//IL_0008: Expected I8, but got I
		//IL_008c: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_004b: Expected I, but got I8
		//IL_005b: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		base._002Ector(string.Format(GenericMessageFormat, -1056964608));
		m_hr = -1056964608;
		try
		{
			InitializeMembers();
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					Dispose(disposing: true);
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num2 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num2 != 0;
				}).Invoke())
				{
				}
				if (num2 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
	}

	protected sealed void Finalize()
	{
		try
		{
			Dispose(disposing: false);
		}
		catch
		{
			//try-fault
			base.Finalize();
			throw;
		}
		base.Finalize();
	}

	private unsafe void Dispose([MarshalAs(UnmanagedType.U1)] bool disposing)
	{
		int num = mp_NativeErrors.Count - 1;
		if (num < 0)
		{
			return;
		}
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIErrorInfo_003E pFComPtr_003CPFIErrorInfo_003E);
		do
		{
			global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bctor_007D(&pFComPtr_003CPFIErrorInfo_003E);
			try
			{
				global::_003CModule_003E.PFComPtrWithParent_003CPFIErrorInfo_003E_002EAttach((PFComPtrWithParent_003CPFIErrorInfo_003E*)(&pFComPtr_003CPFIErrorInfo_003E), (PFIErrorInfo*)mp_NativeErrors[num].ToPointer());
				mp_NativeErrors.RemoveAt(num);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIErrorInfo_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIErrorInfo_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPFIErrorInfo_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIErrorInfo_003E);
			num += -1;
		}
		while (num >= 0);
	}

	public sealed void Dispose()
	{
		Dispose(disposing: true);
	}

	internal void AddLastErrorNote(string name, string tag)
	{
		NameAndTag item = new NameAndTag
		{
			Name = name,
			Tag = tag
		};
		mp_NamesAndTags.Add(item);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe bool RestoreNativeErrorsOnCurrentThread()
	{
		int num = 0;
		int num2 = mp_NativeErrors.Count - 1;
		int num3;
		if (num2 >= 0)
		{
			do
			{
				PFIErrorInfo* ptr = (PFIErrorInfo*)mp_NativeErrors[num2].ToPointer();
				if (ptr != null)
				{
					global::_003CModule_003E.PFImportLastError(ptr, true, true);
					num++;
				}
				num2 += -1;
			}
			while (num2 >= 0);
			if (num > 0)
			{
				num3 = 1;
				goto IL_004c;
			}
		}
		num3 = 0;
		goto IL_004c;
		IL_004c:
		return (byte)num3 != 0;
	}

	[SecurityCritical]
	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	unsafe void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		//IL_00f6: Expected I, but got I8
		int hr = m_hr;
		info.AddValue(ErrorCodeSerializationName, hr);
		int count = mp_NamesAndTags.Count;
		info.AddValue(TagCountSerializationName, count);
		int num = 0;
		if (0 < count)
		{
			do
			{
				NameAndTag nameAndTag = mp_NamesAndTags[num];
				int num2 = num;
				info.AddValue(NameSerializationPrefix + num2, nameAndTag.Name);
				int num3 = num;
				info.AddValue(TagSerializationPrefix + num3, nameAndTag.Tag);
				num++;
			}
			while (num < count);
		}
		int count2 = mp_NativeErrors.Count;
		info.AddValue(NativeErrorCountSerializationName, count2);
		int num4 = 0;
		if (0 < count2)
		{
			do
			{
				IntPtr intPtr = mp_NativeErrors[num4];
				int num5 = num4;
				string name = NativeErrorPointerSerializationPrefix + num5;
				info.AddValue(name, intPtr.ToInt64());
				PFIErrorInfo* ptr = (PFIErrorInfo*)intPtr.ToPointer();
				if (ptr != null)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)ptr + 8)))((nint)ptr);
				}
				num4++;
			}
			while (num4 < count2);
		}
		base.GetObjectData(info, context);
	}

	private void InitializeMembers()
	{
		mp_NamesAndTags = new List<NameAndTag>();
		mp_NativeErrors = new List<IntPtr>();
	}

	private unsafe static string ConstructErrorText(int hr, long revertToErrorCount)
	{
		//IL_002d: Expected I, but got I8
		long num = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAlloca pFAlloca);
		string result;
		if (num > revertToErrorCount)
		{
			global::_003CModule_003E.PFAlloca_002E_007Bctor_007D(&pFAlloca);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			try
			{
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					if (global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFAlloca_002EGetStringAlloc(&pFAlloca), null) >= 0 && global::_003CModule_003E.PFGetErrorText(&pFString, revertToErrorCount, num, 0u, false) >= 0)
					{
						result = new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)));
						goto IL_005f;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				goto end_IL_0015;
				IL_005f:
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
				goto IL_0076;
				end_IL_0015:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
				throw;
			}
			try
			{
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
				throw;
			}
			global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D(&pFAlloca);
		}
		return string.Format(GenericMessageFormat, hr);
		IL_0076:
		global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D(&pFAlloca);
		return result;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
