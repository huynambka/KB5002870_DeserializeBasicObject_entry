using System.ServiceModel.Channels;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.BusinessData.SystemSpecific.Wcf;

public interface IWcfBindingProvider
{
	Binding CreateBinding(ILobSystemInstance lobSystemInstance, Binding existingBinding);
}
