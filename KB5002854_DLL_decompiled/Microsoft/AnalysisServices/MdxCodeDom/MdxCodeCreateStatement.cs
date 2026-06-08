using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.AnalysisServices.MdxCodeDom;

internal class MdxCodeCreateStatement : MdxCodeStatement
{
	protected ArrayList m_rgMeasure;

	protected ArrayList m_rgMember;

	protected ArrayList m_rgSet;

	protected ArrayList m_rgCell;

	protected ArrayList m_rgKPIs;

	public ArrayList KPIs
	{
		get
		{
			ArrayList rgKPIs = m_rgKPIs;
			return (rgKPIs == null) ? (m_rgKPIs = new ArrayList()) : rgKPIs;
		}
		set
		{
			m_rgKPIs = value;
			m_fIsModified = true;
		}
	}

	public ArrayList Cells
	{
		get
		{
			ArrayList rgCell = m_rgCell;
			return (rgCell == null) ? (m_rgCell = new ArrayList()) : rgCell;
		}
		set
		{
			m_rgCell = value;
			m_fIsModified = true;
		}
	}

	public ArrayList Sets
	{
		get
		{
			ArrayList rgSet = m_rgSet;
			return (rgSet == null) ? (m_rgSet = new ArrayList()) : rgSet;
		}
		set
		{
			m_rgSet = value;
			m_fIsModified = true;
		}
	}

	public ArrayList Measures
	{
		get
		{
			ArrayList rgMeasure = m_rgMeasure;
			return (rgMeasure == null) ? (m_rgMeasure = new ArrayList()) : rgMeasure;
		}
		set
		{
			m_rgMeasure = value;
			m_fIsModified = true;
		}
	}

	public ArrayList Members
	{
		get
		{
			ArrayList rgMember = m_rgMember;
			return (rgMember == null) ? (m_rgMember = new ArrayList()) : rgMember;
		}
		set
		{
			m_rgMember = value;
			m_fIsModified = true;
		}
	}

	public MdxCodeCreateStatement()
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
	public unsafe MdxCodeCreateStatement(PCMDXWithOrAlter* in_pStmt, MdxCodeParser in_pParser)
		: base((PCASTDMLNode*)in_pStmt, in_pParser)
	{
		//IL_006b: Expected I, but got I8
		try
		{
			m_rgMeasure = new ArrayList();
			m_rgMember = new ArrayList();
			m_rgSet = new ArrayList();
			m_rgCell = new ArrayList();
			m_rgKPIs = new ArrayList();
			int num = (int)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatementsCount(in_pStmt);
			if (0 >= num)
			{
				return;
			}
			long num2 = 0L;
			int num3 = num;
			do
			{
				PCDMLNoun* intPtr = global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2);
				switch (((delegate* unmanaged[Cdecl, Cdecl]<IntPtr, int>)(*(ulong*)(*(long*)intPtr + 456)))((nint)intPtr))
				{
				case 240:
					m_rgCell.Add(new MdxCodeCalculatedCell((PCMDXCalcCell*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2), in_pParser));
					break;
				case 239:
					if (global::_003CModule_003E.PCMDXCalcMember_002EActsAsXLMeasure((PCMDXCalcMember*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2)))
					{
						m_rgMeasure.Add(new MdxCodeCalculatedMeasure((PCMDXCalcMember*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2), in_pParser));
					}
					else
					{
						m_rgMember.Add(new MdxCodeCalculatedMember((PCMDXCalcMember*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2), in_pParser));
					}
					break;
				case 238:
					m_rgSet.Add(new MdxCodeCalculatedSet((PCMDXCalcSet*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2), in_pParser));
					break;
				case 124:
					m_rgKPIs.Add(new MdxCodeScriptKPI((PCMDXKPI*)global::_003CModule_003E.PCMDXWithOrAlter_002EGetStatement(in_pStmt, num2), in_pParser));
					break;
				}
				num2++;
				num3 += -1;
			}
			while (num3 != 0);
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
		m_fIsModified = true;
		ArrayList rgMeasure = m_rgMeasure;
		if (rgMeasure != null && rgMeasure.Count > 0)
		{
			int num = 0;
			int count = m_rgMeasure.Count;
			if (0 < count)
			{
				do
				{
					if (!(m_rgMeasure[num] as MdxCodeCalculatedMeasure).IsModified())
					{
						num++;
						continue;
					}
					return true;
				}
				while (num < count);
			}
		}
		ArrayList rgMember = m_rgMember;
		if (rgMember != null && rgMember.Count > 0)
		{
			int num2 = 0;
			int count2 = m_rgMember.Count;
			if (0 < count2)
			{
				do
				{
					if (!(m_rgMember[num2] as MdxCodeCalculatedMember).IsModified())
					{
						num2++;
						continue;
					}
					return true;
				}
				while (num2 < count2);
			}
		}
		ArrayList rgSet = m_rgSet;
		if (rgSet != null && rgSet.Count > 0)
		{
			int num3 = 0;
			int count3 = m_rgSet.Count;
			if (0 < count3)
			{
				do
				{
					if (!(m_rgSet[num3] as MdxCodeCalculatedSet).IsModified())
					{
						num3++;
						continue;
					}
					return true;
				}
				while (num3 < count3);
			}
		}
		ArrayList rgCell = m_rgCell;
		if (rgCell != null && rgCell.Count > 0)
		{
			int num4 = 0;
			int count4 = m_rgCell.Count;
			if (0 < count4)
			{
				do
				{
					if (!(m_rgCell[num4] as MdxCodeCalculatedCell).IsModified())
					{
						num4++;
						continue;
					}
					return true;
				}
				while (num4 < count4);
			}
		}
		ArrayList rgKPIs = m_rgKPIs;
		if (rgKPIs != null && rgKPIs.Count > 0)
		{
			int num5 = 0;
			int count5 = m_rgKPIs.Count;
			if (0 < count5)
			{
				do
				{
					if (!(m_rgKPIs[num5] as MdxCodeScriptKPI).IsModified())
					{
						num5++;
						continue;
					}
					return true;
				}
				while (num5 < count5);
			}
		}
		m_fIsModified = false;
		return false;
	}

