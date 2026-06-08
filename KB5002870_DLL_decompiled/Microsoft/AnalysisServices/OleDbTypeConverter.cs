using System;
using System.Data.OleDb;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("85F0C29A-57F5-4866-8D61-3606BAEC8673")]
public static class OleDbTypeConverter
{
	public static Type Convert(OleDbType oleDbType)
	{
		return oleDbType switch
		{
			OleDbType.BigInt => typeof(long), 
			OleDbType.Binary => typeof(byte[]), 
			OleDbType.Boolean => typeof(bool), 
			OleDbType.BSTR => typeof(string), 
			OleDbType.Char => typeof(string), 
			OleDbType.Currency => typeof(decimal), 
			OleDbType.Date => typeof(DateTime), 
			OleDbType.DBDate => typeof(DateTime), 
			OleDbType.DBTime => typeof(TimeSpan), 
			OleDbType.DBTimeStamp => typeof(DateTime), 
			OleDbType.Decimal => typeof(decimal), 
			OleDbType.Double => typeof(double), 
			OleDbType.Error => typeof(Exception), 
			OleDbType.Filetime => typeof(DateTime), 
			OleDbType.Guid => typeof(Guid), 
			OleDbType.IDispatch => typeof(object), 
			OleDbType.Integer => typeof(int), 
			OleDbType.IUnknown => typeof(object), 
			OleDbType.LongVarBinary => typeof(byte[]), 
			OleDbType.LongVarChar => typeof(string), 
			OleDbType.LongVarWChar => typeof(string), 
			OleDbType.Numeric => typeof(decimal), 
			OleDbType.PropVariant => typeof(object), 
			OleDbType.Single => typeof(float), 
			OleDbType.SmallInt => typeof(short), 
			OleDbType.TinyInt => typeof(sbyte), 
			OleDbType.UnsignedBigInt => typeof(ulong), 
			OleDbType.UnsignedInt => typeof(uint), 
			OleDbType.UnsignedSmallInt => typeof(ushort), 
			OleDbType.UnsignedTinyInt => typeof(byte), 
			OleDbType.VarBinary => typeof(byte[]), 
			OleDbType.VarChar => typeof(string), 
			OleDbType.Variant => typeof(object), 
			OleDbType.VarNumeric => typeof(decimal), 
			OleDbType.VarWChar => typeof(string), 
			OleDbType.WChar => typeof(string), 
			_ => null, 
		};
	}

	public static OleDbType GetRestrictedOleDbType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (type == typeof(byte[]))
		{
			return OleDbType.Binary;
		}
		if (type == typeof(bool))
		{
			return OleDbType.Boolean;
		}
		if (type == typeof(string))
		{
			return OleDbType.WChar;
		}
		if (type == typeof(DateTime))
		{
			return OleDbType.Date;
		}
		if (type == typeof(decimal))
		{
			return OleDbType.Double;
		}
		if (type == typeof(double))
		{
			return OleDbType.Double;
		}
		if (type == typeof(Guid))
		{
			return OleDbType.WChar;
		}
		if (type == typeof(object))
		{
			return OleDbType.WChar;
		}
		if (type == typeof(sbyte))
		{
			return OleDbType.TinyInt;
		}
		if (type == typeof(short))
		{
			return OleDbType.SmallInt;
		}
		if (type == typeof(int))
		{
			return OleDbType.Integer;
		}
		if (type == typeof(long))
		{
			return OleDbType.BigInt;
		}
		if (type == typeof(byte))
		{
			return OleDbType.UnsignedTinyInt;
		}
		if (type == typeof(ushort))
		{
			return OleDbType.UnsignedSmallInt;
		}
		if (type == typeof(uint))
		{
			return OleDbType.UnsignedInt;
		}
		if (type == typeof(ulong))
		{
			return OleDbType.UnsignedBigInt;
		}
		if (type == typeof(float))
		{
			return OleDbType.Single;
		}
		if (type == typeof(TimeSpan))
		{
			return OleDbType.WChar;
		}
		if (type == typeof(DateTimeOffset))
		{
			return OleDbType.Date;
		}
		throw new ArgumentOutOfRangeException("type", type, SR.SystemTypeHasNoRestrictedOleDbTypeEquivalent(type.Name));
	}
}
