using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mso;
using Mso.MachineTranslation;

namespace Microsoft.Office.TranslationServices.Parsing;

internal sealed class DocumentTranslatorWrapper
{
	public sealed class TranslateResult
	{
		public ParsedDocument TranslatedDocument;

		public int LanguageNotSupportedCount;

		public int SegmentTooLongCount;

		public int UntranslatableTextCount;

		public int ServiceUnavailableCount;
	}

	public delegate void Ping();

	public unsafe static TranslateResult Translate(ParsedDocument document, IntPtr service, string targetLanguage, Ping ping)
	{
		//IL_0008: Expected I8, but got I
		//IL_00a4: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_007b: Expected I, but got I8
		//IL_00fc: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_00c3: Expected I, but got I8
		//IL_00d3: Expected I, but got I8
		//IL_0024: Expected I8, but got I
		//IL_004f: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		try
		{
			ITranslationService* ptr = (ITranslationService*)service.ToPointer();
			if (ptr == null)
			{
				throw new ArgumentException();
			}
			IDocumentTranslator* ptr2 = global::_003CModule_003E.Mso_002EMachineTranslation_002ECreateDocumentTranslator(ptr);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out DocumentTranslatorHolder documentTranslatorHolder);
			*(long*)(&documentTranslatorHolder) = (nint)ptr2;
			TranslateResult result;
			try
			{
				IDocumentTranslator* ptr3 = ptr2;
				result = TranslateCore(document, ptr2, targetLanguage, ping);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<DocumentTranslatorHolder*, void>)(&global::_003CModule_003E.Microsoft_002EOffice_002ETranslationServices_002EParsing_002EDocumentTranslatorHolder_002E_007Bdtor_007D), &documentTranslatorHolder);
				throw;
			}
			((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, void>)(*(ulong*)(*(long*)ptr2 + 24)))((nint)ptr2);
			return result;
		}
		catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVbad_alloc_0040std_0040_0040_00408), 8, null) != 0)
		{
			uint num2 = 0u;
			global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
			try
			{
				try
				{
					throw new OutOfMemoryException();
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
		catch (Exception)
		{
			throw;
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
					throw new Exception();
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
		return null;
	}

	private unsafe static TranslateResult TranslateCore(ParsedDocument document, IDocumentTranslator* pdoctrans, string targetLanguage, Ping ping)
	{
		//IL_0008: Expected I8, but got I
		//IL_00c9: Expected I, but got I8
		//IL_0079: Expected I, but got I8
		//IL_0089: Expected I, but got I8
		//IL_0132: Expected I, but got I8
		//IL_00e2: Expected I, but got I8
		//IL_00f2: Expected I, but got I8
		//IL_019b: Expected I, but got I8
		//IL_014b: Expected I, but got I8
		//IL_015b: Expected I, but got I8
		//IL_01fe: Expected I, but got I8
		//IL_01b1: Expected I, but got I8
		//IL_01c1: Expected I, but got I8
		//IL_02eb: Expected I, but got I8
		//IL_02a4: Expected I, but got I8
		//IL_02b4: Expected I, but got I8
		//IL_034b: Expected I, but got I8
		//IL_0304: Expected I, but got I8
		//IL_0314: Expected I, but got I8
		//IL_03ab: Expected I, but got I8
		//IL_0364: Expected I, but got I8
		//IL_0374: Expected I, but got I8
		//IL_0405: Expected I, but got I8
		//IL_03c1: Expected I, but got I8
		//IL_03d1: Expected I, but got I8
		//IL_0061: Expected I8, but got I
		//IL_022c: Expected I, but got I8
		//IL_0244: Expected I, but got I8
		//IL_028a: Expected I, but got I8
		//IL_027d: Expected I, but got I8
		//IL_027d: Expected I, but got I8
		long num = (nint)stackalloc byte[global::_003CModule_003E.__CxxQueryExceptionSize()];
		IList<DocumentParagraph> paragraphs = document.Paragraphs;
		List<DocumentParagraph> list = new List<DocumentParagraph>(paragraphs.Count);
		Mso.IAsyncResult*[] array = new Mso.IAsyncResult*[paragraphs.Count];
		TranslateResult translateResult = new TranslateResult();
		System.Runtime.CompilerServices.Unsafe.SkipInit(out uint num2);
		for (int i = 0; i < paragraphs.Count; i++)
		{
			try
			{
				DocumentParagraph para = paragraphs[i];
				ref Mso.IAsyncResult* reference = ref array[i];
				System.Runtime.CompilerServices.Unsafe.As<Mso.IAsyncResult*, long>(ref reference) = (nint)BeginTranslateParagraph(pdoctrans, targetLanguage, para);
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVLanguageNotSupportedException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
			{
				num2 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						translateResult.LanguageNotSupportedCount++;
						System.Runtime.CompilerServices.Unsafe.As<Mso.IAsyncResult*, long>(ref array[i]) = 0L;
						goto end_IL_008a;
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
					end_IL_008a:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
				}
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVSegmentTooLongException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
			{
				num2 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						translateResult.SegmentTooLongCount++;
						System.Runtime.CompilerServices.Unsafe.As<Mso.IAsyncResult*, long>(ref array[i]) = 0L;
						goto end_IL_00f3;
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
					end_IL_00f3:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
				}
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVUntranslatableTextException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
			{
				num2 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						translateResult.UntranslatableTextCount++;
						System.Runtime.CompilerServices.Unsafe.As<Mso.IAsyncResult*, long>(ref array[i]) = 0L;
						goto end_IL_015c;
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
					end_IL_015c:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
				}
			}
			catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVServiceUnavailableException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
			{
				num2 = 0u;
				global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
				try
				{
					try
					{
						translateResult.ServiceUnavailableCount++;
						System.Runtime.CompilerServices.Unsafe.As<Mso.IAsyncResult*, long>(ref array[i]) = 0L;
						goto end_IL_01c2;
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
					end_IL_01c2:;
				}
				finally
				{
					global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
				}
			}
		}
		for (int j = 0; j < paragraphs.Count; j++)
		{
			DocumentParagraph item = default(DocumentParagraph);
			bool flag = false;
			Mso.IAsyncResult* ptr = (Mso.IAsyncResult*)((long[])(object)array)[j];
			if (ptr != null)
			{
				int num3 = 0;
				if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)ptr + 24)))((nint)ptr) == 0)
				{
					long num4;
					do
					{
						if (num3 == 0)
						{
							ping?.Invoke();
						}
						num3++;
						num3 = ((num3 != 100) ? num3 : 0);
						global::_003CModule_003E.Sleep(10u);
						num4 = ((long[])(object)array)[j];
					}
					while (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, byte>)(*(ulong*)(*(long*)num4 + 24)))((nint)num4) == 0);
				}
				try
				{
					item = EndTranslateParagraph(pdoctrans, (Mso.IAsyncResult*)((long[])(object)array)[j]);
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVLanguageNotSupportedException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
				{
					num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							translateResult.LanguageNotSupportedCount++;
							flag = true;
							goto end_IL_02b5;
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
						end_IL_02b5:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVSegmentTooLongException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
				{
					num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							translateResult.SegmentTooLongCount++;
							flag = true;
							goto end_IL_0315;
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
						end_IL_0315:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVUntranslatableTextException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
				{
					num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							translateResult.UntranslatableTextCount++;
							flag = true;
							goto end_IL_0375;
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
						end_IL_0375:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
				}
				catch when (global::_003CModule_003E.__CxxExceptionFilter((void*)Marshal.GetExceptionPointers(), System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_R0_003FAVServiceUnavailableException_0040MachineTranslation_0040Mso_0040_0040_00408), 8, null) != 0)
				{
					num2 = 0u;
					global::_003CModule_003E.__CxxRegisterExceptionObject((void*)Marshal.GetExceptionPointers(), (void*)num);
					try
					{
						try
						{
							translateResult.ServiceUnavailableCount++;
							flag = true;
							goto end_IL_03d2;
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
						end_IL_03d2:;
					}
					finally
					{
						global::_003CModule_003E.__CxxUnregisterExceptionObject((void*)num, (int)num2);
					}
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				item.Runs = new List<DocumentRun>(paragraphs[j].Runs);
				List<int> annotations = ((paragraphs[j].Annotations == null) ? null : new List<int>(paragraphs[j].Annotations));
				item.Annotations = annotations;
			}
			list.Add(item);
		}
		(translateResult.TranslatedDocument = new ParsedDocument()).Paragraphs = list;
		return translateResult;
	}

	private unsafe static Mso.IAsyncResult* BeginTranslateParagraph(IDocumentTranslator* ptranslator, string targetLanguage, DocumentParagraph para)
	{
		//IL_00b0: Expected I, but got I8
		//IL_0093: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_0057->IL0057: Incompatible stack types: I8 vs Ref
		//IL_00ea->IL00ea: Incompatible stack types: I8 vs Ref
		//The blocks IL_0011, IL_001d, IL_003a, IL_0047, IL_0055 are reachable both inside and outside the pinned region starting at IL_0057. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
		bool flag = false;
		using (IEnumerator<DocumentRun> enumerator = para.Runs.GetEnumerator())
		{
			System.Runtime.CompilerServices.Unsafe.SkipInit(out IDocumentTranslator.RunInfo runInfo);
			while (enumerator.MoveNext())
			{
				DocumentRun current = enumerator.Current;
				string text = current.Text;
				if (text.Length == 0)
				{
					continue;
				}
				CultureInfo language = current.Language;
				ref _003F reference = ref language != null ? ref System.Runtime.CompilerServices.Unsafe.As<char, _003F>(ref global::_003CModule_003E.PtrToStringChars(language.Name)) : ref *(_003F*)null;
				while (true)
				{
					IL_0057:
					fixed (char* ptr = &System.Runtime.CompilerServices.Unsafe.As<_003F, char>(ref reference))
					{
						fixed (char* ptr2 = &global::_003CModule_003E.PtrToStringChars(text))
						{
							*(long*)(&runInfo) = (nint)ptr;
							System.Runtime.CompilerServices.Unsafe.As<IDocumentTranslator.RunInfo, long>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref runInfo, 8)) = (nint)ptr2;
							System.Runtime.CompilerServices.Unsafe.As<IDocumentTranslator.RunInfo, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref runInfo, 16)) = text.Length;
							System.Runtime.CompilerServices.Unsafe.As<IDocumentTranslator.RunInfo, int>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref runInfo, 20)) = current.Style;
							((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, IDocumentTranslator.RunInfo*, void>)(*(ulong*)(*(ulong*)ptranslator)))((nint)ptranslator, &runInfo);
							flag = true;
							while (enumerator.MoveNext())
							{
								current = enumerator.Current;
								text = current.Text;
								if (text.Length == 0)
								{
									continue;
								}
								language = current.Language;
								reference = ref language == null ? ref *(_003F*)null : ref System.Runtime.CompilerServices.Unsafe.As<char, _003F>(ref global::_003CModule_003E.PtrToStringChars(language.Name));
								goto IL_0057;
							}
						}
					}
					break;
				}
				break;
			}
		}
		if (!flag)
		{
			return null;
		}
		ref byte reference2 = ref *(byte*)targetLanguage;
		if (System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2) != null)
		{
			reference2 = ref *(byte*)((ref *(_003F*)(uint)RuntimeHelpers.OffsetToStringData) + (ref System.Runtime.CompilerServices.Unsafe.As<byte, _003F>(ref reference2)));
		}
		fixed (char* ptr3 = &System.Runtime.CompilerServices.Unsafe.As<byte, char>(ref reference2))
		{
			IList<int> annotations = para.Annotations;
			int[] array = ((annotations == null) ? null : new int[annotations.Count]);
			fixed (int* ptr4 = &(array != null ? ref array[0] : ref *(int*)null))
			{
				int num = ((array != null) ? array.Length : 0);
				if (annotations != null)
				{
					int num2 = 0;
					if (0 < annotations.Count)
					{
						do
						{
							array[num2] = annotations[num2];
							num2++;
						}
						while (num2 < annotations.Count);
					}
				}
				return ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, char*, int*, int, Mso.IAsyncResult*>)(*(ulong*)(*(long*)ptranslator + 8)))((nint)ptranslator, ptr3, ptr4, num);
			}
		}
	}

	private unsafe static DocumentParagraph EndTranslateParagraph(IDocumentTranslator* ptranslator, Mso.IAsyncResult* presult)
	{
		//IL_001e: Expected I, but got I8
		//IL_0058: Expected I, but got I8
		//IL_0075: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		DocumentParagraph result = default(DocumentParagraph);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out IDocumentTranslator.RunInfo* ptr);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out int num);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out int* ptr2);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out int num2);
		((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, Mso.IAsyncResult*, IDocumentTranslator.RunInfo**, int*, int**, int*, void>)(*(ulong*)(*(long*)ptranslator + 16)))((nint)ptranslator, presult, &ptr, &num, &ptr2, &num2);
		List<DocumentRun> list = (List<DocumentRun>)(result.Runs = new List<DocumentRun>(num));
		int num3 = 0;
		if (0 < num)
		{
			long num4 = 0L;
			long num5 = 0L;
			do
			{
				DocumentRun item = default(DocumentRun);
				IntPtr ptr3 = new IntPtr((void*)(*(ulong*)((nint)ptr + num5 + 8)));
				item.Text = Marshal.PtrToStringUni(ptr3, *(int*)((nint)ptr + num5 + 16));
				IDocumentTranslator.RunInfo* ptr4 = (IDocumentTranslator.RunInfo*)(num5 + (nint)ptr);
				item.Style = *(int*)((ulong)(nint)ptr4 + 20uL);
				if (num4 > 0 && *(long*)ptr4 == *(long*)((nint)ptr + num5 - 24))
				{
					item.Language = ((IList<DocumentRun>)list)[num3 - 1].Language;
				}
				else
				{
					IntPtr ptr5 = new IntPtr((void*)(*(ulong*)ptr4));
					string name = Marshal.PtrToStringUni(ptr5);
					item.Language = CultureInfo.GetCultureInfo(name);
				}
				((ICollection<DocumentRun>)list).Add(item);
				num3++;
				num4++;
				num5 += 24;
			}
			while (num3 < num);
		}
		if (num2 == 0)
		{
			result.Annotations = null;
		}
		else
		{
			List<int> list2 = (List<int>)(result.Annotations = new List<int>(num2));
			int num6 = 0;
			if (0 < num2)
			{
				long num7 = 0L;
				do
				{
					((IList<int>)list2)[num6] = *(int*)(num7 + (nint)ptr2);
					num6++;
					num7 += 4;
				}
				while (num6 < num2);
			}
		}
		return result;
	}
}
