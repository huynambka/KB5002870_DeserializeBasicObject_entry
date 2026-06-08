using System;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<ListKey>))]
internal class ListKeyModelBinder : ModelBinderBase<ListKey>
{
	protected override ListKey BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string unquotedDecodedAttemptedValue;
		if (valueProviderResult != null && (unquotedDecodedAttemptedValue = ValueProviderResultExtensions.GetUnquotedDecodedAttemptedValue(valueProviderResult)) != null)
		{
			if (unquotedDecodedAttemptedValue == string.Empty)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The value for the list id cannot be blank")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(24700096u));
			}
			if (Guid.TryParse(unquotedDecodedAttemptedValue, out var result))
			{
				return new ListKey(result);
			}
			return new ListKey(unquotedDecodedAttemptedValue);
		}
		return null;
	}
}
