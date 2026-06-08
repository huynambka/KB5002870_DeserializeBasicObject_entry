namespace Microsoft.Office.Server.Search.Query;

internal unsafe class ParseQueueData(CDbRestriction* parent, Constraint node)
{
	private unsafe CDbRestriction* m_parentNode = parent;

	private Constraint m_node = node;

	public Constraint Node => node;

	public unsafe CDbRestriction* Parent => parent;
}
