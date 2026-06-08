using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.Vroom.Application.Formatter.Serialization;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<IDriveKey>))]
internal class DriveKeyModelBinder : ModelBinderBase<IDriveKey>
{
	private readonly IStringSerializer<DriveKey> driveKeySerializer;

	public DriveKeyModelBinder(IStringSerializer<DriveKey> driveKeySerializer)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)driveKeySerializer, "driveKeySerializer");
		this.driveKeySerializer = driveKeySerializer;
	}

	protected override IDriveKey BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		string unquotedDecodedAttemptedValue = ValueProviderResultExtensions.GetUnquotedDecodedAttemptedValue(valueProviderResult);
		if (unquotedDecodedAttemptedValue != null)
		{
			return (IDriveKey)(object)driveKeySerializer.Deserialize(unquotedDecodedAttemptedValue);
		}
		return (IDriveKey)(object)DriveKey.DefaultFromContext;
	}
}
