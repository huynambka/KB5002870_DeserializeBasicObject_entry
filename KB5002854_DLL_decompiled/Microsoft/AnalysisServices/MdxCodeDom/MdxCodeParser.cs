using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeParser : IDisposable
{
	protected string m_Buffer;

	protected CultureInfo m_CultureInfo;

	public string ScriptText => m_Buffer;

	public unsafe MdxCodeParser(CultureInfo inCultureInfo)
	{
		int num = global::_003CModule_003E.InitParserModule();
		if (num < 0)
		{
			int num2 = num;
			throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num2);
		}
		m_CultureInfo = inCultureInfo;
	}

	public unsafe MdxCodeParser()
	{
		int num = global::_003CModule_003E.InitParserModule();
		if (num < 0)
		{
			int num2 = num;
			throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num2);
		}
	}

	protected virtual void Finalize()
	{
		Dispose(disposing: false);
	}

	public MdxCodeScript Parse(string strBuffer)
	{
		return Parse(strBuffer, null);
	}

	public unsafe MdxCodeScript Parse(string strBuffer, object[] inParams)
	{
		//Discarded unreachable code: IL_0240
		//IL_0032: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_01bd: Expected I, but got I8
		//IL_01bd: Expected I, but got I8
		//IL_0112: Expected I, but got I8
		//IL_0112: Expected I, but got I8
		//IL_0112: Expected I, but got I8
		//IL_0175: Expected I, but got I8
		m_Buffer = strBuffer;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCASTDMLBatch_003E pFComPtr_003CPCASTDMLBatch_003E);
		global::_003CModule_003E.PFComPtr_003CPCASTDMLBatch_003E_002E_007Bctor_007D(&pFComPtr_003CPCASTDMLBatch_003E);
		MdxCodeScript result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIFormulaLocator_003E pFComPtr_003CPFIFormulaLocator_003E);
			global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bctor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
					if (num < 0)
					{
						int num2 = num;
						throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num2);
					}
					ref byte reference = ref *(byte*)strBuffer;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
					{
						try
						{
							int num3 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, null, null);
							if (num3 < 0)
							{
								int num4 = num3;
								throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num4);
							}
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
					try
					{
						int num5 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
						if (num5 < 0)
						{
							int num6 = num5;
							throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num6);
						}
						uint num7 = 0u;
						CultureInfo cultureInfo = m_CultureInfo;
						if (cultureInfo != null)
						{
							num7 = (uint)cultureInfo.LCID;
						}
						int num10;
						if (null != inParams)
						{
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFStackObject_003CMDXParamSet_003E pFStackObject_003CMDXParamSet_003E);
							global::_003CModule_003E.PFStackObject_003CMDXParamSet_003E_002E_007Bctor_007D(&pFStackObject_003CMDXParamSet_003E, null, null, null);
							try
							{
								int num8 = global::_003CModule_003E.MDXParamSet_002EInit((MDXParamSet*)(&pFStackObject_003CMDXParamSet_003E), (PFContext*)global::_003CModule_003E.g_Global, inParams);
								if (num8 < 0)
								{
									int num9 = num8;
									throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num9);
								}
								num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, byte, MDICommandParamSet*, uint, PCASTDMLBatch**, PFString*, PFIFormulaLocator**, int>)(*(ulong*)(*(long*)global::_003CModule_003E.g_pMDXUtilsLocal + 280)))((nint)global::_003CModule_003E.g_pMDXUtilsLocal, &pFString, 0, (MDICommandParamSet*)(&pFStackObject_003CMDXParamSet_003E), num7, global::_003CModule_003E.PFComPtrWithParent_003CPCASTDMLBatch_003E_002E_0026((PFComPtrWithParent_003CPCASTDMLBatch_003E*)(&pFComPtr_003CPCASTDMLBatch_003E)), &pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_0026((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E)));
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStackObject_003CMDXParamSet_003E*, void>)(&global::_003CModule_003E.PFStackObject_003CMDXParamSet_003E_002E_007Bdtor_007D), &pFStackObject_003CMDXParamSet_003E);
								throw;
							}
							global::_003CModule_003E.PFStackObject_003CMDXParamSet_003E_002E_007Bdtor_007D(&pFStackObject_003CMDXParamSet_003E);
						}
						else
						{
							num10 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, byte, MDICommandParamSet*, uint, PCASTDMLBatch**, PFString*, PFIFormulaLocator**, int>)(*(ulong*)(*(long*)global::_003CModule_003E.g_pMDXUtilsLocal + 280)))((nint)global::_003CModule_003E.g_pMDXUtilsLocal, &pFString, 0, null, num7, global::_003CModule_003E.PFComPtrWithParent_003CPCASTDMLBatch_003E_002E_0026((PFComPtrWithParent_003CPCASTDMLBatch_003E*)(&pFComPtr_003CPCASTDMLBatch_003E)), &pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_0026((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E)));
						}
						if (num10 < 0)
						{
							throw new MdxCodeScriptException(&pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_002EPEAVPFIFormulaLocator_0040_0040((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E)));
						}
						result = BuildScript(global::_003CModule_003E.PFComPtrWithParent_003CPCASTDMLBatch_003E_002E_002EPEAVPCASTDMLBatch_0040_0040((PFComPtrWithParent_003CPCASTDMLBatch_003E*)(&pFComPtr_003CPCASTDMLBatch_003E)), this);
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIFormulaLocator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIFormulaLocator_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCASTDMLBatch_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCASTDMLBatch_003E_002E_007Bdtor_007D), &pFComPtr_003CPCASTDMLBatch_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPCASTDMLBatch_003E_002E_007Bdtor_007D(&pFComPtr_003CPCASTDMLBatch_003E);
		return result;
	}

	public unsafe MdxCodeExpression ParseExpression(string strExpression)
	{
		//Discarded unreachable code: IL_01b4
		//IL_0032: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_0129: Expected I, but got I8
		m_Buffer = strExpression;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIFormulaLocator_003E pFComPtr_003CPFIFormulaLocator_003E);
		global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bctor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
		MdxCodeExpression result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCFormula_003E pFComPtr_003CPCFormula_003E);
			global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bctor_007D(&pFComPtr_003CPCFormula_003E);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
					if (num < 0)
					{
						int num2 = num;
						throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num2);
					}
					ref byte reference = ref *(byte*)strExpression;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
					{
						try
						{
							int num3 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, null, null);
							if (num3 < 0)
							{
								int num4 = num3;
								throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num4);
							}
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
					try
					{
						int num5 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
						if (num5 < 0)
						{
							int num6 = num5;
							throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num6);
						}
						uint num7 = 0u;
						CultureInfo cultureInfo = m_CultureInfo;
						if (cultureInfo != null)
						{
							num7 = (uint)cultureInfo.LCID;
						}
						if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, uint, PCFormula**, PFString*, PFIFormulaLocator**, int>)(*(ulong*)(*(long*)global::_003CModule_003E.g_pMDXUtilsLocal + 288)))((nint)global::_003CModule_003E.g_pMDXUtilsLocal, &pFString, num7, global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_0026((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)), &pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_0026((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E))) < 0)
						{
							throw new MdxCodeScriptException(&pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_002EPEAVPFIFormulaLocator_0040_0040((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E)));
						}
						result = ((global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)) == null) ? null : new MdxCodeExpression(global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)), this));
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CPCFormula_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CPCFormula_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIFormulaLocator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIFormulaLocator_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
		return result;
	}

	public unsafe MdxCodeExpression ParseDAXExpression(string strExpression)
	{
		//Discarded unreachable code: IL_01b4
		//IL_0032: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_00c1: Expected I, but got I8
		//IL_0129: Expected I, but got I8
		m_Buffer = strExpression;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFIFormulaLocator_003E pFComPtr_003CPFIFormulaLocator_003E);
		global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bctor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
		MdxCodeExpression result;
		try
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCFormula_003E pFComPtr_003CPCFormula_003E);
			global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bctor_007D(&pFComPtr_003CPCFormula_003E);
			try
			{
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
					if (num < 0)
					{
						int num2 = num;
						throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num2);
					}
					ref byte reference = ref *(byte*)strExpression;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
					{
						try
						{
							int num3 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, null, null);
							if (num3 < 0)
							{
								int num4 = num3;
								throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num4);
							}
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
					try
					{
						int num5 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.PFContext_002EGetStringAlloc((PFContext*)global::_003CModule_003E.g_Global), null);
						if (num5 < 0)
						{
							int num6 = num5;
							throw new MdxCodeScriptInternalException(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1FE_0040BGMEBCIM_0040_003F_0024AAU_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AA_003F5_003F_0024AAe_003F_0024AAr_003F_0024AAr_003F_0024AAo_003F_0024AAr_003F_0024AA_003F5_003F_0024AAi_003F_0024AAn_003F_0024AA_003F5_003F_0024AAt_003F_0024AAh_003F_0024AAe_0040)) + num6);
						}
						uint num7 = 0u;
						CultureInfo cultureInfo = m_CultureInfo;
						if (cultureInfo != null)
						{
							num7 = (uint)cultureInfo.LCID;
						}
						if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*, uint, PCFormula**, PFString*, PFIFormulaLocator**, int>)(*(ulong*)(*(long*)global::_003CModule_003E.g_pMDXUtilsLocal + 296)))((nint)global::_003CModule_003E.g_pMDXUtilsLocal, &pFString, num7, global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_0026((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)), &pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_0026((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E))) < 0)
						{
							throw new MdxCodeScriptException(&pFString2, global::_003CModule_003E.PFComPtrWithParent_003CPFIFormulaLocator_003E_002E_002EPEAVPFIFormulaLocator_0040_0040((PFComPtrWithParent_003CPFIFormulaLocator_003E*)(&pFComPtr_003CPFIFormulaLocator_003E)));
						}
						result = ((global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)) == null) ? null : new MdxCodeExpression(global::_003CModule_003E.PFComPtrWithParent_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PFComPtrWithParent_003CPCFormula_003E*)(&pFComPtr_003CPCFormula_003E)), this));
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCFormula_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bdtor_007D), &pFComPtr_003CPCFormula_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtr_003CPCFormula_003E_002E_007Bdtor_007D(&pFComPtr_003CPCFormula_003E);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFIFormulaLocator_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D), &pFComPtr_003CPFIFormulaLocator_003E);
			throw;
		}
		global::_003CModule_003E.PFComPtr_003CPFIFormulaLocator_003E_002E_007Bdtor_007D(&pFComPtr_003CPFIFormulaLocator_003E);
		return result;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool TryParseExpression(string strExpression, out MdxCodeExpression outExpression)
	{
		try
		{
			MdxCodeExpression mdxCodeExpression = ParseExpression(strExpression);
			outExpression = mdxCodeExpression;
			return true;
		}
		catch (MdxCodeScriptException)
		{
			return false;
		}
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool disposing)
	{
		global::_003CModule_003E.ResetParserModule();
	}

	public virtual void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal unsafe MdxCodeScript BuildScript(PCASTDMLBatch* in_pBatch, MdxCodeParser in_pParser)
	{
		//IL_0041: Expected I, but got I8
		//IL_03bf: Expected I, but got I8
		MdxCodeStatement mdxCodeStatement = null;
		if (in_pBatch == null)
		{
			throw new ArgumentException();
		}
		MdxCodeScript mdxCodeScript = new MdxCodeScript();
		long num = global::_003CModule_003E.PCASTDMLBatch_002EGetStmtCount(in_pBatch);
		long num2 = 0L;
		if (0 < num)
		{
			MdxCodeStatement mdxCodeStatement2;
			do
			{
				PCASTDMLRootNode* ptr = global::_003CModule_003E.PCASTDMLBatch_002EGetStmt(in_pBatch, num2);
				int num3 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)ptr + 456)))((nint)ptr);
				mdxCodeStatement2 = num3 switch
				{
					211 => new MdxCodeCreateStatement((PCMDXWithOrAlter*)ptr, in_pParser), 
					200 => new MdxCodeGlobalStatement((PCDMLGlobal*)ptr, in_pParser), 
					206 => new MdxCodeSelectStatement((PCDMLSelect*)ptr, in_pParser), 
					238 => new MdxCodeCalculatedSet((PCMDXCalcSet*)ptr, in_pParser), 
					124 => new MdxCodeScriptKPI((PCMDXKPI*)ptr, in_pParser), 
					239 => (!global::_003CModule_003E.PCMDXCalcMember_002EActsAsXLMeasure((PCMDXCalcMember*)ptr)) ? ((MdxCodeCalc)new MdxCodeCalculatedMember((PCMDXCalcMember*)ptr, in_pParser)) : ((MdxCodeCalc)new MdxCodeCalculatedMeasure((PCMDXCalcMember*)ptr, in_pParser)), 
					240 => new MdxCodeCalculatedCell((PCMDXCalcCell*)ptr, in_pParser), 
					222 => new MdxCodeScriptCommand((PCMDXScriptCmd*)ptr, in_pParser), 
					223 => new MdxCodeAssignment((PCMDXScriptAssignment*)ptr, in_pParser), 
					_ => new MdxCodeGenericStatement((PCASTDMLNode*)ptr, in_pParser, num3), 
				};
				mdxCodeScript.AddStatement(mdxCodeStatement2);
				if (0 == num2)
				{
					string buffer = in_pParser.m_Buffer;
					mdxCodeStatement2.Comment = buffer.Substring(0, mdxCodeStatement2.StartOffset);
				}
				else
				{
					int num4 = mdxCodeStatement.EndOffset;
					string buffer2 = in_pParser.m_Buffer;
					if (buffer2[num4] != ';')
					{
						do
						{
							num4++;
							buffer2 = in_pParser.m_Buffer;
						}
						while (buffer2[num4] != ';');
					}
					string buffer3 = in_pParser.m_Buffer;
					mdxCodeStatement2.Comment = buffer3.Substring(num4 + 1, mdxCodeStatement2.StartOffset - num4 - 1);
				}
				mdxCodeStatement = mdxCodeStatement2;
				num2++;
			}
			while (num2 < num);
			if (num > 0 && MdxCodeObject.ParseComment(in_pParser.m_Buffer, mdxCodeStatement2.EndOffset + 1).Length > 0)
			{
				MdxCodeStatement mdxCodeStatement3 = new MdxCodeComment();
				string buffer4 = in_pParser.m_Buffer;
				string text = buffer4;
				string text2 = buffer4;
				int num5 = -1 - mdxCodeStatement.EndOffset;
				mdxCodeStatement3.Comment = text2.Substring(mdxCodeStatement.EndOffset + 1, text.Length + num5);
				mdxCodeStatement3.Text = string.Empty;
				PCLocator* ptr2 = (PCLocator*)global::_003CModule_003E.@new(56uL);
				PCLocator* ptr3;
				try
				{
					ptr3 = ((ptr2 == null) ? null : global::_003CModule_003E.PCLocator_002E_007Bctor_007D(ptr2));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.delete(ptr2);
					throw;
				}
				PCLocator* locator = mdxCodeStatement.Locator;
				*(long*)ptr3 = *(long*)((ulong)(nint)locator + 16uL);
				*(long*)((ulong)(nint)ptr3 + 8uL) = *(long*)((ulong)(nint)locator + 24uL) + 1;
				*(long*)((ulong)(nint)ptr3 + 16uL) = *(long*)((ulong)(nint)locator + 16uL);
				long num6 = (*(long*)((ulong)(nint)ptr3 + 32uL) = mdxCodeStatement3.Comment.Length);
				*(long*)((ulong)(nint)ptr3 + 24uL) = *(long*)((ulong)(nint)locator + 24uL) + num6;
				*(long*)((ulong)(nint)ptr3 + 40uL) = mdxCodeStatement.EndOffset + 1;
				mdxCodeStatement3.Locator = ptr3;
				mdxCodeScript.AddStatement(mdxCodeStatement3);
			}
		}
		return mdxCodeScript;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
