using System.Net;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.SystemSpecific.OData;

public abstract class ODataExtensionProvider
{
	private INamedPropertyDictionary lobSystemProperties;

	private INamedPropertyDictionary lobSystemInstanceProperties;

	public INamedPropertyDictionary LobSystemProperties => lobSystemProperties;

	public INamedPropertyDictionary LobSystemInstanceProperties => lobSystemInstanceProperties;

	public virtual void Initialize(INamedPropertyDictionary lobProps, INamedPropertyDictionary lsiProps)
	{
		lobSystemProperties = lobProps;
		lobSystemInstanceProperties = lsiProps;
	}

	public abstract void BeforeSendRequest(HttpWebRequest request);

	public abstract void AfterReceiveResponse(HttpWebResponse response);
}
