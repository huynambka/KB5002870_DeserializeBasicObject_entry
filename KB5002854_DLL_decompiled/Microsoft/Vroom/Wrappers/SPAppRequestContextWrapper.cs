using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

[PerRequestLifetime]
[ServiceImplementation(typeof(ISPAppRequestContext))]
internal class SPAppRequestContextWrapper : ISPAppRequestContext
{
	private readonly SPAppRequestContext appRequestContext = SPAppRequestContext.Current;

	public string ClientId
	{
		get
		{
			if (appRequestContext == null)
			{
				return null;
			}
			return appRequestContext.ClientId;
		}
	}
}
