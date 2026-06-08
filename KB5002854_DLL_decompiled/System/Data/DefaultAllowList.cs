using System.Data.SqlTypes;
using System.Drawing;

namespace System.Data;

internal static class DefaultAllowList
{
	internal static Type[] Members = new Type[42]
	{
		typeof(bool),
		typeof(char),
		typeof(sbyte),
		typeof(byte),
		typeof(short),
		typeof(ushort),
		typeof(int),
		typeof(uint),
		typeof(long),
		typeof(ulong),
		typeof(float),
		typeof(double),
		typeof(decimal),
		typeof(DateTime),
		typeof(DateTimeOffset),
		typeof(TimeSpan),
		typeof(string),
		typeof(Guid),
		typeof(SqlBinary),
		typeof(SqlBoolean),
		typeof(SqlByte),
		typeof(SqlBytes),
		typeof(SqlChars),
		typeof(SqlDateTime),
		typeof(SqlDecimal),
		typeof(SqlDouble),
		typeof(SqlGuid),
		typeof(SqlInt16),
		typeof(SqlInt32),
		typeof(SqlInt64),
		typeof(SqlMoney),
		typeof(SqlSingle),
		typeof(SqlString),
		typeof(object),
		typeof(Uri),
		typeof(Color),
		typeof(Point),
		typeof(PointF),
		typeof(Rectangle),
		typeof(RectangleF),
		typeof(Size),
		typeof(SizeF)
	};
}
