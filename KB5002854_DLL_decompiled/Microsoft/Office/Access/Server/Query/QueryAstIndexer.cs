using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryAstIndexer : IAbstractSyntaxTreeIndexer
{
	private ulong m_index;

	public ulong Next()
	{
		return ++m_index;
	}
}
