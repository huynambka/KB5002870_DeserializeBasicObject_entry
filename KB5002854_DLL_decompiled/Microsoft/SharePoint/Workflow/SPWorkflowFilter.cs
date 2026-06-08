using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPWorkflowFilter
{
	private SPWorkflowAssignedToFilter m_filterAssignedTo;

	private SPWorkflowState m_inclusiveFilterStates = SPWorkflowState.All;

	private SPWorkflowState m_exclusiveFilterStates;

	public SPWorkflowAssignedToFilter AssignedTo
	{
		get
		{
			return m_filterAssignedTo;
		}
		set
		{
			m_filterAssignedTo = value;
		}
	}

	public SPWorkflowState InclusiveFilterStates
	{
		get
		{
			return m_inclusiveFilterStates;
		}
		set
		{
			m_inclusiveFilterStates = value;
		}
	}

	public SPWorkflowState ExclusiveFilterStates
	{
		get
		{
			return m_exclusiveFilterStates;
		}
		set
		{
			m_exclusiveFilterStates = value;
		}
	}

	public SPWorkflowFilter()
	{
	}

	public SPWorkflowFilter(SPWorkflowAssignedToFilter filterAssignedTo)
	{
		m_filterAssignedTo = filterAssignedTo;
	}

	public SPWorkflowFilter(SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates)
	{
		m_inclusiveFilterStates = inclusiveFilterStates;
		m_exclusiveFilterStates = exclusiveFilterStates;
	}

	public SPWorkflowFilter(SPWorkflowState inclusiveFilterStates, SPWorkflowState exclusiveFilterStates, SPWorkflowAssignedToFilter filterAssignedTo)
	{
		m_filterAssignedTo = filterAssignedTo;
		m_inclusiveFilterStates = inclusiveFilterStates;
		m_exclusiveFilterStates = exclusiveFilterStates;
	}
}
