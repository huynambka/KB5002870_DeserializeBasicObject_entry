using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeScriptCommand : MdxCodeStatement
{
	protected MdxCodeScriptCommandType m_eType;

	protected MdxCodeExpression m_Expression;

	private static string[] m_rgstrStatements = new string[5];

	public MdxCodeScriptCommandType Type
	{
		get
		{
			return m_eType;
		}
		set
		{
			m_eType = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Expression
	{
		get
		{
			return m_Expression;
		}
		set
		{
			m_Expression = value;
			m_fIsModified = true;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public MdxCodeScriptCommand(MdxCodeScriptCommandType in_Type)
	{
		try
		{
			m_eType = in_Type;
			m_Expression = null;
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
	public MdxCodeScriptCommand()
	{
		try
		{
			m_eType = MdxCodeScriptCommandType.MDX_CODE_SCRIPT_SCOPE;
			m_Expression = null;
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
	public unsafe MdxCodeScriptCommand(PCMDXScriptCmd* in_pStmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_pStmt, in_pParser)
	{
		//IL_001a: Expected I, but got I8
		try
		{
			m_eType = *(MdxCodeScriptCommandType*)((ulong)(nint)in_pStmt + 96uL);
			PCMDXScriptCmd* ptr = (PCMDXScriptCmd*)((ulong)(nint)in_pStmt + 104uL);
			MdxCodeExpression expression = ((global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr) == null) ? null : new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr), in_pParser));
			m_Expression = expression;
			m_strComment = MdxCodeObject.ParseComment(m_Parser.ScriptText, base.EndOffset);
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
		MdxCodeExpression expression = m_Expression;
		int num = (((expression != null && expression.IsModified()) || base.IsModified()) ? 1 : 0);
		return (byte)num != 0;
	}

	internal override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			return;
		}
		in_pStringBuilder.Append(m_rgstrStatements[(int)m_eType]);
		m_Expression?.GenerateTo(in_pStringBuilder);
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}

	unsafe static MdxCodeScriptCommand()
	{
		m_rgstrStatements[0] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040OKLLHNHG_0040_003F_0024AAS_003F_0024AAC_003F_0024AAO_003F_0024AAP_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[1] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1O_0040FPEOHNBP_0040_003F_0024AAF_003F_0024AAR_003F_0024AAE_003F_0024AAE_003F_0024AAZ_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[2] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040FKHMNFAO_0040_003F_0024AAC_003F_0024AAA_003F_0024AAC_003F_0024AAH_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[3] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040HFJMFCJI_0040_003F_0024AAC_003F_0024AAA_003F_0024AAL_003F_0024AAC_003F_0024AAU_003F_0024AAL_003F_0024AAA_003F_0024AAT_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		m_rgstrStatements[4] = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040BEECPANB_0040_003F_0024AAE_003F_0024AAN_003F_0024AAD_003F_0024AA_003F5_003F_0024AAS_003F_0024AAC_003F_0024AAO_003F_0024AAP_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
	}
}
