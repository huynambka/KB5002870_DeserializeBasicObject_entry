using System;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.ApplicationRegistry.SharedService;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal class CheckAccessExecutionContext
{
	public object[] defaultParameterInstances;

	public TypeDescriptor returnTypeDescriptor;

	public TypeDescriptor returnCollectionTypeDescriptor;

	public Parameter returnParameter;

	public CheckAccessMethodInputParameter[] inputParameterDefinitions;

	public MethodInstance checkAccessMethodInstance;

	public Method checkAccessMethod;

	public ParameterCollection inputParameters;

	public IDataSystemUtility dataSystemUtility;

	public LobSystemInstance lobSystemInstance;

	public long effectiveRights;

	public int index;

	public ApplicationRegistryServiceApplicationProxy proxy;

	public AutoResetEvent signal;
}
