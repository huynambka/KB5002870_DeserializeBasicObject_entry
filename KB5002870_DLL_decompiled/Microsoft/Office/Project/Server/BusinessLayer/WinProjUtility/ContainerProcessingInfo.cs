using System.Data;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class ContainerProcessingInfo
{
	private ContainerID _containerId;

	private DataRowState _rowState;

	internal ContainerID ContainerId => _containerId;

	internal DataRowState RowState => _rowState;

	internal ContainerProcessingInfo(ContainerID containerId, DataRowState rowState)
	{
		_containerId = containerId;
		_rowState = rowState;
	}
}
