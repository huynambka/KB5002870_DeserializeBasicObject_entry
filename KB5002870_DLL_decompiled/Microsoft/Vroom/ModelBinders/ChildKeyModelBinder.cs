using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<IChildKey>))]
internal class ChildKeyModelBinder : ModelBinderBase<IChildKey>
{
	protected override IChildKey BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		string unquotedDecodedAttemptedValue;
		if (valueProviderResult != null && (unquotedDecodedAttemptedValue = ValueProviderResultExtensions.GetUnquotedDecodedAttemptedValue(valueProviderResult)) != null)
		{
			if (unquotedDecodedAttemptedValue == string.Empty)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The value for the child name cannot be blank")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(23725390u));
			}
			if (unquotedDecodedAttemptedValue.Contains("/"))
			{
				throw ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "You cannot use a child name with a '/'"), TaggingUtilities.ReserveTag(36794586u));
			}
			return (IChildKey)(object)new ChildKey(unquotedDecodedAttemptedValue);
		}
		return null;
	}
}
