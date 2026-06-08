using System;
using System.Data.OleDb;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DatabaseModelUtil
{
	internal static ImpersonationMode ConvertImpersonationMode(ImpersonationMode impMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if ((int)impMode == 0)
		{
			return (ImpersonationMode)1;
		}
		if ((int)impMode == 4)
		{
			return (ImpersonationMode)2;
		}
		if ((int)impMode == 2)
		{
			return (ImpersonationMode)3;
		}
		if ((int)impMode == 3)
		{
			return (ImpersonationMode)4;
		}
		if ((int)impMode == 1)
		{
			return (ImpersonationMode)5;
		}
		if ((int)impMode == 5)
		{
			return (ImpersonationMode)6;
		}
		throw new InvalidOperationException("Unknown ImpersonationMode!");
	}

	internal static ImpersonationMode ConvertImpersonationMode(ImpersonationMode impMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		return (ImpersonationMode)((impMode - 1) switch
		{
			0 => 0, 
			1 => 4, 
			2 => 2, 
			3 => 3, 
			4 => 1, 
			5 => 5, 
			_ => throw new InvalidOperationException("Unknown ImpersonationMode!"), 
		});
	}

	internal static OleDbType ConvertToOleDbType(DataType dataType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected I4, but got Unknown
		switch (dataType - 1)
		{
		default:
			switch (dataType - 17)
			{
			case 0:
				return OleDbType.Binary;
			case 2:
				return OleDbType.Empty;
			}
			break;
		case 5:
			return OleDbType.BigInt;
		case 10:
			return OleDbType.Boolean;
		case 9:
			return OleDbType.Currency;
		case 8:
			return OleDbType.Date;
		case 7:
			return OleDbType.Double;
		case 1:
			return OleDbType.WChar;
		case 0:
			return OleDbType.Empty;
		case 2:
		case 3:
		case 4:
		case 6:
			break;
		}
		throw new InvalidOperationException("Invalid data type");
	}

	internal static DataType ConvertToDataType(OleDbType oledbType)
	{
		switch (oledbType)
		{
		case OleDbType.SmallInt:
		case OleDbType.Integer:
		case OleDbType.TinyInt:
		case OleDbType.UnsignedTinyInt:
		case OleDbType.UnsignedSmallInt:
		case OleDbType.UnsignedInt:
		case OleDbType.BigInt:
		case OleDbType.UnsignedBigInt:
			return (DataType)6;
		case OleDbType.Binary:
			return (DataType)17;
		case OleDbType.Boolean:
			return (DataType)11;
		case OleDbType.Currency:
			return (DataType)10;
		case OleDbType.Date:
		case OleDbType.DBTime:
			return (DataType)9;
		case OleDbType.Single:
		case OleDbType.Double:
			return (DataType)8;
		case OleDbType.Guid:
		case OleDbType.WChar:
			return (DataType)2;
		default:
			throw new TabularNotSupportedException("Invalid data type");
		}
	}

	internal static RefreshType ConvertToRefreshType(ProcessType processType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		return (RefreshType)((int)processType switch
		{
			0 => 1, 
			4 => 4, 
			6 => 2, 
			10 => 3, 
			5 => 5, 
			1 => 7, 
			11 => 8, 
			_ => throw new InvalidOperationException("Invalid process type!!!"), 
		});
	}
}