	internal unsafe override void GenerateTo(StringBuilder in_pStringBuilder)
	{
		if (!IsModified())
		{
			in_pStringBuilder.Append(Text);
			return;
		}
		in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040CFOEJMDB_0040_003F_0024AAC_003F_0024AAR_003F_0024AAE_003F_0024AAA_003F_0024AAT_003F_0024AAE_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
		ArrayList rgMeasure = m_rgMeasure;
		if (rgMeasure != null && rgMeasure.Count > 0)
		{
			string value = new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BC_0040KFCPLHPI_0040_003F_0024AAM_003F_0024AAE_003F_0024AAA_003F_0024AAS_003F_0024AAU_003F_0024AAR_003F_0024AAE_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040));
			int num = 0;
			int count = m_rgMeasure.Count;
			if (0 < count)
			{
				do
				{
					in_pStringBuilder.Append(value);
					(m_rgMeasure[num] as MdxCodeCalculatedMeasure).GenerateTo(in_pStringBuilder);
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13LBAGMAIH_0040_003F_0024AA_003F6_003F_0024AA_003F_0024AA_0040)));
					num++;
				}
				while (num < count);
			}
		}
		ArrayList rgMember = m_rgMember;
		if (rgMember != null)
		{
			int num2 = 0;
			int count2 = rgMember.Count;
			if (0 < count2)
			{
				do
				{
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1BA_0040EFOADCFN_0040_003F_0024AAM_003F_0024AAE_003F_0024AAM_003F_0024AAB_003F_0024AAE_003F_0024AAR_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
					(m_rgMember[num2] as MdxCodeCalculatedMember).GenerateTo(in_pStringBuilder);
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
					num2++;
				}
				while (num2 < count2);
			}
		}
		ArrayList rgSet = m_rgSet;
		if (rgSet != null)
		{
			int num3 = 0;
			int count3 = rgSet.Count;
			if (0 < count3)
			{
				do
				{
					(m_rgSet[num3] as MdxCodeCalculatedSet).GenerateTo(in_pStringBuilder);
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
					num3++;
				}
				while (num3 < count3);
			}
		}
		ArrayList rgCell = m_rgCell;
		if (rgCell != null)
		{
			int num4 = 0;
			int count4 = rgCell.Count;
			if (0 < count4)
			{
				do
				{
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1CE_0040NLNFNLFE_0040_003F_0024AAC_003F_0024AAE_003F_0024AAL_003F_0024AAL_003F_0024AA_003F5_003F_0024AAC_003F_0024AAA_003F_0024AAL_003F_0024AAC_003F_0024AAU_003F_0024AAL_003F_0024AAA_003F_0024AAT_003F_0024AAI_003F_0024AAO_003F_0024AAN_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
					(m_rgCell[num4] as MdxCodeCalculatedCell).GenerateTo(in_pStringBuilder);
					in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
					num4++;
				}
				while (num4 < count4);
			}
		}
		ArrayList rgKPIs = m_rgKPIs;
		if (rgKPIs == null)
		{
			return;
		}
		int num5 = 0;
		int count5 = rgKPIs.Count;
		if (0 < count5)
		{
			do
			{
				(m_rgKPIs[num5] as MdxCodeScriptKPI).GenerateTo(in_pStringBuilder);
				in_pStringBuilder.Append(new string((char*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_13HOIJIPNN_0040_003F_0024AA_003F5_003F_0024AA_003F_0024AA_0040)));
				num5++;
			}
			while (num5 < count5);
		}
	}

	public new void _007Bdtor_007D()
	{
		GC.SuppressFinalize(this);
		Finalize();
	}
}
