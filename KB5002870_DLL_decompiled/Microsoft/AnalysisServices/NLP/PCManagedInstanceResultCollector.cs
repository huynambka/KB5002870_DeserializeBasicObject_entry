using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.AnalysisServices.AdomdServer;
using Microsoft.InfoNav.Data.Contracts.Internal;
using Microsoft.InfoNav.NaturalLanguage.ServiceContracts.Internal;

namespace Microsoft.AnalysisServices.NLP;

internal abstract class PCManagedInstanceResultCollector
{
	protected unsafe MDContext* m_pCtx;

	protected HashSet<string> m_mpPrefixSet;

	protected int m_cGlobalTargetPrefixMatches;

	private string m_strEntityContainerName;

	public unsafe PCManagedInstanceResultCollector(MDContext* in_rCtx, int in_cGlobalTargetPrefixMatches)
	{
		//IL_0046: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		//IL_006b: Expected I, but got I8
		m_pCtx = in_rCtx;
		m_cGlobalTargetPrefixMatches = in_cGlobalTargetPrefixMatches;
		m_mpPrefixSet = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
		System.Runtime.CompilerServices.Unsafe.SkipInit(out PFString pFString);
		global::_003CModule_003E.PFString_002E_007Bctor_007D(&pFString);
		try
		{
			long revertToErrorCount = global::_003CModule_003E.PFGetErrorsCount();
			int num = global::_003CModule_003E.PFString_002EInit(&pFString, global::_003CModule_003E.MDContext_002EGetStringAlloc(m_pCtx), null);
			if (num < 0)
			{
				throw new AdomdException(num, revertToErrorCount);
			}
			long revertToErrorCount2 = global::_003CModule_003E.PFGetErrorsCount();
			int num2 = global::_003CModule_003E.PFString_002ESet(&pFString, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040DPIPCPEF_0040_003F_0024AAS_003F_0024AAa_003F_0024AAn_003F_0024AAd_003F_0024AAb_003F_0024AAo_003F_0024AAx_003F_0024AA_003F_0024AA_0040), 7L, null, null);
			if (num2 < 0)
			{
				throw new AdomdException(num2, revertToErrorCount2);
			}
			m_strEntityContainerName = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)(&pFString)));
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
			throw;
		}
		global::_003CModule_003E.PFString_002E_007Bdtor_007D(&pFString);
		try
		{
			return;
		}
		catch
		{
			//try-fault
			global::_003CModule_003E.___CxxCallUnwindDtor((delegate*<void*, void>)(delegate*<PFString*, void>)(&global::_003CModule_003E.PFString_002E_007Bdtor_007D), &pFString);
			throw;
		}
	}

	protected virtual void Finalize()
	{
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ShouldPerformPrefixLookup()
	{
		return m_mpPrefixSet.Count < m_cGlobalTargetPrefixMatches;
	}

	public unsafe abstract void MarshalAndAppendResults(PFVectorRefPtr_003CXLStrLookupMatch_003E* in_vecColumnMatches, string in_strLookup, ReadOnlyCollection<TokenMatch> in_mpTokenMatches);

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	protected unsafe EdmPropertyRef GetEdmProperty(XL_ColumnOrdinal* in_iOrdinal)
	{
		//IL_002f: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XL_ColumnOrdinal xL_ColumnOrdinal);
		XLColumn* ptr = global::_003CModule_003E.XLModel_002EGetColumn(global::_003CModule_003E.MDContext_002EXLModel(m_pCtx), global::_003CModule_003E.XL_ColumnOrdinal_002E_007Bctor_007D(&xL_ColumnOrdinal, in_iOrdinal));
		XLTable* intPtr = global::_003CModule_003E.XLTableElement_002ETable((XLTableElement*)ptr);
		string text = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)ptr + 144)))((nint)ptr)));
		string text2 = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, PFString*>)(*(ulong*)(*(long*)intPtr + 144)))((nint)intPtr)));
		System.Runtime.CompilerServices.Unsafe.SkipInit(out EdmPropertyRef result);
		((EdmPropertyRef)(ref result))._002Ector(m_strEntityContainerName, text2, text);
		return result;
	}

	protected unsafe IList<string> MarshalInstanceMatches(PFStrVector* in_rvecInstanceMatches)
	{
		List<string> list = new List<string>((int)global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002ECount((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)in_rvecInstanceMatches));
		int num = 0;
		if (0 < global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002ECount((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)in_rvecInstanceMatches))
		{
			long num2 = 0L;
			do
			{
				string item = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002E_005B_005D((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)in_rvecInstanceMatches, num2)));
				m_mpPrefixSet.Add(item);
				list.Add(item);
				num++;
				num2 = num;
			}
			while (num2 < global::_003CModule_003E.PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E_002ECount((PFVectorBase_003CPFString_002CPFStrVectorElementManip_003E*)in_rvecInstanceMatches));
		}
		return list;
	}

	public void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
