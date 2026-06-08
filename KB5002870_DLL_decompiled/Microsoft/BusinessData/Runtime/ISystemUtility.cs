using System.Collections;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.Runtime;

public interface ISystemUtility
{
	ITypeReflector DefaultTypeReflector { get; }

	IConnectionManager DefaultConnectionManager { get; }

	void ExecuteStatic(IMethodInstance mi, ILobSystemInstance si, object[] args, IExecutionContext context);

	IEnumerator CreateEntityInstanceDataEnumerator(object rawStream, ISharedEntityState sharedEntityState);
}
