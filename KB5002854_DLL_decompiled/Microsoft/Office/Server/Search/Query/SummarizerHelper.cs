using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using ATL;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.NlpBase.WordBreaker;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Query;

public sealed class SummarizerHelper : QueryInternal
{
	private static int ROWS_TO_PROCESS_COUNT = 50;

	private bool m_fDisposed = false;

	public sealed override QueryProperties CreateQueryProperties()
	{
		return null;
	}

	public sealed override ResultTableCollection Execute()
	{
		return null;
	}

	public SummarizerHelper(SearchServiceApplication searchApp)
		: base(searchApp)
	{
	}

	public SummarizerHelper(string strApp)
		: base(strApp)
	{
	}

	public SummarizerHelper()
	{
		try
		{
			SetCommandCreator();
			return;
		}
		catch
		{
			//try-fault
			base.Dispose(A_0: true);
			throw;
		}
	}

	private void _0021SummarizerHelper()
	{
		DisposeObject(fDisposing: false);
	}

	private void _007ESummarizerHelper()
	{
		DisposeObject(fDisposing: true);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe static bool ProcessResults(IMSSSummarizer2* pSummarizer, uint summaryType, ref SummarizerResult[] resultsList, ref Dictionary<string, uint> pidsDictionary, [MarshalAs(UnmanagedType.U1)] bool mustHighlightSummary, [MarshalAs(UnmanagedType.U1)] bool mustHighlightProperties, uint desiredSummaryLen)
	{
		SummarizerResultProperty[] array = null;
		SummarizerResult[] array2 = resultsList;
		if (array2 != null && (nint)array2.LongLength >= 1)
		{
			if (!mustHighlightSummary)
			{
				if (!mustHighlightProperties)
				{
					return false;
				}
			}
			else
			{
				try
				{
					GenerateSummaries(pSummarizer, summaryType, ref resultsList, desiredSummaryLen);
				}
				catch (ArgumentNullException ex)
				{
					ULS.SendTraceTag(data: new object[1] { ex.Message }, tagID: 0u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.Verbose, output: "SummarizerHelper::ProcessResults - Suppressing exception that occurred in GenerateSummaries. Message: {0}");
				}
				if (!mustHighlightProperties)
				{
					goto IL_00b5;
				}
			}
			for (int i = 0; i < (nint)resultsList.LongLength; i++)
			{
				try
				{
					array = resultsList[i].GetProperties();
					if (array != null && (nint)array.LongLength > 0)
					{
						HighlightProperties(pSummarizer, ref array, (uint)resultsList[i].TotalWordCount, ref pidsDictionary);
					}
				}
				catch (ArgumentNullException ex2)
				{
					ULS.SendTraceTag(data: new object[1] { ex2.Message }, tagID: 0u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.Verbose, output: "SummarizerHelper::ProcessResults - Suppressing exception that occurred in HighlightProperties. Message: {0}");
				}
			}
			goto IL_00b5;
		}
		return false;
		IL_00b5:
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool ProcessResults(List<SummarizerResult> resultsList, [MarshalAs(UnmanagedType.U1)] bool mustHighlightSummary, [MarshalAs(UnmanagedType.U1)] bool mustHighlightProperties, Guid partitionId, [MarshalAs(UnmanagedType.U1)] bool mergeWithDefaultPartition, TreeNode queryTree, HashSet<string> stopwords, uint desiredSummaryLen, uint maxSnippetLength, uint desiredSnippetLength)
	{
		//IL_0045: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_005c: Expected I, but got I8
		//IL_00aa: Expected I, but got I8
		//IL_00e8: Expected I, but got I8
		//IL_00e8: Expected I, but got I8
		Dictionary<string, uint> dictionary = null;
		SummarizerResult[] array = null;
		if (resultsList != null && resultsList.Count >= 1)
		{
			if (!mustHighlightSummary && !mustHighlightProperties)
			{
				return false;
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out CComPtr_003CIMSSSummarizer2_003E cComPtr_003CIMSSSummarizer2_003E);
			*(long*)(&cComPtr_003CIMSSSummarizer2_003E) = 0L;
			bool result;
			try
			{
				_GetInterfaces((IMSSSummarizer2**)(&cComPtr_003CIMSSSummarizer2_003E), partitionId, mergeWithDefaultPartition);
				dictionary = new Dictionary<string, uint>();
				ProcessQueryTree(ref queryTree, (IMSSSummarizer2*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E)), ref stopwords, ref dictionary);
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, uint, int>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E)) + 24)))((nint)(*(long*)(&cComPtr_003CIMSSSummarizer2_003E)), desiredSummaryLen, maxSnippetLength, desiredSnippetLength);
				uint summaryType;
				if (mustHighlightSummary)
				{
					int num = -1;
					if (!mustHighlightProperties)
					{
						num = -num;
					}
					summaryType = (uint)num;
				}
				else
				{
					summaryType = (mustHighlightProperties ? 2u : 0u);
				}
				int num2 = 0;
				if (0 < resultsList.Count)
				{
					while (true)
					{
						array = resultsList.GetRange(num2, Math.Min(50, resultsList.Count - num2)).ToArray();
						if (ProcessResults((IMSSSummarizer2*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E)), summaryType, ref array, ref dictionary, mustHighlightSummary, mustHighlightProperties, desiredSummaryLen))
						{
							num2 += 50;
							if (num2 >= resultsList.Count)
							{
								break;
							}
							continue;
						}
						result = false;
						goto end_IL_0024;
					}
				}
				result = true;
				end_IL_0024:;
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<CComPtr_003CIMSSSummarizer2_003E*, void>)(&global::_003CModule_003E.ATL_002ECComPtr_003CIMSSSummarizer2_003E_002E_007Bdtor_007D), &cComPtr_003CIMSSSummarizer2_003E);
				throw;
			}
			if (*(long*)(&cComPtr_003CIMSSSummarizer2_003E) != 0L)
			{
				((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint>)(*(ulong*)(*(long*)(*(ulong*)(&cComPtr_003CIMSSSummarizer2_003E)) + 16)))((nint)(*(long*)(&cComPtr_003CIMSSSummarizer2_003E)));
			}
			return result;
		}
		return false;
	}

	private unsafe static void GenerateSummaries(IMSSSummarizer2* pSummarizer, uint summaryType, ref SummarizerResult[] results, uint desiredSummaryLen)
	{
		//IL_0193: Expected I8, but got I
		//IL_00ce: Expected I8, but got I
		//IL_01a6: Expected I, but got I8
		//IL_01b8: Expected I8, but got I
		//IL_01de: Expected I8, but got I
		//IL_01f1: Expected I, but got I8
		//IL_0202: Expected I8, but got I
		//IL_0225: Expected I8, but got I
		//IL_0238: Expected I, but got I8
		//IL_023d: Expected I, but got I8
		//IL_0242: Expected I, but got I8
		//IL_0247: Expected I, but got I8
		//IL_024c: Expected I, but got I8
		//IL_0251: Expected I, but got I8
		//IL_0256: Expected I, but got I8
		//IL_025b: Expected I, but got I8
		//IL_0260: Expected I, but got I8
		//IL_0265: Expected I, but got I8
		//IL_026a: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_02a5: Expected I, but got I8
		//IL_03a3: Expected I8, but got I
		//IL_03d1: Expected I8, but got I
		//IL_03fc: Expected I8, but got I
		//IL_0404: Expected I, but got I8
		//IL_040d: Expected I, but got I8
		//IL_0412: Expected I, but got I8
		//IL_0417: Expected I, but got I8
		//IL_041c: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_044f: Expected I, but got I8
		//IL_02d2: Expected I, but got I8
		//IL_0308: Expected I, but got I8
		//IL_033e: Expected I, but got I8
		//IL_0471: Expected I, but got I8
		//IL_04a7: Expected I, but got I8
		//IL_04dd: Expected I, but got I8
		//IL_052c: Expected I, but got I8
		//IL_0534: Expected I, but got I8
		//IL_056b: Expected I, but got I8
		//IL_0573: Expected I, but got I8
		//IL_05c1: Expected I, but got I8
		//IL_05c9: Expected I, but got I8
		//IL_0617: Expected I, but got I8
		//IL_061f: Expected I, but got I8
		//IL_063f: Expected I, but got I8
		//IL_0647: Expected I, but got I8
		//IL_0667: Expected I, but got I8
		//IL_066f: Expected I, but got I8
		if (pSummarizer == null)
		{
			throw new ArgumentNullException("pSummarizer");
		}
		SummarizerResult[] array = results;
		if (array != null)
		{
			int num = array.Length;
			if (num >= 1)
			{
				uint num2 = (uint)num;
				IntPtr[] array2 = new IntPtr[num2];
				try
				{
					uint num3 = 0u;
					System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003CtagBLOB_003E tCountedArray_003CtagBLOB_003E);
					global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CtagBLOB_003E_002E_007Bctor_007D(&tCountedArray_003CtagBLOB_003E, num2);
					try
					{
						StringBuilder stringBuilder = new StringBuilder();
						System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj);
						global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bctor_007D(&obj, num2);
						try
						{
							uint num4 = 0u;
							StringBuilder stringBuilder2 = new StringBuilder();
							System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj2);
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bctor_007D(&obj2, num2);
							try
							{
								uint num5 = 0u;
								for (uint num6 = 0u; num6 < num2; num6++)
								{
									byte[] decompressedBlob = results[num6].GetDecompressedBlob();
									int num7 = (int)(Marshal.SizeOf(decompressedBlob[0]) * (nint)decompressedBlob.LongLength);
									IntPtr intPtr = Marshal.AllocHGlobal(num7);
									array2[num6] = intPtr;
									Marshal.Copy(decompressedBlob, 0, array2[num6], decompressedBlob.Length);
									*(long*)((ulong)(nint)global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CtagBLOB_003E_002E_005B_005D(&tCountedArray_003CtagBLOB_003E, num6) + 8uL) = (nint)array2[num6].ToPointer();
									*(int*)global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CtagBLOB_003E_002E_005B_005D(&tCountedArray_003CtagBLOB_003E, num6) = num7;
									string text = results[num6].Title;
									if (text == null)
									{
										text = string.Empty;
									}
									*global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj, num6) = (uint)text.Length;
									uint* ptr = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj, num6);
									num4 += *ptr + 56;
									stringBuilder.Append(text);
									string text2 = results[num6].Path;
									if (text2 == null)
									{
										text2 = string.Empty;
									}
									*global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj2, num6) = (uint)text2.Length;
									uint* ptr2 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj2, num6);
									num5 += *ptr2 + 52;
									stringBuilder2.Append(text2);
								}
								uint num8 = (uint)(stringBuilder.Length + 1);
								char* ptr3 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num8 * 2uL);
								System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E);
								*(long*)(&xPtr_003Cwchar_t_003E) = (nint)ptr3;
								try
								{
									ManagedStringToUnmanaged((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num8, stringBuilder.ToString(), num8);
									char* ptr4 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num4 * 2uL);
									System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E2);
									*(long*)(&xPtr_003Cwchar_t_003E2) = (nint)ptr4;
									try
									{
										System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj3);
										global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bctor_007D(&obj3, num2);
										try
										{
											uint num9 = (uint)(stringBuilder2.Length + 1);
											char* ptr5 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num9 * 2uL);
											System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E3);
											*(long*)(&xPtr_003Cwchar_t_003E3) = (nint)ptr5;
											try
											{
												ManagedStringToUnmanaged((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E3)), num9, stringBuilder2.ToString(), num9);
												char* ptr6 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num5 * 2uL);
												System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E4);
												*(long*)(&xPtr_003Cwchar_t_003E4) = (nint)ptr6;
												try
												{
													System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj4);
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bctor_007D(&obj4, num2);
													try
													{
														uint num10 = (desiredSummaryLen + 55) * num2;
														char* ptr7 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num10 * 2uL);
														System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E5);
														*(long*)(&xPtr_003Cwchar_t_003E5) = (nint)ptr7;
														try
														{
															System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj5);
															global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bctor_007D(&obj5, num2);
															try
															{
																uint num11 = num2 + 1;
																uint* ptr8 = (uint*)(*(ulong*)(&obj4));
																char* ptr9 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E4));
																uint* ptr10 = (uint*)(*(ulong*)(&obj3));
																char* ptr11 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2));
																uint* ptr12 = (uint*)(*(ulong*)(&obj5));
																char* ptr13 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5));
																uint* ptr14 = (uint*)(*(ulong*)(&obj2));
																char* ptr15 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E3));
																uint* ptr16 = (uint*)(*(ulong*)(&obj));
																char* ptr17 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E));
																tagBLOB* ptr18 = (tagBLOB*)(*(ulong*)(&tCountedArray_003CtagBLOB_003E));
																int num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, tagBLOB*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 64)))((nint)pSummarizer, summaryType, num2, (tagBLOB*)(*(ulong*)(&tCountedArray_003CtagBLOB_003E)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num8, (uint*)(*(ulong*)(&obj)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E3)), num9, (uint*)(*(ulong*)(&obj2)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5)), num10, (uint*)(*(ulong*)(&obj5)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2)), num4, (uint*)(*(ulong*)(&obj3)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E4)), num5, (uint*)(*(ulong*)(&obj4)), &num11);
																uint num13 = 0u;
																uint num14 = 0u;
																uint num15 = 0u;
																uint num16 = 0u;
																while (true)
																{
																	int num17 = -2147024774;
																	if (num12 != -2147024774)
																	{
																		break;
																	}
																	for (; num16 < num11; num16++)
																	{
																		char* value = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5));
																		uint* ptr19 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj5, num16);
																		results[num16].Summary = new string(value, (int)num13, (int)(*ptr19));
																		uint* ptr20 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj5, num16);
																		num13 += *ptr20;
																		char* value2 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2));
																		uint* ptr21 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj3, num16);
																		results[num16].Title = new string(value2, (int)num14, (int)(*ptr21));
																		uint* ptr22 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj3, num16);
																		num14 += *ptr22;
																		char* value3 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E4));
																		uint* ptr23 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj4, num16);
																		results[num16].Path = new string(value3, (int)num15, (int)(*ptr23));
																		uint* ptr24 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj4, num16);
																		num15 += *ptr24;
																	}
																	global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002EFree(&xPtr_003Cwchar_t_003E5);
																	uint* ptr25 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj5, num16);
																	num10 += *ptr25;
																	char* ptr26 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num10 * 2uL);
																	*(long*)(&xPtr_003Cwchar_t_003E5) = (nint)ptr26;
																	num13 = 0u;
																	global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002EFree(&xPtr_003Cwchar_t_003E2);
																	uint* ptr27 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj3, num16);
																	num4 += *ptr27;
																	char* ptr28 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num4 * 2uL);
																	*(long*)(&xPtr_003Cwchar_t_003E2) = (nint)ptr28;
																	num14 = 0u;
																	global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002EFree(&xPtr_003Cwchar_t_003E4);
																	uint* ptr29 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj4, num16);
																	num5 += *ptr29;
																	char* ptr30 = (char*)global::_003CModule_003E.new_005B_005D((ulong)num5 * 2uL);
																	*(long*)(&xPtr_003Cwchar_t_003E4) = (nint)ptr30;
																	num15 = 0u;
																	uint* ptr31 = (uint*)(*(ulong*)(&obj4));
																	char* ptr32 = ptr30;
																	uint* ptr33 = (uint*)(*(ulong*)(&obj3));
																	char* ptr34 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2));
																	uint* ptr35 = (uint*)(*(ulong*)(&obj5));
																	char* ptr36 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5));
																	num12 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, tagBLOB*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 64)))((nint)pSummarizer, summaryType, num2, null, null, 0u, null, null, 0u, null, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5)), num10, (uint*)(*(ulong*)(&obj5)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2)), num4, (uint*)(*(ulong*)(&obj3)), ptr30, num5, (uint*)(*(ulong*)(&obj4)), &num11);
																}
																if (num12 < 0)
																{
																	Marshal.ThrowExceptionForHR(num12);
																}
																for (; num16 < num11; num16++)
																{
																	char* value4 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E5));
																	uint* ptr37 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj5, num16);
																	results[num16].Summary = new string(value4, (int)num13, (int)(*ptr37));
																	uint* ptr38 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj5, num16);
																	num13 += *ptr38;
																	char* value5 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E2));
																	uint* ptr39 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj3, num16);
																	results[num16].Title = new string(value5, (int)num14, (int)(*ptr39));
																	uint* ptr40 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj3, num16);
																	num14 += *ptr40;
																	char* value6 = (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E4));
																	uint* ptr41 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj4, num16);
																	results[num16].Path = new string(value6, (int)num15, (int)(*ptr41));
																	uint* ptr42 = global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_005B_005D(&obj4, num16);
																	num15 += *ptr42;
																}
															}
															catch
															{
																//try-fault
																global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj5);
																throw;
															}
															uint* ptr43 = (uint*)(*(ulong*)(&obj5));
															global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj5)));
															*(long*)(&obj5) = 0L;
															System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj5, 8)) = 0;
														}
														catch
														{
															//try-fault
															global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E5);
															throw;
														}
														global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D(&xPtr_003Cwchar_t_003E5);
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj4);
														throw;
													}
													uint* ptr44 = (uint*)(*(ulong*)(&obj4));
													global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj4)));
													*(long*)(&obj4) = 0L;
													System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)) = 0;
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E4);
													throw;
												}
												global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D(&xPtr_003Cwchar_t_003E4);
											}
											catch
											{
												//try-fault
												global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E3);
												throw;
											}
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D(&xPtr_003Cwchar_t_003E3);
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj3);
											throw;
										}
										uint* ptr45 = (uint*)(*(ulong*)(&obj3));
										global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj3)));
										*(long*)(&obj3) = 0L;
										System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) = 0;
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E2);
										throw;
									}
									global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D(&xPtr_003Cwchar_t_003E2);
								}
								catch
								{
									//try-fault
									global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
									throw;
								}
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D(&xPtr_003Cwchar_t_003E);
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj2);
								throw;
							}
							uint* ptr46 = (uint*)(*(ulong*)(&obj2));
							global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj2)));
							*(long*)(&obj2) = 0L;
							System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)) = 0;
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj);
							throw;
						}
						uint* ptr47 = (uint*)(*(ulong*)(&obj));
						global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj)));
						*(long*)(&obj) = 0L;
						System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)) = 0;
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003CtagBLOB_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CtagBLOB_003E_002E_007Bdtor_007D), &tCountedArray_003CtagBLOB_003E);
						throw;
					}
					tagBLOB* ptr48 = (tagBLOB*)(*(ulong*)(&tCountedArray_003CtagBLOB_003E));
					global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&tCountedArray_003CtagBLOB_003E)));
					*(long*)(&tCountedArray_003CtagBLOB_003E) = 0L;
					return;
				}
				finally
				{
					int num18 = 0;
					if (0 < (nint)array2.LongLength)
					{
						do
						{
							Marshal.FreeHGlobal(array2[num18]);
							num18++;
						}
						while (num18 < (nint)array2.LongLength);
					}
				}
			}
		}
		throw new ArgumentNullException("results");
	}

	private unsafe static void HighlightProperties(IMSSSummarizer2* pSummarizer, ref SummarizerResultProperty[] properties, uint allValueTokensTotalLen, ref Dictionary<string, uint> pidsDictionary)
	{
		//IL_004f: Expected I8, but got I
		//IL_006b: Expected I8, but got I
		//IL_0087: Expected I8, but got I
		//IL_0161: Expected I8, but got I
		//IL_0178: Expected I8, but got I
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_019c: Expected I, but got I8
		//IL_01fe: Expected I, but got I8
		//IL_021c: Expected I8, but got I
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_023e: Expected I, but got I8
		//IL_01c9: Expected I, but got I8
		//IL_01d9: Expected I, but got I8
		//IL_01e2: Expected I, but got I8
		//IL_0280: Expected I, but got I8
		//IL_0290: Expected I, but got I8
		//IL_0299: Expected I, but got I8
		//IL_02c8: Expected I, but got I8
		//IL_02e0: Expected I, but got I8
		//IL_030f: Expected I, but got I8
		//IL_0327: Expected I, but got I8
		//IL_033f: Expected I, but got I8
		//The blocks IL_00b2, IL_00c6, IL_0145, IL_0154, IL_0161, IL_02d8 are reachable both inside and outside the pinned region starting at IL_00d3. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		WordBreakerOutput[] array = null;
		SummarizerResultProperty[] array2 = properties;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cwchar_t_0020const_0020_002A_003E obj);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj3);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E wordInfo);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out TCountedArray_003Cunsigned_0020long_003E obj4);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E);
		if (array2 != null)
		{
			int num = array2.Length;
			if (num >= 1 && allValueTokensTotalLen >= 1)
			{
				if (pSummarizer == null)
				{
					throw new ArgumentNullException("pSummarizer");
				}
				uint num2 = (uint)num;
				*(long*)(&obj) = 0L;
				System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cwchar_t_0020const_0020_002A_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj, 8)) = num2;
				if (0 != num2)
				{
					*(long*)(&obj) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num2 * 8uL);
				}
				try
				{
					*(long*)(&obj2) = 0L;
					System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj2, 8)) = num2;
					if (0 != num2)
					{
						*(long*)(&obj2) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num2 * 4uL);
					}
					try
					{
						*(long*)(&obj3) = 0L;
						System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj3, 8)) = num2;
						if (0 != num2)
						{
							*(long*)(&obj3) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num2 * 4uL);
						}
						try
						{
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002E_007Bctor_007D(&wordInfo, allValueTokensTotalLen);
							try
							{
								uint num3 = 0u;
								uint index = 0u;
								uint num4 = 0u;
								uint num8;
								long num13;
								if (0 < num2)
								{
									long num5 = *(long*)(&obj3);
									long num6 = *(long*)(&obj);
									long num7 = *(long*)(&obj2) - *(long*)(&obj3);
									string value = properties[num4].Value;
									ref byte reference = ref *(byte*)value;
									if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
									{
										reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
									}
									while (true)
									{
										fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
										{
											if (num4 < num2)
											{
												*(long*)num6 = (nint)ptr;
												*(uint*)(num7 + num5) = ReadPID(ref pidsDictionary, properties[num4].Name);
												array = properties[num4].GetWords();
												*(int*)num5 = array.Length;
												num3 += (uint)(value.Length + 37);
												WordBreakerOutputToWordInfo(value, ref array, ref wordInfo, ref index);
												num4++;
												num6 += 8;
												num5 += 4;
												if (num4 < num2)
												{
													value = properties[num4].Value;
													reference = ref *(byte*)value;
													if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
													{
														reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
													}
													continue;
												}
												*(long*)(&obj4) = 0L;
												System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)) = num2;
												if (0 != num2)
												{
													*(long*)(&obj4) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num2 * 4uL);
												}
												try
												{
													num8 = num2 + 1;
													*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
													try
													{
														*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num3 * 2uL);
														int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char**, uint*, uint*, uint, __MIDL_IMSSSummarizer_0001*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 72)))((nint)pSummarizer, num2, (char**)(*(ulong*)(&obj)), (uint*)(*(ulong*)(&obj2)), (uint*)(*(ulong*)(&obj3)), allValueTokensTotalLen, (__MIDL_IMSSSummarizer_0001*)(*(ulong*)(&wordInfo)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num3, (uint*)(*(ulong*)(&obj4)), &num8);
														uint num10 = 0u;
														uint num11 = 0u;
														if (num9 == -2147024774)
														{
															do
															{
																if (num11 < num8)
																{
																	do
																	{
																		if (num11 < num2)
																		{
																			long num12 = (long)num11 * 4L + *(long*)(&obj4);
																			uint* ptr2 = (uint*)num12;
																			properties[num11].Value = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), (int)num10, (int)(*ptr2));
																			uint* ptr3 = (uint*)num12;
																			num10 += *ptr3;
																			num11++;
																			continue;
																		}
																		throw new IndexOutOfRangeException();
																	}
																	while (num11 < num8);
																}
																num13 = *(long*)(&xPtr_003Cwchar_t_003E);
																*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
																global::_003CModule_003E.delete((void*)num13);
																if (num11 < num2)
																{
																	num3 += (uint)(*(int*)((long)num11 * 4L + *(long*)(&obj4)));
																	*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num3 * 2uL);
																	num10 = 0u;
																	num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char**, uint*, uint*, uint, __MIDL_IMSSSummarizer_0001*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 72)))((nint)pSummarizer, num2, null, null, null, 0u, null, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num3, (uint*)(*(ulong*)(&obj4)), &num8);
																	continue;
																}
																throw new IndexOutOfRangeException();
															}
															while (num9 == -2147024774);
														}
														if (num9 < 0)
														{
															Marshal.ThrowExceptionForHR(num9);
														}
														if (num11 < num8)
														{
															do
															{
																if (num11 < num2)
																{
																	long num14 = (long)num11 * 4L + *(long*)(&obj4);
																	uint* ptr4 = (uint*)num14;
																	properties[num11].Value = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), (int)num10, (int)(*ptr4));
																	uint* ptr5 = (uint*)num14;
																	num10 += *ptr5;
																	num11++;
																	continue;
																}
																throw new IndexOutOfRangeException();
															}
															while (num11 < num8);
														}
													}
													catch
													{
														//try-fault
														global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
														throw;
													}
													global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
												}
												catch
												{
													//try-fault
													global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj4);
													throw;
												}
												global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj4)));
												break;
											}
											throw new IndexOutOfRangeException();
										}
									}
								}
								else
								{
									*(long*)(&obj4) = 0L;
									System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003Cunsigned_0020long_003E, uint>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref obj4, 8)) = num2;
									if (0 != num2)
									{
										*(long*)(&obj4) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num2 * 4uL);
									}
									try
									{
										num8 = num2 + 1;
										*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
										try
										{
											*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num3 * 2uL);
											int num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char**, uint*, uint*, uint, __MIDL_IMSSSummarizer_0001*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 72)))((nint)pSummarizer, num2, (char**)(*(ulong*)(&obj)), (uint*)(*(ulong*)(&obj2)), (uint*)(*(ulong*)(&obj3)), allValueTokensTotalLen, (__MIDL_IMSSSummarizer_0001*)(*(ulong*)(&wordInfo)), (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num3, (uint*)(*(ulong*)(&obj4)), &num8);
											uint num10 = 0u;
											uint num11 = 0u;
											if (num9 == -2147024774)
											{
												do
												{
													if (num11 < num8)
													{
														do
														{
															if (num11 < num2)
															{
																long num12 = (long)num11 * 4L + *(long*)(&obj4);
																uint* ptr2 = (uint*)num12;
																properties[num11].Value = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), (int)num10, (int)(*ptr2));
																uint* ptr3 = (uint*)num12;
																num10 += *ptr3;
																num11++;
																continue;
															}
															throw new IndexOutOfRangeException();
														}
														while (num11 < num8);
													}
													num13 = *(long*)(&xPtr_003Cwchar_t_003E);
													*(long*)(&xPtr_003Cwchar_t_003E) = 0L;
													global::_003CModule_003E.delete((void*)num13);
													if (num11 < num2)
													{
														num3 += (uint)(*(int*)((long)num11 * 4L + *(long*)(&obj4)));
														*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D((ulong)num3 * 2uL);
														num10 = 0u;
														num9 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, char**, uint*, uint*, uint, __MIDL_IMSSSummarizer_0001*, char*, uint, uint*, uint*, int>)(*(ulong*)(*(long*)pSummarizer + 72)))((nint)pSummarizer, num2, null, null, null, 0u, null, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num3, (uint*)(*(ulong*)(&obj4)), &num8);
														continue;
													}
													throw new IndexOutOfRangeException();
												}
												while (num9 == -2147024774);
											}
											if (num9 < 0)
											{
												Marshal.ThrowExceptionForHR(num9);
											}
											if (num11 < num8)
											{
												do
												{
													if (num11 < num2)
													{
														long num14 = (long)num11 * 4L + *(long*)(&obj4);
														uint* ptr4 = (uint*)num14;
														properties[num11].Value = new string((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), (int)num10, (int)(*ptr4));
														uint* ptr5 = (uint*)num14;
														num10 += *ptr5;
														num11++;
														continue;
													}
													throw new IndexOutOfRangeException();
												}
												while (num11 < num8);
											}
										}
										catch
										{
											//try-fault
											global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
											throw;
										}
										global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
									}
									catch
									{
										//try-fault
										global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj4);
										throw;
									}
									global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj4)));
								}
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002E_007Bdtor_007D), &wordInfo);
								throw;
							}
							global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002EClear(&wordInfo);
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj3);
							throw;
						}
						global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj3)));
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj2);
						throw;
					}
					global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj2)));
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cwchar_t_0020const_0020_002A_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cwchar_t_0020const_0020_002A_003E_002E_007Bdtor_007D), &obj);
					throw;
				}
				global::_003CModule_003E.delete_005B_005D((void*)(*(ulong*)(&obj)));
			}
		}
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
							try
							{
								return;
							}
							catch
							{
								//try-fault
								global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
								throw;
							}
						}
						catch
						{
							//try-fault
							global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj4);
							throw;
						}
					}
					catch
					{
						//try-fault
						global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E_002E_007Bdtor_007D), &wordInfo);
						throw;
					}
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj3);
					throw;
				}
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cunsigned_0020long_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cunsigned_0020long_003E_002E_007Bdtor_007D), &obj2);
				throw;
			}
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<TCountedArray_003Cwchar_t_0020const_0020_002A_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ETCountedArray_003Cwchar_t_0020const_0020_002A_003E_002E_007Bdtor_007D), &obj);
			throw;
		}
	}

	private unsafe static void ProcessQueryTree(ref TreeNode root, IMSSSummarizer2* pSummarizer, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary)
	{
		ArrayList arrayList = null;
		TreeNode val = null;
		arrayList = new ArrayList();
		val = root;
		if (val != null)
		{
			do
			{
				ProcessTreeNode(ref val, pSummarizer, ref arrayList, ref stopwords, ref pidsDictionary, 1, isRange: false, 2147450879u);
				val = val.NextSibling;
			}
			while (val != null);
		}
	}

	private unsafe static int ProcessTreeNode(ref TreeNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary)
	{
		return ProcessTreeNode(ref node, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, 1, isRange: false, 2147450879u);
	}

	private unsafe static int ProcessTreeNode(ref TreeNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected O, but got Unknown
		TreeNode val = node;
		if (val == null)
		{
			return -1;
		}
		Type type = ((object)val).GetType();
		if (type == typeof(TokenNode))
		{
			return AddWord(((TokenNode)node).Token, pSummarizer, ref stopwords, pos, isRange, pid, isSynonym: false);
		}
		if (!(type == typeof(AndNode)) && !(type == typeof(OrNode)) && !(type == typeof(NearNode)))
		{
			if (type == typeof(WordsNode))
			{
				WordsNode node2 = (WordsNode)node;
				return ProcessSynonyms(ref node2, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
			}
			if (type == typeof(StringNode))
			{
				TreeNode node3 = ((TreeNode)(StringNode)node).FirstChild;
				return ProcessTreeNode(ref node3, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
			}
			if (type == typeof(WildcardNode))
			{
				return AddWord(((WildcardNode)node).Token, pSummarizer, ref stopwords, pos, isRange: true, pid, isSynonym: false);
			}
			if (type == typeof(OnearNode))
			{
				OnearNode node4 = (OnearNode)node;
				return ProcessOnear(ref node4, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
			}
			if (type == typeof(ScopeNode))
			{
				ScopeNode node5 = (ScopeNode)node;
				return ProcessScope(ref node5, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
			}
			if (!(type == typeof(AndNotNode)) && !(type == typeof(FilterNode)) && !(type == typeof(RankNode)) && !(type == typeof(XRankNode)))
			{
				if (type == typeof(NotNode))
				{
					return -1;
				}
				if (type == typeof(GraphNode<long>))
				{
					return -1;
				}
				ULS.SendTraceTag(data: new object[1] { type }, tagID: 0u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.High, output: "SummarizerHelper::ProcessTreeNode - Ignoring unknown node (if this node must be ignored, put a check to ignore this): [type={0}]");
				return -1;
			}
			TreeNode node6 = node.FirstChild;
			return ProcessTreeNode(ref node6, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
		}
		GroupNode node7 = (GroupNode)node;
		return ProcessAndOr(ref node7, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
	}

	private unsafe static int AddWord(string token, IMSSSummarizer2* pSummarizer, ref HashSet<string> stopwords)
	{
		return AddWord(token, pSummarizer, ref stopwords, 1, isRange: false, 2147450879u, isSynonym: false);
	}

	private unsafe static int AddWord(string token, IMSSSummarizer2* pSummarizer, ref HashSet<string> stopwords, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		return AddWord(token, pSummarizer, ref stopwords, pos, isRange, pid, isSynonym: false);
	}

	private unsafe static int AddWord(string token, IMSSSummarizer2* pSummarizer, ref HashSet<string> stopwords, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid, [MarshalAs(UnmanagedType.U1)] bool isSynonym)
	{
		//IL_0030: Expected I8, but got I
		//IL_003f: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_00ee: Expected I, but got I8
		HashSet<string> hashSet = stopwords;
		if (hashSet != null && hashSet.Contains(token))
		{
			return -1;
		}
		uint num = (uint)(token.Length + 1);
		ulong num2 = (ulong)num * 2uL;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XPtr_003Cwchar_t_003E xPtr_003Cwchar_t_003E);
		*(long*)(&xPtr_003Cwchar_t_003E) = (nint)global::_003CModule_003E.new_005B_005D(num2);
		int result;
		try
		{
			ManagedStringToUnmanaged((char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num, token, num - 1);
			if (!BitConverter.IsLittleEndian)
			{
				uint num3 = (uint)num2;
				uint num4 = 0u;
				if (0 < num3)
				{
					do
					{
						uint num5 = num4;
						ulong num6 = num4;
						uint num7 = (uint)(num6 + 1);
						if (num4 < num7)
						{
							do
							{
								long num8 = num7 + *(long*)(&xPtr_003Cwchar_t_003E);
								long num9 = num5 + *(long*)(&xPtr_003Cwchar_t_003E);
								byte b = *(byte*)num8;
								if (*(byte*)num9 != b)
								{
									byte b2 = (*(byte*)num8 = (byte)((*(byte*)num9 ^= b) ^ *(byte*)num8));
									*(sbyte*)num9 = (sbyte)(*(byte*)num9 ^ b2);
								}
								num5++;
								num7 += uint.MaxValue;
							}
							while (num5 < num7);
						}
						num4 = (uint)(num6 + 2);
					}
					while (num4 < num3);
				}
			}
			System.Runtime.CompilerServices.Unsafe.SkipInit(out int num10);
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, uint, uint, char*, uint, byte, byte, int*, int>)(*(ulong*)(*(long*)pSummarizer + 32)))((nint)pSummarizer, pid, (uint)pos, (char*)(*(ulong*)(&xPtr_003Cwchar_t_003E)), num - 1, isRange ? ((byte)1) : ((byte)0), isSynonym ? ((byte)1) : ((byte)0), &num10);
			result = num10;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<XPtr_003Cwchar_t_003E*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002EXPtr_003Cwchar_t_003E_002E_007Bdtor_007D), &xPtr_003Cwchar_t_003E);
			throw;
		}
		global::_003CModule_003E.delete((void*)(*(ulong*)(&xPtr_003Cwchar_t_003E)));
		return result;
	}

	private unsafe static int ProcessSynonyms(ref WordsNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I, but got I8
		TreeNode val = null;
		int num = -1;
		int num2 = -1;
		val = ((TreeNode)node).FirstChild;
		if (val != null)
		{
			do
			{
				int num3;
				if (((object)val).GetType() == typeof(TokenNode))
				{
					string token = ((TokenNode)val).Token;
					num3 = AddWord(token, pSummarizer, ref stopwords, pos, isRange, pid, isSynonym: true);
					if (num3 < 0)
					{
						goto IL_008f;
					}
					tokenList.Add(token);
				}
				else
				{
					num3 = ProcessTreeNode(ref val, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
				}
				if (num3 >= 0)
				{
					if (num2 != -1)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int, int>)(*(ulong*)(*(long*)pSummarizer + 56)))((nint)pSummarizer, num2, num3);
					}
					num = ((num == -1) ? num3 : num);
					num2 = num3;
				}
				goto IL_008f;
				IL_008f:
				val = val.NextSibling;
			}
			while (val != null);
		}
		return num;
	}

	private unsafe static int ProcessAndOr(ref GroupNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected I, but got I8
		TreeNode val = null;
		Type type = ((object)node).GetType();
		if (type != typeof(AndNode) && type != typeof(OrNode) && type != typeof(NearNode))
		{
			ULS.SendTraceTag(data: new object[1] { type }, tagID: 0u, categoryID: ULSCat.msoulscat_SEARCH_Query, level: ULSTraceLevel.High, output: "SummarizerHelper::ProcessAndOr - Ignoring unknown GroupNode (if this GroupNode must be ignored, put a check to ignore this): [type={0}]");
			return -1;
		}
		int num = -1;
		int num2 = -1;
		val = ((TreeNode)node).FirstChild;
		if (val != null)
		{
			do
			{
				int num3;
				if (((object)val).GetType() == typeof(TokenNode))
				{
					string token = ((TokenNode)val).Token;
					num3 = AddWord(token, pSummarizer, ref stopwords, pos, isRange, pid, isSynonym: false);
					if (num3 < 0)
					{
						goto IL_00f0;
					}
					tokenList.Add(token);
				}
				else
				{
					num3 = ProcessTreeNode(ref val, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
				}
				if (num3 >= 0)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int, byte, int>)(*(ulong*)(*(long*)pSummarizer + 48)))((nint)pSummarizer, num2, num3, 0);
					num = ((num2 == -1) ? num3 : num);
					num2 = num3;
				}
				goto IL_00f0;
				IL_00f0:
				val = val.NextSibling;
			}
			while (val != null);
		}
		return num;
	}

	private unsafe static int ProcessOnear(ref OnearNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		//IL_003e: Expected I, but got I8
		//IL_0052: Expected I, but got I8
		TreeNode val = null;
		int num = -1;
		int num2 = -1;
		val = ((TreeNode)node).FirstChild;
		if (val != null)
		{
			do
			{
				int num3 = ProcessTreeNode(ref val, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange, pid);
				pos++;
				if (num3 >= 0)
				{
					((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, int, byte, int>)(*(ulong*)(*(long*)pSummarizer + 48)))((nint)pSummarizer, num2, num3, 1);
					if (num != -1)
					{
						((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int, byte, int>)(*(ulong*)(*(long*)pSummarizer + 40)))((nint)pSummarizer, num3, 1);
					}
					num = ((num2 == -1) ? num3 : num);
					num2 = num3;
				}
				val = val.NextSibling;
			}
			while (val != null);
		}
		return num;
	}

	private unsafe static int ProcessScope(ref ScopeNode node, IMSSSummarizer2* pSummarizer, ref ArrayList tokenList, ref HashSet<string> stopwords, ref Dictionary<string, uint> pidsDictionary, int pos, [MarshalAs(UnmanagedType.U1)] bool isRange, uint pid)
	{
		TreeNode val = null;
		string scope = node.Scope;
		if (!string.IsNullOrWhiteSpace(scope) && !scope.Equals("HostingPartition", StringComparison.OrdinalIgnoreCase) && !scope.Equals("contentclass", StringComparison.OrdinalIgnoreCase) && !scope.Equals("docacl", StringComparison.OrdinalIgnoreCase))
		{
			pid = AddPID(ref pidsDictionary, scope);
			int num = -1;
			val = ((TreeNode)node).FirstChild;
			if (val != null)
			{
				do
				{
					int num2 = ProcessTreeNode(ref val, pSummarizer, ref tokenList, ref stopwords, ref pidsDictionary, pos, isRange: true, pid);
					num = ((num2 >= 0) ? num2 : num);
					val = val.NextSibling;
				}
				while (val != null);
			}
			return num;
		}
		return -1;
	}

	private static uint AddPID(ref Dictionary<string, uint> pidsDictionary, string prop)
	{
		if (pidsDictionary.Count < 1)
		{
			pidsDictionary[string.Empty] = 2147450879u;
			pidsDictionary["Title"] = 2u;
			pidsDictionary["Path"] = 7u;
		}
		if (string.IsNullOrWhiteSpace(prop))
		{
			prop = string.Empty;
		}
		if (!pidsDictionary.ContainsKey(prop))
		{
			pidsDictionary[prop] = (uint)(pidsDictionary.Count + 1001);
		}
		return pidsDictionary[prop];
	}

	private static uint ReadPID(ref Dictionary<string, uint> pidsDictionary, string prop)
	{
		Dictionary<string, uint> dictionary = pidsDictionary;
		if (dictionary != null && dictionary.ContainsKey(prop))
		{
			return pidsDictionary[prop];
		}
		return 1u;
	}

	private unsafe static void ManagedStringToUnmanaged(char* dest, uint size, string source, uint len)
	{
		//IL_0003: Expected I, but got I8
		char* ptr = null;
		try
		{
			ptr = (char*)Marshal.StringToHGlobalUni(source).ToPointer();
			global::_003CModule_003E.wcsncpy_s(dest, size, ptr, len);
		}
		finally
		{
			if (ptr != null)
			{
				Marshal.FreeHGlobal((IntPtr)ptr);
			}
		}
	}

	private unsafe static void WordBreakerOutputToWordInfo(string value, ref WordBreakerOutput[] valueTokens, ref TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E wordInfo, ref uint index)
	{
		//IL_011e: Expected I, but got I8
		//IL_011e: Expected I, but got I8
		//IL_00f6: Expected I, but got I8
		//IL_01f1: Expected I, but got I8
		//IL_01f1: Expected I, but got I8
		//IL_01cc: Expected I, but got I8
		//The blocks IL_0011, IL_0031, IL_003f, IL_004d, IL_005e, IL_0065, IL_006c, IL_00ac, IL_00b0, IL_00c1, IL_00f8, IL_0108, IL_011e, IL_012b, IL_0132, IL_0185, IL_0189, IL_019a, IL_01a5, IL_01ab, IL_01b6, IL_01ce, IL_01db, IL_01f1, IL_0202, IL_0204, IL_021d, IL_0223, IL_0229 are reachable both inside and outside the pinned region starting at IL_00ce. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0011, IL_0031, IL_003f, IL_004d, IL_005e, IL_0065, IL_006c, IL_00ac, IL_00b0, IL_00c1, IL_00f8, IL_0108, IL_011e, IL_012b, IL_0132, IL_0185, IL_0189, IL_019a, IL_01ce, IL_01db, IL_01f1, IL_0202, IL_0204, IL_021d, IL_0229 are reachable both inside and outside the pinned region starting at IL_01a7. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		//The blocks IL_0011, IL_0031, IL_003f, IL_004d, IL_005e, IL_0065, IL_006c, IL_00ac, IL_00b0, IL_00c1, IL_00cc, IL_00f8, IL_0108, IL_011e, IL_012b, IL_0132, IL_0185, IL_0189, IL_019a, IL_01ce, IL_01db, IL_01f1, IL_0202, IL_0204, IL_021d, IL_0229 are reachable both inside and outside the pinned region starting at IL_01a7. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		int num = -1;
		int num2 = 0;
		WordBreakerOutput[] array = valueTokens;
		if (0 >= (nint)array.LongLength)
		{
			return;
		}
		while (true)
		{
			ValueType valueType = array[num2];
			if (((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Word && ((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Phrase)
			{
				if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
				{
					num = num2;
				}
			}
			else
			{
				int start = ((WordBreakerOutput)valueType).Start;
				int iSrcLen = ((WordBreakerOutput)valueType).End - start;
				WordBreakerUtils.TokenType tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
				ref uint reference2;
				ref uint reference4;
				uint num5;
				if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
				{
					ref byte reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
					{
						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
					}
					while (true)
					{
						fixed (char* pwszAltBuffer = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
						{
							uint num3 = index;
							if (num3 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
							{
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num3 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, false, pwszAltBuffer);
								while (true)
								{
									reference2 = ref index;
									reference2++;
									if (num >= 0)
									{
										if (num < num2)
										{
											while (true)
											{
												valueType = valueTokens[num];
												start = ((WordBreakerOutput)valueType).Start;
												iSrcLen = ((WordBreakerOutput)valueType).End - start;
												tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
												uint num6;
												if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
												{
													ref byte reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
													if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
													{
														reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
													}
													while (true)
													{
														IL_01a5:
														fixed (char* pwszAltBuffer2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
														{
															uint num4 = index;
															if (num4 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
															{
																global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num4 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, false, pwszAltBuffer2);
																while (true)
																{
																	reference4 = ref index;
																	reference4++;
																	num++;
																	if (num >= num2)
																	{
																		while (true)
																		{
																			num = -1;
																			while (true)
																			{
																				num2++;
																				array = valueTokens;
																				if (num2 >= (nint)array.LongLength)
																				{
																					return;
																				}
																				valueType = array[num2];
																				if (((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Word && ((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Phrase)
																				{
																					if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
																					{
																						num = num2;
																					}
																					continue;
																				}
																				start = ((WordBreakerOutput)valueType).Start;
																				iSrcLen = ((WordBreakerOutput)valueType).End - start;
																				tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																				if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																				{
																					reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
																					{
																						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
																					}
																					break;
																				}
																				num5 = index;
																				if (num5 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																				{
																					global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
																					reference2 = ref index;
																					reference2++;
																					if (num < 0)
																					{
																						continue;
																					}
																					goto IL_012b;
																				}
																				throw new IndexOutOfRangeException();
																			}
																			break;
																			IL_012b:
																			if (num >= num2)
																			{
																				continue;
																			}
																			goto IL_0132_2;
																		}
																		break;
																	}
																	goto IL_0132_2;
																	IL_0132_2:
																	valueType = valueTokens[num];
																	start = ((WordBreakerOutput)valueType).Start;
																	iSrcLen = ((WordBreakerOutput)valueType).End - start;
																	tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																	if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																	{
																		reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
																		{
																			reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
																		}
																		goto IL_01a5;
																	}
																	num6 = index;
																	if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																	{
																		global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
																		continue;
																	}
																	throw new IndexOutOfRangeException();
																}
																break;
															}
															throw new IndexOutOfRangeException();
														}
													}
													break;
												}
												num6 = index;
												if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
												{
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
													reference4 = ref index;
													reference4++;
													num++;
													if (num < num2)
													{
														continue;
													}
													goto IL_0202_2;
												}
												throw new IndexOutOfRangeException();
											}
											break;
										}
										goto IL_0202_2;
									}
									goto IL_0204_2;
									IL_0202_2:
									num = -1;
									goto IL_0204_2;
									IL_0204_2:
									while (true)
									{
										num2++;
										array = valueTokens;
										if (num2 < (nint)array.LongLength)
										{
											valueType = array[num2];
											if (((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.Word || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.Phrase)
											{
												break;
											}
											if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
											{
												num = num2;
											}
											continue;
										}
										return;
									}
									start = ((WordBreakerOutput)valueType).Start;
									iSrcLen = ((WordBreakerOutput)valueType).End - start;
									tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
									if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
									{
										reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
										if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
										{
											reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
										}
										break;
									}
									num5 = index;
									if (num5 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
									{
										global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
										continue;
									}
									throw new IndexOutOfRangeException();
								}
								continue;
							}
							throw new IndexOutOfRangeException();
						}
					}
				}
				num5 = index;
				if (num5 >= (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
				{
					break;
				}
				global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
				reference2 = ref index;
				reference2++;
				if (num >= 0)
				{
					if (num < num2)
					{
						do
						{
							valueType = valueTokens[num];
							start = ((WordBreakerOutput)valueType).Start;
							iSrcLen = ((WordBreakerOutput)valueType).End - start;
							tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
							uint num6;
							if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
							{
								ref byte reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
								if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
								{
									reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
								}
								while (true)
								{
									fixed (char* pwszAltBuffer2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
									{
										uint num4 = index;
										if (num4 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
										{
											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num4 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, false, pwszAltBuffer2);
											while (true)
											{
												reference4 = ref index;
												reference4++;
												num++;
												if (num >= num2)
												{
													do
													{
														num = -1;
														while (true)
														{
															num2++;
															array = valueTokens;
															if (num2 >= (nint)array.LongLength)
															{
																return;
															}
															valueType = array[num2];
															if (((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Word && ((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Phrase)
															{
																if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
																{
																	num = num2;
																}
																continue;
															}
															start = ((WordBreakerOutput)valueType).Start;
															iSrcLen = ((WordBreakerOutput)valueType).End - start;
															tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
															if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
															{
																ref byte reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
																{
																	reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
																}
																while (true)
																{
																	fixed (char* pwszAltBuffer = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference))
																	{
																		uint num3 = index;
																		if (num3 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																		{
																			global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num3 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, false, pwszAltBuffer);
																			while (true)
																			{
																				reference2 = ref index;
																				reference2++;
																				if (num >= 0)
																				{
																					if (num < num2)
																					{
																						while (true)
																						{
																							valueType = valueTokens[num];
																							start = ((WordBreakerOutput)valueType).Start;
																							iSrcLen = ((WordBreakerOutput)valueType).End - start;
																							tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																							if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																							{
																								reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																								if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
																								{
																									reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
																								}
																								while (true)
																								{
																									IL_01a5_3:
																									fixed (char* pwszAltBuffer2 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference3))
																									{
																										num4 = index;
																										if (num4 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																										{
																											global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num4 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, false, pwszAltBuffer2);
																											while (true)
																											{
																												reference4 = ref index;
																												reference4++;
																												num++;
																												if (num >= num2)
																												{
																													while (true)
																													{
																														num = -1;
																														while (true)
																														{
																															num2++;
																															array = valueTokens;
																															if (num2 >= (nint)array.LongLength)
																															{
																																return;
																															}
																															valueType = array[num2];
																															if (((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Word && ((WordBreakerOutput)valueType).WordBreakerOutputType != WordBreakerOutputType.Phrase)
																															{
																																if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
																																{
																																	num = num2;
																																}
																																continue;
																															}
																															start = ((WordBreakerOutput)valueType).Start;
																															iSrcLen = ((WordBreakerOutput)valueType).End - start;
																															tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																															if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																															{
																																reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																																if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
																																{
																																	reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
																																}
																																break;
																															}
																															num5 = index;
																															if (num5 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																															{
																																global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
																																reference2 = ref index;
																																reference2++;
																																if (num < 0)
																																{
																																	continue;
																																}
																																goto IL_012b_2;
																															}
																															throw new IndexOutOfRangeException();
																														}
																														break;
																														IL_012b_2:
																														if (num >= num2)
																														{
																															continue;
																														}
																														goto IL_0132_5;
																													}
																													break;
																												}
																												goto IL_0132_5;
																												IL_0132_5:
																												valueType = valueTokens[num];
																												start = ((WordBreakerOutput)valueType).Start;
																												iSrcLen = ((WordBreakerOutput)valueType).End - start;
																												tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																												if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																												{
																													reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																													if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
																													{
																														reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
																													}
																													goto IL_01a5_3;
																												}
																												num6 = index;
																												if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																												{
																													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
																													continue;
																												}
																												throw new IndexOutOfRangeException();
																											}
																											break;
																										}
																										throw new IndexOutOfRangeException();
																									}
																								}
																								break;
																							}
																							num6 = index;
																							if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																							{
																								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
																								reference4 = ref index;
																								reference4++;
																								num++;
																								if (num < num2)
																								{
																									continue;
																								}
																								goto IL_0202_5;
																							}
																							throw new IndexOutOfRangeException();
																						}
																						break;
																					}
																					goto IL_0202_5;
																				}
																				goto IL_0204_6;
																				IL_0202_5:
																				num = -1;
																				goto IL_0204_6;
																				IL_0204_6:
																				while (true)
																				{
																					num2++;
																					array = valueTokens;
																					if (num2 < (nint)array.LongLength)
																					{
																						valueType = array[num2];
																						if (((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.Word || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.Phrase)
																						{
																							break;
																						}
																						if ((((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativeWord || ((WordBreakerOutput)valueType).WordBreakerOutputType == WordBreakerOutputType.AlternativePhrase) && num < 0)
																						{
																							num = num2;
																						}
																						continue;
																					}
																					return;
																				}
																				start = ((WordBreakerOutput)valueType).Start;
																				iSrcLen = ((WordBreakerOutput)valueType).End - start;
																				tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
																				if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
																				{
																					reference = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
																					if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference) != null)
																					{
																						reference = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference)));
																					}
																					break;
																				}
																				num5 = index;
																				if (num5 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
																				{
																					global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
																					continue;
																				}
																				throw new IndexOutOfRangeException();
																			}
																			continue;
																		}
																		throw new IndexOutOfRangeException();
																	}
																}
															}
															num5 = index;
															if (num5 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
															{
																global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num5 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, false, true, null);
																reference2 = ref index;
																reference2++;
																if (num >= 0)
																{
																	break;
																}
																continue;
															}
															throw new IndexOutOfRangeException();
														}
													}
													while (num >= num2);
												}
												valueType = valueTokens[num];
												start = ((WordBreakerOutput)valueType).Start;
												iSrcLen = ((WordBreakerOutput)valueType).End - start;
												tokenType = WordBreakerUtils.GetTokenType(((WordBreakerOutput)valueType).TypeMask);
												if (!(((WordBreakerOutput)valueType).OutputForm == null) && tokenType == WordBreakerUtils.TokenType.None)
												{
													break;
												}
												num6 = index;
												if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
												{
													global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
													continue;
												}
												throw new IndexOutOfRangeException();
											}
											reference3 = ref *(byte*)((WordBreakerOutput)valueType).OutputForm;
											if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference3) != null)
											{
												reference3 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference3)));
											}
											continue;
										}
										throw new IndexOutOfRangeException();
									}
								}
							}
							num6 = index;
							if (num6 < (uint)System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref wordInfo, 8)))
							{
								global::_003CModule_003E.Microsoft_002EOffice_002EServer_002ESearch_002EQuery_002ECWordInfo_002EInitialize((CWordInfo*)((long)num6 * 24L + System.Runtime.CompilerServices.Unsafe.As<TCountedArray_003CMicrosoft_003A_003AOffice_003A_003AServer_003A_003ASearch_003A_003AQuery_003A_003ACWordInfo_003E, long>(ref wordInfo)), start, iSrcLen, true, true, null);
								reference4 = ref index;
								reference4++;
								num++;
								continue;
							}
							throw new IndexOutOfRangeException();
						}
						while (num < num2);
					}
					num = -1;
				}
			}
			num2++;
			array = valueTokens;
			if (num2 >= (nint)array.LongLength)
			{
				return;
			}
		}
		throw new IndexOutOfRangeException();
	}

	private static uint FindSummaryType([MarshalAs(UnmanagedType.U1)] bool mustHighlightSummary, [MarshalAs(UnmanagedType.U1)] bool mustHighlightProperties)
	{
		if (mustHighlightSummary)
		{
			int num = -1;
			if (!mustHighlightProperties)
			{
				num = -num;
			}
			return (uint)num;
		}
		return mustHighlightProperties ? 2u : 0u;
	}

	private void DisposeObject([MarshalAs(UnmanagedType.U1)] bool fDisposing)
	{
		if (!m_fDisposed)
		{
			m_fDisposed = true;
			if (fDisposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	[HandleProcessCorruptedStateExceptions]
	protected sealed override void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			try
			{
				DisposeObject(fDisposing: true);
				return;
			}
			finally
			{
				base.Dispose(A_0: true);
			}
		}
		try
		{
			DisposeObject(fDisposing: false);
		}
		finally
		{
			base.Dispose(A_0: false);
		}
	}

	~SummarizerHelper()
	{
		Dispose(A_0: false);
	}
}
