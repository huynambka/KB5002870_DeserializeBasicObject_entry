using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.Office.Web.Common;

public interface IChannelFactoryCache<TService> where TService : class
{
	TService CreateChannel(Binding binding, EndpointAddress endpoint);

	TService CreateChannel(Binding binding, EndpointAddress endpoint, int bindingId);
}
