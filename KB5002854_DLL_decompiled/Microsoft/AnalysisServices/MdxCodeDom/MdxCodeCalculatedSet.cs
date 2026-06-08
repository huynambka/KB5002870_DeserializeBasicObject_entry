using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCalculatedSet : MdxCodeNoun
{
	protected string m_Name;

	protected MdxCodeExpression m_Expression;

	protected string m_DisplayFolder;

	protected bool m_fStatic;

	public bool IsStatic
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fStatic;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			m_fStatic = value;
			m_fIsModified = true;
		}
	}

	public string DisplayFolder
	{
		get
		{
			return m_DisplayFolder;
		}
		set
		{
			m_DisplayFolder = value;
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

	public string Name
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

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public MdxCodeCalculatedSet()
	{
		try
		{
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
	public unsafe MdxCodeCalculatedSet(PCMDXCalcSet* in_pStmt, MdxCodeParser in_pParser)
		: base((PCDMLNoun*)in_pStmt, in_pParser)
	{
		//IL_0013: Expected I, but got I8
		//IL_0078: Expected I, but got I8
		//IL_00a5: Expected I, but got I8
		try
		{
			m_Name = new string((char*)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)((ulong)(nint)in_pStmt + 104uL)));
			if (!m_Name.StartsWith(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase))
			{
				string text = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)) + m_Name + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040));
				if (Text.Contains(text))
				{
					m_Name = text;
				}
			}
			m_Expression = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)((ulong)(nint)in_pStmt + 128uL)), in_pParser);
			m_strComment = MdxCodeObject.ParseComment(m_Parser.ScriptText, base.EndOffset);
			PCMDXCalcSet* ptr = (PCMDXCalcSet*)((ulong)(nint)in_pStmt + 120uL);
			ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr));
			m_DisplayFolder = new string((char*)value);
			m_fStatic = *(bool*)((ulong)(nint)in_pStmt + 137uL);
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

	internal unsafe override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			in_pStringBuilder.Append(GetComment());
			return;
		}
		if (!m_fStatic)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BK_0040HOBIPCFG_0040_003F_0024AAD_003F_0024AAY_003F_0024AAN_003F_0024AAA_003F_0024AAM_003F_0024AAI_003F_0024AAC_003F_0024AA_003F5_003F_0024AAS_003F_0024AAE_003F_0024AAT_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		else
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19BIAGIDJE_0040_003F_0024AAS_003F_0024AAE_003F_0024AAT_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string noun = base.Noun;
		if (!string.IsNullOrEmpty(noun))
		{
			in_pStringBuilder.Append(noun);
			in_pStringBuilder.Append(MdxCodeObject.strDot);
		}
		if (Text != null)
		{
			if (!m_Name.StartsWith(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)), StringComparison.CurrentCultureIgnoreCase))
			{
				string value = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13MCLHKIEA_0040_003F_0024AA_003F_0024FL_003F_0024AA_003F_0024AA_0040)) + m_Name + new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13OHNMPHJM_0040_003F_0024AA_003F_0024FN_003F_0024AA_003F_0024AA_0040));
				if (Text.Contains(value))
				{
					in_pStringBuilder.Append(value);
				}
				else if (Text.Contains(m_Name))
				{
					in_pStringBuilder.Append(m_Name);
				}
				else
				{
					in_pStringBuilder.Append(value);
				}
			}
			else
			{
				in_pStringBuilder.Append(m_Name);
			}
		}
		else
		{
			in_pStringBuilder.Append(m_Name);
		}
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040OOFPMFDF_0040_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAA_003F_0024AAS_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		m_Expression.GenerateTo(in_pStringBuilder);
		string displayFolder = m_DisplayFolder;
		if (displayFolder != null && displayFolder.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CK_0040GHCDNNEF_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAD_003F_0024AAI_003F_0024AAS_003F_0024AAP_003F_0024AAL_003F_0024AAA_003F_0024AAY_003F_0024AA__003F_0024AAF_003F_0024AAO_003F_0024AAL_003F_0024AAD_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_DisplayFolder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
