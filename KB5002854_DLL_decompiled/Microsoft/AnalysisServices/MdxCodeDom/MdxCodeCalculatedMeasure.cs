using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCalculatedMeasure : MdxCodeCalc
{
	protected string m_Table;

	protected MdxCodeCompoundName m_Name;

	public MdxCodeCompoundName Name
	{
		get
		{
			return m_Name;
		}
		set
		{
			m_Name = value;
			m_fIsModified = true;
		}
	}

	public string Table
	{
		get
		{
			return m_Table;
		}
		set
		{
			m_Table = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeCalculatedMeasure()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeCalculatedMeasure(PCMDXCalcMember* in_Stmt, MdxCodeParser in_pParser)
		: base((PCMDXCalc*)in_Stmt, in_pParser)
	{
		//IL_0011: Expected I, but got I8
		//IL_0044: Expected I, but got I8
		try
		{
			PCMDXCalcMember* ptr = (PCMDXCalcMember*)((ulong)(nint)in_Stmt + 232uL);
			ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)ptr));
			m_Table = new string((char*)value);
			m_Name = new MdxCodeCompoundName(global::_003CModule_003E.PCAutoPtr_003CPCCompoundName_003E_002E_002EPEAVPCCompoundName_0040_0040((PCAutoPtr_003CPCCompoundName_003E*)((ulong)(nint)in_Stmt + 200uL)), in_pParser);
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

	internal unsafe override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			in_pStringBuilder.Append(GetComment());
			return;
		}
		m_fIsModified = true;
		string noun = base.Noun;
		if (!string.IsNullOrEmpty(noun))
		{
			in_pStringBuilder.Append(noun);
			in_pStringBuilder.Append(MdxCodeObject.strDot);
		}
		in_pStringBuilder.Append(m_Table);
		m_Name.GenerateTo(in_pStringBuilder);
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17HLHNPJIN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		base.GenerateTo(in_pStringBuilder);
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
