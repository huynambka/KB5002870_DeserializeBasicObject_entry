using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal abstract class ContainerInfo
{
	protected readonly ContainerID _containerID;

	protected readonly Guid _entityTypeGuid;

	protected PSError _error = new PSError();

	internal abstract int PIDMask { get; }

	internal virtual int CustomPIDMask => PIDMask;

	internal ContainerID ContainerID => _containerID;

	internal abstract int GuidPid { get; }

	internal abstract string GuidColName { get; }

	internal string GuidParamName => "@" + GuidColName;

	internal Guid EntityTypeGuid => _entityTypeGuid;

	internal virtual bool HasBaselineProperties => false;

	protected ContainerInfo(ContainerID containerID, Guid entityTypeGuid, IPlatformContext context)
	{
		_containerID = containerID;
		_entityTypeGuid = entityTypeGuid;
	}

	internal abstract Property GetProperty(int pid);

	internal virtual bool IsCompressedProperty(int pid)
	{
		return false;
	}
}
