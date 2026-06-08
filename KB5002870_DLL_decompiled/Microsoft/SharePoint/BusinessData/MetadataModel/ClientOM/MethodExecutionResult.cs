using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.ClientOM;

[ClientCallableType(ServerTypeId = "EA36AF83-3D6A-4AE3-9EB1-4ED8E85EB179")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class MethodExecutionResult
{
	private ReturnParameterCollection m_returnParamCollection;

	[ClientCallable]
	internal ReturnParameterCollection ReturnParameterCollection => m_returnParamCollection;

	internal MethodExecutionResult(ReturnParameterCollection returnParameterCollection)
	{
		m_returnParamCollection = returnParameterCollection;
	}
}
