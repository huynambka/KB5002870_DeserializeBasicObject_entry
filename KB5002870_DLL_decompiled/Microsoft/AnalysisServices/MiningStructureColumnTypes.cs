using System.Data.OleDb;

namespace Microsoft.AnalysisServices;

public static class MiningStructureColumnTypes
{
	public const string Text = "Text";

	public const string Long = "Long";

	public const string Boolean = "Boolean";

	public const string Double = "Double";

	public const string Date = "Date";

	public const string Binary = "Binary";

	public static string[] AllTypes => new string[6] { "Text", "Long", "Boolean", "Double", "Date", "Binary" };

	public static string GetColumnType(OleDbType oleDbType)
	{
		return oleDbType switch
		{
			OleDbType.BigInt => "Long", 
			OleDbType.Binary => "Binary", 
			OleDbType.Boolean => "Boolean", 
			OleDbType.BSTR => "Text", 
			OleDbType.Char => "Text", 
			OleDbType.Currency => "Double", 
			OleDbType.Date => "Date", 
			OleDbType.DBDate => "Date", 
			OleDbType.DBTime => "Date", 
			OleDbType.DBTimeStamp => "Date", 
			OleDbType.Decimal => "Double", 
			OleDbType.Double => "Double", 
			OleDbType.Empty => "Text", 
			OleDbType.Error => "Text", 
			OleDbType.Filetime => "Date", 
			OleDbType.Guid => "Text", 
			OleDbType.IDispatch => "Text", 
			OleDbType.Integer => "Long", 
			OleDbType.IUnknown => "Text", 
			OleDbType.LongVarBinary => "Binary", 
			OleDbType.LongVarChar => "Text", 
			OleDbType.LongVarWChar => "Text", 
			OleDbType.Numeric => "Double", 
			OleDbType.PropVariant => "Text", 
			OleDbType.Single => "Double", 
			OleDbType.SmallInt => "Long", 
			OleDbType.TinyInt => "Long", 
			OleDbType.UnsignedBigInt => "Long", 
			OleDbType.UnsignedInt => "Long", 
			OleDbType.UnsignedSmallInt => "Long", 
			OleDbType.UnsignedTinyInt => "Long", 
			OleDbType.VarBinary => "Binary", 
			OleDbType.VarChar => "Text", 
			OleDbType.Variant => "Text", 
			OleDbType.VarNumeric => "Double", 
			OleDbType.VarWChar => "Text", 
			OleDbType.WChar => "Text", 
			_ => "Text", 
		};
	}

	public static OleDbType GetOleDbType(string miningStructureColumnType)
	{
		return miningStructureColumnType switch
		{
			"Text" => OleDbType.WChar, 
			"Long" => OleDbType.Integer, 
			"Boolean" => OleDbType.Boolean, 
			"Double" => OleDbType.Double, 
			"Date" => OleDbType.Date, 
			"Binary" => OleDbType.Binary, 
			_ => OleDbType.Error, 
		};
	}
}
