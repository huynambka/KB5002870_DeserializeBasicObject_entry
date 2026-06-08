using System.Collections;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowCreatedDateComparer : IComparer
{
	private bool m_fAscending;

	public SPWorkflowCreatedDateComparer(bool fAscending)
	{
		m_fAscending = fAscending;
	}

	int IComparer.Compare(object o1, object o2)
	{
		SPWorkflow sPWorkflow = (SPWorkflow)o1;
		SPWorkflow sPWorkflow2 = (SPWorkflow)o2;
		if (sPWorkflow == null && sPWorkflow2 == null)
		{
			return 0;
		}
		if (sPWorkflow == null)
		{
			return -1;
		}
		if (sPWorkflow2 == null)
		{
			return 1;
		}
		if (sPWorkflow.Created < sPWorkflow2.Created)
		{
			if (!m_fAscending)
			{
				return 1;
			}
			return -1;
		}
		if (sPWorkflow.Created == sPWorkflow2.Created)
		{
			return 0;
		}
		if (!m_fAscending)
		{
			return -1;
		}
		return 1;
	}
}
