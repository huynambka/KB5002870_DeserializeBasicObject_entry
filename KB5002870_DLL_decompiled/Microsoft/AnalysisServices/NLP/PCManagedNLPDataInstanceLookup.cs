using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security;
using Microsoft.AnalysisServices.AdomdServer;
using Microsoft.InfoNav.ASHost.NaturalLanguageServices;
using Microsoft.InfoNav.Data.Contracts.Internal;
using Microsoft.InfoNav.NaturalLanguage.ServiceContracts.Internal;

namespace Microsoft.AnalysisServices.NLP;

internal class PCManagedNLPDataInstanceLookup : IDataInstanceLookup
{
	protected override void Finalize()
	{
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override IEnumerable<TokenSequenceMatch> FindTokenSequenceMatches(InstanceLookupContext in_instanceLookupContext, IEnumerable<ITokenSequenceSearchDefinition> in_mpSearchDefs)
	{
		IEnumerator<ITokenSequenceSearchDefinition> enumerator = null;
		try
		{
			PCManagedGeneralInstanceResultCollector pCManagedGeneralInstanceResultCollector = new PCManagedGeneralInstanceResultCollector(((PCManagedNLPDatabaseContext)(object)in_instanceLookupContext.DatabaseContext).Context, 0);
			try
			{
				enumerator = in_mpSearchDefs.GetEnumerator();
				while (enumerator.MoveNext())
				{
					ITokenSequenceSearchDefinition current = enumerator.Current;
					ExecuteFindTokenSequence(current, in_instanceLookupContext.DatabaseContext, current.CreateTokenSequenceBuilder((TokenSequenceBuilderBehavior)0), 3uL, 0, in_instanceLookupContext.TargetProperties, pCManagedGeneralInstanceResultCollector);
					ExecuteFindTokenSequence(current, in_instanceLookupContext.DatabaseContext, current.CreateTokenSequenceBuilder((TokenSequenceBuilderBehavior)1), 3uL, 0, in_instanceLookupContext.TargetProperties, pCManagedGeneralInstanceResultCollector);
				}
				return pCManagedGeneralInstanceResultCollector.TokenSequenceMatches;
			}
			finally
			{
				enumerator?.Dispose();
			}
		}
		catch (AdomdException in_mpException)
		{
			NaturalLanguageServicesHostException ex = PCManagedNLPUtils.TranslateException(in_mpException);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override IEnumerable<TokenSequencePrefixMatch> FindTokenSequencePrefixMatches(InstanceLookupContext in_instanceLookupContext, ITokenSequenceSearchDefinition in_mpSearchDef, int in_cColumnTargetMatches)
	{
		PCManagedPrefixInstanceResultCollector pCManagedPrefixInstanceResultCollector = null;
		AdomdException ex = null;
		try
		{
			pCManagedPrefixInstanceResultCollector = new PCManagedPrefixInstanceResultCollector(((PCManagedNLPDatabaseContext)(object)in_instanceLookupContext.DatabaseContext).Context, InstanceLookupParameters.PrefixMatchGlobalTargetMatches);
			ExecuteFindTokenSequence(in_mpSearchDef, in_instanceLookupContext.DatabaseContext, in_mpSearchDef.CreateTokenSequenceBuilder((TokenSequenceBuilderBehavior)0), 4uL, in_cColumnTargetMatches, in_instanceLookupContext.TargetProperties, pCManagedPrefixInstanceResultCollector);
			ExecuteFindTokenSequence(in_mpSearchDef, in_instanceLookupContext.DatabaseContext, in_mpSearchDef.CreatePrefixTokenSequenceBuilder((TokenSequenceBuilderBehavior)3), 4uL, in_cColumnTargetMatches, in_instanceLookupContext.TargetProperties, pCManagedPrefixInstanceResultCollector);
			return pCManagedPrefixInstanceResultCollector.TokenSequenceMatches;
		}
		catch (AdomdException in_mpException)
		{
			NaturalLanguageServicesHostException ex2 = PCManagedNLPUtils.TranslateException(in_mpException);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override IEnumerable<string> GetSampleValues(IDatabaseContext in_mpDatabaseContext, EdmPropertyRef in_EdmPropertyRef, int in_cMaxSamples)
	{
		//IL_003f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_007f: Expected I, but got I8
		//IL_00bb: Expected I, but got I8
		//IL_00fb: Expected I, but got I8
		//IL_00fb: Expected I, but got I8
		//IL_0130: Expected I, but got I8
		//IL_0132: Expected I8, but got I
		//IL_014b: Expected I, but got I8
		//IL_014b: Expected I, but got I8
		//IL_01b4: Expected I, but got I8
		//IL_03de: Expected I, but got I8
		//IL_021d: Expected I, but got I8
		//IL_021d: Expected I, but got I8
		//IL_0421: Expected I, but got I8
		//IL_0423: Expected I8, but got I
		//IL_043e: Expected I, but got I8
		//IL_043e: Expected I, but got I8
		//IL_025a: Expected I, but got I8
		//IL_025c: Expected I8, but got I
		//IL_0278: Expected I, but got I8
		//IL_0278: Expected I, but got I8
		//IL_02a6: Expected I, but got I8
		//IL_02e7: Expected I, but got I8
		//IL_0323: Expected I, but got I8
		string text = null;
		string text2 = null;
		string[] array = null;
		string text3 = null;
		AdomdException ex = null;
		try
		{
			List<string> list = new List<string>(in_cMaxSamples);
			MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
			long num8;
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(((EdmPropertyRef)(ref in_EdmPropertyRef)).EntitySetReferenceName))
				{
					try
					{
						long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
						int num2 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, ((EdmPropertyRef)(ref in_EdmPropertyRef)).EntitySetReferenceName.Length, null, null);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount2);
						}
					}
					catch
					{
						//try-fault
						ptr = null;
						throw;
					}
				}
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
				try
				{
					long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
					int num3 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount3);
					}
					fixed (char* ptr2 = &global::_003CModule_003E.PtrToStringChars(((EdmPropertyRef)(ref in_EdmPropertyRef)).PropertyReferenceName))
					{
						try
						{
							long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
							int num4 = global::_003CModule_003E.PFString_002ESet(&pFString2, (ushort*)ptr2, ((EdmPropertyRef)(ref in_EdmPropertyRef)).PropertyReferenceName.Length, null, null);
							if (num4 < 0)
							{
								throw new AdomdException(num4, revertToErrorCount4);
							}
						}
						catch
						{
							//try-fault
							ptr2 = null;
							throw;
						}
					}
					long revertToErrorCount5 = global::_003CModule_003E.PFGetErrorsCount();
					long num5 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
					System.Runtime.CompilerServices.Unsafe.SkipInit(out long num7);
					int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, PFString*, long*, int>)(*(ulong*)(*(long*)num5 + 488)))((nint)num5, context, &pFString, &pFString2, &num7);
					if (num6 < 0)
					{
						throw new AdomdException(num6, revertToErrorCount5);
					}
					num8 = in_cMaxSamples;
					if (num7 > num8 && num7 <= InstanceLookupParameters.SampleValuesMaxColumnCardinalityForRankedResults)
					{
						text = PCManagedNLPUtils.EscapeEntitySetName(((EdmPropertyRef)(ref in_EdmPropertyRef)).EntitySetReferenceName);
						text2 = PCManagedNLPUtils.EscapePropertyName(((EdmPropertyRef)(ref in_EdmPropertyRef)).PropertyReferenceName);
						System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString3);
						global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString3);
						try
						{
							long revertToErrorCount6 = global::_003CModule_003E.PFGetErrorsCount();
							int num9 = global::_003CModule_003E.PFString_002EInit(&pFString3, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
							if (num9 < 0)
							{
								throw new AdomdException(num9, revertToErrorCount6);
							}
							text3 = string.Format(args: new string[3]
							{
								Convert.ToString(in_cMaxSamples + 2),
								text,
								text2
							}, provider: CultureInfo.InvariantCulture, format: new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0HH_0040JFJOMOGN_0040EVALUATE_003F5Filter_003F_0024CITopN_003F_0024CI_003F_0024HL0_003F_0024HN_003F0_003F5AddCol_0040)));
							fixed (char* ptr3 = &global::_003CModule_003E.PtrToStringChars(text3))
							{
								try
								{
									long revertToErrorCount7 = global::_003CModule_003E.PFGetErrorsCount();
									int num10 = global::_003CModule_003E.PFString_002ESet(&pFString3, (ushort*)ptr3, text3.Length, null, null);
									if (num10 < 0)
									{
										throw new AdomdException(num10, revertToErrorCount7);
									}
								}
								catch
								{
									//try-fault
									ptr3 = null;
									throw;
								}
							}
							System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
							global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
							try
							{
								long revertToErrorCount8 = global::_003CModule_003E.PFGetErrorsCount();
								long num11 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
								int num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, PCRowset**, int>)(*(ulong*)(*(long*)num11 + 472)))((nint)num11, context, &pFString3, global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_0026((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E)));
								if (num12 < 0)
								{
									throw new AdomdException(num12, revertToErrorCount8);
								}
								long revertToErrorCount9 = global::_003CModule_003E.PFGetErrorsCount();
								_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
								int num13 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
								if (num13 < 0)
								{
									throw new AdomdException(num13, revertToErrorCount9);
								}
								System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
								global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
								try
								{
									for (int i = 0; i < in_cMaxSamples; i++)
									{
										long revertToErrorCount10 = global::_003CModule_003E.PFGetErrorsCount();
										_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
										int num14 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
										if (0 != num14)
										{
											if (1 == num14)
											{
												break;
											}
											if (num14 < 0)
											{
												throw new AdomdException(num14, revertToErrorCount10);
											}
										}
										long revertToErrorCount11 = global::_003CModule_003E.PFGetErrorsCount();
										_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr4 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
										int num15 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr4 + 536)))((nint)ptr4, 0L, &pFVariant);
										if (num15 < 0)
										{
											throw new AdomdException(num15, revertToErrorCount11);
										}
										list.Add(new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFVariantBase_002EGetString((PFVariantBase*)(&pFVariant)))));
									}
									IEnumerable<string> enumerable = list;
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
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
								throw;
							}
							global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString3);
							throw;
						}
						global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString3);
						goto IL_03ae;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString2);
					throw;
				}
				goto end_IL_0029;
				IL_03ae:
				global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString2);
				goto IL_03c5;
				end_IL_0029:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
			try
			{
				try
				{
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFStrVector pFStrVector);
					global::_003CModule_003E.PFStrVector_002E_007Bctor_007D(&pFStrVector, null);
					try
					{
						long revertToErrorCount12 = global::_003CModule_003E.PFGetErrorsCount();
						int num16 = global::_003CModule_003E.PFStrVector_002EInit(&pFStrVector, global::_003CModule_003E.MDContext_002EGetVectorAlloc(context), global::_003CModule_003E.MDContext_002EGetStringAlloc(context));
						if (num16 < 0)
						{
							throw new AdomdException(num16, revertToErrorCount12);
						}
						long revertToErrorCount13 = global::_003CModule_003E.PFGetErrorsCount();
						long num17 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
						int num18 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, PFString*, long, PFStrVector*, int>)(*(ulong*)(*(long*)num17 + 480)))((nint)num17, context, &pFString, &pFString2, num8, &pFStrVector);
						if (num18 < 0)
						{
							throw new AdomdException(num18, revertToErrorCount13);
						}
						int num19 = 0;
						while (true)
						{
							long num20 = num19;
							if (num20 >= global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002ECount((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)(&pFStrVector)))
							{
								break;
							}
							list.Add(new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002EGetAt((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)(&pFStrVector), num20))));
							num19++;
						}
						IEnumerable<string> enumerable2 = list;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStrVector*, void>)(&global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D), &pFStrVector);
						throw;
					}
					global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D(&pFStrVector);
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
			return list;
			IL_03c5:
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			return list;
		}
		catch (AdomdException in_mpException)
		{
			NaturalLanguageServicesHostException ex2 = PCManagedNLPUtils.TranslateException(in_mpException);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override IEnumerable<string> GetMatchingValues(IDatabaseContext in_mpDatabaseContext, EdmPropertyRef in_SourceEdmPropertyRef, EdmPropertyRef in_MatchingValuesEdmPropertyRef, string in_strSourceValue, int in_cMaxValues)
	{
		//IL_006b: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_010d: Expected I, but got I8
		//IL_010f: Expected I8, but got I
		//IL_012c: Expected I, but got I8
		//IL_012c: Expected I, but got I8
		//IL_015a: Expected I, but got I8
		//IL_019a: Expected I, but got I8
		//IL_01d6: Expected I, but got I8
		AdomdException ex = null;
		try
		{
			List<string> list = new List<string>(in_cMaxValues);
			MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
			string text = PCManagedNLPUtils.EscapeEntitySetName(((EdmPropertyRef)(ref in_SourceEdmPropertyRef)).EntitySetReferenceName);
			string text2 = PCManagedNLPUtils.EscapePropertyName(((EdmPropertyRef)(ref in_SourceEdmPropertyRef)).PropertyReferenceName);
			string text3 = PCManagedNLPUtils.EscapePropertyName(((EdmPropertyRef)(ref in_MatchingValuesEdmPropertyRef)).PropertyReferenceName);
			string text4 = PCManagedNLPUtils.EscapeStringValue(in_strSourceValue);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
				if (num < 0)
				{
					throw new AdomdException(num, revertToErrorCount);
				}
				string text5 = string.Format(args: new string[4] { text, text2, text4, text3 }, provider: CultureInfo.InvariantCulture, format: new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0EA_0040PGHABLNI_0040EVALUATE_003F5Summarize_003F_0024CIFilter_003F_0024CI_003F_0024HL0_003F_0024HN_003F0_003F5_003F_0024HL_0040)));
				fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(text5))
				{
					try
					{
						long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
						int num2 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, text5.Length, null, null);
						if (num2 < 0)
						{
							throw new AdomdException(num2, revertToErrorCount2);
						}
					}
					catch
					{
						//try-fault
						ptr = null;
						throw;
					}
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPCRowset_003E pFComPtr_003CPCRowset_003E);
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bctor_007D(&pFComPtr_003CPCRowset_003E);
				try
				{
					long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
					long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, PCRowset**, int>)(*(ulong*)(*(long*)num3 + 472)))((nint)num3, context, &pFString, global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_0026((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E)));
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount3);
					}
					long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
					int num5 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 440)))((nint)intPtr);
					if (num5 < 0)
					{
						throw new AdomdException(num5, revertToErrorCount4);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVariant pFVariant);
					global::_003CModule_003E.PFVariant_002E_007Bctor_007D(&pFVariant);
					try
					{
						for (int i = 0; i < in_cMaxValues; i++)
						{
							long revertToErrorCount5 = global::_003CModule_003E.PFGetErrorsCount();
							_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* intPtr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
							int num6 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr2 + 448)))((nint)intPtr2);
							if (0 != num6)
							{
								if (1 == num6)
								{
									break;
								}
								if (num6 < 0)
								{
									throw new AdomdException(num6, revertToErrorCount5);
								}
							}
							long revertToErrorCount6 = global::_003CModule_003E.PFGetErrorsCount();
							_PFNoAddRefReleaseOnPFComPtr_003CPCRowset_003E* ptr2 = global::_003CModule_003E.PFComPtrWithParent_003CPCRowset_003E_002E_002D_003E((PFComPtrWithParent_003CPCRowset_003E*)(&pFComPtr_003CPCRowset_003E));
							int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, long, PFVariant*, int>)(*(ulong*)(*(long*)ptr2 + 536)))((nint)ptr2, 0L, &pFVariant);
							if (num7 < 0)
							{
								throw new AdomdException(num7, revertToErrorCount6);
							}
							list.Add(new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFVariantBase_002EGetString((PFVariantBase*)(&pFVariant)))));
						}
						IEnumerable<string> enumerable = list;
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPCRowset_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D), &pFComPtr_003CPCRowset_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPCRowset_003E_002E_007Bdtor_007D(&pFComPtr_003CPCRowset_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
			global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
			return list;
		}
		catch (AdomdException in_mpException)
		{
			NaturalLanguageServicesHostException ex2 = PCManagedNLPUtils.TranslateException(in_mpException);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override IEnumerable<string> GetDistinctValues(IDatabaseContext in_mpDatabaseContext, EdmPropertyRef in_EdmPropertyRef)
	{
		AdomdException ex = null;
		try
		{
			return new PCManagedColumnDataEnumerable(((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context, ((EdmPropertyRef)(ref in_EdmPropertyRef)).EntitySetReferenceName, ((EdmPropertyRef)(ref in_EdmPropertyRef)).PropertyReferenceName, InstanceLookupParameters.DistinctValuesMaxValuesPerColumn);
		}
		catch (AdomdException in_mpException)
		{
			NaturalLanguageServicesHostException ex2 = PCManagedNLPUtils.TranslateException(in_mpException);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	private void ExecuteFindTokenSequence(ITokenSequenceSearchDefinition in_mpSearchDef, IDatabaseContext in_mpDatabaseContext, ITokenSequenceBuilder in_mpTokenSequenceBuilder, ulong in_mskRequestedMatchTypes, int in_cTargetMatchingInstances, ReadOnlyCollection<EdmPropertyRef> in_mpTargetProperties, PCManagedInstanceResultCollector io_mpResultCollector)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		PrepareNewModelStringLookup(in_mpDatabaseContext);
		SetTargetSearchColumns(in_mpTargetProperties, in_mpDatabaseContext);
		TokenSequenceSearchType searchType = in_mpSearchDef.SearchType;
		if ((int)searchType != 0)
		{
			if ((int)searchType != 1)
			{
				if ((int)searchType != 4)
				{
					throw new ArgumentException();
				}
				FindTokenSequenceSuffixContraction(in_mpSearchDef, in_mpDatabaseContext, in_mpTokenSequenceBuilder, in_mskRequestedMatchTypes, in_cTargetMatchingInstances, io_mpResultCollector);
			}
			else
			{
				FindTokenSequencePrefixExpansion(in_mpSearchDef, in_mpDatabaseContext, in_mpTokenSequenceBuilder, in_mskRequestedMatchTypes, in_cTargetMatchingInstances, io_mpResultCollector);
			}
		}
		else
		{
			FindTokenSequenceExact(in_mpSearchDef, in_mpDatabaseContext, in_mpTokenSequenceBuilder, in_mskRequestedMatchTypes, in_cTargetMatchingInstances, io_mpResultCollector);
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	private unsafe void FindTokenSequenceExact(ITokenSequenceSearchDefinition in_mpSearchDef, IDatabaseContext in_mpDatabaseContext, ITokenSequenceBuilder in_mpTokenSequenceBuilder, ulong in_mskRequestedMatchTypes, int in_cTargetMatchingInstances, PCManagedInstanceResultCollector io_mpResultCollector)
	{
		//IL_0015: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_00e1: Expected I, but got I8
		//IL_0183: Expected I, but got I8
		//IL_0133: Expected I, but got I8
		//IL_0135: Expected I8, but got I
		//IL_0151: Expected I, but got I8
		//IL_0151: Expected I, but got I8
		MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVectorRefPtr_003CXLStrLookupMatch_003E pFVectorRefPtr_003CXLStrLookupMatch_003E);
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bctor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E, null);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EInit((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E), global::_003CModule_003E.MDContext_002EGetVectorAlloc(context));
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			try
			{
				long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
				int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount2);
				}
				ReadOnlyCollection<int> exactSearchTokenIndexes = in_mpSearchDef.ExactSearchTokenIndexes;
				if (exactSearchTokenIndexes.Count < 1)
				{
					throw new ArgumentException();
				}
				int num3 = 0;
				if (0 < exactSearchTokenIndexes.Count)
				{
					do
					{
						int num4 = exactSearchTokenIndexes[num3];
						in_mpTokenSequenceBuilder.Append(num4);
						num3++;
					}
					while (num3 < exactSearchTokenIndexes.Count);
				}
				if (in_mpTokenSequenceBuilder.IsValid())
				{
					string text = in_mpTokenSequenceBuilder.GenerateSequenceText();
					fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(text))
					{
						try
						{
							long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
							int num5 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, text.Length, null, null);
							if (num5 < 0)
							{
								throw new AdomdException(num5, revertToErrorCount3);
							}
						}
						catch
						{
							//try-fault
							ptr = null;
							throw;
						}
					}
					ulong num6 = in_mskRequestedMatchTypes;
					if (!io_mpResultCollector.ShouldPerformPrefixLookup())
					{
						num6 = in_mskRequestedMatchTypes & 0xFFFFFFFFFFFFFFFBuL;
					}
					if (num6 != 0L)
					{
						long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
						long num7 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
						int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, ulong, long, PFVectorRefPtr_003CXLStrLookupMatch_003E*, int>)(*(ulong*)(*(long*)num7 + 456)))((nint)num7, context, &pFString, num6, in_cTargetMatchingInstances, &pFVectorRefPtr_003CXLStrLookupMatch_003E);
						if (num8 < 0)
						{
							throw new AdomdException(num8, revertToErrorCount4);
						}
						io_mpResultCollector.MarshalAndAppendResults(&pFVectorRefPtr_003CXLStrLookupMatch_003E, text, in_mpTokenSequenceBuilder.GenerateSequence());
						global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EClear((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E));
					}
					global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
				}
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
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	private unsafe void FindTokenSequencePrefixExpansion(ITokenSequenceSearchDefinition in_mpSearchDef, IDatabaseContext in_mpDatabaseContext, ITokenSequenceBuilder in_mpTokenSequenceBuilder, ulong in_mskRequestedMatchTypes, int in_cTargetMatchingInstances, PCManagedInstanceResultCollector io_mpResultCollector)
	{
		//IL_0015: Expected I, but got I8
		//IL_0059: Expected I, but got I8
		//IL_00d7: Expected I, but got I8
		//IL_00d7: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		//IL_0122: Expected I, but got I8
		//IL_0124: Expected I8, but got I
		//IL_0140: Expected I, but got I8
		//IL_0140: Expected I, but got I8
		MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVectorRefPtr_003CXLStrLookupMatch_003E pFVectorRefPtr_003CXLStrLookupMatch_003E);
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bctor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E, null);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EInit((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E), global::_003CModule_003E.MDContext_002EGetVectorAlloc(context));
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			try
			{
				long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
				int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount2);
				}
				ReadOnlyCollection<int> exactSearchTokenIndexes = in_mpSearchDef.ExactSearchTokenIndexes;
				if (exactSearchTokenIndexes.Count < 1)
				{
					throw new ArgumentException();
				}
				int num3 = 0;
				if (0 < exactSearchTokenIndexes.Count)
				{
					do
					{
						int num4 = exactSearchTokenIndexes[num3];
						in_mpTokenSequenceBuilder.Append(num4);
						if (in_mpTokenSequenceBuilder.IsValid())
						{
							string text = in_mpTokenSequenceBuilder.GenerateSequenceText();
							fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(text))
							{
								long revertToErrorCount3;
								int num5;
								try
								{
									revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
									num5 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, text.Length, null, null);
									if (num5 < 0)
									{
										goto IL_017c;
									}
								}
								catch
								{
									//try-fault
									ptr = null;
									throw;
								}
								goto end_IL_00bc;
								IL_017c:
								try
								{
									throw new AdomdException(num5, revertToErrorCount3);
								}
								catch
								{
									//try-fault
									ptr = null;
									throw;
								}
								end_IL_00bc:;
							}
							ulong num6 = in_mskRequestedMatchTypes;
							if (!io_mpResultCollector.ShouldPerformPrefixLookup())
							{
								num6 = in_mskRequestedMatchTypes & 0xFFFFFFFFFFFFFFFBuL;
							}
							if (num6 != 0L)
							{
								long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
								long num7 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
								int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, ulong, long, PFVectorRefPtr_003CXLStrLookupMatch_003E*, int>)(*(ulong*)(*(long*)num7 + 456)))((nint)num7, context, &pFString, num6, in_cTargetMatchingInstances, &pFVectorRefPtr_003CXLStrLookupMatch_003E);
								if (num8 < 0)
								{
									throw new AdomdException(num8, revertToErrorCount4);
								}
								io_mpResultCollector.MarshalAndAppendResults(&pFVectorRefPtr_003CXLStrLookupMatch_003E, text, in_mpTokenSequenceBuilder.GenerateSequence());
								global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EClear((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E));
							}
							global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
						}
						num3++;
					}
					while (num3 < exactSearchTokenIndexes.Count);
				}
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
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	private unsafe void FindTokenSequenceSuffixContraction(ITokenSequenceSearchDefinition in_mpSearchDef, IDatabaseContext in_mpDatabaseContext, ITokenSequenceBuilder in_mpTokenSequenceBuilder, ulong in_mskRequestedMatchTypes, int in_cTargetMatchingInstances, PCManagedInstanceResultCollector io_mpResultCollector)
	{
		//IL_0016: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_0185: Expected I, but got I8
		//IL_013e: Expected I, but got I8
		//IL_0140: Expected I8, but got I
		//IL_015d: Expected I, but got I8
		//IL_015d: Expected I, but got I8
		MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFVectorRefPtr_003CXLStrLookupMatch_003E pFVectorRefPtr_003CXLStrLookupMatch_003E);
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bctor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E, null);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EInit((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E), global::_003CModule_003E.MDContext_002EGetVectorAlloc(context));
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
			try
			{
				long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
				int num2 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount2);
				}
				ReadOnlyCollection<int> exactSearchTokenIndexes = in_mpSearchDef.ExactSearchTokenIndexes;
				if (exactSearchTokenIndexes.Count < 1)
				{
					throw new ArgumentException();
				}
				int num3 = 0;
				if (0 < exactSearchTokenIndexes.Count)
				{
					do
					{
						int num4 = exactSearchTokenIndexes[num3];
						in_mpTokenSequenceBuilder.Append(num4);
						num3++;
					}
					while (num3 < exactSearchTokenIndexes.Count);
				}
				int num5 = exactSearchTokenIndexes.Count;
				if (num5 > 0)
				{
					do
					{
						if (in_mpTokenSequenceBuilder.IsValid())
						{
							string text = in_mpTokenSequenceBuilder.GenerateSequenceText();
							fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(text))
							{
								long revertToErrorCount3;
								int num6;
								try
								{
									revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
									num6 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, text.Length, null, null);
									if (num6 < 0)
									{
										goto IL_019a;
									}
								}
								catch
								{
									//try-fault
									ptr = null;
									throw;
								}
								goto end_IL_00d7;
								IL_019a:
								try
								{
									throw new AdomdException(num6, revertToErrorCount3);
								}
								catch
								{
									//try-fault
									ptr = null;
									throw;
								}
								end_IL_00d7:;
							}
							ulong num7 = in_mskRequestedMatchTypes;
							if (!io_mpResultCollector.ShouldPerformPrefixLookup())
							{
								num7 = in_mskRequestedMatchTypes & 0xFFFFFFFFFFFFFFFBuL;
							}
							if (num7 != 0L)
							{
								long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
								long num8 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
								int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString*, ulong, long, PFVectorRefPtr_003CXLStrLookupMatch_003E*, int>)(*(ulong*)(*(long*)num8 + 448)))((nint)num8, context, &pFString, num7, in_cTargetMatchingInstances, &pFVectorRefPtr_003CXLStrLookupMatch_003E);
								if (num9 < 0)
								{
									throw new AdomdException(num9, revertToErrorCount4);
								}
								io_mpResultCollector.MarshalAndAppendResults(&pFVectorRefPtr_003CXLStrLookupMatch_003E, text, in_mpTokenSequenceBuilder.GenerateSequence());
								global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002EClear((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)(&pFVectorRefPtr_003CXLStrLookupMatch_003E));
							}
							global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
						}
						in_mpTokenSequenceBuilder.RemoveFirst();
						num5 += -1;
					}
					while (num5 > 0);
				}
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
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
		global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D(&pFVectorRefPtr_003CXLStrLookupMatch_003E);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFVectorRefPtr_003CXLStrLookupMatch_003E*, void>)(&global::_003CModule_003E.PFVectorRefPtr_003CXLStrLookupMatch_003E_002E_007Bdtor_007D), &pFVectorRefPtr_003CXLStrLookupMatch_003E);
			throw;
		}
	}

	private unsafe void PrepareNewModelStringLookup(IDatabaseContext in_mpDatabaseContext)
	{
		//IL_00e2: Expected I, but got I8
		//IL_00e3: Expected I8, but got I
		//IL_00f4: Expected I, but got I8
		//IL_00f4: Expected I, but got I8
		//IL_007c: Expected I, but got I8
		//IL_007d: Expected I8, but got I
		//IL_0092: Expected I, but got I8
		//IL_0092: Expected I, but got I8
		MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XLStrLookupPartialMatchConfig xLStrLookupPartialMatchConfig);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XLStrLookupPrefixMatchConfig xLStrLookupPrefixMatchConfig);
		if (global::_003CModule_003E.MDContext_002EGetModelStringLookup(context) == null)
		{
			global::_003CModule_003E.XLStrLookupPartialMatchConfig_002E_007Bctor_007D(&xLStrLookupPartialMatchConfig);
			try
			{
				global::_003CModule_003E.XLStrLookupPartialMatchConfig_002EInit(&xLStrLookupPartialMatchConfig, InstanceLookupParameters.PartialMatchMaxColumnCardinalityForUnoptimizedLookup, InstanceLookupParameters.PartialMatchShortQueryLengthLimit, InstanceLookupParameters.PartialMatchMaxColumnCardinalityForShortQueryString, InstanceLookupParameters.PartialMatchMaxTotalLookups);
				global::_003CModule_003E.XLStrLookupPrefixMatchConfig_002E_007Bctor_007D(&xLStrLookupPrefixMatchConfig);
				try
				{
					global::_003CModule_003E.XLStrLookupPrefixMatchConfig_002EInit(&xLStrLookupPrefixMatchConfig, InstanceLookupParameters.PrefixMatchMaxColumnCardinalityForUnoptimizedLookup, InstanceLookupParameters.PrefixMatchShortQueryLengthLimit, InstanceLookupParameters.PrefixMatchMaxColumnCardinalityForShortQueryString, InstanceLookupParameters.PrefixMatchMaxTotalLookups);
					long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
					long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
					int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, XLStrLookupPartialMatchConfig*, XLStrLookupPrefixMatchConfig*, int>)(*(ulong*)(*(long*)num + 432)))((nint)num, context, &xLStrLookupPartialMatchConfig, &xLStrLookupPrefixMatchConfig);
					if (num2 < 0)
					{
						throw new AdomdException(num2, revertToErrorCount);
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XLStrLookupPrefixMatchConfig*, void>)(&global::_003CModule_003E.XLStrLookupPrefixMatchConfig_002E_007Bdtor_007D), &xLStrLookupPrefixMatchConfig);
					throw;
				}
				global::_003CModule_003E.XLStrLookupPrefixMatchConfig_002E_007Bdtor_007D(&xLStrLookupPrefixMatchConfig);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XLStrLookupPartialMatchConfig*, void>)(&global::_003CModule_003E.XLStrLookupPartialMatchConfig_002E_007Bdtor_007D), &xLStrLookupPartialMatchConfig);
				throw;
			}
			global::_003CModule_003E.XLStrLookupPartialMatchConfig_002E_007Bdtor_007D(&xLStrLookupPartialMatchConfig);
		}
		else
		{
			long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, void>)(*(ulong*)(*(long*)num3 + 440)))((nint)num3, context);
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XLStrLookupPrefixMatchConfig*, void>)(&global::_003CModule_003E.XLStrLookupPrefixMatchConfig_002E_007Bdtor_007D), &xLStrLookupPrefixMatchConfig);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XLStrLookupPartialMatchConfig*, void>)(&global::_003CModule_003E.XLStrLookupPartialMatchConfig_002E_007Bdtor_007D), &xLStrLookupPartialMatchConfig);
			throw;
		}
	}

	private unsafe void SetTargetSearchColumns(ReadOnlyCollection<EdmPropertyRef> in_mpTargetProperties, IDatabaseContext in_mpDatabaseContext)
	{
		//IL_0015: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		//IL_0088: Expected I, but got I8
		//IL_00b7: Expected I, but got I8
		//IL_021f: Expected I, but got I8
		//IL_0221: Expected I8, but got I
		//IL_0238: Expected I, but got I8
		//IL_0238: Expected I, but got I8
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected I, but got I8
		//IL_011e: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		//IL_01b0: Expected I, but got I8
		//IL_01ba: Expected I, but got I8
		MDContext* context = ((PCManagedNLPDatabaseContext)(object)in_mpDatabaseContext).Context;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFStrVector pFStrVector);
		global::_003CModule_003E.PFStrVector_002E_007Bctor_007D(&pFStrVector, null);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFStrVector pFStrVector2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString2);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFStrVector_002EInit(&pFStrVector, global::_003CModule_003E.MDContext_002EGetVectorAlloc(context));
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			global::_003CModule_003E.PFStrVector_002E_007Bctor_007D(&pFStrVector2, null);
			try
			{
				long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
				int num2 = global::_003CModule_003E.PFStrVector_002EInit(&pFStrVector2, global::_003CModule_003E.MDContext_002EGetVectorAlloc(context));
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount2);
				}
				global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
				try
				{
					long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
					int num3 = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
					if (num3 < 0)
					{
						throw new AdomdException(num3, revertToErrorCount3);
					}
					global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString2);
					try
					{
						long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
						int num4 = global::_003CModule_003E.PFString_002EInit(&pFString2, global::_003CModule_003E.MDContext_002EGetStringAlloc(context), null);
						if (num4 < 0)
						{
							throw new AdomdException(num4, revertToErrorCount4);
						}
						long num5 = 0L;
						if (0 < in_mpTargetProperties.Count)
						{
							do
							{
								EdmPropertyRef val = in_mpTargetProperties[(int)num5];
								ref byte reference = ref *(byte*)((EdmPropertyRef)(ref val)).EntitySetReferenceName;
								if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
								{
									reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
								}
								fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
								{
									long revertToErrorCount5;
									int num6;
									try
									{
										revertToErrorCount5 = global::_003CModule_003E.PFGetErrorsCount();
										num6 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)ptr, ((EdmPropertyRef)(ref val)).EntitySetReferenceName.Length, null, null);
										if (num6 < 0)
										{
											goto IL_01d3;
										}
									}
									catch
									{
										//try-fault
										ptr = null;
										throw;
									}
									goto end_IL_00fe;
									IL_01d3:
									try
									{
										throw new AdomdException(num6, revertToErrorCount5);
									}
									catch
									{
										//try-fault
										ptr = null;
										throw;
									}
									end_IL_00fe:;
								}
								ref byte reference2 = ref *(byte*)((EdmPropertyRef)(ref val)).PropertyReferenceName;
								if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
								{
									reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
								}
								fixed (char* ptr2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
								{
									long revertToErrorCount6;
									int num7;
									try
									{
										revertToErrorCount6 = global::_003CModule_003E.PFGetErrorsCount();
										num7 = global::_003CModule_003E.PFString_002ESet(&pFString2, (ushort*)ptr2, ((EdmPropertyRef)(ref val)).PropertyReferenceName.Length, null, null);
										if (num7 < 0)
										{
											goto IL_01e4;
										}
									}
									catch
									{
										//try-fault
										ptr2 = null;
										throw;
									}
									goto end_IL_0148;
									IL_01e4:
									try
									{
										throw new AdomdException(num7, revertToErrorCount6);
									}
									catch
									{
										//try-fault
										ptr2 = null;
										throw;
									}
									end_IL_0148:;
								}
								long revertToErrorCount7 = global::_003CModule_003E.PFGetErrorsCount();
								int num8 = global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002EAdd((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)(&pFStrVector), &pFString);
								if (num8 >= 0)
								{
									long revertToErrorCount8 = global::_003CModule_003E.PFGetErrorsCount();
									int num9 = global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002EAdd((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)(&pFStrVector2), &pFString2);
									if (num9 >= 0)
									{
										global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString), null);
										global::_003CModule_003E.PFBaseString_002EClear((PFBaseString*)(&pFString2), null);
										num5++;
										continue;
									}
									throw new AdomdException(num9, revertToErrorCount8);
								}
								throw new AdomdException(num8, revertToErrorCount7);
							}
							while (num5 < in_mpTargetProperties.Count);
						}
						long revertToErrorCount9 = global::_003CModule_003E.PFGetErrorsCount();
						long num10 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)context + 496)))((nint)context);
						int num11 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFStrVector*, PFStrVector*, int>)(*(ulong*)(*(long*)num10 + 464)))((nint)num10, context, &pFStrVector, &pFStrVector2);
						if (num11 < 0)
						{
							throw new AdomdException(num11, revertToErrorCount9);
						}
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
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStrVector*, void>)(&global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D), &pFStrVector2);
				throw;
			}
			global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D(&pFStrVector2);
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStrVector*, void>)(&global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D), &pFStrVector);
			throw;
		}
		global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D(&pFStrVector);
		try
		{
			try
			{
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
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStrVector*, void>)(&global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D), &pFStrVector2);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFStrVector*, void>)(&global::_003CModule_003E.PFStrVector_002E_007Bdtor_007D), &pFStrVector);
			throw;
		}
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
