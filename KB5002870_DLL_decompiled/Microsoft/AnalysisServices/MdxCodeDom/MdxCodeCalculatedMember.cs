using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCalculatedMember : MdxCodeCalc
{
	protected MdxCodeCompoundName m_Name;

	protected bool m_fHidden;

	protected string m_DisplayFolder;

	protected string m_AssociatedMeasureGroup;

	public string AssociatedMeasureGroup
	{
		get
		{
			return m_AssociatedMeasureGroup;
		}
		set
		{
			m_AssociatedMeasureGroup = value;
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

	public bool IsHidden
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fHidden;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			m_fHidden = value;
			m_fIsModified = true;
		}
	}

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

	public MdxCodeCalculatedMember()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeCalculatedMember(PCMDXCalcMember* in_Stmt, MdxCodeParser in_pParser)
		: base((PCMDXCalc*)in_Stmt, in_pParser)
	{
		//IL_002d: Expected I, but got I8
		//IL_005d: Expected I, but got I8
		//IL_008b: Expected I, but got I8
		try
		{
			bool fHidden = ((*(bool*)((ulong)(nint)in_Stmt + 104uL)) ? true : false);
			m_fHidden = fHidden;
			m_Name = new MdxCodeCompoundName(global::_003CModule_003E.PCAutoPtr_003CPCCompoundName_003E_002E_002EPEAVPCCompoundName_0040_0040((PCAutoPtr_003CPCCompoundName_003E*)((ulong)(nint)in_Stmt + 200uL)), in_pParser);
			m_strComment = MdxCodeObject.ParseComment(m_Parser.ScriptText, base.EndOffset);
			PCMDXCalcMember* ptr = (PCMDXCalcMember*)((ulong)(nint)in_Stmt + 224uL);
			ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr));
			m_DisplayFolder = new string((char*)value);
			PCMDXCalcMember* ptr2 = (PCMDXCalcMember*)((ulong)(nint)in_Stmt + 232uL);
			ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr2)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr2));
			m_AssociatedMeasureGroup = new string((char*)value2);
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
		MdxCodeCompoundName name = m_Name;
		int num = (((name != null && name.IsModified()) || base.IsModified()) ? 1 : 0);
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
		m_fIsModified = true;
		string noun = base.Noun;
		if (!string.IsNullOrEmpty(noun))
		{
			in_pStringBuilder.Append(noun);
			in_pStringBuilder.Append(MdxCodeObject.strDot);
		}
		m_Name.GenerateTo(in_pStringBuilder);
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040OOFPMFDF_0040_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAA_003F_0024AAS_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		base.GenerateTo(in_pStringBuilder);
		in_pStringBuilder.Append(MdxCodeObject.strComma);
		in_pStringBuilder.Append(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0M_0040MDKMMKKI_0040_003F6VISIBLE_003F5_003F_0024DN_003F5_003F_0024AA_0040)));
		ushort* value = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_fHidden ? ref global::_003CModule_003E._003F_003F_C_0040_15OKHFPGMP_0040_003F_0024AA0_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040 : ref global::_003CModule_003E._003F_003F_C_0040_15CBCJCFGK_0040_003F_0024AA1_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040);
		in_pStringBuilder.Append(new string((char*)value));
		string displayFolder = m_DisplayFolder;
		if (displayFolder != null && displayFolder.Length != 0)
		{
			in_pStringBuilder.Append(MdxCodeObject.strComma);
			in_pStringBuilder.Append(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BE_0040PMOEFFPH_0040_003F5DISPLAY_FOLDER_003F5_003F_0024DN_003F5_003F8_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_DisplayFolder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string associatedMeasureGroup = m_AssociatedMeasureGroup;
		if (associatedMeasureGroup != null && associatedMeasureGroup.Length != 0)
		{
			in_pStringBuilder.Append(MdxCodeObject.strComma);
			in_pStringBuilder.Append(new string((sbyte*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_0BO_0040MGFPBFMK_0040_003F5ASSOCIATED_MEASURE_GROUP_003F5_003F_0024DN_003F5_003F8_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_AssociatedMeasureGroup);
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
