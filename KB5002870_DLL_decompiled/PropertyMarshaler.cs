using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class PropertyMarshaler
{
	private static Dictionary<Type, VarEnum> typeHash;

	private unsafe static int Marshal(object @object, tagPROPVARIANT* pPropVariant)
	{
		//IL_01aa: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_0194: Expected I, but got I8
		Exception ex = null;
		int result = 0;
		try
		{
			if (typeHash.ContainsKey(@object.GetType()))
			{
				switch (typeHash[@object.GetType()])
				{
				case VarEnum.VT_LPWSTR:
					*(short*)pPropVariant = 31;
					result = CHelper.FromManagedString(@object.ToString(), (char**)((ulong)(nint)pPropVariant + 8uL));
					break;
				case VarEnum.VT_BOOL:
					*(short*)pPropVariant = 11;
					*(short*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToInt16(@object);
					break;
				case VarEnum.VT_I1:
					*(short*)pPropVariant = 16;
					*(sbyte*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToSByte(@object);
					break;
				case VarEnum.VT_DATE:
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out _FILETIME fILETIME);
					result = ConvertDateTimeToFileTime(@object, &fILETIME);
					*(short*)pPropVariant = 64;
					// IL cpblk instruction
					System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)(nint)pPropVariant + 8L, ref fILETIME, 8);
					break;
				}
				case VarEnum.VT_DECIMAL:
					*(short*)pPropVariant = 5;
					*(double*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToDouble(@object);
					break;
				case VarEnum.VT_R4:
					*(short*)pPropVariant = 4;
					*(float*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToSingle(@object);
					break;
				case VarEnum.VT_R8:
					*(short*)pPropVariant = 5;
					*(double*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToDouble(@object);
					break;
				case VarEnum.VT_I2:
					*(short*)pPropVariant = 2;
					*(short*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToInt16(@object);
					break;
				case VarEnum.VT_I4:
					*(short*)pPropVariant = 3;
					*(int*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToInt32(@object);
					break;
				case VarEnum.VT_I8:
					*(short*)pPropVariant = 20;
					*(long*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToInt64(@object);
					break;
				case VarEnum.VT_UI1:
					*(short*)pPropVariant = 17;
					*(byte*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToByte(@object);
					break;
				case VarEnum.VT_UI2:
					*(short*)pPropVariant = 18;
					*(ushort*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToUInt16(@object);
					break;
				case VarEnum.VT_UI4:
					*(short*)pPropVariant = 19;
					*(uint*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToUInt32(@object);
					break;
				case VarEnum.VT_UI8:
					*(short*)pPropVariant = 21;
					*(ulong*)((ulong)(nint)pPropVariant + 8uL) = Convert.ToUInt64(@object);
					break;
				default:
					*(short*)pPropVariant = 31;
					result = CHelper.FromManagedString(@object.ToString(), (char**)((ulong)(nint)pPropVariant + 8uL));
					break;
				}
			}
			else
			{
				*(short*)pPropVariant = 31;
				result = CHelper.FromManagedString(@object.ToString(), (char**)((ulong)(nint)pPropVariant + 8uL));
			}
		}
		catch (Exception ex2)
		{
			CHelper.Log(ex2, &result);
		}
		return result;
	}

	public unsafe static int Marshal(object @object, tagPROPVARIANT** ppPropVariant)
	{
		//IL_007c: Expected I, but got I8
		//IL_002d: Expected I8, but got I
		//IL_0047: Expected I4, but got I8
		//IL_0067: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		int num = 0;
		if (0L == (nint)ppPropVariant)
		{
			return -2147467261;
		}
		if (null == @object)
		{
			return Marshal(string.Empty, ppPropVariant);
		}
		*(long*)ppPropVariant = 0L;
		try
		{
			void* ptr = global::_003CModule_003E.CoTaskMemAlloc(24uL);
			*(long*)ppPropVariant = (nint)ptr;
			if (0L == (nint)ptr)
			{
				num = -2147024882;
				return -2147024882;
			}
			// IL initblk instruction
			System.Runtime.CompilerServices.Unsafe.InitBlock(ptr, 0, 24);
			if (@object.GetType().IsArray)
			{
				MarshalArray(@object, (tagPROPVARIANT*)(*(ulong*)ppPropVariant));
			}
			else
			{
				Marshal(@object, (tagPROPVARIANT*)(*(ulong*)ppPropVariant));
			}
		}
		finally
		{
			if (num < 0)
			{
				ulong num2 = *(ulong*)ppPropVariant;
				if (0 != num2)
				{
					global::_003CModule_003E.CoTaskMemFree((void*)num2);
				}
				*(long*)ppPropVariant = 0L;
			}
		}
		return num;
	}

	public unsafe static int MarshalLink(Uri linkUri, tagPROPVARIANT** ppPropVariant)
	{
		int result = 0;
		if (0L == (nint)ppPropVariant)
		{
			return -2147467261;
		}
		try
		{
			result = Marshal(linkUri.OriginalString, ppPropVariant);
		}
		catch (Exception ex)
		{
			CHelper.Log(ex, &result);
		}
		return result;
	}

	static PropertyMarshaler()
	{
		typeHash = new Dictionary<Type, VarEnum>();
		typeHash[typeof(bool)] = VarEnum.VT_BOOL;
		typeHash[typeof(byte)] = VarEnum.VT_UI1;
		typeHash[typeof(DateTime)] = VarEnum.VT_DATE;
		typeHash[typeof(decimal)] = VarEnum.VT_DECIMAL;
		typeHash[typeof(double)] = VarEnum.VT_R8;
		typeHash[typeof(short)] = VarEnum.VT_I2;
		typeHash[typeof(int)] = VarEnum.VT_I4;
		typeHash[typeof(long)] = VarEnum.VT_I8;
		typeHash[typeof(sbyte)] = VarEnum.VT_I1;
		typeHash[typeof(float)] = VarEnum.VT_R4;
		typeHash[typeof(ushort)] = VarEnum.VT_UI2;
		typeHash[typeof(uint)] = VarEnum.VT_UI4;
		typeHash[typeof(ulong)] = VarEnum.VT_UI8;
		typeHash[typeof(string)] = VarEnum.VT_LPWSTR;
		typeHash[typeof(bool?)] = VarEnum.VT_BOOL;
		typeHash[typeof(byte?)] = VarEnum.VT_UI1;
		typeHash[typeof(DateTime?)] = VarEnum.VT_DATE;
		typeHash[typeof(decimal?)] = VarEnum.VT_DECIMAL;
		typeHash[typeof(double?)] = VarEnum.VT_R8;
		typeHash[typeof(short?)] = VarEnum.VT_I2;
		typeHash[typeof(int?)] = VarEnum.VT_I4;
		typeHash[typeof(long?)] = VarEnum.VT_I8;
		typeHash[typeof(sbyte?)] = VarEnum.VT_I1;
		typeHash[typeof(float?)] = VarEnum.VT_R4;
		typeHash[typeof(ushort?)] = VarEnum.VT_UI2;
		typeHash[typeof(uint?)] = VarEnum.VT_UI4;
		typeHash[typeof(ulong?)] = VarEnum.VT_UI8;
	}

	private unsafe static int ConvertDateTimeToFileTime(object datetime, _FILETIME* timestamp)
	{
		long num = Convert.ToDateTime(datetime).ToFileTimeUtc();
		*(int*)timestamp = (int)num;
		*(int*)((ulong)(nint)timestamp + 4uL) = (int)(num >>> 32);
		return 0;
	}

	private unsafe static int MarshalArray(object @object, tagPROPVARIANT* pPropVariant)
	{
		//IL_014b: Expected I8, but got I
		//IL_0134: Expected I, but got I8
		//IL_0224: Expected I8, but got I
		//IL_02f7: Expected I8, but got I
		//IL_03cc: Expected I8, but got I
		//IL_04a5: Expected I8, but got I
		//IL_057d: Expected I8, but got I
		//IL_0655: Expected I8, but got I
		//IL_072d: Expected I8, but got I
		//IL_0805: Expected I8, but got I
		//IL_08de: Expected I8, but got I
		//IL_09b1: Expected I8, but got I
		//IL_0a8a: Expected I8, but got I
		//IL_0b63: Expected I8, but got I
		//IL_0c3c: Expected I8, but got I
		//IL_0d09: Expected I8, but got I
		//IL_0cf4: Expected I, but got I8
		Exception ex = null;
		int result = 0;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out gcroot_003CSystem_003A_003AArray_0020_005E_003E obj);
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bctor_007D(&obj, @object as Array);
			int result2;
			try
			{
				if (global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) == 0)
				{
					result2 = Marshal(string.Empty, pPropVariant);
					goto IL_0041;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			VarEnum varEnum;
			char** ptr;
			try
			{
				*(short*)pPropVariant = 4127;
				if (typeHash.ContainsKey(@object.GetType().GetElementType()))
				{
					varEnum = typeHash[@object.GetType().GetElementType()];
					if (varEnum != VarEnum.VT_LPWSTR)
					{
						goto IL_0168;
					}
					*(short*)pPropVariant = 4127;
					ptr = (char**)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr)
					{
						goto IL_00eb;
					}
					result = -2147024882;
					int num = -2147024882;
					goto IL_00d8;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0041:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return result2;
			IL_0946:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_00d8:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_00eb:
			try
			{
				int num2 = 0;
				for (int i = 0; i < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); i++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(i))
					{
						result = CHelper.FromManagedString(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(i).ToString(), (char**)((long)i * 8L + (nint)ptr));
						num2++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0168:
			short* ptr2;
			try
			{
				if (varEnum == VarEnum.VT_BOOL)
				{
					*(short*)pPropVariant = 4107;
					ptr2 = (short*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 2uL);
					if (0L != (nint)ptr2)
					{
						goto IL_01c9;
					}
					result = -2147024882;
					int num3 = -2147024882;
					goto IL_01b6;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			sbyte* ptr3;
			try
			{
				if (varEnum == VarEnum.VT_I1)
				{
					*(short*)pPropVariant = 4112;
					ptr3 = (sbyte*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0));
					if (0L != (nint)ptr3)
					{
						goto IL_029f;
					}
					result = -2147024882;
					int num4 = -2147024882;
					goto IL_028c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			_FILETIME* ptr4;
			try
			{
				if (varEnum == VarEnum.VT_DATE)
				{
					*(short*)pPropVariant = 4160;
					ptr4 = (_FILETIME*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr4)
					{
						goto IL_0374;
					}
					result = -2147024882;
					int num5 = -2147024882;
					goto IL_0361;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			double* ptr5;
			try
			{
				if (varEnum == VarEnum.VT_DECIMAL)
				{
					*(short*)pPropVariant = 4101;
					ptr5 = (double*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr5)
					{
						goto IL_044a;
					}
					result = -2147024882;
					int num6 = -2147024882;
					goto IL_0437;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			float* ptr6;
			try
			{
				if (varEnum == VarEnum.VT_R4)
				{
					*(short*)pPropVariant = 4100;
					ptr6 = (float*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 4uL);
					if (0L != (nint)ptr6)
					{
						goto IL_0522;
					}
					result = -2147024882;
					int num7 = -2147024882;
					goto IL_050f;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			double* ptr7;
			try
			{
				if (varEnum == VarEnum.VT_R8)
				{
					*(short*)pPropVariant = 4101;
					ptr7 = (double*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr7)
					{
						goto IL_05fa;
					}
					result = -2147024882;
					int num8 = -2147024882;
					goto IL_05e7;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			short* ptr8;
			try
			{
				if (varEnum == VarEnum.VT_I2)
				{
					*(short*)pPropVariant = 4098;
					ptr8 = (short*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 2uL);
					if (0L != (nint)ptr8)
					{
						goto IL_06d2;
					}
					result = -2147024882;
					int num9 = -2147024882;
					goto IL_06bf;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			int* ptr9;
			try
			{
				if (varEnum == VarEnum.VT_I4)
				{
					*(short*)pPropVariant = 4099;
					ptr9 = (int*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 4uL);
					if (0L != (nint)ptr9)
					{
						goto IL_07aa;
					}
					result = -2147024882;
					int num10 = -2147024882;
					goto IL_0797;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			_LARGE_INTEGER* ptr10;
			try
			{
				if (varEnum == VarEnum.VT_I8)
				{
					*(short*)pPropVariant = 4116;
					ptr10 = (_LARGE_INTEGER*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr10)
					{
						goto IL_0883;
					}
					result = -2147024882;
					int num11 = -2147024882;
					goto IL_0870;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			byte* ptr11;
			try
			{
				if (varEnum == VarEnum.VT_UI1)
				{
					*(short*)pPropVariant = 4113;
					ptr11 = (byte*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0));
					if (0L != (nint)ptr11)
					{
						goto IL_0959;
					}
					result = -2147024882;
					int num12 = -2147024882;
					goto IL_0946;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			ushort* ptr12;
			try
			{
				if (varEnum == VarEnum.VT_UI2)
				{
					*(short*)pPropVariant = 4114;
					ptr12 = (ushort*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 2uL);
					if (0L != (nint)ptr12)
					{
						goto IL_0a2f;
					}
					result = -2147024882;
					int num13 = -2147024882;
					goto IL_0a1c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			uint* ptr13;
			try
			{
				if (varEnum == VarEnum.VT_UI4)
				{
					*(short*)pPropVariant = 4115;
					ptr13 = (uint*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 4uL);
					if (0L != (nint)ptr13)
					{
						goto IL_0b08;
					}
					result = -2147024882;
					int num14 = -2147024882;
					goto IL_0af5;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			_ULARGE_INTEGER* ptr14;
			try
			{
				if (varEnum == VarEnum.VT_UI8)
				{
					*(short*)pPropVariant = 4117;
					ptr14 = (_ULARGE_INTEGER*)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
					if (0L != (nint)ptr14)
					{
						goto IL_0be1;
					}
					result = -2147024882;
					int num15 = -2147024882;
					goto IL_0bce;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			char** ptr15;
			try
			{
				*(short*)pPropVariant = 4127;
				ptr15 = (char**)global::_003CModule_003E.CoTaskMemAlloc((ulong)global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0) * 8uL);
				if (0L == (nint)ptr15)
				{
					result = -2147024882;
					int num16 = -2147024882;
					goto IL_0c9d;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			try
			{
				int num17 = 0;
				for (int j = 0; j < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); j++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(j))
					{
						result = CHelper.FromManagedString(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(j).ToString(), (char**)((long)j * 8L + (nint)ptr15));
						num17++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr15;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num17;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_01b6:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_01c9:
			try
			{
				int num18 = 0;
				for (int k = 0; k < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); k++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(k))
					{
						*(short*)((long)k * 2L + (nint)ptr2) = Convert.ToInt16(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(k));
						num18++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr2;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num18;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0959:
			try
			{
				int num19 = 0;
				for (int l = 0; l < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); l++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(l))
					{
						*(byte*)((ulong)l + (ulong)(nint)ptr11) = Convert.ToByte(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(l));
						num19++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr11;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num19;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_028c:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_029f:
			try
			{
				int num20 = 0;
				for (int m = 0; m < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); m++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(m))
					{
						*(sbyte*)((ulong)m + (ulong)(nint)ptr3) = Convert.ToSByte(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(m));
						num20++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr3;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num20;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0be1:
			try
			{
				int num21 = 0;
				for (int n = 0; n < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); n++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(n))
					{
						*(ulong*)((long)n * 8L + (nint)ptr14) = Convert.ToUInt64(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(n));
						num21++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr14;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num21;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0361:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_0374:
			try
			{
				int num22 = 0;
				System.Runtime.CompilerServices.Unsafe.SkipInit(out _FILETIME fILETIME);
				for (int num23 = 0; num23 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num23++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num23))
					{
						result = ConvertDateTimeToFileTime(@object, &fILETIME);
						// IL cpblk instruction
						System.Runtime.CompilerServices.Unsafe.CopyBlockUnaligned((long)num23 * 8L + (nint)ptr4, ref fILETIME, 8);
						num22++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr4;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num22;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0a1c:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_0437:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_044a:
			try
			{
				int num24 = 0;
				for (int num25 = 0; num25 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num25++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num25))
					{
						*(double*)((long)num25 * 8L + (nint)ptr5) = Convert.ToDouble(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num25));
						num24++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr5;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num24;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0a2f:
			try
			{
				int num26 = 0;
				for (int num27 = 0; num27 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num27++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num27))
					{
						*(ushort*)((long)num27 * 2L + (nint)ptr12) = Convert.ToUInt16(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num27));
						num26++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr12;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num26;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_050f:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_0522:
			try
			{
				int num28 = 0;
				for (int num29 = 0; num29 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num29++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num29))
					{
						*(float*)((long)num29 * 4L + (nint)ptr6) = Convert.ToSingle(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num29));
						num28++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr6;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num28;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0d20:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			goto end_IL_0005;
			IL_05e7:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_05fa:
			try
			{
				int num30 = 0;
				for (int num31 = 0; num31 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num31++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num31))
					{
						*(double*)((long)num31 * 8L + (nint)ptr7) = Convert.ToDouble(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num31));
						num30++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr7;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num30;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0af5:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_06bf:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_06d2:
			try
			{
				int num32 = 0;
				for (int num33 = 0; num33 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num33++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num33))
					{
						*(short*)((long)num33 * 2L + (nint)ptr8) = Convert.ToInt16(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num33));
						num32++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr8;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num32;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0b08:
			try
			{
				int num34 = 0;
				for (int num35 = 0; num35 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num35++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num35))
					{
						*(uint*)((long)num35 * 4L + (nint)ptr13) = Convert.ToUInt32(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num35));
						num34++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr13;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num34;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0797:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_07aa:
			try
			{
				int num36 = 0;
				for (int num37 = 0; num37 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num37++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num37))
					{
						*(int*)((long)num37 * 4L + (nint)ptr9) = Convert.ToInt32(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num37));
						num36++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr9;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num36;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0c9d:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_0870:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			IL_0883:
			try
			{
				int num38 = 0;
				for (int num39 = 0; num39 < global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetLength(0); num39++)
				{
					if (null != global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num39))
					{
						*(long*)((long)num39 * 8L + (nint)ptr10) = Convert.ToInt64(global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_002D_003E(&obj).GetValue(num39));
						num38++;
					}
				}
				*(long*)((ulong)(nint)pPropVariant + 16uL) = (nint)ptr10;
				*(int*)((ulong)(nint)pPropVariant + 8uL) = num38;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<gcroot_003CSystem_003A_003AArray_0020_005E_003E*, void>)(&global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D), &obj);
				throw;
			}
			goto IL_0d20;
			IL_0bce:
			global::_003CModule_003E.gcroot_003CSystem_003A_003AArray_0020_005E_003E_002E_007Bdtor_007D(&obj);
			return -2147024882;
			end_IL_0005:;
		}
		catch (Exception ex2)
		{
			CHelper.Log(ex2, &result);
		}
		return result;
	}
}
