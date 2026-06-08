using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCalc : MdxCodeNoun
{
	protected int m_iSolveOrder;

	protected bool m_fSolveOrder;

	protected MdxCodeExpression[] m_rgProps;

	private static string[] m_rgstrPropertyNames = new string[9];

	public MdxCodeExpression Expression
	{
		get
		{
			return m_rgProps[0];
		}
		set
		{
			m_rgProps[0] = value;
			m_fIsModified = true;
		}
	}

	public int SolveOrder
	{
		get
		{
			if (m_fSolveOrder)
			{
				return m_iSolveOrder;
			}
			return int.MinValue;
		}
		set
		{
			m_fSolveOrder = true;
			m_iSolveOrder = value;
			m_fIsModified = true;
		}
	}

	public bool SolveOrderSpecified
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fSolveOrder;
		}
	}

	public MdxCodeExpression Property
	{
		get
		{
			return m_rgProps[(int)in_iProp];
		}
		set
		{
			m_fIsModified = true;
			if (m_rgstrPropertyNames[(int)in_iProp].Length > 0)
			{
				m_rgProps[(int)in_iProp] = value;
				return;
			}
			throw new ApplicationException();
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public MdxCodeCalc()
	{
		try
		{
			m_iSolveOrder = 0;
			m_fSolveOrder = false;
			m_rgProps = new MdxCodeExpression[9];
			return;
		}
		catch
		{
			//try-fault
			base._007Bdtor_007D();
			throw;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeCalc(PCMDXCalc* in_pStmt, MdxCodeParser in_pParser)
		: base((PCDMLNoun*)in_pStmt, in_pParser)
	{
		try
		{
			m_rgProps = new MdxCodeExpression[9];
			int num = 0;
			long num2 = 0L;
			do
			{
				if (global::_003CModule_003E.PCMDXCalc_002EGetPropW(in_pStmt, num2) != null)
				{
					m_rgProps[num] = new MdxCodeExpression(global::_003CModule_003E.PCMDXCalc_002EGetPropW(in_pStmt, num2), in_pParser);
				}
				num++;
				num2++;
			}
			while (num < 9);
			System.Runtime.CompilerServices.Unsafe.SkipInit(out int iSolveOrder);
			bool fSolveOrder = (global::_003CModule_003E.PCMDXCalc_002EGetSolveOrder(in_pStmt, &iSolveOrder) ? true : false);
			m_fSolveOrder = fSolveOrder;
			m_iSolveOrder = iSolveOrder;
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
		base.Finalize();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public new bool IsModified()
	{
		if (base.IsModified())
		{
			return true;
		}
		MdxCodeExpression[] rgProps = m_rgProps;
		if (rgProps != null && ((ICollection)rgProps).Count > 0)
		{
			int num = 0;
			int count = ((ICollection)m_rgProps).Count;
			if (0 < count)
			{
				do
				{
					MdxCodeExpression mdxCodeExpression = m_rgProps[num];
					if (mdxCodeExpression == null || !mdxCodeExpression.IsModified())
					{
						num++;
						continue;
					}
					m_fIsModified = true;
					return true;
				}
				while (num < count);
			}
		}
		return false;
	}

	internal unsafe override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			in_pStringBuilder.Append(GetComment());
			return;
		}
		int length = in_pStringBuilder.Length;
		Expression.GenerateTo(in_pStringBuilder);
		int num = 1;
		do
		{
			if (m_rgstrPropertyNames[num].Length > 0 && null != ((IList)m_rgProps)[num])
			{
				in_pStringBuilder.Insert(MdxCodeScript.LastCommentBeginning(in_pStringBuilder, length), MdxCodeObject.strComma);
				in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13LBAGMAIH_0040_003F_0024AA_003F6_003F_0024AA_003F_0024AA_0040)));
				in_pStringBuilder.Append(m_rgstrPropertyNames[num]);
				in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17HLHNPJIN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
				m_rgProps[num].GenerateTo(in_pStringBuilder);
			}
			num++;
		}
		while (num < 9);
		if (m_fSolveOrder)
		{
			in_pStringBuilder.Insert(MdxCodeScript.LastCommentBeginning(in_pStringBuilder, length), MdxCodeObject.strComma);
			in_pStringBuilder.Append(string.Format(args: new object[1] { m_iSolveOrder }, provider: CultureInfo.InvariantCulture, format: new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CG_0040DJIPMIME_0040_003F_0024AA_003F6_003F_0024AAS_003F_0024AAO_003F_0024AAL_003F_0024AAV_003F_0024AAE_003F_0024AA__003F_0024AAO_003F_0024AAR_003F_0024AAD_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024HL_003F_0024AA0_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024AA_0040))));
		}
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}

	unsafe static MdxCodeCalc()
	{
		m_rgstrPropertyNames[0] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[1] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BM_0040LDGLIPEP_0040_003F_0024AAF_003F_0024AAO_003F_0024AAR_003F_0024AAM_003F_0024AAA_003F_0024AAT_003F_0024AA__003F_0024AAS_003F_0024AAT_003F_0024AAR_003F_0024AAI_003F_0024AAN_003F_0024AAG_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[2] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040HPBCKBDJ_0040_003F_0024AAB_003F_0024AAA_003F_0024AAC_003F_0024AAK_003F_0024AA__003F_0024AAC_003F_0024AAO_003F_0024AAL_003F_0024AAO_003F_0024AAR_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[3] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040NLDIGFAM_0040_003F_0024AAF_003F_0024AAO_003F_0024AAR_003F_0024AAE_003F_0024AA__003F_0024AAC_003F_0024AAO_003F_0024AAL_003F_0024AAO_003F_0024AAR_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[4] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040JPPEIMO_0040_003F_0024AAF_003F_0024AAO_003F_0024AAN_003F_0024AAT_003F_0024AA__003F_0024AAN_003F_0024AAA_003F_0024AAM_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[5] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040BGJJGLAA_0040_003F_0024AAF_003F_0024AAO_003F_0024AAN_003F_0024AAT_003F_0024AA__003F_0024AAS_003F_0024AAI_003F_0024AAZ_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[6] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040BNFDNDNL_0040_003F_0024AAF_003F_0024AAO_003F_0024AAN_003F_0024AAT_003F_0024AA__003F_0024AAF_003F_0024AAL_003F_0024AAA_003F_0024AAG_003F_0024AAS_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[7] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040HEMCLPBJ_0040_003F_0024AAL_003F_0024AAA_003F_0024AAN_003F_0024AAG_003F_0024AAU_003F_0024AAA_003F_0024AAG_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrPropertyNames[8] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CG_0040MJEDIIOF_0040_003F_0024AAN_003F_0024AAO_003F_0024AAN_003F_0024AA__003F_0024AAE_003F_0024AAM_003F_0024AAP_003F_0024AAT_003F_0024AAY_003F_0024AA__003F_0024AAB_003F_0024AAE_003F_0024AAH_003F_0024AAA_003F_0024AAV_003F_0024AAI_003F_0024AAO_003F_0024AAR_003F_0024AA_003F_0024AA_0040));
	}
}
