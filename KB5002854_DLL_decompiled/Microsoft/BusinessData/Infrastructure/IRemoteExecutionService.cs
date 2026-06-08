using System;
using System.IO;
using System.ServiceModel;

namespace Microsoft.BusinessData.Infrastructure;

[ServiceContract]
[XmlSerializerFormat]
public interface IRemoteExecutionService
{
	[FaultContract(typeof(ArgumentException))]
	[FaultContract(typeof(ArgumentNullException))]
	[FaultContract(typeof(ArgumentOutOfRangeException))]
	[FaultContract(typeof(BdcSerializedExceptionState))]
	[FaultContract(typeof(InvalidOperationException))]
	[OperationContract]
	Stream ExecuteBdcMethod(string dataClassNamespace, string dataClassName, string dataClassVersion, string lobSystemInstanceName, string methodInstanceName, int callerLcid, string[] serializedOverrideArgs);
}
