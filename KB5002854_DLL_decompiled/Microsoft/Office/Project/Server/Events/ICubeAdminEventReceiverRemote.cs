using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface ICubeAdminEventReceiverRemote
{
	[OperationContract]
	CubeAdminPreCubeBuildEventArgs OnCubeBuildingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPreCubeBuildEventArgs e);

	[OperationContract]
	void OnCubeBuiltRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeBuildEventArgs e);

	[OperationContract]
	void OnCubeProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeProcessEventArgs e);
}
