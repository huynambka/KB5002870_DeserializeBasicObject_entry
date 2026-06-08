using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisWebServiceInstanceProvider : IInstanceProvider
{
	public object GetInstance(InstanceContext instanceContext, Message message)
	{
		return SPIisWebServiceApplication.Current;
	}

	public object GetInstance(InstanceContext instanceContext)
	{
		return GetInstance(instanceContext, null);
	}

	public void ReleaseInstance(InstanceContext instanceContext, object instance)
	{
	}
}
