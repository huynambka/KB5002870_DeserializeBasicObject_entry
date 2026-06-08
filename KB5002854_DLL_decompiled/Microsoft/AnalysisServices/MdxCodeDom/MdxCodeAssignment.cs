using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeAssignment : MdxCodeStatement
{
	protected MdxCodeExpression m_SubCubeExpr;

	protected MdxCodeExpression m_AssignExpr;

	protected MdxCodeExpression m_ConditionExpr;

	public MdxCodeExpression AssignExpression
	{
		get
		{
			return m_AssignExpr;
		}
		set
		{
			m_AssignExpr = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression SubCubeExpression
	{
		get
		{
			return m_SubCubeExpr;
		}
		set
		{
			m_SubCubeExpr = value;
			m_fIsModified = true;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public MdxCodeAssignment()
	{
		try
		{
			m_SubCubeExpr = null;
			m_AssignExpr = null;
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
	public unsafe MdxCodeAssignment(PCMDXScriptAssignment* in_pStmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_pStmt, in_pParser)
	{
		//IL_0013: Expected I, but got I8
		//IL_0029: Expected I, but got I8
		//IL_003a: Expected I, but got I8
		try
		{
			m_SubCubeExpr = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)((ulong)(nint)in_pStmt + 96uL)), in_pParser);
			m_AssignExpr = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)((ulong)(nint)in_pStmt + 104uL)), in_pParser);
			PCMDXScriptAssignment* ptr = (PCMDXScriptAssignment*)((ulong)(nint)in_pStmt + 112uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr) != null)
			{
				m_ConditionExpr = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr), in_pParser);
			}
			else
			{
				m_ConditionExpr = null;
			}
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
		MdxCodeExpression subCubeExpr = m_SubCubeExpr;
		int num;
		if (subCubeExpr == null || !subCubeExpr.IsModified())
		{
			MdxCodeExpression assignExpr = m_AssignExpr;
			if (assignExpr == null || !assignExpr.IsModified())
			{
				MdxCodeExpression conditionExpr = m_ConditionExpr;
				if ((conditionExpr == null || !conditionExpr.IsModified()) && !base.IsModified())
				{
					num = 0;
					goto IL_0044;
				}
			}
		}
		num = 1;
		goto IL_0044;
		IL_0044:
		return (byte)num != 0;
	}

	internal unsafe override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			return;
		}
		if (m_ConditionExpr != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17NFDMLPBP_0040_003F_0024AAI_003F_0024AAF_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			m_ConditionExpr.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040CACGLDDG_0040_003F_0024AA_003F5_003F_0024AAT_003F_0024AAH_003F_0024AAE_003F_0024AAN_003F_0024AA_003F5_003F_0024AA_003F6_003F_0024AA_003F_0024AA_0040)));
		}
		m_SubCubeExpr.GenerateTo(in_pStringBuilder);
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17HLHNPJIN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		m_AssignExpr.GenerateTo(in_pStringBuilder);
		if (m_ConditionExpr != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040DLAGKDN_0040_003F_0024AA_003F6_003F_0024AAE_003F_0024AAN_003F_0024AAD_003F_0024AA_003F5_003F_0024AAI_003F_0024AAF_003F_0024AA_003F_0024AA_0040)));
		}
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
