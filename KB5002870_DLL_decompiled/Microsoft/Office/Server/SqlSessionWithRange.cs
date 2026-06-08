using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server;

internal class SqlSessionWithRange
{
	public SqlSession SqlSession { get; private set; }

	public byte[] RangeStart { get; private set; }

	public byte[] RangeEnd { get; private set; }

	public SqlSessionWithRange(SqlSession sqlSession, byte[] rangeStart, byte[] rangeEnd)
	{
		SqlSession = sqlSession;
		RangeStart = rangeStart;
		RangeEnd = rangeEnd;
	}
}
