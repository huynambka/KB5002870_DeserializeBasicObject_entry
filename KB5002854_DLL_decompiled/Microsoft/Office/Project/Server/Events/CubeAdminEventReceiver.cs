using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class CubeAdminEventReceiver : ICubeAdminEventReceiverRemote
{
	public virtual void OnCubeBuilding(PSContextInfo contextInfo, CubeAdminPreCubeBuildEventArgs e)
	{
	}

	public virtual CubeAdminPreCubeBuildEventArgs OnCubeBuildingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPreCubeBuildEventArgs e)
	{
		return e;
	}

	public virtual void OnCubeBuilt(PSContextInfo contextInfo, CubeAdminPostCubeBuildEventArgs e)
	{
	}

	public virtual void OnCubeBuiltRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeBuildEventArgs e)
	{
	}

	public virtual void OnCubeProcessed(PSContextInfo contextInfo, CubeAdminPostCubeProcessEventArgs e)
	{
	}

	public virtual void OnCubeProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeProcessEventArgs e)
	{
	}
}
