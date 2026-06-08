using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

public delegate void OnPostGenerateProxyAssemblyBytes(byte[] proxyAssemblyBytesGenerated, ILobSystemStruct lobSystemStruct);
