using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal delegate StsInformation StsInformationProviderDelegate(IEntity entity, ILobSystemInstance lobSystemInstance);
