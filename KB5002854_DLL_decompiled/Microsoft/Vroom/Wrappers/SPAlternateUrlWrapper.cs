using System;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPAlternateUrl))]
[SingletonLifetime]
internal class SPAlternateUrlWrapper : ISPAlternateUrl
{
	public Uri ContextUri => SPAlternateUrl.ContextUri;
}
