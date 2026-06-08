using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeGlobalStatement : MdxCodeStatement
{
	internal static string[] m_rgstrStatements = new string[6];

	protected MdxCodeScriptGlobalType m_eStmt;

	public MdxCodeScriptGlobalType StmtType => m_eStmt;

	public MdxCodeScriptGlobalType StmtType
	{
		set
		{
			m_eStmt = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeGlobalStatement()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeGlobalStatement(PCDMLGlobal* in_pStmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_pStmt, in_pParser)
	{
		try
		{
			m_eStmt = (MdxCodeScriptGlobalType)global::_003CModule_003E._003FGetStmtType_0040PCDMLGlobal_0040_0040_0024_0024FQEAA_003FAW4PCDMLGlobalType_0040_0040XZ(in_pStmt);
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

	internal override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
		}
		else
		{
			in_pStringBuilder.Append(m_rgstrStatements[(int)m_eStmt]);
		}
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}

	unsafe static MdxCodeGlobalStatement()
	{
		m_rgstrStatements[0] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040FACFGDEF_0040_003F_0024AAB_003F_0024AAE_003F_0024AAG_003F_0024AAI_003F_0024AAN_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[1] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1O_0040OEIPOEOO_0040_003F_0024AAC_003F_0024AAO_003F_0024AAM_003F_0024AAM_003F_0024AAI_003F_0024AAT_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[2] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040ENAOMIDE_0040_003F_0024AAR_003F_0024AAO_003F_0024AAL_003F_0024AAL_003F_0024AAB_003F_0024AAA_003F_0024AAC_003F_0024AAK_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[3] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040BBEHCOIL_0040_003F_0024AAR_003F_0024AAE_003F_0024AAF_003F_0024AAR_003F_0024AAE_003F_0024AAS_003F_0024AAH_003F_0024AA_003F5_003F_0024AAC_003F_0024AAU_003F_0024AAB_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[4] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040FOECIPLI_0040_003F_0024AAN_003F_0024AAE_003F_0024AAW_003F_0024AAC_003F_0024AAA_003F_0024AAL_003F_0024AAC_003F_0024AAP_003F_0024AAA_003F_0024AAS_003F_0024AAS_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[5] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040BEECPANB_0040_003F_0024AAE_003F_0024AAN_003F_0024AAD_003F_0024AA_003F5_003F_0024AAS_003F_0024AAC_003F_0024AAO_003F_0024AAP_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
	}
}
