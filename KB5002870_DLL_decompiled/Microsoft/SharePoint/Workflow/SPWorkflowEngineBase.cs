using System;
using System.Collections.ObjectModel;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowEngineBase : SPWorkflowEngine
{
	private string m_engineId;

	public override string Id => m_engineId;

	public override bool IsGlobal => false;

	public override bool IsReentrant => false;

	internal SPWorkflowEngineBase(string engineId)
	{
		if (engineId == null || engineId.Length == 0)
		{
			throw new ArgumentException();
		}
		m_engineId = engineId;
	}

	internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
	{
		throw new NotSupportedException();
	}

	internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation assoc, SPWorkflowEvent startEvent, bool bCreateOnly)
	{
		throw new NotSupportedException();
	}
}
