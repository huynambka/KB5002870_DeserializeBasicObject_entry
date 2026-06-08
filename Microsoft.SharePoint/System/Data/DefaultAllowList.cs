using System;
using System.Data.SqlTypes;
using System.Drawing;

namespace System.Data
{
	// Token: 0x02000006 RID: 6
	internal static class DefaultAllowList
	{
		// Token: 0x04000004 RID: 4
		internal static Type[] Members = new Type[]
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
}
