using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CCppImplementationDetails_003E;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCalculatedCell : MdxCodeCalc
{
	protected ArrayList m_Subcube;

	protected MdxCodeExpression m_Cond;

	protected int m_PassDepth;

	protected int m_PassNumber;

	protected string m_Name;

	protected string m_Description;

	protected bool m_fDisabled;

	public bool IsDisabled
	{
		[return: MarshalAs(UnmanagedType.U1)]
		get
		{
			return m_fDisabled;
		}
		[param: MarshalAs(UnmanagedType.U1)]
		set
		{
			m_fDisabled = value;
			m_fIsModified = true;
		}
	}

	public int PassNumber
	{
		get
		{
			return m_PassNumber;
		}
		set
		{
			m_PassNumber = value;
			m_fIsModified = true;
		}
	}

	public int PassDepth
	{
		get
		{
			return m_PassDepth;
		}
		set
		{
			m_PassDepth = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Cond
	{
		get
		{
			return m_Cond;
		}
		set
		{
			m_Cond = value;
			m_fIsModified = true;
		}
	}

	public ArrayList Subcube
	{
		get
		{
			ArrayList subcube = m_Subcube;
			return (subcube == null) ? (m_Subcube = new ArrayList()) : subcube;
		}
		set
		{
			m_Subcube = value;
			m_fIsModified = true;
		}
	}

	public string Description
	{
		get
		{
			return m_Description;
		}
		set
		{
			m_Description = value;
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
	public MdxCodeCalculatedCell()
	{
		try
		{
			m_Subcube = null;
			m_Cond = null;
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
	public unsafe MdxCodeCalculatedCell(PCMDXCalcCell* in_pStmt, MdxCodeParser in_pParser)
		: base((PCMDXCalc*)in_pStmt, in_pParser)
	{
		//IL_0012: Expected I, but got I8
		//IL_0049: Expected I, but got I8
		//IL_008c: Expected I, but got I8
		//IL_00ba: Expected I, but got I8
		try
		{
			PCMDXCalcCell* ptr = (PCMDXCalcCell*)((ulong)(nint)in_pStmt + 200uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr) != null)
			{
				m_Subcube = new ArrayList();
				m_Subcube.Add(new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr), in_pParser));
			}
			PCMDXCalcCell* ptr2 = (PCMDXCalcCell*)((ulong)(nint)in_pStmt + 208uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr2) != null)
			{
				m_Cond = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr2), in_pParser);
			}
			m_PassDepth = *(int*)((ulong)(nint)in_pStmt + 232uL);
			m_PassNumber = *(int*)((ulong)(nint)in_pStmt + 236uL);
			PCMDXCalcCell* ptr3 = (PCMDXCalcCell*)((ulong)(nint)in_pStmt + 216uL);
			ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr3)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr3));
			m_Name = new string((char*)value);
			PCMDXCalcCell* ptr4 = (PCMDXCalcCell*)((ulong)(nint)in_pStmt + 224uL);
			ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr4)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr4));
			m_Description = new string((char*)value2);
			bool fDisabled = ((*(bool*)((ulong)(nint)in_pStmt + 240uL)) ? true : false);
			m_fDisabled = fDisabled;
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
		MdxCodeExpression cond = m_Cond;
		int num = (((cond != null && cond.IsModified()) || base.IsModified()) ? 1 : 0);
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
		string noun = base.Noun;
		if (!string.IsNullOrEmpty(noun))
		{
			in_pStringBuilder.Append(noun);
			in_pStringBuilder.Append(MdxCodeObject.strDot);
		}
		in_pStringBuilder.Append(m_Name);
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040MEEPNNGN_0040_003F_0024AA_003F5_003F_0024AAF_003F_0024AAO_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024CI_003F_0024AA_003F_0024AA_0040)));
		ArrayList subcube = m_Subcube;
		if (subcube == null)
		{
			throw new ApplicationException();
		}
		int num = 0;
		int count = subcube.Count;
		if (0 < count)
		{
			do
			{
				(m_Subcube[num] as MdxCodeExpression).GenerateTo(in_pStringBuilder);
				int num2 = num + 1;
				if (num2 < count)
				{
					in_pStringBuilder.Append(MdxCodeObject.strComma);
				}
				num = num2;
			}
			while (num < count);
		}
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15FDHLJNCF_0040_003F_0024AA_003F_0024CJ_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19JMDHIDEN_0040_003F_0024AA_003F5_003F_0024AAA_003F_0024AAS_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		base.GenerateTo(in_pStringBuilder);
		if (m_Cond != null)
		{
			int length = in_pStringBuilder.Length;
			m_Cond.GenerateTo(in_pStringBuilder);
			if (in_pStringBuilder.Length - length > 0)
			{
				in_pStringBuilder.Insert(length, new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BO_0040HDACGKCJ_0040_003F_0024AA_003F5_003F_0024AAC_003F_0024AAO_003F_0024AAN_003F_0024AAD_003F_0024AAI_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			}
		}
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BO_0040EONDAHPN_0040_003F_0024AA_003F0_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAD_003F_0024AAI_003F_0024AAS_003F_0024AAA_003F_0024AAB_003F_0024AAL_003F_0024AAE_003F_0024AAD_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		ushort* value = (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_fDisabled ? ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY04_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_19ELAAHEEL_0040_003F_0024AAT_003F_0024AAR_003F_0024AAU_003F_0024AAE_003F_0024AA_003F_0024AA_0040) : ref System.Runtime.CompilerServices.Unsafe.As<_0024ArrayType_0024_0024_0024BY05_0024_0024CBG, _003F>(ref global::_003CModule_003E._003F_003F_C_0040_1M_0040HCOOECOK_0040_003F_0024AAF_003F_0024AAA_003F_0024AAL_003F_0024AAS_003F_0024AAE_003F_0024AA_003F_0024AA_0040));
		in_pStringBuilder.Append(new string((char*)value));
		if (!string.IsNullOrEmpty(m_Description))
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CG_0040HEBGFPO_0040_003F_0024AA_003F0_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAD_003F_0024AAE_003F_0024AAS_003F_0024AAC_003F_0024AAR_003F_0024AAI_003F_0024AAP_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_Description);
		}
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DM_0040FEFFNAJC_0040_003F_0024AA_003F0_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAC_003F_0024AAA_003F_0024AAL_003F_0024AAC_003F_0024AAU_003F_0024AAL_003F_0024AAA_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA__003F_0024AAP_003F_0024AAA_003F_0024AAS_003F_0024AAS_003F_0024AA__003F_0024AAN_003F_0024AAU_003F_0024AAM_003F_0024AAB_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		in_pStringBuilder.Append(string.Format(args: new object[1] { m_PassNumber }, provider: CultureInfo.InvariantCulture, format: new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17PGMINCLM_0040_003F_0024AA_003F_0024HL_003F_0024AA0_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024AA_0040))));
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DK_0040GMPIEEJI_0040_003F_0024AA_003F0_003F_0024AA_003F6_003F_0024AA_003F5_003F_0024AAC_003F_0024AAA_003F_0024AAL_003F_0024AAC_003F_0024AAU_003F_0024AAL_003F_0024AAA_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA__003F_0024AAP_003F_0024AAA_003F_0024AAS_003F_0024AAS_003F_0024AA__003F_0024AAD_003F_0024AAE_003F_0024AAP_003F_0024AAT_003F_0024AAH_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		in_pStringBuilder.Append(string.Format(args: new object[1] { m_PassDepth }, provider: CultureInfo.InvariantCulture, format: new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_17PGMINCLM_0040_003F_0024AA_003F_0024HL_003F_0024AA0_003F_0024AA_003F_0024HN_003F_0024AA_003F_0024AA_0040))));
		in_pStringBuilder.Append(GetComment());
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
