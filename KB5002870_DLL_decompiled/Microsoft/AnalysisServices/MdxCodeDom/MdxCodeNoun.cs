using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeNoun : MdxCodeStatement
{
	protected string m_Noun;

	public unsafe string Noun
	{
		get
		{
			string noun = m_Noun;
			if (noun != null && noun.Length != 0)
			{
				return m_Noun;
			}
			return new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040ODKPGIMH_0040_003F_0024AAC_003F_0024AAU_003F_0024AAR_003F_0024AAR_003F_0024AAE_003F_0024AAN_003F_0024AAT_003F_0024AAC_003F_0024AAU_003F_0024AAB_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		}
		set
		{
			m_Noun = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeNoun()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeNoun(PCDMLNoun* in_pStmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_pStmt, in_pParser)
	{
		try
		{
			m_Noun = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG(global::_003CModule_003E.PCDMLNoun_002EGetNoun(in_pStmt)));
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

	internal override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		in_pStringBuilder.Append(m_Noun);
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
