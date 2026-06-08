using System.ServiceModel;
using System.Threading;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal class CheckAccessExecutionContext
{
	public IEntity thisEntity;

	public object[] defaultParameterInstances;

	public ITypeDescriptor returnTypeDescriptor;

	public ITypeDescriptor returnCollectionTypeDescriptor;

	public IParameter returnParameter;

	public IMethodInstance checkAccessMethodInstance;

	public IMethod checkAccessMethod;

	public IParameterCollection nonReturnParameters;

	public ISystemUtility dataSystemUtility;

	public ILobSystemInstance lobSystemInstance;

	public long effectiveRights;

	public int index;

	public AutoResetEvent signal;

	public OperationContext operationContext;
}
