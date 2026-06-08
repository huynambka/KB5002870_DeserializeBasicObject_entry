using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.AnalysisServices.Dax.ExtensionInterfaces;

namespace Microsoft.AnalysisServices.Dax.Extensions;

public class PCRowSchemaColumn : IReadOnlyColumn
{
	protected string m_mspName;

	protected DbType m_mspDataType;

	protected bool m_fNameSet;

	protected bool m_fDataTypeSet;

	protected unsafe XLRowSchemaColumn* m_rRowSchemaColumn;

	public unsafe XLRowSchemaColumn* RowSchemaColumn => m_rRowSchemaColumn;

	public unsafe override DbType DataType
	{
		get
		{
			if (!m_fDataTypeSet)
			{
				DbType mspDataType;
				switch (global::_003CModule_003E._003FDataType_0040XLRowSchemaColumn_0040_0040_0024_0024FQEBA_003FAW4XL_ExtensionType_0040_0040XZ(m_rRowSchemaColumn))
				{
				case 8:
					mspDataType = DbType.String;
					goto IL_0095;
				case 23:
					mspDataType = DbType.Object;
					goto IL_0095;
				case 11:
					mspDataType = DbType.Boolean;
					goto IL_0095;
				case 7:
					mspDataType = DbType.DateTime;
					goto IL_0095;
				case 5:
					mspDataType = DbType.Double;
					goto IL_0095;
				case 20:
					mspDataType = DbType.Int64;
					goto IL_0095;
				case 6:
					mspDataType = DbType.Currency;
					goto IL_0095;
				case 25:
					mspDataType = DbType.Object;
					goto IL_0095;
				default:
					{
						global::_003CModule_003E.PFSetInternalErrorInfo((ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1JC_0040LFPLEFF_0040_003F_0024AAf_003F_0024AA_003F3_003F_0024AA_003F2_003F_0024AA__003F_0024AAw_003F_0024AAr_003F_0024AAk_003F_0024AA_003F2_003F_0024AA1_003F_0024AA_003F2_003F_0024AAs_003F_0024AAr_003F_0024AAc_003F_0024AA_003F2_003F_0024AAs_003F_0024AAq_003F_0024AAl_003F_0024AA_003F2_003F_0024AAp_003F_0024AAi_003F_0024AAc_003F_0024AAa_003F_0024AAs_003F_0024AAs_003F_0024AAo_003F_0024AA_003F2_003F_0024AAe_003F_0024AAn_003F_0024AAg_003F_0024AAi_003F_0024AAn_003F_0024AAe_0040), 238, (ushort*)System.Runtime.CompilerServices.Unsafe.AsPointer(ref global::_003CModule_003E._003F_003F_C_0040_1DG_0040HEPIIDKL_0040_003F_0024AAE_003F_0024AAx_003F_0024AAt_003F_0024AAe_003F_0024AAn_003F_0024AAs_003F_0024AAi_003F_0024AAo_003F_0024AAn_003F_0024AAP_003F_0024AAa_003F_0024AAr_003F_0024AAa_003F_0024AAm_003F_0024AAT_003F_0024AAy_003F_0024AAp_003F_0024AAe_003F_0024AAT_003F_0024AAo_003F_0024AAD_003F_0024AAb_003F_0024AAT_003F_0024AAy_003F_0024AAp_003F_0024AAe_003F_0024AA_003F_0024AA_0040));
						break;
					}
					IL_0095:
					m_mspDataType = mspDataType;
					m_fDataTypeSet = true;
					break;
				}
			}
			return m_mspDataType;
		}
	}

	public unsafe override string Name
	{
		get
		{
			if (!m_fNameSet)
			{
				m_mspName = new string((char*)global::_003CModule_003E.PFBaseString_002EGetData((PFBaseString*)global::_003CModule_003E.XLRowSchemaColumn_002EAlias(m_rRowSchemaColumn)));
				m_fNameSet = true;
			}
			return m_mspName;
		}
	}

	public unsafe PCRowSchemaColumn(XLRowSchemaColumn* in_rRowSchemaCol)
	{
		m_fNameSet = false;
		m_fDataTypeSet = false;
		m_rRowSchemaColumn = in_rRowSchemaCol;
	}

	public unsafe override object Clone()
	{
		return new PCRowSchemaColumn(m_rRowSchemaColumn);
	}
}
