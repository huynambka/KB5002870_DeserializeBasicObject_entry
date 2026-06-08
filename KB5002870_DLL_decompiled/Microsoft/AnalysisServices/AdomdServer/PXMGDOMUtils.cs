using System;
using System.Collections;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.AdomdServer;

internal sealed class PXMGDOMUtils
{
	public unsafe static int ConvertRuntimeToVariant(PFContext* in_pContext, object in_pObject, int in_bindingVarType, PFVariant* out_pVariant)
	{
		//IL_0118: Expected I, but got I8
		//IL_02d2->IL02d2: Incompatible stack types: I8 vs Ref
		//IL_039e->IL039e: Incompatible stack types: I8 vs Ref
		int num;
		if (in_pObject == null)
		{
			num = global::_003CModule_003E.PFVariantBase_002ESetNull((PFVariantBase*)out_pVariant);
			if (num >= 0)
			{
				num = 0;
			}
		}
		else
		{
			Type type = in_pObject.GetType();
			if ((object)type == typeof(byte[]))
			{
				byte[] array = in_pObject as byte[];
				uint length = (uint)array.Length;
				if (length != 0)
				{
					fixed (byte* ptr = &array[0])
					{
						long num2;
						long num3;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
						try
						{
							num2 = length;
							num3 = global::_003CModule_003E.PFBase64_002EGetEncodeSize(num2);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
							try
							{
								num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc(in_pContext), global::_003CModule_003E.PFContext_002EGetCollation(in_pContext));
								if (num < 0)
								{
									goto end_IL_0067;
								}
								goto end_IL_0051;
								end_IL_0067:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
								throw;
							}
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
							goto end_IL_0051_2;
							end_IL_0051:;
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAutoStringUpdate pFAutoStringUpdate);
						try
						{
							try
							{
								global::_003CModule_003E.PFAutoStringUpdate_002E_007Bctor_007D(&pFAutoStringUpdate, (PFBaseString*)(&pFString));
								try
								{
									num = global::_003CModule_003E.PFAutoStringUpdate_002EBeginUpdate(&pFAutoStringUpdate, num3, global::_003CModule_003E.PFContext_002EGetStringAlloc(in_pContext));
									if (num < 0)
									{
										goto end_IL_00b1;
									}
									goto end_IL_00a7;
									end_IL_00b1:;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAutoStringUpdate*, void>)(&global::_003CModule_003E.PFAutoStringUpdate_002E_007Bdtor_007D), &pFAutoStringUpdate);
									throw;
								}
								global::_003CModule_003E.PFAutoStringUpdate_002E_007Bdtor_007D(&pFAutoStringUpdate);
								goto IL_00ee;
								end_IL_00a7:;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
								throw;
							}
							goto end_IL_00a7_2;
							IL_00ee:
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
							goto end_IL_0051_2;
							end_IL_00a7_2:;
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
						try
						{
							try
							{
								try
								{
									ushort** ptr2 = global::_003CModule_003E.PFAutoStringUpdate_002E_002EAEAPEAG(&pFAutoStringUpdate);
									global::_003CModule_003E.PFBase64_002EEncode(ptr, num2, (ushort*)(*(ulong*)ptr2));
									ushort** ptr3 = global::_003CModule_003E.PFAutoStringUpdate_002E_002EAEAPEAG(&pFAutoStringUpdate);
									*(short*)(num3 * 2 + *(long*)ptr3) = 0;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAutoStringUpdate*, void>)(&global::_003CModule_003E.PFAutoStringUpdate_002E_007Bdtor_007D), &pFAutoStringUpdate);
									throw;
								}
								global::_003CModule_003E.PFAutoStringUpdate_002E_007Bdtor_007D(&pFAutoStringUpdate);
								global::_003CModule_003E.PFVariantBase_002EAttachString((PFVariantBase*)out_pVariant, (PFBaseString*)(&pFString));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
								throw;
							}
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
						end_IL_0051_2:;
					}
				}
				else
				{
					num = global::_003CModule_003E.PFVariantBase_002ESetNull((PFVariantBase*)out_pVariant);
					if (num < 0)
					{
					}
				}
			}
			else if ((object)type == typeof(DBNull))
			{
				num = global::_003CModule_003E.PFVariantBase_002ESetNull((PFVariantBase*)out_pVariant);
				if (num < 0)
				{
				}
			}
			else if ((object)type == typeof(string))
			{
				string text = in_pObject.ToString();
				ref byte reference = ref *(byte*)text;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr4 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					try
					{
						num = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)out_pVariant, (ushort*)ptr4, text.Length, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(in_pContext), global::_003CModule_003E.PFContext_002EGetCollation(in_pContext));
						if (num < 0)
						{
							goto end_IL_01cf;
						}
						goto end_IL_01cf_2;
						end_IL_01cf:;
					}
					catch
					{
						//try-fault
						ptr4 = null;
						throw;
					}
					end_IL_01cf_2:;
				}
			}
			else if ((object)type == typeof(decimal))
			{
				if (in_bindingVarType != 13 && in_bindingVarType != 12)
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out tagVARIANT tagVARIANT);
					global::_003CModule_003E.PFVARIANTWrap_002EVarInit(&tagVARIANT);
					IntPtr pDstNativeVariant = new IntPtr(&tagVARIANT);
					Marshal.GetNativeVariantForObject(in_pObject, pDstNativeVariant);
					num = global::_003CModule_003E.VariantChangeType(&tagVARIANT, &tagVARIANT, 0, (ushort)in_bindingVarType);
					if (num < 0)
					{
						num = global::_003CModule_003E.PFSetLastErrorFromHResult(num);
					}
					else
					{
						num = global::_003CModule_003E.PFVariantBase_002EAttachVARIANT((PFVariantBase*)out_pVariant, &tagVARIANT, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(in_pContext), global::_003CModule_003E.PFContext_002EGetCollation(in_pContext));
						if (num < 0)
						{
						}
					}
				}
				else
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out tagCY tagCY);
					*(long*)(&tagCY) = decimal.ToOACurrency(!(in_pObject is decimal) ? ref *(decimal*)null : ref (decimal)in_pObject);
					num = global::_003CModule_003E.PFVariantBase_002ESetCy((PFVariantBase*)out_pVariant, tagCY);
					if (num < 0)
					{
					}
				}
			}
			else if ((object)type == typeof(Guid))
			{
				fixed (byte* ptr5 = &(in_pObject is Guid ? ref (Guid)in_pObject : ref *(Guid*)null).ToByteArray()[0])
				{
					try
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out global::_GUID gUID);
						global::_003CModule_003E.PFCopyMemory_003Cstruct_0020_GUID_003E(&gUID, (global::_GUID*)ptr5, 1uL);
						num = global::_003CModule_003E.PFVariantBase_002ESetGUID((PFVariantBase*)out_pVariant, &gUID, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(in_pContext));
						if (num < 0)
						{
							goto end_IL_02df;
						}
						goto end_IL_02df_2;
						end_IL_02df:;
					}
					catch
					{
						//try-fault
						ptr5 = null;
						throw;
					}
					end_IL_02df_2:;
				}
			}
			else if ((object)type == typeof(DateTime))
			{
				ref DateTime reference2 = ref !(in_pObject is DateTime) ? ref *(DateTime*)null : ref (DateTime)in_pObject;
				DateTimeKind kind = reference2.Kind;
				DateTime dateTime = default(DateTime);
				num = global::_003CModule_003E.PFVariantBase_002ESetDate((PFVariantBase*)out_pVariant, ((DateTimeKind.Local != kind) ? reference2 : reference2.ToUniversalTime()).ToOADate());
				if (num < 0)
				{
				}
			}
			else if ((object)type == typeof(DateTimeOffset))
			{
				num = global::_003CModule_003E.PFVariantBase_002ESetDate((PFVariantBase*)out_pVariant, (in_pObject is DateTimeOffset ? ref (DateTimeOffset)in_pObject : ref *(DateTimeOffset*)null).DateTime.ToOADate());
				if (num < 0)
				{
				}
			}
			else if ((object)type == typeof(TimeSpan))
			{
				ref TimeSpan reference3 = ref !(in_pObject is TimeSpan) ? ref *(TimeSpan*)null : ref (TimeSpan)in_pObject;
				switch (in_bindingVarType)
				{
				case 7:
				{
					DateTime dateTime2 = new DateTime(1899, 12, 30, 0, 0, 0, DateTimeKind.Utc);
					num = global::_003CModule_003E.PFVariantBase_002ESetDate((PFVariantBase*)out_pVariant, (dateTime2 + reference3).ToOADate());
					if (num < 0)
					{
					}
					break;
				}
				case 5:
					num = global::_003CModule_003E.PFVariantBase_002ESetR8((PFVariantBase*)out_pVariant, (double)reference3.Ticks / 864000000000.0);
					if (num < 0)
					{
					}
					break;
				default:
				{
					string text2 = reference3.ToString();
					ref byte reference4 = ref *(byte*)text2;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference4) != null)
					{
						reference4 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference4)));
					}
					fixed (char* ptr6 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference4))
					{
						try
						{
							num = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)out_pVariant, (ushort*)ptr6, text2.Length, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(in_pContext), global::_003CModule_003E.PFGetBinaryCollation());
							if (num >= 0)
							{
								break;
							}
						}
						catch
						{
							//try-fault
							ptr6 = null;
							throw;
						}
					}
					break;
				}
				}
			}
			else
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out tagVARIANT tagVARIANT2);
				global::_003CModule_003E.PFVARIANTWrap_002EVarInit(&tagVARIANT2);
				IntPtr pDstNativeVariant2 = new IntPtr(&tagVARIANT2);
				Marshal.GetNativeVariantForObject(in_pObject, pDstNativeVariant2);
				num = global::_003CModule_003E.PFVariantBase_002EAttachVARIANT((PFVariantBase*)out_pVariant, &tagVARIANT2);
			}
		}
		return num;
	}

	public unsafe static int ConvertRuntimeToVariant(PFContext* in_pContext, object in_pObject, PFVariant* out_pVariant)
	{
		return ConvertRuntimeToVariant(in_pContext, in_pObject, 13, out_pVariant);
	}

	public unsafe static object ConvertFormulaToRuntime(MDContext* in_pMDContext, Type in_pType, MDFormula* in_pFormula)
	{
		//Discarded unreachable code: IL_007c
		//IL_0040: Expected I, but got I8
		if (in_pMDContext != null && in_pFormula != null)
		{
			if ((object)in_pType == typeof(Expression))
			{
				return new Expression(in_pFormula);
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			object result;
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue**, int>)(*(ulong*)(*(long*)in_pFormula + 536)))((nint)in_pFormula, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = ConvertValueToRuntime(in_pMDContext, in_pType, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
			return result;
		}
		throw new ArgumentException();
	}

	public unsafe static void CanConvertFormulaToRuntime(MDContext* in_pMDContext, Type in_pType, MDFormula* in_pFormula, long* out_rConvertWeight)
	{
		//IL_0048: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
		if (in_pMDContext != null && in_pFormula != null)
		{
			long num = global::_003CModule_003E.PFGetErrorsCount();
			if ((object)in_pType == typeof(Expression))
			{
				*out_rConvertWeight = 1L;
				return;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue**, int>)(*(ulong*)(*(long*)in_pFormula + 536)))((nint)in_pFormula, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E))) >= 0)
				{
					CanConvertValueToRuntime(in_pMDContext, in_pType, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)), out_rConvertWeight);
					goto IL_006c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			try
			{
				global::_003CModule_003E.PFResetLastError(num);
				*out_rConvertWeight = 0L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
			return;
		}
		throw new ArgumentException();
		IL_006c:
		global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
	}

	public unsafe static object ConvertScalarFormulaToRuntime(MDContext* in_pMDContext, Type in_pType, MDFormula* in_pFormula)
	{
		//Discarded unreachable code: IL_016b
		//IL_0046: Expected I, but got I8
		//IL_0084: Expected I, but got I8
		//IL_00a3: Expected I, but got I8
		//IL_00be: Expected I, but got I8
		//IL_00eb: Expected I, but got I8
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
		object result;
		if (in_pMDContext != null && in_pFormula != null)
		{
			if ((object)in_pType == typeof(Expression))
			{
				return new Expression(in_pFormula);
			}
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue**, int>)(*(ulong*)(*(long*)in_pFormula + 536)))((nint)in_pFormula, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				if ((object)in_pType == typeof(object))
				{
					_PFNoAddRefReleaseOnPFComPtr_003CMDValue_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002D_003E((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E));
					if (11 != ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ptr + 560)))((nint)ptr))
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
						global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
						try
						{
							MDXUtils* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
							int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr2 + 272)))((nint)ptr2, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							_PFNoAddRefReleaseOnPFComPtr_003CMDValue_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002D_003E((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E));
							int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002A((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
							if (num3 < 0)
							{
								throw new AdomdException(num3, revertToErrorCount);
							}
							result = ConvertValueToRuntime(in_pMDContext, in_pType, (MDValue*)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002EPEAVMDScalar_0040_0040((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
						goto IL_012f;
					}
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			object result2;
			try
			{
				result2 = ConvertValueToRuntime(in_pMDContext, in_pType, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
			return result2;
		}
		throw new ArgumentException();
		IL_012f:
		global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
		return result;
	}

	public unsafe static object ConvertValueToRuntime(MDContext* in_pMDContext, Type in_pType, MDValue* in_pValue)
	{
		//Discarded unreachable code: IL_144a
		//IL_0010: Expected I, but got I8
		//IL_07d1: Expected I, but got I8
		//IL_0141: Expected I, but got I8
		//IL_02c6: Expected I, but got I8
		//IL_0496: Expected I, but got I8
		//IL_033a: Expected I, but got I8
		//IL_050a: Expected I, but got I8
		//IL_03ae: Expected I, but got I8
		//IL_057e: Expected I, but got I8
		//IL_0422: Expected I, but got I8
		//IL_05f2: Expected I, but got I8
		//IL_0666: Expected I, but got I8
		//IL_06da: Expected I, but got I8
		//IL_074e: Expected I, but got I8
		//IL_024c: Expected I, but got I8
		//IL_008a: Expected I, but got I8
		//IL_07f8: Expected I, but got I8
		//IL_02ea: Expected I, but got I8
		//IL_04ba: Expected I, but got I8
		//IL_035e: Expected I, but got I8
		//IL_052e: Expected I, but got I8
		//IL_03d2: Expected I, but got I8
		//IL_05a2: Expected I, but got I8
		//IL_0446: Expected I, but got I8
		//IL_0616: Expected I, but got I8
		//IL_068a: Expected I, but got I8
		//IL_06fe: Expected I, but got I8
		//IL_0772: Expected I, but got I8
		//IL_0271: Expected I, but got I8
		//IL_085b: Expected I, but got I8
		//IL_0177: Expected I, but got I8
		//IL_00c0: Expected I, but got I8
		//IL_08d3: Expected I, but got I8
		//IL_0935: Expected I, but got I8
		//IL_09a0: Expected I, but got I8
		//IL_0a05: Expected I, but got I8
		//IL_0b44: Expected I, but got I8
		//IL_11f7: Expected I, but got I8
		//IL_0c8f: Expected I, but got I8
		//IL_0a3b: Expected I, but got I8
		//IL_0caf: Expected I, but got I8
		//IL_0cd8: Expected I, but got I8
		//IL_0b7d: Expected I, but got I8
		//IL_13cd: Expected I, but got I8
		//IL_0a5f: Expected I, but got I8
		//IL_1378: Expected I, but got I8
		//IL_109b: Expected I, but got I8
		//IL_0d12: Expected I, but got I8
		//IL_0ba4: Expected I, but got I8
		//IL_0a89: Expected I, but got I8
		//IL_13f5: Expected I, but got I8
		//IL_13ef: Expected I, but got I8
		//IL_1323: Expected I, but got I8
		//IL_10bc: Expected I, but got I8
		//IL_0bd1: Expected I, but got I8
		//IL_12ce: Expected I, but got I8
		//IL_1265: Expected I, but got I8
		//IL_1180: Expected I, but got I8
		//IL_1115: Expected I, but got I8
		//IL_00e4->IL00e9: Incompatible stack types: I vs Ref
		//IL_0d30->IL0d30: Incompatible stack types: I8 vs Ref
		MDXUtils* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E6);
		object result9;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		int num7;
		switch (Type.GetTypeCode(in_pType))
		{
		case TypeCode.String:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E16);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E16);
			object result18;
			try
			{
				int num19 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E16)));
				if (num19 < 0)
				{
					throw new AdomdException(num19, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString4);
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString4);
				try
				{
					num19 = global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E16)) + 16uL), &pFString4, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext));
					if (num19 < 0)
					{
						throw new AdomdException(num19, revertToErrorCount);
					}
					result18 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString4)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString4))));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString4);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString4);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E16);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E16);
			return result18;
		}
		case TypeCode.Char:
		{
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E6);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString3);
			ushort* ptr5;
			try
			{
				int num13 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)));
				if (num13 < 0)
				{
					throw new AdomdException(num13, revertToErrorCount);
				}
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString3);
				try
				{
					num13 = global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)) + 16uL), &pFString3, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext));
					if (num13 < 0)
					{
						throw new AdomdException(num13, revertToErrorCount);
					}
					if (0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString3)))
					{
						goto IL_01a2;
					}
					ptr5 = global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString3));
					if (*ptr5 == 0)
					{
						goto IL_01a2;
					}
					goto end_IL_0159;
					IL_01a2:
					result9 = '\0';
					goto IL_01ba;
					end_IL_0159:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString3);
					throw;
				}
				goto end_IL_0129;
				IL_01ba:
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString3);
				goto IL_01d1;
				end_IL_0129:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			try
			{
				try
				{
					result9 = new string((char*)ptr5)[0];
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString3);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString3);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			return result9;
		}
		case TypeCode.DateTime:
		{
			double d = 0.0;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E14);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E14);
			object result16;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E14)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				num = global::_003CModule_003E.PFVariantBase_002EGetAsDate((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E14)) + 16uL), &d, global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result16 = DateTime.FromOADate(d);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E14);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E14);
			return result16;
		}
		case TypeCode.SByte:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E7);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E7);
			object result10;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out sbyte b);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsI1((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)) + 16uL), &b, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result10 = b;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
			return result10;
		}
		case TypeCode.Int16:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E4);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E4);
			object result7;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out short num11);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsI2((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)) + 16uL), &num11, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result7 = num11;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
			return result7;
		}
		case TypeCode.Int32:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E15);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E15);
			object result17;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E15)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num18);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsI4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E15)) + 16uL), &num18, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result17 = num18;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E15);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E15);
			return result17;
		}
		case TypeCode.Int64:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E10);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E10);
			object result13;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E10)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out long num15);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsI8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E10)) + 16uL), &num15, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result13 = num15;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E10);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E10);
			return result13;
		}
		case TypeCode.Byte:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E8);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E8);
			object result11;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E8)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte b2);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsUI1((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E8)) + 16uL), &b2, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result11 = b2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E8);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E8);
			return result11;
		}
		case TypeCode.UInt16:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E9);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E9);
			object result12;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E9)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num14);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsUI2((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E9)) + 16uL), &num14, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result12 = num14;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E9);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E9);
			return result12;
		}
		case TypeCode.UInt32:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E5);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E5);
			object result8;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num12);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsUI4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)) + 16uL), &num12, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result8 = num12;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
			return result8;
		}
		case TypeCode.UInt64:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E3);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E3);
			object result6;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ulong num10);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsUI8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)) + 16uL), &num10, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result6 = num10;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
			return result6;
		}
		case TypeCode.Single:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E17);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E17);
			object result15;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E17)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out float num20);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsR4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E17)) + 16uL), &num20, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result15 = num20;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E17);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E17);
			return result15;
		}
		case TypeCode.Double:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E13);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E13);
			object result15;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E13)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out double num17);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsR8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E13)) + 16uL), &num17, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result15 = num17;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E13);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E13);
			return result15;
		}
		case TypeCode.Decimal:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E12);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E12);
			object result14;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E12)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out double num16);
				num = global::_003CModule_003E.PFVariantBase_002EGetAsR8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E12)) + 16uL), &num16, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result14 = Convert.ToDecimal(num16, CultureInfo.InvariantCulture);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E12);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E12);
			return result14;
		}
		case TypeCode.Boolean:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E11);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E11);
			object result;
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E11)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				bool flag = false;
				num = global::_003CModule_003E.PFVariantBase_002EGetAsBool((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E11)) + 16uL), &flag, global::_003CModule_003E.PFGetBinaryCollation());
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				bool flag2 = (flag ? true : false);
				result = flag2;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E11);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E11);
			return result;
		}
		default:
			{
				if (in_pType.IsArray)
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDArray_003E pFComPtr_003CMDArray_003E);
					global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bctor_007D(&pFComPtr_003CMDArray_003E);
					object result;
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDArray**, int>)(*(ulong*)(*(long*)in_pValue + 544)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDArray_003E_002E_0026((PFComPtrWithParent_003CMDArray_003E*)(&pFComPtr_003CMDArray_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = ConvertArrayToRuntime(in_pMDContext, in_pType, global::_003CModule_003E.PFComPtrWithParent_003CMDArray_003E_002E_002EPEAVMDArray_0040_0040((PFComPtrWithParent_003CMDArray_003E*)(&pFComPtr_003CMDArray_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDArray_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D), &pFComPtr_003CMDArray_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D(&pFComPtr_003CMDArray_003E);
					return result;
				}
				if ((object)in_pType == typeof(MDXValue))
				{
					return new MDXValue(in_pValue);
				}
				if ((object)in_pType == typeof(Set))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
					object result;
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet**, int>)(*(ulong*)(*(long*)in_pValue + 528)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
					return result;
				}
				if ((object)in_pType == typeof(Tuple))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
					global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
					object result;
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple**, int>)(*(ulong*)(*(long*)in_pValue + 536)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = new Tuple(global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
					return result;
				}
				if ((object)in_pType == typeof(Member))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
					global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
					object result;
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember**, long, int>)(*(ulong*)(*(long*)in_pValue + 424)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), -1L);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						result = new Member(global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
					return result;
				}
				if ((object)in_pType == typeof(Hierarchy))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFHier_003E pFComPtr_003CMDFHier_003E);
					global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bctor_007D(&pFComPtr_003CMDFHier_003E);
					object result2;
					try
					{
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFHier**, int>)(*(ulong*)(*(long*)in_pValue + 472)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_0026((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)));
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
						try
						{
							num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue*, MDFormula**, int>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr, in_pMDContext, (MDValue*)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_002EPEAVMDFHier_0040_0040((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
							if (num < 0)
							{
								throw new AdomdException(num, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
							try
							{
								num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), null);
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFormula*, byte, PFString*, int>)(*(ulong*)(*(long*)ptr + 312)))((nint)ptr, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)), 1, &pFString);
								if (num < 0)
								{
									throw new AdomdException(num, revertToErrorCount);
								}
								CubeDef currentCube_Exception = Context.CurrentCube_Exception;
								ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)));
								result2 = currentCube_Exception.GetSchemaObject(SchemaObjectType.ObjectTypeHierarchy, new string((char*)value)) as Hierarchy;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
								throw;
							}
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
					return result2;
				}
				if ((object)in_pType == typeof(Level))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFLevel_003E pFComPtr_003CMDFLevel_003E);
					global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bctor_007D(&pFComPtr_003CMDFLevel_003E);
					object result3;
					try
					{
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFLevel**, int>)(*(ulong*)(*(long*)in_pValue + 464)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_0026((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E2);
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E2);
						try
						{
							num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue*, MDFormula**, int>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr, in_pMDContext, (MDValue*)global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_002EPEAVMDFLevel_0040_0040((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)));
							if (num2 < 0)
							{
								throw new AdomdException(num2, revertToErrorCount);
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
							global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
							try
							{
								num2 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), null);
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFormula*, byte, PFString*, int>)(*(ulong*)(*(long*)ptr + 312)))((nint)ptr, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_002EPEAVMDFormula_0040_0040((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E2)), 1, &pFString2);
								if (num2 < 0)
								{
									throw new AdomdException(num2, revertToErrorCount);
								}
								CubeDef currentCube_Exception2 = Context.CurrentCube_Exception;
								ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString2))) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString2)));
								result3 = currentCube_Exception2.GetSchemaObject(SchemaObjectType.ObjectTypeLevel, new string((char*)value2)) as Level;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
								throw;
							}
							global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E2);
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
					return result3;
				}
				if ((object)in_pType == typeof(DataTable))
				{
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
					DataTable dataTable;
					try
					{
						int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						PFIDBBaseReader* ptr2 = (PFIDBBaseReader*)global::_003CModule_003E.PFVariantBase_002EGetIUnknown((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL));
						dataTable = new DataTable();
						dataTable.Locale = CultureInfo.InvariantCulture;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out long num4);
						num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long*, int>)(*(ulong*)(*(long*)ptr2 + 424)))((nint)ptr2, &num4);
						if (num3 < 0)
						{
							throw new AdomdException(num3, revertToErrorCount);
						}
						long num5 = 0L;
						if (0 < num4)
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFDBColumnInfo* ptr3);
							do
							{
								DataColumn dataColumn = new DataColumn();
								num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFDBColumnInfo**, int>)(*(ulong*)(*(long*)ptr2 + 432)))((nint)ptr2, num5, &ptr3);
								if (num3 >= 0)
								{
									ulong num6 = *(ulong*)ptr3;
									ushort* value3 = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0 == num6 ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)num6);
									dataColumn.ColumnName = new string((char*)value3);
									Type typeFromHandle;
									switch (*(int*)((ulong)(nint)ptr3 + 8uL))
									{
									case 11:
										typeFromHandle = typeof(bool);
										break;
									case 16:
										typeFromHandle = typeof(sbyte);
										break;
									case 2:
										typeFromHandle = typeof(short);
										break;
									case 3:
										typeFromHandle = typeof(int);
										break;
									case 20:
										typeFromHandle = typeof(long);
										break;
									case 17:
										typeFromHandle = typeof(byte);
										break;
									case 18:
										typeFromHandle = typeof(ushort);
										break;
									case 19:
										typeFromHandle = typeof(uint);
										break;
									case 21:
										typeFromHandle = typeof(ulong);
										break;
									case 4:
										typeFromHandle = typeof(float);
										break;
									case 5:
										typeFromHandle = typeof(double);
										break;
									case 6:
										typeFromHandle = typeof(long);
										break;
									case 7:
									case 133:
									case 135:
										typeFromHandle = typeof(DateTime);
										break;
									default:
										typeFromHandle = typeof(string);
										break;
									}
									dataColumn.DataType = typeFromHandle;
									if ((object)typeFromHandle == typeof(string))
									{
										dataColumn.MaxLength = (int)(*(long*)((ulong)(nint)ptr3 + 24uL));
									}
									dataColumn.AllowDBNull = (byte)((uint)(byte)(*(byte*)((ulong)(nint)ptr3 + 32uL) & 8) >> 3) != 0;
									dataTable.Columns.Add(dataColumn);
									num5++;
									continue;
								}
								throw new AdomdException(num3, revertToErrorCount);
							}
							while (num5 < num4);
						}
						num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ptr2 + 440)))((nint)ptr2);
						if (num7 < 0)
						{
							throw new AdomdException(num7, revertToErrorCount);
						}
						num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ptr2 + 448)))((nint)ptr2);
						if (num7 < 0)
						{
							goto IL_118a;
						}
						while (0 == num7)
						{
							DataRow dataRow = dataTable.NewRow();
							long num8 = 0L;
							if (0 >= num4)
							{
								goto IL_1161;
							}
							while (true)
							{
								DataColumn dataColumn2 = dataTable.Columns[(int)num8];
								global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
								try
								{
									num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 536)))((nint)ptr2, num8, &pFVariant);
									if (num7 < 0)
									{
										break;
									}
									object value4 = ConvertVariantToRuntime(in_pMDContext, dataColumn2.DataType, &pFVariant);
									dataRow[dataColumn2] = value4;
									goto IL_114d;
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
									throw;
								}
								IL_114d:
								global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
								num8++;
								if (num8 < num4)
								{
									continue;
								}
								goto IL_1161;
							}
							goto IL_11ae;
							IL_1161:
							dataTable.Rows.Add(dataRow);
							num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ptr2 + 448)))((nint)ptr2);
							if (num7 >= 0)
							{
								continue;
							}
							goto IL_118a;
						}
						goto end_IL_0c77;
						IL_118a:
						throw new AdomdException(num7, revertToErrorCount);
						end_IL_0c77:;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
					return dataTable;
				}
				if ((object)in_pType == typeof(object))
				{
					switch (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
					{
					default:
					{
						AdomdException ex = new AdomdException(-1056309090);
						ex.AddLastErrorNote(in_pType.ToString(), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04GPMDFGEJ_0040type_003F_0024AA_0040)));
						throw ex;
					}
					case 11:
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDArray_003E pFComPtr_003CMDArray_003E2);
						global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bctor_007D(&pFComPtr_003CMDArray_003E2);
						object result5;
						try
						{
							int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDArray**, int>)(*(ulong*)(*(long*)in_pValue + 544)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDArray_003E_002E_0026((PFComPtrWithParent_003CMDArray_003E*)(&pFComPtr_003CMDArray_003E2)));
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount);
							}
							result5 = ConvertArrayToRuntime(in_pMDContext, typeof(object), global::_003CModule_003E.PFComPtrWithParent_003CMDArray_003E_002E_002EPEAVMDArray_0040_0040((PFComPtrWithParent_003CMDArray_003E*)(&pFComPtr_003CMDArray_003E2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDArray_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D), &pFComPtr_003CMDArray_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D(&pFComPtr_003CMDArray_003E2);
						return result5;
					}
					case 4:
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E2);
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E2);
						object result5;
						try
						{
							int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember**, long, int>)(*(ulong*)(*(long*)in_pValue + 424)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E2)), -1L);
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount);
							}
							result5 = new Member(global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_002EPEAVMDMember_0040_0040((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E2);
						return result5;
					}
					case 3:
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E2);
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E2);
						object result5;
						try
						{
							int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple**, int>)(*(ulong*)(*(long*)in_pValue + 536)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E2)));
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount);
							}
							result5 = new Tuple(global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_002EPEAVMDFTuple_0040_0040((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E2);
						return result5;
					}
					case 2:
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E2);
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E2);
						object result5;
						try
						{
							int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet**, int>)(*(ulong*)(*(long*)in_pValue + 528)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount);
							}
							result5 = new Set(global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_002EPEAVMDSet_0040_0040((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E2)));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E2);
						return result5;
					}
					case 1:
					{
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E2);
						global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E2);
						object result4;
						try
						{
							int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2)));
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount);
							}
							MDScalar* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002EPEAVMDScalar_0040_0040((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2));
							ptr4 = (MDScalar*)((ptr4 == null) ? 0 : ((ulong)(nint)ptr4 + 16uL));
							result4 = ConvertVariantToRuntime(global::_003CModule_003E.MDContext_002EGetGeneralAlloc(in_pMDContext), global::_003CModule_003E.PFGetBinaryCollation(), (PFVariant*)ptr4);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E2);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E2);
						return result4;
					}
					}
				}
				AdomdException ex2 = new AdomdException(-1056309090);
				ex2.AddLastErrorNote(in_pType.ToString(), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04GPMDFGEJ_0040type_003F_0024AA_0040)));
				throw ex2;
			}
			IL_11ae:
			try
			{
				try
				{
					throw new AdomdException(num7, revertToErrorCount);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
				throw;
			}
			IL_01d1:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			return result9;
		}
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe static object ConvertVariantToRuntime(PFIAllocator* in_pAlloc, PFICollation* in_pCollation, PFVariant* in_pValue)
	{
		if (global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)in_pValue) == 8)
		{
			return ConvertVariantToRuntime(in_pAlloc, in_pCollation, typeof(string), in_pValue);
		}
		IntPtr pSrcNativeVariant = new IntPtr(in_pValue);
		return Marshal.GetObjectForNativeVariant(pSrcNativeVariant);
	}

	public unsafe static object ConvertVariantToRuntime(MDContext* in_pMDContext, PFVariant* in_pValue)
	{
		//IL_0019: Expected I, but got I8
		return ConvertVariantToRuntime(in_pCollation: (global::_003CModule_003E.MDContext_002EGetExecCtx(in_pMDContext) == null) ? null : global::_003CModule_003E.PCExecutionContext_002EGetCollation(global::_003CModule_003E.MDContext_002EGetExecCtx(in_pMDContext)), in_pAlloc: global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), in_pValue: in_pValue);
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe static object ConvertVariantToRuntime(PFIAllocator* in_pAlloc, PFICollation* in_pCollation, Type in_pType, PFVariant* in_pValue)
	{
		//Discarded unreachable code: IL_00a6
		//IL_0052->IL0057: Incompatible stack types: I vs Ref
		if (global::_003CModule_003E.PFVariantBase_002EIsNull((PFVariantBase*)in_pValue))
		{
			return null;
		}
		if ((object)in_pType == typeof(string))
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			object result;
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)in_pValue, &pFString, in_pAlloc, in_pCollation);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			return result;
		}
		if ((object)in_pType == typeof(object))
		{
			return ConvertVariantToRuntime(in_pAlloc, in_pCollation, in_pValue);
		}
		IntPtr pSrcNativeVariant = new IntPtr(in_pValue);
		return Convert.ChangeType(Marshal.GetObjectForNativeVariant(pSrcNativeVariant), in_pType, CultureInfo.InvariantCulture);
	}

	public unsafe static object ConvertVariantToRuntime(MDContext* in_pMDContext, Type in_pType, PFVariant* in_pValue)
	{
		//IL_0019: Expected I, but got I8
		return ConvertVariantToRuntime(in_pCollation: (global::_003CModule_003E.MDContext_002EGetExecCtx(in_pMDContext) == null) ? null : global::_003CModule_003E.PCExecutionContext_002EGetCollation(global::_003CModule_003E.MDContext_002EGetExecCtx(in_pMDContext)), in_pAlloc: global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), in_pType: in_pType, in_pValue: in_pValue);
	}

	public unsafe static void CanConvertValueToRuntime(MDContext* in_pMDContext, Type in_pType, MDValue* in_pValue, long* out_rConvertWeight)
	{
		//IL_04d2: Expected I, but got I8
		//IL_03fa: Expected I, but got I8
		//IL_05a8: Expected I, but got I8
		//IL_08ee: Expected I, but got I8
		//IL_067a: Expected I, but got I8
		//IL_09c0: Expected I, but got I8
		//IL_074b: Expected I, but got I8
		//IL_0a92: Expected I, but got I8
		//IL_081c: Expected I, but got I8
		//IL_0b64: Expected I, but got I8
		//IL_0c36: Expected I, but got I8
		//IL_021b: Expected I, but got I8
		//IL_0078: Expected I, but got I8
		//IL_0149: Expected I, but got I8
		//IL_0d07: Expected I, but got I8
		//IL_02ec: Expected I, but got I8
		//IL_0d27: Expected I, but got I8
		//IL_0df3: Expected I, but got I8
		//IL_0d4c: Expected I, but got I8
		//IL_0506: Expected I, but got I8
		//IL_05dc: Expected I, but got I8
		//IL_0922: Expected I, but got I8
		//IL_06ad: Expected I, but got I8
		//IL_09f4: Expected I, but got I8
		//IL_077e: Expected I, but got I8
		//IL_0ac6: Expected I, but got I8
		//IL_0850: Expected I, but got I8
		//IL_0b98: Expected I, but got I8
		//IL_0c69: Expected I, but got I8
		//IL_024e: Expected I, but got I8
		//IL_00ab: Expected I, but got I8
		//IL_017c: Expected I, but got I8
		//IL_031f: Expected I, but got I8
		//IL_0442: Expected I, but got I8
		//IL_0e76: Expected I, but got I8
		//IL_0f04: Expected I, but got I8
		//IL_0546: Expected I, but got I8
		//IL_0618: Expected I, but got I8
		//IL_095e: Expected I, but got I8
		//IL_06e9: Expected I, but got I8
		//IL_0a30: Expected I, but got I8
		//IL_07ba: Expected I, but got I8
		//IL_0b02: Expected I, but got I8
		//IL_088c: Expected I, but got I8
		//IL_0bd4: Expected I, but got I8
		//IL_0ca5: Expected I, but got I8
		//IL_028a: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_01b9: Expected I, but got I8
		//IL_0f92: Expected I, but got I8
		//IL_0ea1: Expected I, but got I8
		//IL_0d86: Expected I, but got I8
		//IL_1029: Expected I, but got I8
		//IL_0f2f: Expected I, but got I8
		//IL_036a: Expected I, but got I8
		//IL_10b7: Expected I, but got I8
		//IL_0fc6: Expected I, but got I8
		//IL_1054: Expected I, but got I8
		//IL_10e2: Expected I, but got I8
		//IL_1169: Expected I, but got I8
		//IL_1198: Expected I, but got I8
		long num = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E11);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E7);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E5);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E6);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E14);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E10);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E8);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E16);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E15);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E13);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E12);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E9);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E4);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E17);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
		int num3;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDArray_003E pFComPtr_003CMDArray_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFHier_003E pFComPtr_003CMDFHier_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFLevel_003E pFComPtr_003CMDFLevel_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
		switch (Type.GetTypeCode(in_pType))
		{
		case TypeCode.Decimal:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E11);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E11))) >= 0)
				{
					goto IL_009a;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E11);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E11);
			goto IL_11d3;
		case TypeCode.DateTime:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E7);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7))) >= 0)
				{
					goto IL_016b;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
			goto IL_11d3;
		case TypeCode.Double:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E5);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5))) >= 0)
				{
					goto IL_023d;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
			goto IL_11d3;
		case TypeCode.String:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E6);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6))) >= 0)
				{
					goto IL_030e;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			goto IL_11d3;
		case TypeCode.Char:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E14);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E14))) >= 0)
				{
					goto IL_041c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E14);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E14);
			goto IL_11d3;
		case TypeCode.Boolean:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E10);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E10))) >= 0)
				{
					goto IL_04f4;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E10);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E10);
			goto IL_11d3;
		case TypeCode.SByte:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E8);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E8))) >= 0)
				{
					goto IL_05ca;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E8);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E8);
			goto IL_11d3;
		case TypeCode.Int16:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E16);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E16))) >= 0)
				{
					goto IL_069c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E16);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E16);
			goto IL_11d3;
		case TypeCode.Int32:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E15);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E15))) >= 0)
				{
					goto IL_076d;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E15);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E15);
			goto IL_11d3;
		case TypeCode.Int64:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E13);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E13))) >= 0)
				{
					goto IL_083e;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E13);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E13);
			goto IL_11d3;
		case TypeCode.Byte:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E12);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E12))) >= 0)
				{
					goto IL_0910;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E12);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E12);
			goto IL_11d3;
		case TypeCode.UInt16:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E9);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E9))) >= 0)
				{
					goto IL_09e2;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E9);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E9);
			goto IL_11d3;
		case TypeCode.UInt32:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E4);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4))) >= 0)
				{
					goto IL_0ab4;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
			goto IL_11d3;
		case TypeCode.UInt64:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E3);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3))) >= 0)
				{
					goto IL_0b86;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
			goto IL_11d3;
		case TypeCode.Single:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E17);
			try
			{
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E17))) >= 0)
				{
					goto IL_0c58;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E17);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E17);
			goto IL_11d3;
		default:
			{
				if ((object)in_pType == typeof(object))
				{
					MDXUtils* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
					try
					{
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, num);
						}
						num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar*, int>)(*(ulong*)(*(long*)in_pValue + 432)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002A((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
						if (num3 >= 0)
						{
							goto IL_0d70;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
				}
				else if (in_pType.IsArray)
				{
					global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bctor_007D(&pFComPtr_003CMDArray_003E);
					try
					{
						if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDArray**, int>)(*(ulong*)(*(long*)in_pValue + 544)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDArray_003E_002E_0026((PFComPtrWithParent_003CMDArray_003E*)(&pFComPtr_003CMDArray_003E))) >= 0)
						{
							goto IL_0e15;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDArray_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D), &pFComPtr_003CMDArray_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D(&pFComPtr_003CMDArray_003E);
				}
				else
				{
					if ((object)in_pType == typeof(MDXValue) || (object)in_pType == typeof(Expression))
					{
						*out_rConvertWeight = 1L;
						break;
					}
					if ((object)in_pType == typeof(Set))
					{
						if (2 == ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
						{
							*out_rConvertWeight = 2L;
							break;
						}
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
						try
						{
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDSet**, int>)(*(ulong*)(*(long*)in_pValue + 528)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E))) >= 0)
							{
								goto IL_0ec3;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
					}
					else if ((object)in_pType == typeof(Tuple))
					{
						if (3 == ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
						{
							*out_rConvertWeight = 2L;
							break;
						}
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
						try
						{
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFTuple**, int>)(*(ulong*)(*(long*)in_pValue + 536)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E))) >= 0)
							{
								goto IL_0f51;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
					}
					else if ((object)in_pType == typeof(Member))
					{
						if (4 == ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
						{
							*out_rConvertWeight = 2L;
							break;
						}
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
						try
						{
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDMember**, long, int>)(*(ulong*)(*(long*)in_pValue + 424)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)), -1L) >= 0)
							{
								goto IL_0fe8;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
					}
					else if ((object)in_pType == typeof(Hierarchy))
					{
						if (6 == ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
						{
							*out_rConvertWeight = 2L;
							break;
						}
						global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bctor_007D(&pFComPtr_003CMDFHier_003E);
						try
						{
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFHier**, int>)(*(ulong*)(*(long*)in_pValue + 472)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_0026((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E))) >= 0)
							{
								goto IL_1076;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
					}
					else if ((object)in_pType == typeof(Level))
					{
						if (5 == ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)in_pValue + 560)))((nint)in_pValue))
						{
							*out_rConvertWeight = 2L;
							break;
						}
						global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bctor_007D(&pFComPtr_003CMDFLevel_003E);
						try
						{
							if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDFLevel**, int>)(*(ulong*)(*(long*)in_pValue + 464)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_0026((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E))) >= 0)
							{
								goto IL_1104;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
					}
					else
					{
						bool flag;
						try
						{
							flag = IsDataTable(in_pType);
						}
						catch (Exception in_exception)
						{
							if (global::_003CModule_003E.PCIsBadException(in_exception))
							{
								throw;
							}
							goto IL_11d3;
						}
						catch
						{
							throw;
						}
						if (flag)
						{
							global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E2);
							try
							{
								if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDScalar**, int>)(*(ulong*)(*(long*)in_pValue + 520)))((nint)in_pValue, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2))) >= 0)
								{
									goto IL_1188;
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E2);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E2);
						}
					}
				}
				goto IL_11d3;
			}
			IL_0bf6:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
			break;
			IL_0bb0:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
			break;
			IL_0d70:
			try
			{
				if (num3 == 0 && 0 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0d9e;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
				throw;
			}
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
			break;
			IL_0d9e:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
			break;
			IL_0337:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			break;
			IL_0ab4:
			try
			{
				if (19 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0ade;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num4);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsUI4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)) + 16uL), &num4, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0b24;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
			goto IL_11d3;
			IL_01db:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
			break;
			IL_0e15:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDArray_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D), &pFComPtr_003CMDArray_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDArray_003E_002E_007Bdtor_007D(&pFComPtr_003CMDArray_003E);
			break;
			IL_0b24:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
			break;
			IL_063a:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E8);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E8);
			break;
			IL_0ade:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
			break;
			IL_023d:
			try
			{
				if (5 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0266;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out double num5);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsR8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)) + 16uL), &num5, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_02ac;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
			goto IL_11d3;
			IL_04f4:
			try
			{
				if (11 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E10)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_051e;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E10);
				throw;
			}
			try
			{
				bool flag2 = false;
				if (global::_003CModule_003E.PFVariantBase_002EGetAsBool((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E10)) + 16uL), &flag2, global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext)) >= 0)
				{
					goto IL_0568;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E10);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E10);
			goto IL_11d3;
			IL_0a52:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E9);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E9);
			break;
			IL_0ec3:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
			break;
			IL_00c3:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E11);
			break;
			IL_09e2:
			try
			{
				if (18 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E9)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0a0c;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E9);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num6);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsUI2((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E9)) + 16uL), &num6, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0a52;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E9);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E9);
			goto IL_11d3;
			IL_0a0c:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E9);
			break;
			IL_0194:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
			break;
			IL_0910:
			try
			{
				if (17 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E12)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_093a;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E12);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out byte b);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsUI1((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E12)) + 16uL), &b, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0980;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E12);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E12);
			goto IL_11d3;
			IL_0568:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E10);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E10);
			break;
			IL_0f51:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
			break;
			IL_02ac:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
			break;
			IL_0980:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E12);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E12);
			break;
			IL_093a:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E12);
			break;
			IL_0fe8:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
			break;
			IL_083e:
			try
			{
				if (20 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E13)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0868;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E13);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out long num7);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsI8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E13)) + 16uL), &num7, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_08ae;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E13);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E13);
			goto IL_11d3;
			IL_051e:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E10);
			break;
			IL_08ae:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E13);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E13);
			break;
			IL_0266:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
			break;
			IL_0868:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E13);
			break;
			IL_1076:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
			break;
			IL_041c:
			try
			{
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					if (global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E14)) + 16uL), &pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext)) < 0)
					{
						goto end_IL_0424;
					}
					goto end_IL_041c;
					end_IL_0424:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
				goto IL_046e;
				end_IL_041c:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E14);
				throw;
			}
			try
			{
				try
				{
					*out_rConvertWeight = 1L;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E14);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E14);
			break;
			IL_046e:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E14);
			goto IL_11d3;
			IL_07dc:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E15);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E15);
			break;
			IL_1104:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
			break;
			IL_11d3:
			*out_rConvertWeight = 0L;
			break;
			IL_076d:
			try
			{
				if (3 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E15)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0796;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E15);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out int num8);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsI4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E15)) + 16uL), &num8, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_07dc;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E15);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E15);
			goto IL_11d3;
			IL_0796:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E15);
			break;
			IL_030e:
			try
			{
				if (8 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0337;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			try
			{
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
				try
				{
					if (global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)) + 16uL), &pFString2, global::_003CModule_003E.MDContext_002EGetStringAlloc(in_pMDContext), global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext)) < 0)
					{
						goto end_IL_034c;
					}
					goto end_IL_0344;
					end_IL_034c:;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
				goto IL_0396;
				end_IL_0344:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			try
			{
				try
				{
					*out_rConvertWeight = 1L;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			break;
			IL_1188:
			try
			{
				if (global::_003CModule_003E.PFVariantBase_002EIsIUnknown((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2)) + 16uL)))
				{
					goto IL_11b6;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E2);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E2);
			goto IL_11d3;
			IL_069c:
			try
			{
				if (2 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E16)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_06c5;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E16);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out short num9);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsI2((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E16)) + 16uL), &num9, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_070b;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E16);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E16);
			goto IL_11d3;
			IL_11b6:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E2);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E2);
			break;
			IL_016b:
			try
			{
				if (7 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0194;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out double num10);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsDate((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)) + 16uL), &num10, global::_003CModule_003E.MDContext_002EGetCollation(in_pMDContext)) >= 0)
				{
					goto IL_01db;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
			goto IL_11d3;
			IL_05f4:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E8);
			break;
			IL_009a:
			try
			{
				if (6 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E11)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_00c3;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E11);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out double num11);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsR8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E11)) + 16uL), &num11, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0109;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E11);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E11);
			goto IL_11d3;
			IL_0c58:
			try
			{
				if (4 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E17)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0c81;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E17);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out float num12);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsR4((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E17)) + 16uL), &num12, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0cc7;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E17);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E17);
			goto IL_11d3;
			IL_070b:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E16);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E16);
			break;
			IL_0109:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E11);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E11);
			break;
			IL_0cc7:
			try
			{
				*out_rConvertWeight = 1L;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E17);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E17);
			break;
			IL_06c5:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E16);
			break;
			IL_0c81:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E17);
			break;
			IL_0b86:
			try
			{
				if (21 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_0bb0;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out ulong num13);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsUI8((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)) + 16uL), &num13, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_0bf6;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
			goto IL_11d3;
			IL_0396:
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
			goto IL_11d3;
			IL_05ca:
			try
			{
				if (16 == global::_003CModule_003E._003FGetType_0040PFVariantBase_0040_0040_0024_0024FQEBA_003FAW4PF_VariantType_0040_0040XZ((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E8)) + 16uL)))
				{
					*out_rConvertWeight = 2L;
					goto IL_05f4;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E8);
				throw;
			}
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out sbyte b2);
				if (global::_003CModule_003E.PFVariantBase_002EGetAsI1((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E8)) + 16uL), &b2, global::_003CModule_003E.PFGetBinaryCollation()) >= 0)
				{
					goto IL_063a;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E8);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E8);
			goto IL_11d3;
		}
		global::_003CModule_003E.PFResetLastError(num);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool IsDataTable(Type in_pType)
	{
		return (object)in_pType == typeof(DataTable);
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe static void ConvertRuntimeToValue(MDContext* in_pMDContext, object in_pObject, MDValue** out_ppValue)
	{
		//IL_0014: Expected I, but got I8
		//IL_003d: Expected I, but got I8
		//IL_00fa: Expected I, but got I8
		//IL_0188: Expected I, but got I8
		//IL_023a: Expected I, but got I8
		//IL_02d5: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_0066: Expected I8, but got I
		//IL_0134: Expected I, but got I8
		//IL_0374: Expected I, but got I8
		//IL_014d: Expected I8, but got I
		//IL_041c: Expected I, but got I8
		//IL_01dc: Expected I, but got I8
		//IL_0281: Expected I, but got I8
		//IL_0310: Expected I, but got I8
		//IL_01f5: Expected I8, but got I
		//IL_029a: Expected I8, but got I
		//IL_0329: Expected I8, but got I
		//IL_03b8: Expected I, but got I8
		//IL_0528: Expected I8, but got I
		//IL_03d1: Expected I8, but got I
		//IL_0578: Expected I8, but got I
		//IL_05cd: Expected I8, but got I
		//IL_047f: Expected I, but got I8
		//IL_061d: Expected I8, but got I
		//IL_0498: Expected I8, but got I
		//IL_066f: Expected I8, but got I
		//IL_02f7->IL02f7: Incompatible stack types: I8 vs Ref
		//IL_0396->IL0396: Incompatible stack types: I8 vs Ref
		//IL_043e->IL043e: Incompatible stack types: I8 vs Ref
		MDContext* intPtr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		MDXUtils* ptr = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)intPtr + 496)))((nint)intPtr);
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E3);
		if (in_pObject == null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
			try
			{
				int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				global::_003CModule_003E.PFVariantBase_002ESetEmpty((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL));
				*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
		}
		else
		{
			Type type = in_pObject.GetType();
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.Boolean:
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
			case TypeCode.Single:
			case TypeCode.Double:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E4);
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E4);
				try
				{
					int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)));
					if (num7 < 0)
					{
						throw new AdomdException(num7, revertToErrorCount);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out tagVARIANT tagVARIANT);
					global::_003CModule_003E.PFVARIANTWrap_002EVarInit(&tagVARIANT);
					IntPtr pDstNativeVariant = new IntPtr(&tagVARIANT);
					Marshal.GetNativeVariantForObject(in_pObject, pDstNativeVariant);
					int num8 = global::_003CModule_003E.PFVariantBase_002EAttachVARIANT((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4)) + 16uL), &tagVARIANT);
					if (num8 < 0)
					{
						throw new AdomdException(num8, revertToErrorCount);
					}
					*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E4));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E4);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E4);
				break;
			}
			case TypeCode.Char:
			case TypeCode.String:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E6);
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E6);
				try
				{
					int num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)));
					if (num12 < 0)
					{
						throw new AdomdException(num12, revertToErrorCount);
					}
					string text2 = in_pObject.ToString();
					ref byte reference2 = ref *(byte*)text2;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
					{
						reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
					}
					fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
					{
						try
						{
							int num13 = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6)) + 16uL), (ushort*)ptr3, text2.Length, global::_003CModule_003E.MDContext_002EGetGeneralAlloc(in_pMDContext), global::_003CModule_003E.PFGetBinaryCollation());
							if (num13 < 0)
							{
								throw new AdomdException(num13, revertToErrorCount);
							}
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E6));
						}
						catch
						{
							//try-fault
							ptr3 = null;
							throw;
						}
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E6);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E6);
				break;
			}
			case TypeCode.Decimal:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E7);
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E7);
				try
				{
					int num14 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)));
					if (num14 < 0)
					{
						throw new AdomdException(num14, revertToErrorCount);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out tagCY tagCY);
					*(long*)(&tagCY) = decimal.ToOACurrency(!(in_pObject is decimal) ? ref *(decimal*)null : ref (decimal)in_pObject);
					int num15 = global::_003CModule_003E.PFVariantBase_002ESetCy((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7)) + 16uL), tagCY);
					if (num15 < 0)
					{
						throw new AdomdException(num15, revertToErrorCount);
					}
					*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E7));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E7);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E7);
				break;
			}
			case TypeCode.DateTime:
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E5);
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E5);
				try
				{
					int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)));
					if (num9 < 0)
					{
						throw new AdomdException(num9, revertToErrorCount);
					}
					double num10 = (in_pObject is DateTime ? ref (DateTime)in_pObject : ref *(DateTime*)null).ToOADate();
					int num11 = global::_003CModule_003E.PFVariantBase_002ESetDate((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5)) + 16uL), num10);
					if (num11 < 0)
					{
						throw new AdomdException(num11, revertToErrorCount);
					}
					*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E5));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E5);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E5);
				break;
			}
			default:
				if ((object)type == typeof(DateTimeOffset))
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E2);
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E2);
					try
					{
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						double num3 = (in_pObject is DateTimeOffset ? ref (DateTimeOffset)in_pObject : ref *(DateTimeOffset*)null).DateTime.ToOADate();
						int num4 = global::_003CModule_003E.PFVariantBase_002ESetDate((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2)) + 16uL), num3);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount);
						}
						*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E2));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E2);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E2);
				}
				else if ((object)type == typeof(TimeSpan))
				{
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E3);
					try
					{
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr + 272)))((nint)ptr, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)));
						if (num5 < 0)
						{
							throw new AdomdException(num5, revertToErrorCount);
						}
						string text = (in_pObject is TimeSpan ? ref (TimeSpan)in_pObject : ref *(TimeSpan*)null).ToString();
						ref byte reference = ref *(byte*)text;
						if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
						{
							reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
						}
						fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
						{
							try
							{
								int num6 = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3)) + 16uL), (ushort*)ptr2, text.Length, global::_003CModule_003E.MDContext_002EGetGeneralAlloc(in_pMDContext), global::_003CModule_003E.PFGetBinaryCollation());
								if (num6 < 0)
								{
									throw new AdomdException(num6, revertToErrorCount);
								}
								*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E3));
							}
							catch
							{
								//try-fault
								ptr2 = null;
								throw;
							}
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E3);
				}
				else
				{
					if ((object)type == typeof(object))
					{
						break;
					}
					if ((object)type == typeof(MDXValue))
					{
						(in_pObject as MDXValue).m_mpMDValue.GetObjectPtr((global::IUnknown**)out_ppValue);
					}
					else if ((object)type == typeof(Set))
					{
						Set set = in_pObject as Set;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDSet_003E pFComPtr_003CMDSet_003E);
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bctor_007D(&pFComPtr_003CMDSet_003E);
						try
						{
							set.m_parent.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002E_0026((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E)));
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDSet_003E_002EDetach((PFComPtrWithParent_003CMDSet_003E*)(&pFComPtr_003CMDSet_003E));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDSet_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D), &pFComPtr_003CMDSet_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDSet_003E_002E_007Bdtor_007D(&pFComPtr_003CMDSet_003E);
					}
					else if ((object)type == typeof(Level))
					{
						Level level = in_pObject as Level;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFLevel_003E pFComPtr_003CMDFLevel_003E);
						global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bctor_007D(&pFComPtr_003CMDFLevel_003E);
						try
						{
							level.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002E_0026((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E)));
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDFLevel_003E_002EDetach((PFComPtrWithParent_003CMDFLevel_003E*)(&pFComPtr_003CMDFLevel_003E));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFLevel_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFLevel_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFLevel_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFLevel_003E);
					}
					else if ((object)type == typeof(Member))
					{
						Member member = in_pObject as Member;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDMember_003E pFComPtr_003CMDMember_003E);
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bctor_007D(&pFComPtr_003CMDMember_003E);
						try
						{
							member.m_MDMember.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002E_0026((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E)));
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDMember_003E_002EDetach((PFComPtrWithParent_003CMDMember_003E*)(&pFComPtr_003CMDMember_003E));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDMember_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D), &pFComPtr_003CMDMember_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDMember_003E_002E_007Bdtor_007D(&pFComPtr_003CMDMember_003E);
					}
					else if ((object)type == typeof(Hierarchy))
					{
						Hierarchy hierarchy = in_pObject as Hierarchy;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFHier_003E pFComPtr_003CMDFHier_003E);
						global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bctor_007D(&pFComPtr_003CMDFHier_003E);
						try
						{
							hierarchy.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002E_0026((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E)));
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDFHier_003E_002EDetach((PFComPtrWithParent_003CMDFHier_003E*)(&pFComPtr_003CMDFHier_003E));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFHier_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFHier_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFHier_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFHier_003E);
					}
					else if ((object)type == typeof(Tuple))
					{
						Tuple tuple = in_pObject as Tuple;
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFTuple_003E pFComPtr_003CMDFTuple_003E);
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bctor_007D(&pFComPtr_003CMDFTuple_003E);
						try
						{
							tuple.m_MDFTuple.GetObjectPtr((global::IUnknown**)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002E_0026((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E)));
							*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDFTuple_003E_002EDetach((PFComPtrWithParent_003CMDFTuple_003E*)(&pFComPtr_003CMDFTuple_003E));
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFTuple_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFTuple_003E);
							throw;
						}
						global::_003CModule_003E.PFComPtr_003CMDFTuple_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFTuple_003E);
					}
					else
					{
						ConvertRuntimeDatasetToValue(in_pMDContext, in_pObject, out_ppValue);
					}
				}
				break;
			}
		}
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E3);
			throw;
		}
	}

	public unsafe static void ConvertRuntimeToValue(MDContext* in_pMDContext, Type in_pType, int* out_pVarType)
	{
		int num = 1;
		switch (Type.GetTypeCode(in_pType))
		{
		case TypeCode.Char:
		case TypeCode.String:
			num = 8;
			break;
		case TypeCode.SByte:
			num = 16;
			break;
		case TypeCode.Int16:
			num = 2;
			break;
		case TypeCode.Int32:
			num = 3;
			break;
		case TypeCode.Int64:
			num = 20;
			break;
		case TypeCode.Byte:
			num = 17;
			break;
		case TypeCode.UInt16:
			num = 18;
			break;
		case TypeCode.UInt32:
			num = 19;
			break;
		case TypeCode.UInt64:
			num = 21;
			break;
		case TypeCode.Single:
			num = 4;
			break;
		case TypeCode.Double:
			num = 5;
			break;
		case TypeCode.Decimal:
			num = 6;
			break;
		case TypeCode.DateTime:
			num = 7;
			break;
		case TypeCode.Boolean:
			num = 11;
			break;
		default:
			num = (((object)in_pType != typeof(DateTimeOffset)) ? (((object)in_pType != typeof(TimeSpan)) ? (((object)in_pType != typeof(object)) ? (((object)in_pType != typeof(IDataReader)) ? (((object)in_pType != typeof(DataSet)) ? (((object)in_pType == typeof(DataTable)) ? 13 : num) : 13) : 13) : 12) : 8) : 7);
			break;
		}
		*out_pVarType = num;
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe static void ConvertRuntimeDatasetToValue(MDContext* in_pMDContext, object in_pObject, MDValue** out_ppValue)
	{
		//IL_0008: Expected I8, but got I
		//IL_0028: Expected I, but got I8
		//IL_008f: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_00e7: Expected I, but got I8
		//IL_00b4: Expected I, but got I8
		//IL_00b4: Expected I, but got I8
		//IL_00c4: Expected I, but got I8
		//IL_013f: Expected I, but got I8
		//IL_010c: Expected I, but got I8
		//IL_010c: Expected I, but got I8
		//IL_011c: Expected I, but got I8
		//IL_018c: Expected I, but got I8
		//IL_023a: Expected I, but got I8
		//IL_0296: Expected I, but got I8
		//IL_02bd: Expected I, but got I8
		//IL_02c6: Expected I8, but got I
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		MDContext* ptr = global::_003CModule_003E.Microsoft_002EAnalysisServices_002EAdomdServer_002Eg_GetMDContext();
		PCExecutionContext* ptr2 = global::_003CModule_003E.MDContext_002EGetExecCtx(ptr);
		MDXUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)ptr + 496)))((nint)ptr);
		Type type = in_pObject.GetType();
		IDataReader dataReader = null;
		DataSet dataSet = null;
		DataTable dataTable = null;
		try
		{
			dataReader = in_pObject as IDataReader;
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
					goto end_IL_006d;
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
				end_IL_006d:;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		try
		{
			dataSet = in_pObject as DataSet;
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
					goto end_IL_00c5;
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
				end_IL_00c5:;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		try
		{
			dataTable = in_pObject as DataTable;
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
					goto end_IL_011d;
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
				end_IL_011d:;
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
			}
		}
		if (dataReader == null && dataSet == null && dataTable == null)
		{
			AdomdException ex = new AdomdException(-1056309090);
			ex.AddLastErrorNote(type.ToString(), new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_04GPMDFGEJ_0040type_003F_0024AA_0040)));
			throw ex;
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCManagedReader_003E pFComPtr_003CPCManagedReader_003E);
		global::_003CModule_003E.PFComPtr_003CPCManagedReader_003E_002E_007Bctor_007D(&pFComPtr_003CPCManagedReader_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCDBReaderRowset_003E pFComPtr_003CPCDBReaderRowset_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDScalar_003E pFComPtr_003CMDScalar_003E);
		try
		{
			int num3 = global::_003CModule_003E.PFComPtr_003CPCManagedReader_003E_002ECreateInstance(&pFComPtr_003CPCManagedReader_003E, null);
			if (num3 < 0)
			{
				throw new AdomdException(num3, revertToErrorCount);
			}
			if (dataReader != null)
			{
				int num4 = global::_003CModule_003E.PCManagedReader_002EInit((PCManagedReader*)global::_003CModule_003E.PFComPtrWithParent_003CPCManagedReader_003E_002E_002D_003E((PFComPtrWithParent_003CPCManagedReader_003E*)(&pFComPtr_003CPCManagedReader_003E)), global::_003CModule_003E.PCExecutionContext_002EIsPrepare(ptr2), global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2), dataReader);
				if (num4 < 0)
				{
					throw new AdomdException(num4, revertToErrorCount);
				}
			}
			else if (dataSet != null)
			{
				int num5 = global::_003CModule_003E.PCManagedReader_002EInit((PCManagedReader*)global::_003CModule_003E.PFComPtrWithParent_003CPCManagedReader_003E_002E_002D_003E((PFComPtrWithParent_003CPCManagedReader_003E*)(&pFComPtr_003CPCManagedReader_003E)), global::_003CModule_003E.PCExecutionContext_002EIsPrepare(ptr2), global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2), dataSet);
				if (num5 < 0)
				{
					throw new AdomdException(num5, revertToErrorCount);
				}
			}
			else
			{
				int num6 = global::_003CModule_003E.PCManagedReader_002EInit((PCManagedReader*)global::_003CModule_003E.PFComPtrWithParent_003CPCManagedReader_003E_002E_002D_003E((PFComPtrWithParent_003CPCManagedReader_003E*)(&pFComPtr_003CPCManagedReader_003E)), global::_003CModule_003E.PCExecutionContext_002EIsPrepare(ptr2), global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr2), dataTable);
				if (num6 < 0)
				{
					throw new AdomdException(num6, revertToErrorCount);
				}
			}
			global::_003CModule_003E.PFComPtr_003CPCDBReaderRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCDBReaderRowset_003E);
			try
			{
				int num7 = global::_003CModule_003E.PFComPtrWithParent_003CPCDBReaderRowset_003E_002ECreateInstance((PFComPtrWithParent_003CPCDBReaderRowset_003E*)(&pFComPtr_003CPCDBReaderRowset_003E), global::_003CModule_003E.PCExecutionContext_002EGetGeneralAlloc(ptr2), (PFObjectRootNoParent*)ptr2, null);
				if (num7 < 0)
				{
					throw new AdomdException(num7, revertToErrorCount);
				}
				int num8 = global::_003CModule_003E.PCDBReaderRowset_002EInit((PCDBReaderRowset*)global::_003CModule_003E.PFComPtrWithParent_003CPCDBReaderRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCDBReaderRowset_003E*)(&pFComPtr_003CPCDBReaderRowset_003E)), (PFIDBReader*)global::_003CModule_003E.PFComPtrWithParent_003CPCManagedReader_003E_002E_002EPEAVPCManagedReader_0040_0040((PFComPtrWithParent_003CPCManagedReader_003E*)(&pFComPtr_003CPCManagedReader_003E)), global::_003CModule_003E.PCExecutionContext_002EIsResultRowset(ptr2), 0uL);
				if (num8 < 0)
				{
					throw new AdomdException(num8, revertToErrorCount);
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bctor_007D(&pFComPtr_003CMDScalar_003E);
				try
				{
					int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDScalar**, int>)(*(ulong*)(*(long*)ptr3 + 272)))((nint)ptr3, global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_0026((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)));
					if (num9 < 0)
					{
						throw new AdomdException(num9, revertToErrorCount);
					}
					global::_003CModule_003E.PFVariantBase_002ESetIUnknown((PFVariantBase*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002E_002D_003E((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E)) + 16uL), (global::IUnknown*)global::_003CModule_003E.PFComPtrWithParent_003CPCDBReaderRowset_003E_002E_002EPEAVPCDBReaderRowset_0040_0040((PFComPtrWithParent_003CPCDBReaderRowset_003E*)(&pFComPtr_003CPCDBReaderRowset_003E)));
					*(long*)out_ppValue = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDScalar_003E_002EDetach((PFComPtrWithParent_003CMDScalar_003E*)(&pFComPtr_003CMDScalar_003E));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D(&pFComPtr_003CMDScalar_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDBReaderRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDBReaderRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDBReaderRowset_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCDBReaderRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCDBReaderRowset_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCManagedReader_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCManagedReader_003E_002E_007Bdtor_007D), &pFComPtr_003CPCManagedReader_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPCManagedReader_003E_002E_007Bdtor_007D(&pFComPtr_003CPCManagedReader_003E);
		try
		{
			try
			{
				try
				{
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDScalar_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDScalar_003E_002E_007Bdtor_007D), &pFComPtr_003CMDScalar_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCDBReaderRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCDBReaderRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCDBReaderRowset_003E);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCManagedReader_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCManagedReader_003E_002E_007Bdtor_007D), &pFComPtr_003CPCManagedReader_003E);
			throw;
		}
	}

	public unsafe static void ConvertRuntimeToFormula(MDContext* in_pMDContext, object in_pObject, MDFormula** out_ppFormula)
	{
		//IL_0070: Expected I, but got I8
		//IL_0071: Expected I8, but got I
		//IL_0090: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_00a6: Expected I8, but got I
		if (in_pMDContext != null && in_pObject != null && out_ppFormula != null)
		{
			Type type = in_pObject.GetType();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDValue_003E pFComPtr_003CMDValue_003E);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CMDFormula_003E pFComPtr_003CMDFormula_003E);
			if ((object)typeof(Expression) == type)
			{
				(in_pObject as Expression).m_parent.GetObjectPtr((global::IUnknown**)out_ppFormula);
			}
			else
			{
				global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bctor_007D(&pFComPtr_003CMDValue_003E);
				try
				{
					ConvertRuntimeToValue(in_pMDContext, in_pObject, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_0026((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)));
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bctor_007D(&pFComPtr_003CMDFormula_003E);
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
						int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, MDValue*, MDFormula**, int>)(*(ulong*)(*(long*)num + 144)))((nint)num, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CMDValue_003E_002E_002EPEAVMDValue_0040_0040((PFComPtrWithParent_003CMDValue_003E*)(&pFComPtr_003CMDValue_003E)), global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002E_0026((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E)));
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount);
						}
						*(long*)out_ppFormula = (nint)global::_003CModule_003E.PFComPtrWithParent_003CMDFormula_003E_002EDetach((PFComPtrWithParent_003CMDFormula_003E*)(&pFComPtr_003CMDFormula_003E));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
						throw;
					}
					global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CMDFormula_003E);
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D(&pFComPtr_003CMDValue_003E);
			}
			try
			{
				try
				{
					return;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CMDFormula_003E);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CMDValue_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CMDValue_003E_002E_007Bdtor_007D), &pFComPtr_003CMDValue_003E);
				throw;
			}
		}
		throw new ArgumentException();
	}

	public unsafe static object ConvertScalarToRuntime(MDContext* in_pMDContext, int in_Type, MDScalar* in_pScalar)
	{
		//Discarded unreachable code: IL_02c7
		//IL_0097: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		//IL_01a1: Expected I, but got I8
		//IL_01a1: Expected I, but got I8
		//IL_01c7: Expected I, but got I8
		//IL_01c7: Expected I, but got I8
		//IL_02a1: Expected I, but got I8
		//IL_02a1: Expected I, but got I8
		//IL_0279: Expected I, but got I8
		//IL_0279: Expected I, but got I8
		//IL_024b: Expected I, but got I8
		//IL_024b: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0071: Expected I, but got I8
		//IL_0109: Expected I, but got I8
		//IL_0109: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_0155: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		//IL_017b: Expected I, but got I8
		//IL_017b: Expected I, but got I8
		//IL_01f3: Expected I, but got I8
		//IL_0217->IL021c: Incompatible stack types: I vs Ref
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		switch (in_Type)
		{
		case 16:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out sbyte b);
			int num5 = global::_003CModule_003E.PFVariantBase_002EGetAsI1((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &b, null);
			if (num5 < 0)
			{
				throw new AdomdException(num5, revertToErrorCount);
			}
			return b;
		}
		case 2:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out short num17);
			int num16 = global::_003CModule_003E.PFVariantBase_002EGetAsI2((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num17, null);
			if (num16 < 0)
			{
				throw new AdomdException(num16, revertToErrorCount);
			}
			return num17;
		}
		case 3:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out int num8);
			int num7 = global::_003CModule_003E.PFVariantBase_002EGetAsI4((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num8, null);
			if (num7 < 0)
			{
				throw new AdomdException(num7, revertToErrorCount);
			}
			return num8;
		}
		case 20:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out long num15);
			int num14 = global::_003CModule_003E.PFVariantBase_002EGetAsI8((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num15, null);
			if (num14 < 0)
			{
				throw new AdomdException(num14, revertToErrorCount);
			}
			return num15;
		}
		case 17:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out byte b2);
			int num18 = global::_003CModule_003E.PFVariantBase_002EGetAsUI1((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &b2, null);
			if (num18 < 0)
			{
				throw new AdomdException(num18, revertToErrorCount);
			}
			return b2;
		}
		case 18:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ushort num13);
			int num12 = global::_003CModule_003E.PFVariantBase_002EGetAsUI2((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num13, null);
			if (num12 < 0)
			{
				throw new AdomdException(num12, revertToErrorCount);
			}
			return num13;
		}
		case 19:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num23);
			int num22 = global::_003CModule_003E.PFVariantBase_002EGetAsUI4((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num23, null);
			if (num22 < 0)
			{
				throw new AdomdException(num22, revertToErrorCount);
			}
			return num23;
		}
		case 21:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out ulong num20);
			int num19 = global::_003CModule_003E.PFVariantBase_002EGetAsUI8((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num20, null);
			if (num19 < 0)
			{
				throw new AdomdException(num19, revertToErrorCount);
			}
			return num20;
		}
		case 4:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out float num10);
			int num9 = global::_003CModule_003E.PFVariantBase_002EGetAsR4((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num10, null);
			if (num9 < 0)
			{
				throw new AdomdException(num9, revertToErrorCount);
			}
			return num10;
		}
		case 5:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out double num4);
			int num3 = global::_003CModule_003E.PFVariantBase_002EGetAsR8((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num4, null);
			if (num3 < 0)
			{
				throw new AdomdException(num3, revertToErrorCount);
			}
			return num4;
		}
		case 8:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			object result;
			try
			{
				int num21 = global::_003CModule_003E.PFVariantBase_002EGetAsString((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &pFString);
				if (num21 < 0)
				{
					throw new AdomdException(num21, revertToErrorCount);
				}
				result = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString))));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			return result;
		}
		case 11:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out bool flag);
			int num11 = global::_003CModule_003E.PFVariantBase_002EGetAsBool((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &flag, null);
			if (num11 < 0)
			{
				throw new AdomdException(num11, revertToErrorCount);
			}
			bool flag2 = (flag ? true : false);
			return flag2;
		}
		case 7:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out double value);
			int num6 = global::_003CModule_003E.PFVariantBase_002EGetAsDate((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &value, null);
			if (num6 < 0)
			{
				throw new AdomdException(num6, revertToErrorCount);
			}
			return Convert.ToDateTime(value);
		}
		case 6:
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out long num2);
			int num = global::_003CModule_003E.PFVariantBase_002EGetAsI8((PFVariantBase*)((ulong)(nint)in_pScalar + 16uL), &num2, null);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			return num2;
		}
		default:
			throw new InvalidCastException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_00CNPNBAHC_0040_003F_0024AA_0040)));
		}
	}

	[SuppressMessage("Microsoft.Security", "CA2122:DoNotIndirectlyExposeMethodsWithLinkDemands")]
	public unsafe static object ConvertArrayToRuntime(MDContext* in_pMDContext, Type in_pType, MDArray* in_pArray)
	{
		//IL_0008: Expected I8, but got I
		//IL_000f: Expected I, but got I8
		//IL_01f1: Expected I, but got I8
		//IL_01b4: Expected I, but got I8
		//IL_01c4: Expected I, but got I8
		//IL_024a: Expected I, but got I8
		//IL_021b: Expected I, but got I8
		//IL_029e: Expected I, but got I8
		//IL_0264: Expected I, but got I8
		//IL_0274: Expected I, but got I8
		//IL_02f7: Expected I, but got I8
		//IL_02b8: Expected I, but got I8
		//IL_02b8: Expected I, but got I8
		//IL_02c8: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_0090: Expected I, but got I8
		//IL_0139: Expected I, but got I8
		//IL_0127: Expected I, but got I8
		//IL_0133: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		Array array = null;
		long* ptr = null;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFServerError* ptr8);
		try
		{
			long num2 = global::_003CModule_003E.MDArray_002EGetDimensions(in_pArray);
			PFVector_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E* ptr2 = global::_003CModule_003E.MDArray_002EGetElementCounts(in_pArray);
			long num3 = global::_003CModule_003E.MDArray_002EGetAllElements(in_pArray);
			Type type = ((!in_pType.IsArray) ? in_pType : in_pType.GetElementType());
			int length = (int)num2;
			Array array2 = Array.CreateInstance(typeof(int), length);
			Array array3 = Array.CreateInstance(typeof(int), length);
			ptr = global::_003CModule_003E.PF_NEW_ARRAY_internal_003C__int64_003E(num2, global::_003CModule_003E.MDContext_002EGetVectorAlloc(in_pMDContext));
			void* ptr3 = ptr;
			if (ptr == null)
			{
				int num4 = global::_003CModule_003E.PFRaiseError(global::_003CModule_003E.PFSetLastError(-1056767999, null, null, 268435471uL));
			}
			else
			{
				*ptr = 1L;
				for (long num5 = 0L; num5 < num2; num5++)
				{
					ValueType value = (int)(*global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002EGetAt((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)ptr2, num5));
					array2.SetValue(value, (int)num5);
					if (num5 > 0)
					{
						long* ptr4 = global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002EGetAt((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)ptr2, num5 - 1);
						long num6 = num5 * 8 + (nint)ptr;
						*(long*)num6 = *(long*)(num6 - 8) * *ptr4;
					}
				}
				array = Array.CreateInstance(type, array2 as int[]);
				for (long num7 = 0L; num7 < num3; num7++)
				{
					PFVariant* ptr5 = global::_003CModule_003E.PFVectorBase_003CPFVariant_002CPFVectorVariantManip_003E_002EGetAt((PFVectorBase_003CPFVariant_002CPFVectorVariantManip_003E*)global::_003CModule_003E.MDArray_002EGetValues(in_pArray), num7);
					PFVariant* in_pValue;
					if (ptr5 != null)
					{
						PFVariant* ptr6 = (PFVariant*)((ulong)(nint)ptr5 - 16uL);
						if (ptr6 != null)
						{
							in_pValue = (PFVariant*)((ulong)(nint)ptr6 + 16uL);
							goto IL_0139;
						}
					}
					in_pValue = null;
					goto IL_0139;
					IL_0139:
					object value2 = ConvertVariantToRuntime(in_pMDContext, type, in_pValue);
					for (long num8 = 0L; num8 < num2; num8++)
					{
						long* ptr7 = global::_003CModule_003E.PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E_002EGetAt((PFVectorBase_003C__int64_002CPFVectorSupport_003A_003ADefaultElemManip_003C__int64_003E_0020_003E*)ptr2, num8);
						ValueType value3 = (int)(num7 / *(long*)(num8 * 8 + (nint)ptr) % *ptr7);
						array3.SetValue(value3, num8);
					}
					array.SetValue(value2, array3 as int[]);
				}
			}
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVPFCaughtSEHException_0040_0040_00408), 9, null) != 0)
		{
			uint num9 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					int num4 = -1056964608;
					goto end_IL_01b6;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num9 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num9 != 0;
				}).Invoke())
				{
				}
				if (num9 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num9);
			}
			goto IL_0302;
			end_IL_01b6:;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVPFServerError_0040_0040_00408), 9, &ptr8) != 0)
		{
			uint num9 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					int num4 = global::_003CModule_003E.PFServerError_002EGetError(ptr8);
					goto end_IL_020d;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num9 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num9 != 0;
				}).Invoke())
				{
				}
				if (num9 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num9);
			}
			goto IL_0302;
			end_IL_020d:;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVPFUncatchableException_0040_0040_00408), 9, null) != 0)
		{
			uint num9 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					global::_003CModule_003E._CxxThrowException(null, null);
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num9 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num9 != 0;
				}).Invoke())
				{
				}
				if (num9 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num9);
			}
			goto IL_0302;
		}
		catch when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			uint exceptionCode = (uint)Marshal.GetExceptionCode();
			return (byte)global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), null, 0, null) != 0;
		}).Invoke())
		{
			uint num9 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					global::_003CModule_003E.PFHandleUnsupportedException();
					int num4 = -1056964608;
					goto end_IL_02ba;
				}
				catch when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					num9 = (uint)global::_003CModule_003E.__CxxDetectRethrow((void*)Marshal.GetExceptionPointers());
					return (byte)num9 != 0;
				}).Invoke())
				{
				}
				if (num9 != 0)
				{
					throw;
				}
			}
			finally
			{
				global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num9);
			}
			goto IL_0302;
			end_IL_02ba:;
		}
		goto IL_0317;
		IL_0302:
		global::_003CModule_003E.PFSetInternalErrorInfo((ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1HK_0040JMNDGMDI_0040_003F_0024AAf_003F_0024AA_003F3_003F_0024AA_003F2_003F_0024AA__003F_0024AAw_003F_0024AAr_003F_0024AAk_003F_0024AA_003F2_003F_0024AA1_003F_0024AA_003F2_003F_0024AAs_003F_0024AAr_003F_0024AAc_003F_0024AA_003F2_003F_0024AAs_003F_0024AAq_003F_0024AAl_003F_0024AA_003F2_003F_0024AAp_003F_0024AAi_003F_0024AAc_003F_0024AAa_003F_0024AAs_003F_0024AAs_003F_0024AAo_003F_0024AA_003F2_003F_0024AAe_003F_0024AAn_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AAe_0040), 1641, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1JM_0040CGJMIFPJ_0040_003F_0024AAM_003F_0024AAi_003F_0024AAc_003F_0024AAr_003F_0024AAo_003F_0024AAs_003F_0024AAo_003F_0024AAf_003F_0024AAt_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAA_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AAy_003F_0024AAs_003F_0024AAi_003F_0024AAs_003F_0024AAS_003F_0024AAe_003F_0024AAr_003F_0024AAv_003F_0024AAi_003F_0024AAc_003F_0024AAe_003F_0024AAs_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAA_003F_0024AAd_003F_0024AAo_0040));
		goto IL_0317;
		IL_0317:
		global::_003CModule_003E.PF_DELETE_ARRAY_003C__int64_003E(&ptr, global::_003CModule_003E.MDContext_002EGetVectorAlloc(in_pMDContext));
		return array;
	}

	public unsafe static void CreateRestrictionsObject(MDContext* in_pMDContext, int in_SchemaID, PCXMLARestrictions** out_ppRestrictions)
	{
		//IL_0027: Expected I, but got I8
		//IL_0029: Expected I8, but got I
		//IL_0040: Expected I, but got I8
		//IL_0040: Expected I, but got I8
		//IL_006c: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		//IL_00ec: Expected I8, but got I
		//IL_00c5: Expected I, but got I8
		if (out_ppRestrictions == null)
		{
			throw new ArgumentException();
		}
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCXMLARestrictions_003E pFComPtr_003CPCXMLARestrictions_003E);
		global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bctor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
		try
		{
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
			int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PCXMLARestrictions**, int>)(*(ulong*)(*(long*)num + 96)))((nint)num, in_pMDContext, global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_0026((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E)));
			if (num2 < 0)
			{
				throw new AdomdException(num2, revertToErrorCount);
			}
			_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
			int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int>)(*(ulong*)(*(long*)ptr + 424)))((nint)ptr, in_SchemaID);
			if (num3 < 0)
			{
				throw new AdomdException(num3, revertToErrorCount);
			}
			_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
			PCXMLASchema* ptr2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PCXMLASchema*>)(*(ulong*)(*(long*)intPtr + 472)))((nint)intPtr);
			global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
			try
			{
				long num4 = 0L;
				if (*(long*)((ulong)(nint)ptr2 + 32uL) > 0)
				{
					do
					{
						_PFNoAddRefReleaseOnPFComPtr_003CPCXMLARestrictions_003E* ptr3 = global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002E_002D_003E((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
						int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr3 + 432)))((nint)ptr3, num4, &pFVariant);
						if (num5 >= 0)
						{
							num4++;
							continue;
						}
						throw new AdomdException(num5, revertToErrorCount);
					}
					while (*(long*)((ulong)(nint)ptr2 + 32uL) > num4);
				}
				*(long*)out_ppRestrictions = (nint)global::_003CModule_003E.PFComPtrWithParent_003CPCXMLARestrictions_003E_002EDetach((PFComPtrWithParent_003CPCXMLARestrictions_003E*)(&pFComPtr_003CPCXMLARestrictions_003E));
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
				throw;
			}
			global::_003CModule_003E.PFVariant_002E_007Bdtor_007D(&pFVariant);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D(&pFComPtr_003CPCXMLARestrictions_003E);
		try
		{
			try
			{
				return;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVariant*, void>)(&global::_003CModule_003E.PFVariant_002E_007Bdtor_007D), &pFVariant);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCXMLARestrictions_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCXMLARestrictions_003E_002E_007Bdtor_007D), &pFComPtr_003CPCXMLARestrictions_003E);
			throw;
		}
	}

	public unsafe static void CreateDiscoverRowset(MDContext* in_pMDContext, PCXMLARestrictions* in_pRestrictions, PCDiscoverRowset** out_ppDiscRowset)
	{
		//IL_0016: Expected I, but got I8
		//IL_0017: Expected I8, but got I
		//IL_0027: Expected I, but got I8
		//IL_0027: Expected I, but got I8
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)in_pMDContext + 496)))((nint)in_pMDContext);
		int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PCXMLARestrictions*, PCDiscoverRowset**, int>)(*(ulong*)(*(long*)num + 104)))((nint)num, in_pMDContext, in_pRestrictions, out_ppDiscRowset);
		if (num2 < 0)
		{
			throw new AdomdException(num2, revertToErrorCount);
		}
	}

	public unsafe static string VarToString(MDContext* in_pMDContext, PFVariant* in_rvarValue)
	{
		//IL_0027->IL002c: Incompatible stack types: I vs Ref
		if (!global::_003CModule_003E.PFVariantBase_002EIsString((PFVariantBase*)in_rvarValue))
		{
			throw new ArgumentException();
		}
		PFString* ptr = global::_003CModule_003E.PFVariantBase_002EGetString((PFVariantBase*)in_rvarValue);
		return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref 0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr) ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY00_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : ref *(_003F*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr)));
	}

	public unsafe static int VarToInt(MDContext* in_pMDContext, PFVariant* in_rvarValue)
	{
		//IL_0012: Expected I, but got I8
		int result = 0;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num = global::_003CModule_003E.PFVariantBase_002EGetAsI4((PFVariantBase*)in_rvarValue, &result, null);
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe static bool VarToBool(MDContext* in_pMDContext, PFVariant* in_rvarValue)
	{
		//IL_0012: Expected I, but got I8
		bool flag = false;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num = global::_003CModule_003E.PFVariantBase_002EGetAsBool((PFVariantBase*)in_rvarValue, &flag, null);
		if (num < 0)
		{
			throw new AdomdException(num, revertToErrorCount);
		}
		return flag ? true : false;
	}

	public unsafe static DateTime VarToDateTime(MDContext* in_pMDContext, PFVariant* in_rvarValue)
	{
		//IL_001a: Expected I, but got I8
		double num = 0.0;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		int num2 = global::_003CModule_003E.PFVariantBase_002EGetAsDate((PFVariantBase*)in_rvarValue, &num, null);
		if (num2 < 0)
		{
			throw new AdomdException(num2, revertToErrorCount);
		}
		return new DateTime((long)num);
	}

	public unsafe static void StringToVar(MDContext* in_pMDContext, string in_mpstrValue, PFVariant* inout_varValue)
	{
		//IL_0043: Expected I, but got I8
		if (in_pMDContext != null && in_mpstrValue != null && inout_varValue != null)
		{
			PCExecutionContext* ptr = global::_003CModule_003E.MDContext_002EGetExecCtx(in_pMDContext);
			ref byte reference = ref *(byte*)in_mpstrValue;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.PFVariantBase_002ESetString((PFVariantBase*)inout_varValue, (ushort*)ptr2, in_mpstrValue.Length, global::_003CModule_003E.PFContext_002EGetGeneralAlloc(global::_003CModule_003E.PCExecutionContext_002EGetObjectContext(ptr)), null);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				return;
			}
		}
		throw new ArgumentException();
	}

	public static string Enquote(string in_mpstrValue, string in_mpstrOpenQuote, string in_mpstrCloseQuote)
	{
		string newValue = in_mpstrCloseQuote + in_mpstrCloseQuote;
		string text = in_mpstrValue.Replace(in_mpstrCloseQuote, newValue);
		return in_mpstrOpenQuote + text + in_mpstrCloseQuote;
	}

	public static void CallDelegatesAndHandleExceptions(EventHandler in_mpDelegate, object in_mpSender, EventArgs in_mpArgs, PXMGDOMEventInfo in_mpEventInfo)
	{
		CallDelegatesAndHandleExceptions(in_mpDelegate.GetInvocationList(), in_mpSender, in_mpArgs, in_mpEventInfo);
	}

	public unsafe static void CallDelegatesAndHandleExceptions(Delegate[] in_mpDelegates, object in_mpSender, EventArgs in_mpArgs, PXMGDOMEventInfo in_mpEventInfo)
	{
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFCheckCancelScopes.Disabled disabled);
		global::_003CModule_003E.PFCheckCancelScopes_002ENormal_003CPFCheckCancelScopes_003A_003ADisabledScopeManip_003E_002E_007Bctor_007D((PFCheckCancelScopes.Normal_003CPFCheckCancelScopes_003A_003ADisabledScopeManip_003E*)(&disabled));
		try
		{
			for (int i = 0; i < in_mpDelegates.Length; i++)
			{
				try
				{
					(((IList)in_mpDelegates)[i] as EventHandler)(in_mpSender, in_mpArgs);
				}
				catch (Exception in_mpException)
				{
					TraceExceptionDuringEvent(new PXMGDOMEventExceptionInfo(in_mpEventInfo, in_mpException));
				}
				catch
				{
					throw;
				}
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFCheckCancelScopes.Disabled*, void>)(&global::_003CModule_003E.PFCheckCancelScopes_002EDisabled_002E_007Bdtor_007D), &disabled);
			throw;
		}
		global::_003CModule_003E.PFCheckCancelScopes_002ENormal_003CPFCheckCancelScopes_003A_003ADisabledScopeManip_003E_002E_007Bdtor_007D((PFCheckCancelScopes.Normal_003CPFCheckCancelScopes_003A_003ADisabledScopeManip_003E*)(&disabled));
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFCheckCancelScopes.Disabled*, void>)(&global::_003CModule_003E.PFCheckCancelScopes_002EDisabled_002E_007Bdtor_007D), &disabled);
			throw;
		}
	}

	public unsafe static void TraceExceptionDuringEvent(PXMGDOMEventExceptionInfo in_mpExceptionInfo)
	{
		//IL_0031: Expected I, but got I8
		//IL_0042: Expected I, but got I8
		//IL_00b1: Expected I, but got I8
		//IL_00d8: Expected I, but got I8
		//IL_0141: Expected I, but got I8
		//IL_0194: Expected I, but got I8
		MDManagedCallContext* ptr = global::_003CModule_003E.PFThreadContext_002EGetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast());
		if (ptr == null)
		{
			throw new AdomdException(-1053884415);
		}
		PXMGDOMEventInfo eventInfo = in_mpExceptionInfo.EventInfo;
		string assemblyName = eventInfo.AssemblyName;
		PXSession* ptr2 = (PXSession*)(*(ulong*)ptr);
		PXSessionUtils* ptr3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PXSessionUtils*>)(*(ulong*)(*(long*)ptr2 + 1224)))((nint)ptr2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFAlloca pFAlloca);
		global::_003CModule_003E.PFAlloca_002E_007Bctor_007D(&pFAlloca);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			long num = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PCSetLastErrorException(-1056308934, in_mpExceptionInfo.Exception);
			ref byte reference = ref *(byte*)assemblyName;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
			{
				reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
			}
			fixed (char* ptr4 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
			{
				try
				{
					global::_003CModule_003E.PFSetLastErrorNote((ushort*)ptr4, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1O_0040NHDPCNCI_0040_003F_0024AAp_003F_0024AAl_003F_0024AAu_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AA_003F_0024AA_0040), 268435470uL);
				}
				catch
				{
					//try-fault
					ptr4 = null;
					throw;
				}
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			try
			{
				int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFAlloca_002EGetStringAlloc(&pFAlloca), null);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, PFString*, int>)(*(ulong*)(*(long*)ptr3 + 8)))((nint)ptr3, eventInfo.ServerEventCode, &pFString);
				if (num3 < 0)
				{
					throw new AdomdException(num3, revertToErrorCount);
				}
				if (!global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)(&pFString)))
				{
					global::_003CModule_003E.PFSetLastErrorNote(global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString)), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040IBCECAGJ_0040_003F_0024AAe_003F_0024AAv_003F_0024AAe_003F_0024AAn_003F_0024AAt_003F_0024AA_003F_0024AA_0040), 268435470uL);
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			long num4 = global::_003CModule_003E.PFGetErrorsCount();
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
			try
			{
				int num5 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PFAlloca_002EGetStringAlloc(&pFAlloca), null);
				if (num5 < 0)
				{
					throw new AdomdException(num5, revertToErrorCount);
				}
				int num6 = global::_003CModule_003E.PFGetErrorText(&pFString2, num, num4, 0u, false);
				if (num6 < 0)
				{
					throw new AdomdException(num6, revertToErrorCount);
				}
				ref byte reference2 = ref *(byte*)assemblyName;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
				{
					reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
				}
				fixed (char* ptr5 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
				{
					try
					{
						int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PXSession*, ushort*, ushort*, int>)(*(ulong*)(*(ulong*)ptr3)))((nint)ptr3, ptr2, (ushort*)ptr5, global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)(&pFString2)));
						if (num7 < 0)
						{
							throw new AdomdException(num7, revertToErrorCount);
						}
					}
					catch
					{
						//try-fault
						ptr5 = null;
						throw;
					}
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
			global::_003CModule_003E.PFResetLastError(num);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
			throw;
		}
		global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D(&pFAlloca);
		try
		{
			try
			{
				try
				{
					return;
				}
				catch
				{
					//try-fault
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFAlloca*, void>)(&global::_003CModule_003E.PFAlloca_002E_007Bdtor_007D), &pFAlloca);
			throw;
		}
	}

	public unsafe static void ContextTraceEvent(int eventSubclass, int numberData, string textData)
	{
		//IL_0023: Expected I, but got I8
		//IL_0028: Expected I, but got I8
		//IL_0039: Expected I, but got I8
		//IL_0043: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		//IL_0080: Expected I, but got I8
		MDManagedCallContext* ptr = global::_003CModule_003E.PFThreadContext_002EGetManagedCallContext(global::_003CModule_003E.PFThreadContext_002EGetThreadContextFast());
		if (ptr == null)
		{
			throw new AdomdException(-1053884415);
		}
		PCExecutionContext* ptr2 = (PCExecutionContext*)(*(ulong*)((ulong)(nint)ptr + 8uL));
		PXSession* ptr3 = (PXSession*)(*(ulong*)ptr);
		PXSessionUtils* ptr4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PXSessionUtils*>)(*(ulong*)(*(long*)ptr3 + 1224)))((nint)ptr3);
		MDContext* ptr5 = (MDContext*)(*(ulong*)((ulong)(nint)ptr + 16uL));
		if (ptr5 != null)
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out MDAutoUnImpersonate mDAutoUnImpersonate);
			global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bctor_007D(&mDAutoUnImpersonate, ptr5);
			try
			{
				ref byte reference = ref *(byte*)textData;
				if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
				{
					reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
				}
				fixed (char* ptr6 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
				{
					try
					{
						long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
						int num = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PXSession*, PCExecutionContext*, long, long, ushort*, int>)(*(ulong*)(*(long*)ptr4 + 40)))((nint)ptr4, ptr3, ptr2, eventSubclass, numberData, (ushort*)ptr6);
						if (num < 0)
						{
							throw new AdomdException(num, revertToErrorCount);
						}
					}
					catch
					{
						//try-fault
						ptr6 = null;
						throw;
					}
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<MDAutoUnImpersonate*, void>)(&global::_003CModule_003E.MDAutoUnImpersonate_002E_007Bdtor_007D), &mDAutoUnImpersonate);
				throw;
			}
			global::_003CModule_003E.MDAutoUnImpersonateBase_002E_007Bdtor_007D((MDAutoUnImpersonateBase*)(&mDAutoUnImpersonate));
		}
		else
		{
			ref byte reference2 = ref *(byte*)textData;
			if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
			{
				reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
			}
			fixed (char* ptr7 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
			{
				try
				{
					long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PXSession*, PCExecutionContext*, long, long, ushort*, int>)(*(ulong*)(*(long*)ptr4 + 40)))((nint)ptr4, ptr3, ptr2, eventSubclass, numberData, (ushort*)ptr7);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount2);
					}
				}
				catch
				{
					//try-fault
					ptr7 = null;
					throw;
				}
			}
		}
		try
		{
			return;
		}
		catch
		{
			//try-fault
			throw;
		}
	}
}
