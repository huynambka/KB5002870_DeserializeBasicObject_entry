using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeScriptKPI : MdxCodeNoun
{
	protected string m_Name;

	protected string m_StatusGraphic;

	protected string m_TrendGraphic;

	protected string m_ParentKPI;

	protected string m_Caption;

	protected string m_DisplayFolder;

	protected string m_AMG;

	protected MdxCodeExpression m_Expression;

	protected MdxCodeExpression m_Goal;

	protected MdxCodeExpression m_Status;

	protected MdxCodeExpression m_Trend;

	protected MdxCodeExpression m_Weight;

	protected MdxCodeExpression m_CurrentTimeMember;

	public MdxCodeExpression CurrentTimeMember
	{
		get
		{
			return m_CurrentTimeMember;
		}
		set
		{
			m_CurrentTimeMember = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Weight
	{
		get
		{
			return m_Weight;
		}
		set
		{
			m_Weight = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Trend
	{
		get
		{
			return m_Trend;
		}
		set
		{
			m_Trend = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			m_Status = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeExpression Goal
	{
		get
		{
			return m_Goal;
		}
		set
		{
			m_Goal = value;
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

	public string AssociatedMeasureGroup
	{
		get
		{
			return m_AMG;
		}
		set
		{
			m_AMG = value;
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

	public string Caption
	{
		get
		{
			return m_Caption;
		}
		set
		{
			m_Caption = value;
			m_fIsModified = true;
		}
	}

	public string ParentKPI
	{
		get
		{
			return m_ParentKPI;
		}
		set
		{
			m_ParentKPI = value;
			m_fIsModified = true;
		}
	}

	public string TrendGraphic
	{
		get
		{
			return m_TrendGraphic;
		}
		set
		{
			m_TrendGraphic = value;
			m_fIsModified = true;
		}
	}

	public string StatusGraphic
	{
		get
		{
			return m_StatusGraphic;
		}
		set
		{
			m_StatusGraphic = value;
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
	public MdxCodeScriptKPI()
	{
		try
		{
			m_Expression = null;
			m_Goal = null;
			m_Status = null;
			m_Trend = null;
			m_Weight = null;
			m_CurrentTimeMember = null;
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
	public unsafe MdxCodeScriptKPI(PCMDXKPI* in_pStmt, MdxCodeParser in_pParser)
		: base((PCDMLNoun*)in_pStmt, in_pParser)
	{
		//IL_0013: Expected I, but got I8
		//IL_0074: Expected I, but got I8
		//IL_0097: Expected I, but got I8
		//IL_00bd: Expected I, but got I8
		//IL_00e3: Expected I, but got I8
		//IL_0109: Expected I, but got I8
		//IL_012f: Expected I, but got I8
		//IL_0171: Expected I, but got I8
		//IL_01a5: Expected I, but got I8
		//IL_01d9: Expected I, but got I8
		//IL_020d: Expected I, but got I8
		//IL_0240: Expected I, but got I8
		//IL_026e: Expected I, but got I8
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
			PCMDXKPI* ptr = (PCMDXKPI*)((ulong)(nint)in_pStmt + 112uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr) != null)
			{
				m_Expression = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr), in_pParser);
			}
			PCMDXKPI* ptr2 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 120uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr2) != null)
			{
				m_Goal = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr2), in_pParser);
			}
			PCMDXKPI* ptr3 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 128uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr3) != null)
			{
				m_Status = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr3), in_pParser);
			}
			PCMDXKPI* ptr4 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 144uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr4) != null)
			{
				m_Trend = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr4), in_pParser);
			}
			PCMDXKPI* ptr5 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 160uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr5) != null)
			{
				m_Weight = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr5), in_pParser);
			}
			PCMDXKPI* ptr6 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 168uL);
			if (global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr6) != null)
			{
				m_CurrentTimeMember = new MdxCodeExpression(global::_003CModule_003E.PCAutoPtr_003CPCFormula_003E_002E_002EPEAVPCFormula_0040_0040((PCAutoPtr_003CPCFormula_003E*)ptr6), in_pParser);
			}
			m_strComment = MdxCodeObject.ParseComment(m_Parser.ScriptText, base.EndOffset);
			PCMDXKPI* ptr7 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 136uL);
			ushort* value = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr7)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr7));
			m_StatusGraphic = new string((char*)value);
			PCMDXKPI* ptr8 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 152uL);
			ushort* value2 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr8)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr8));
			m_TrendGraphic = new string((char*)value2);
			PCMDXKPI* ptr9 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 176uL);
			ushort* value3 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr9)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr9));
			m_ParentKPI = new string((char*)value3);
			PCMDXKPI* ptr10 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 184uL);
			ushort* value4 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr10)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr10));
			m_Caption = new string((char*)value4);
			PCMDXKPI* ptr11 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 192uL);
			ushort* value5 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr11)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr11));
			m_DisplayFolder = new string((char*)value5);
			PCMDXKPI* ptr12 = (PCMDXKPI*)((ulong)(nint)in_pStmt + 200uL);
			ushort* value6 = (ushort*)((0L == (nint)global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr12)) ? System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_11LOCGONAA_0040_003F_0024AA_003F_0024AA_0040) : global::_003CModule_003E.PFBaseString_002E_002EPEBG((PFBaseString*)ptr12));
			m_AMG = new string((char*)value6);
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
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_19KHGMGMIC_0040_003F_0024AAK_003F_0024AAP_003F_0024AAI_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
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
		if (m_Goal != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BE_0040GOOMDJIA_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAG_003F_0024AAO_003F_0024AAA_003F_0024AAL_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			m_Goal.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		if (m_Status != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040NNIHKMKB_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAS_003F_0024AAT_003F_0024AAA_003F_0024AAT_003F_0024AAU_003F_0024AAS_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			m_Status.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string statusGraphic = m_StatusGraphic;
		if (statusGraphic != null && statusGraphic.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CK_0040NPNIANAA_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAS_003F_0024AAT_003F_0024AAA_003F_0024AAT_003F_0024AAU_003F_0024AAS_003F_0024AA__003F_0024AAG_003F_0024AAR_003F_0024AAA_003F_0024AAP_003F_0024AAH_003F_0024AAI_003F_0024AAC_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_StatusGraphic);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		if (m_Trend != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BG_0040JKJBKMBN_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAT_003F_0024AAR_003F_0024AAE_003F_0024AAN_003F_0024AAD_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			m_Trend.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string trendGraphic = m_TrendGraphic;
		if (trendGraphic != null && trendGraphic.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CI_0040PKODFFLO_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAT_003F_0024AAR_003F_0024AAE_003F_0024AAN_003F_0024AAD_003F_0024AA__003F_0024AAG_003F_0024AAR_003F_0024AAA_003F_0024AAP_003F_0024AAH_003F_0024AAI_003F_0024AAC_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_TrendGraphic);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		if (m_Weight != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BI_0040ELDANMJC_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAW_003F_0024AAE_003F_0024AAI_003F_0024AAG_003F_0024AAH_003F_0024AAT_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			m_Weight.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		if (m_CurrentTimeMember != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DC_0040NDMGNCLM_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAC_003F_0024AAU_003F_0024AAR_003F_0024AAR_003F_0024AAE_003F_0024AAN_003F_0024AAT_003F_0024AA__003F_0024AAT_003F_0024AAI_003F_0024AAM_003F_0024AAE_003F_0024AA__003F_0024AAM_003F_0024AAE_003F_0024AAM_003F_0024AAB_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
			CurrentTimeMember.GenerateTo(in_pStringBuilder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		if (m_ParentKPI != null)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CC_0040HOCGMLMM_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAP_003F_0024AAA_003F_0024AAR_003F_0024AAE_003F_0024AAN_003F_0024AAT_003F_0024AA__003F_0024AAK_003F_0024AAP_003F_0024AAI_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_ParentKPI);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string caption = m_Caption;
		if (caption != null && caption.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BM_0040HCCHGLEM_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAC_003F_0024AAA_003F_0024AAP_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_Caption);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string displayFolder = m_DisplayFolder;
		if (displayFolder != null && displayFolder.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CK_0040GHCDNNEF_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAD_003F_0024AAI_003F_0024AAS_003F_0024AAP_003F_0024AAL_003F_0024AAA_003F_0024AAY_003F_0024AA__003F_0024AAF_003F_0024AAO_003F_0024AAL_003F_0024AAD_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_DisplayFolder);
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_15PEKGMEOM_0040_003F_0024AA_003F8_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		}
		string aMG = m_AMG;
		if (aMG != null && aMG.Length != 0)
		{
			in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DO_0040NIBAIEGE_0040_003F_0024AA_003F0_003F_0024AA_003F5_003F_0024AAA_003F_0024AAS_003F_0024AAS_003F_0024AAO_003F_0024AAC_003F_0024AAI_003F_0024AAA_003F_0024AAT_003F_0024AAE_003F_0024AAD_003F_0024AA__003F_0024AAM_003F_0024AAE_003F_0024AAA_003F_0024AAS_003F_0024AAU_003F_0024AAR_003F_0024AAE_003F_0024AA__003F_0024AAG_003F_0024AAR_003F_0024AAO_003F_0024AAU_003F_0024AAP_003F_0024AA_003F5_003F_0024AA_003F_0024DN_003F_0024AA_003F5_003F_0024AA_003F8_003F_0024AA_003F_0024AA_0040)));
			in_pStringBuilder.Append(m_AMG);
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
