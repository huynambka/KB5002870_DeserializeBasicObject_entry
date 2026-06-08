using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models.Keys;
using Microsoft.Vroom.Wrappers;
using OneDrive.DotNetUtilities.Extensions;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<SiteKey>))]
internal class SiteKeyModelBinder : ModelBinderBase<SiteKey>
{
	private readonly ISPAlternateUrl spAlternateUrl;

	private readonly IStringSerializer<SiteKey> siteKeySerializer;

	public SiteKeyModelBinder(IStringSerializer<SiteKey> siteKeySerializer, ISPAlternateUrl spAlternateUrl)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)siteKeySerializer, "siteKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)spAlternateUrl, "spAlternateUrl");
		this.siteKeySerializer = siteKeySerializer;
		this.spAlternateUrl = spAlternateUrl;
	}

	protected override SiteKey BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		if (valueProviderResult == null)
		{
			return null;
		}
		string unquotedDecodedAttemptedValue = ValueProviderResultExtensions.GetUnquotedDecodedAttemptedValue(valueProviderResult);
		if (unquotedDecodedAttemptedValue == null)
		{
			return null;
		}
		SiteKey siteKey = siteKeySerializer.Deserialize(unquotedDecodedAttemptedValue);
		string host = spAlternateUrl.ContextUri.Host;
		if (string.IsNullOrEmpty(siteKey.HostName))
		{
			siteKey = new SiteKey(host, siteKey.SiteId, siteKey.WebId);
		}
		else if (!StringExtensions.IEquals(siteKey.HostName, host))
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "Provided id is not suitable for the current host")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(24700098u));
		}
		return siteKey;
	}
}
