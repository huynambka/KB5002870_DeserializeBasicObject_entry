using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class OptimizerEventReceiver : IOptimizerEventReceiverRemote
{
	public virtual void OnOptimizerSolutionCommitted(PSContextInfo contextInfo, OptimizerSolutionCommittedArgs e)
	{
	}

	public virtual void OnOptimizerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e)
	{
	}

	public virtual void OnPlannerSolutionCommitted(PSContextInfo contextInfo, OptimizerSolutionCommittedArgs e)
	{
	}

	public virtual void OnPlannerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e)
	{
	}
}
