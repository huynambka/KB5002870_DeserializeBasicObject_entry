using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.AnalysisServices.AdomdServer;
using Microsoft.InfoNav.ASHost.NaturalLanguageServices;
using Microsoft.InfoNav.NaturalLanguage.ServiceContracts.Internal;

namespace Microsoft.AnalysisServices.NLP;

internal class PCManagedNLPDatabaseContext : IDatabaseContext
{
	private string m_strDBName;

	private unsafe MDContext* m_pCtx;

	internal unsafe MDContext* Context => m_pCtx;

	public override string DatabaseName => m_strDBName;

	public unsafe PCManagedNLPDatabaseContext(string in_strDBName, MDContext* in_rCtx)
	{
		m_strDBName = in_strDBName;
		m_pCtx = in_rCtx;
	}

	protected override void Finalize()
	{
		Dispose(fDisposing: false);
	}

	protected unsafe virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool fDisposing)
	{
		//IL_0008: Expected I, but got I8
		m_pCtx = null;
	}

	public override void Dispose()
	{
		Dispose(fDisposing: true);
	}

	public unsafe override DateTime GetLastUpdateTime()
	{
		//IL_0022: Expected I, but got I8
		//IL_0023: Expected I8, but got I
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		try
		{
			CheckDisposed();
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			MDContext* pCtx = m_pCtx;
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out long fileTime);
			int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, long*, int>)(*(ulong*)(*(long*)num + 392)))((nint)num, m_pCtx, &fileTime);
			if (num2 < 0)
			{
				throw new AdomdException(num2, revertToErrorCount);
			}
			return DateTime.FromFileTime(fileTime);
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

	public unsafe override IEnumerable<XmlReader> GetConceptualSchemaReaders()
	{
		//IL_002a: Expected I, but got I8
		//IL_002c: Expected I8, but got I
		//IL_0048: Expected I, but got I8
		//IL_0048: Expected I, but got I8
		//IL_007d: Expected I, but got I8
		//IL_007f: Expected I8, but got I
		//IL_009e: Expected I, but got I8
		//IL_009e: Expected I, but got I8
		//IL_00d1: Expected I, but got I8
		//IL_00cb: Expected I, but got I8
		//IL_0119: Expected I, but got I8
		//IL_011b: Expected I8, but got I
		//IL_013a: Expected I, but got I8
		//IL_013a: Expected I, but got I8
		//IL_0168: Expected I, but got I8
		//IL_019a: Expected I, but got I8
		//IL_019a: Expected I, but got I8
		try
		{
			CheckDisposed();
			System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtrWithParent_003CPFMemStream_003E pFComPtrWithParent_003CPFMemStream_003E);
			global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_007Bctor_007D(&pFComPtrWithParent_003CPFMemStream_003E);
			List<XmlReader> list;
			try
			{
				long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
				MDContext* pCtx = m_pCtx;
				long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
				int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFMemStream**, int>)(*(ulong*)(*(long*)num + 120)))((nint)num, m_pCtx, global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_0026(&pFComPtrWithParent_003CPFMemStream_003E));
				if (num2 < 0)
				{
					throw new AdomdException(num2, revertToErrorCount);
				}
				System.Runtime.CompilerServices.Unsafe.SkipInit(out PFComPtr_003CPFXMLWriter_003E pFComPtr_003CPFXMLWriter_003E);
				global::_003CModule_003E.PFComPtr_003CPFXMLWriter_003E_002E_007Bctor_007D(&pFComPtr_003CPFXMLWriter_003E);
				try
				{
					long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
					MDContext* pCtx2 = m_pCtx;
					long num3 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx2 + 496)))((nint)pCtx2);
					int num4 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFXMLWriter**, int>)(*(ulong*)(*(long*)num3 + 128)))((nint)num3, m_pCtx, global::_003CModule_003E.PFComPtrWithParent_003CPFXMLWriter_003E_002E_0026((PFComPtrWithParent_003CPFXMLWriter_003E*)(&pFComPtr_003CPFXMLWriter_003E)));
					if (num4 < 0)
					{
						throw new AdomdException(num4, revertToErrorCount2);
					}
					long revertToErrorCount3 = global::_003CModule_003E.PFGetErrorsCount();
					PFMemStream* ptr = global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_002EPEAVPFMemStream_0040_0040(&pFComPtrWithParent_003CPFMemStream_003E);
					PFMemStream* ptr2 = (PFMemStream*)((ptr == null) ? 0 : ((ulong)(nint)ptr + 32uL));
					int num5 = global::_003CModule_003E.PFXMLWriterBase_002ESetOutput((PFXMLWriterBase*)global::_003CModule_003E.PFComPtrWithParent_003CPFXMLWriter_003E_002E_002D_003E((PFComPtrWithParent_003CPFXMLWriter_003E*)(&pFComPtr_003CPFXMLWriter_003E)), (IStream*)ptr2);
					if (num5 < 0)
					{
						throw new AdomdException(num5, revertToErrorCount3);
					}
					global::_003CModule_003E._003FSetResponseType_0040PFXMLWriterBase_0040_0040_0024_0024FQEAAXW4PCXMLAResponseType_0040_0040_0040Z((PFXMLWriterBase*)global::_003CModule_003E.PFComPtrWithParent_003CPFXMLWriter_003E_002E_002D_003E((PFComPtrWithParent_003CPFXMLWriter_003E*)(&pFComPtr_003CPFXMLWriter_003E)), 0);
					long revertToErrorCount4 = global::_003CModule_003E.PFGetErrorsCount();
					MDContext* pCtx3 = m_pCtx;
					long num6 = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx3 + 496)))((nint)pCtx3);
					int num7 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFXMLWriter*, int>)(*(ulong*)(*(long*)num6 + 424)))((nint)num6, m_pCtx, global::_003CModule_003E.PFComPtrWithParent_003CPFXMLWriter_003E_002E_002A((PFComPtrWithParent_003CPFXMLWriter_003E*)(&pFComPtr_003CPFXMLWriter_003E)));
					if (num7 < 0)
					{
						throw new AdomdException(num7, revertToErrorCount4);
					}
					long revertToErrorCount5 = global::_003CModule_003E.PFGetErrorsCount();
					_PFNoAddRefReleaseOnPFComPtr_003CPFXMLWriter_003E* intPtr = global::_003CModule_003E.PFComPtrWithParent_003CPFXMLWriter_003E_002E_002D_003E((PFComPtrWithParent_003CPFXMLWriter_003E*)(&pFComPtr_003CPFXMLWriter_003E));
					int num8 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 416)))((nint)intPtr);
					if (num8 < 0)
					{
						throw new AdomdException(num8, revertToErrorCount5);
					}
					System.Runtime.CompilerServices.Unsafe.SkipInit(out _LARGE_INTEGER lARGE_INTEGER);
					*(long*)(&lARGE_INTEGER) = 0L;
					long revertToErrorCount6 = global::_003CModule_003E.PFGetErrorsCount();
					int num9 = global::_003CModule_003E.PFStream_MemStore_002ESeek((PFStream_MemStore*)((ulong)(nint)global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_002D_003E(&pFComPtrWithParent_003CPFMemStream_003E) + 32uL), lARGE_INTEGER, 0u, null);
					if (num9 < 0)
					{
						throw new AdomdException(num9, revertToErrorCount6);
					}
					XmlReader item = XmlReader.Create(new PCManagedMemStream(global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_002A(&pFComPtrWithParent_003CPFMemStream_003E)), new XmlReaderSettings
					{
						CloseInput = true
					});
					list = new List<XmlReader>();
					list.Add(item);
					IEnumerable<XmlReader> enumerable = list;
				}
				catch
				{
					//try-fault
					global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtr_003CPFXMLWriter_003E*, void>)(&global::_003CModule_003E.PFComPtr_003CPFXMLWriter_003E_002E_007Bdtor_007D), &pFComPtr_003CPFXMLWriter_003E);
					throw;
				}
				global::_003CModule_003E.PFComPtr_003CPFXMLWriter_003E_002E_007Bdtor_007D(&pFComPtr_003CPFXMLWriter_003E);
			}
			catch
			{
				//try-fault
				global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFComPtrWithParent_003CPFMemStream_003E*, void>)(&global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_007Bdtor_007D), &pFComPtrWithParent_003CPFMemStream_003E);
				throw;
			}
			global::_003CModule_003E.PFComPtrWithParent_003CPFMemStream_003E_002E_007Bdtor_007D(&pFComPtrWithParent_003CPFMemStream_003E);
			return list;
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

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe override bool TryGetLinguisticSchemaReaders(ref ReadOnlyCollection<XmlReader> A_0)
	{
		//IL_001b: Expected I, but got I8
		//IL_001c: Expected I8, but got I
		//IL_0032: Expected I, but got I8
		//IL_0032: Expected I, but got I8
		try
		{
			CheckDisposed();
			MDContext* pCtx = m_pCtx;
			long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
			if (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, byte>)(*(ulong*)(*(long*)num + 416)))((nint)num, m_pCtx) != 0)
			{
				return TryGetLinguisticSchemaReadersTM(ref A_0);
			}
			return TryGetLinguisticSchemaReadersUDM(ref A_0);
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

	private unsafe void CheckDisposed()
	{
		if (m_pCtx == null)
		{
			throw new ObjectDisposedException(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BM_0040JJHLGKFO_0040DatabaseContext_003F5is_003F5disposed_003F_0024AA_0040)));
		}
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool TryGetLinguisticSchemaReadersUDM(ref ReadOnlyCollection<XmlReader> A_0)
	{
		//IL_0006: Expected I, but got I8
		//IL_0022: Expected I, but got I8
		//IL_0024: Expected I8, but got I
		//IL_003e: Expected I, but got I8
		//IL_003e: Expected I, but got I8
		string text = null;
		PFString* ptr = null;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		MDContext* pCtx = m_pCtx;
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
		int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString**, int>)(*(ulong*)(*(long*)num + 400)))((nint)num, m_pCtx, &ptr);
		if (num2 < 0)
		{
			throw new AdomdException(num2, revertToErrorCount);
		}
		if (global::_003CModule_003E.PFBaseString_002EGetLength((PFBaseString*)ptr) <= 0)
		{
			A_0 = Array.AsReadOnly(new XmlReader[0]);
			return true;
		}
		if (global::_003CModule_003E.PFBaseString_002EGetLength((PFBaseString*)ptr) > 10485760)
		{
			A_0 = null;
			return false;
		}
		string text2 = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr));
		string name = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040KHGIDNPC_0040_003F_0024AAA_003F_0024AAn_003F_0024AAn_003F_0024AAo_003F_0024AAt_003F_0024AAa_003F_0024AAt_003F_0024AAi_003F_0024AAo_003F_0024AAn_003F_0024AA_003F_0024AA_0040));
		string name2 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19DINFBLAK_0040_003F_0024AAN_003F_0024AAa_003F_0024AAm_003F_0024AAe_003F_0024AA_003F_0024AA_0040));
		string name3 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040LJBKIHIF_0040_003F_0024AAV_003F_0024AAa_003F_0024AAl_003F_0024AAu_003F_0024AAe_003F_0024AA_003F_0024AA_0040));
		string text3 = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CC_0040JNGKHMGJ_0040_003F_0024AAL_003F_0024AAi_003F_0024AAn_003F_0024AAg_003F_0024AAu_003F_0024AAi_003F_0024AAs_003F_0024AAt_003F_0024AAi_003F_0024AAc_003F_0024AAS_003F_0024AAc_003F_0024AAh_003F_0024AAe_003F_0024AAm_003F_0024AAa_003F_0024AA_003F_0024AA_0040));
		string value = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CE_0040JEAGHPOB_0040_003F_0024AAL_003F_0024AAi_003F_0024AAn_003F_0024AAg_003F_0024AAu_003F_0024AAi_003F_0024AAs_003F_0024AAt_003F_0024AAi_003F_0024AAc_003F_0024AAS_003F_0024AAc_003F_0024AAh_003F_0024AAe_003F_0024AAm_003F_0024AAa_003F_0024AAs_003F_0024AA_003F_0024AA_0040));
		bool flag = false;
		XmlReader xmlReader = null;
		XmlReader xmlReader2 = null;
		XmlReader xmlReader3 = null;
		if ((object)text2.Trim() != string.Empty)
		{
			try
			{
				xmlReader = XmlReader.Create(new StringReader(text2));
				xmlReader.MoveToContent();
				if (xmlReader.ReadToDescendant(name))
				{
					do
					{
						xmlReader2 = xmlReader.ReadSubtree();
						if (xmlReader2.ReadToFollowing(name2))
						{
							text = xmlReader2.ReadString().Trim();
							if ((text.Equals(text3, StringComparison.OrdinalIgnoreCase) || text.Equals(value, StringComparison.OrdinalIgnoreCase)) && xmlReader2.ReadToFollowing(name3) && xmlReader2.ReadToDescendant(text3))
							{
								xmlReader3 = xmlReader2.ReadSubtree();
								flag = true;
								break;
							}
						}
						((IDisposable)xmlReader2).Dispose();
					}
					while (xmlReader.ReadToNextSibling(name));
				}
			}
			catch (XmlException)
			{
				global::_003CModule_003E._003FPFDevTrace_0040_0040_0024_0024FYAXJW4PFDevTraceVerbosity_0040_0040PEBGZZ(0, 3, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1PG_0040IJJAEDKF_0040_003F_0024AAE_003F_0024AAn_003F_0024AAc_003F_0024AAo_003F_0024AAu_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAu_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAe_003F_0024AAx_003F_0024AAc_003F_0024AAe_003F_0024AAp_003F_0024AAt_003F_0024AAi_003F_0024AAo_003F_0024AAn_0040), __arglist(global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1MA_0040OMMALOEF_0040_003F_0024AAM_003F_0024AAi_003F_0024AAc_003F_0024AAr_003F_0024AAo_003F_0024AAs_003F_0024AAo_003F_0024AAf_003F_0024AAt_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAA_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AAy_003F_0024AAs_003F_0024AAi_003F_0024AAs_003F_0024AAS_003F_0024AAe_003F_0024AAr_003F_0024AAv_003F_0024AAi_003F_0024AAc_003F_0024AAe_003F_0024AAs_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAN_003F_0024AAL_003F_0024AAP_0040), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1KA_0040NPFGFIGM_0040_003F_0024AAf_003F_0024AA_003F3_003F_0024AA_003F2_003F_0024AA__003F_0024AAw_003F_0024AAr_003F_0024AAk_003F_0024AA_003F2_003F_0024AA1_003F_0024AA_003F2_003F_0024AAs_003F_0024AAr_003F_0024AAc_003F_0024AA_003F2_003F_0024AAs_003F_0024AAq_003F_0024AAl_003F_0024AA_003F2_003F_0024AAp_003F_0024AAi_003F_0024AAc_003F_0024AAa_003F_0024AAs_003F_0024AAs_003F_0024AAo_003F_0024AA_003F2_003F_0024AAe_003F_0024AAn_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AAe_0040), 332));
				throw;
			}
			finally
			{
				if (!flag)
				{
					((IDisposable)xmlReader3)?.Dispose();
					((IDisposable)xmlReader2)?.Dispose();
					((IDisposable)xmlReader)?.Dispose();
				}
			}
			if (flag)
			{
				List<XmlReader> list = new List<XmlReader>();
				list.Add(xmlReader3);
				A_0 = new ReadOnlyCollection<XmlReader>(list);
				return true;
			}
		}
		A_0 = Array.AsReadOnly(new XmlReader[0]);
		return true;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	private unsafe bool TryGetLinguisticSchemaReadersTM(ref ReadOnlyCollection<XmlReader> A_0)
	{
		//IL_0003: Expected I, but got I8
		//IL_001f: Expected I, but got I8
		//IL_0021: Expected I8, but got I
		//IL_003b: Expected I, but got I8
		//IL_003b: Expected I, but got I8
		PFString* ptr = null;
		long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
		MDContext* pCtx = m_pCtx;
		long num = (nint)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDXUtils*>)(*(ulong*)(*(long*)pCtx + 496)))((nint)pCtx);
		int num2 = ((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, MDContext*, PFString**, int>)(*(ulong*)(*(long*)num + 408)))((nint)num, m_pCtx, &ptr);
		if (num2 < 0)
		{
			throw new AdomdException(num2, revertToErrorCount);
		}
		if (global::_003CModule_003E.PFBaseString_002EIsEmpty((PFBaseString*)ptr))
		{
			A_0 = Array.AsReadOnly(new XmlReader[0]);
			return true;
		}
		string s = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr));
		XmlReader xmlReader = null;
		try
		{
			xmlReader = XmlReader.Create(new StringReader(s));
			xmlReader.MoveToContent();
		}
		catch (XmlException)
		{
			global::_003CModule_003E._003FPFDevTrace_0040_0040_0024_0024FYAXJW4PFDevTraceVerbosity_0040_0040PEBGZZ(0, 3, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1PG_0040IJJAEDKF_0040_003F_0024AAE_003F_0024AAn_003F_0024AAc_003F_0024AAo_003F_0024AAu_003F_0024AAn_003F_0024AAt_003F_0024AAe_003F_0024AAr_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAu_003F_0024AAn_003F_0024AAe_003F_0024AAx_003F_0024AAp_003F_0024AAe_003F_0024AAc_003F_0024AAt_003F_0024AAe_003F_0024AAd_003F_0024AA_003F5_003F_0024AAe_003F_0024AAx_003F_0024AAc_003F_0024AAe_003F_0024AAp_003F_0024AAt_003F_0024AAi_003F_0024AAo_003F_0024AAn_0040), __arglist(global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1LO_0040DOABIAF_0040_003F_0024AAM_003F_0024AAi_003F_0024AAc_003F_0024AAr_003F_0024AAo_003F_0024AAs_003F_0024AAo_003F_0024AAf_003F_0024AAt_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAA_003F_0024AAn_003F_0024AAa_003F_0024AAl_003F_0024AAy_003F_0024AAs_003F_0024AAi_003F_0024AAs_003F_0024AAS_003F_0024AAe_003F_0024AAr_003F_0024AAv_003F_0024AAi_003F_0024AAc_003F_0024AAe_003F_0024AAs_003F_0024AA_003F3_003F_0024AA_003F3_003F_0024AAN_003F_0024AAL_003F_0024AAP_0040), (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1KA_0040NPFGFIGM_0040_003F_0024AAf_003F_0024AA_003F3_003F_0024AA_003F2_003F_0024AA__003F_0024AAw_003F_0024AAr_003F_0024AAk_003F_0024AA_003F2_003F_0024AA1_003F_0024AA_003F2_003F_0024AAs_003F_0024AAr_003F_0024AAc_003F_0024AA_003F2_003F_0024AAs_003F_0024AAq_003F_0024AAl_003F_0024AA_003F2_003F_0024AAp_003F_0024AAi_003F_0024AAc_003F_0024AAa_003F_0024AAs_003F_0024AAs_003F_0024AAo_003F_0024AA_003F2_003F_0024AAe_003F_0024AAn_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AAe_0040), 428));
			throw;
		}
		List<XmlReader> list = new List<XmlReader>();
		list.Add(xmlReader);
		A_0 = new ReadOnlyCollection<XmlReader>(list);
		return true;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
