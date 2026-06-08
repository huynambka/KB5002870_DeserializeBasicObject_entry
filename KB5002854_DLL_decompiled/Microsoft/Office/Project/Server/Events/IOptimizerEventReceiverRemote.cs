using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IOptimizerEventReceiverRemote
{
	[OperationContract]
	void OnOptimizerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e);

	[OperationContract]
	void OnPlannerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e);
}
