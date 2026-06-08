using System.ServiceModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent;

[ServiceContract(Namespace = "http://schemas.microsoft.com/ceres/searchcore/2010/07/agents")]
public interface IMarsLookupAgent
{
	[OperationContract]
	bool IsIndexComponentActive(string indexComponent);
}
