using System;
using System.Web.OData.Formatter.Serialization;
using Microsoft.OData;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization.Helpers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Formatter.Serialization;

[ServiceImplementation(typeof(IServiceRootProvider))]
internal class ServiceRootProvider : IServiceRootProvider
{
	private readonly ISPAlternateUrl spAlternateUrl;

	public ServiceRootProvider(ISPAlternateUrl spAlternateUrl)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)spAlternateUrl, "spAlternateUrl");
		this.spAlternateUrl = spAlternateUrl;
	}

	public Uri GetServiceRoot(ODataMessageWriterSettings messageWriterSettings, ODataSerializerContext writeContext)
	{
		Uri contextUri = spAlternateUrl.ContextUri;
		int num = contextUri.AbsoluteUri.IndexOf(messageWriterSettings.ODataUri.ServiceRoot.AbsolutePath, StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return null;
		}
		return new Uri(contextUri.AbsoluteUri.Substring(0, num) + messageWriterSettings.ODataUri.ServiceRoot.AbsolutePath);
	}
}
