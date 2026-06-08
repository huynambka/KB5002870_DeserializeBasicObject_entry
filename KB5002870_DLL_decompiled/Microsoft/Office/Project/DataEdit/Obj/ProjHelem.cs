using System;

namespace Microsoft.Office.Project.DataEdit.Obj;

[Serializable]
internal class ProjHelem
{
	private ProjNode m_node;

	public ProjNode node
	{
		get
		{
			return m_node;
		}
		set
		{
			m_node = value;
		}
	}

	public ProjHelem(ProjNode node)
	{
		m_node = node;
	}
}
