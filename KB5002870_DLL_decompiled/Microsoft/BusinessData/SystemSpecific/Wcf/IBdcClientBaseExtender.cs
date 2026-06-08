using System.ServiceModel;

namespace Microsoft.BusinessData.SystemSpecific.Wcf;

public interface IBdcClientBaseExtender
{
	T CreateChannel<T>(ChannelFactory<T> factory);
}
