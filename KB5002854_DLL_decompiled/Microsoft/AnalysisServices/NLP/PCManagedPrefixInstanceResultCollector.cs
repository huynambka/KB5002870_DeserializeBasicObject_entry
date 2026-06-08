using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security;
using Microsoft.InfoNav.Data.Contracts.Internal;
using Microsoft.InfoNav.NaturalLanguage.ServiceContracts.Internal;

namespace Microsoft.AnalysisServices.NLP;

internal class PCManagedPrefixInstanceResultCollector : PCManagedInstanceResultCollector
{
	protected List<TokenSequencePrefixMatch> m_mpResultList;

	public IList<TokenSequencePrefixMatch> TokenSequenceMatches => m_mpResultList;

	public unsafe PCManagedPrefixInstanceResultCollector(MDContext* in_rCtx, int in_cGlobalTargetPrefixMatches)
		: base(in_rCtx, in_cGlobalTargetPrefixMatches)
	{
		try
		{
			m_mpResultList = new List<TokenSequencePrefixMatch>((int)global::_003CModule_003E.XLModel_002EColumnCount(global::_003CModule_003E.MDContext_002EXLModel(m_pCtx)));
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	protected override void Finalize()
	{
	}

	[SecurityCritical]
	[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods", Justification = "Method is secured using SecurityCriticalAttribute (confirmed as false alarm by FXCop team)")]
	public unsafe override void MarshalAndAppendResults(PFVectorRefPtr_003CXLStrLookupMatch_003E* in_vecColumnMatches, string in_strLookup, ReadOnlyCollection<TokenMatch> in_mpTokenMatches)
	{
		//IL_001c: Expected I, but got I8
		//IL_002b: Expected I, but got I8
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected I, but got I8
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		int num = 0;
		if (0 >= global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002ECount((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)in_vecColumnMatches))
		{
			return;
		}
		long num2 = 0L;
		System.Runtime.CompilerServices.Unsafe.SkipInit(out XL_ColumnOrdinal xL_ColumnOrdinal);
		do
		{
			if (global::_003CModule_003E.XLStrLookupMatch_002EIsPrefixMatch((XLStrLookupMatch*)(*(ulong*)global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002E_005B_005D((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)in_vecColumnMatches, num2))))
			{
				long num3 = global::_003CModule_003E.XLStrLookupMatch_002EGetOrdinal((XLStrLookupMatch*)(*(ulong*)global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002E_005B_005D((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)in_vecColumnMatches, num2)));
				EdmPropertyRef edmProperty = GetEdmProperty(global::_003CModule_003E.XL_ColumnOrdinal_002E_007Bctor_007D(&xL_ColumnOrdinal, &num3));
				XLStrLookupMatch** ptr = global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002E_005B_005D((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)in_vecColumnMatches, num2);
				IList<string> list = MarshalInstanceMatches(global::_003CModule_003E.XLStrLookupMatch_002EGetPrefixInstanceMatches((XLStrLookupMatch*)(*(ulong*)ptr)));
				TokenSequencePrefixMatch item = new TokenSequencePrefixMatch((IEnumerable<TokenMatch>)in_mpTokenMatches, edmProperty, (TokenSequenceMatchType)4, in_strLookup, (IEnumerable<string>)list);
				m_mpResultList.Add(item);
			}
			num++;
			num2 = num;
		}
		while (num2 < global::_003CModule_003E.PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E_002ECount((PFVectorBase_003CXLStrLookupMatch_0020_002A_002CPFVectorSupport_003A_003ARefCountableManip_003CXLStrLookupMatch_003E_0020_003E*)in_vecColumnMatches));
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
