using System.Linq;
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
using Microsoft.Vroom.Models;
using Microsoft.Vroom.Models.Keys;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<IItemKey>))]
internal class ItemKeyModelBinder : ModelBinderBase<IItemKey>
{
	private const string SpecialKey = "specialKey";

	private readonly IStringSerializer<ItemKey, DriveKey> itemKeySerializer;

	private readonly ModelBinderBase<ISpecialKey> specialKeyModelBinder;

	public ItemKeyModelBinder(IStringSerializer<ItemKey, DriveKey> itemKeySerializer, ModelBinderBase<ISpecialKey> specialKeyModelBinder)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)itemKeySerializer, "itemKeySerializer");
		ObjectExtensions.ThrowIfArgumentNull((object)specialKeyModelBinder, "specialKeyModelBinder");
		this.itemKeySerializer = itemKeySerializer;
		this.specialKeyModelBinder = specialKeyModelBinder;
	}

	protected override IItemKey BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		string text = null;
		ISpecialKey val = null;
		if (valueProviderResult == null || (text = ValueProviderResultExtensions.GetUnquotedDecodedAttemptedValue(valueProviderResult)) == null)
		{
			val = specialKeyModelBinder.BindChildModel(actionContext, bindingContext, "specialKey");
			if (val == null)
			{
				return null;
			}
		}
		IItemKey val2 = null;
		if (val != null)
		{
			val2 = (IItemKey)(object)new ItemKey(val);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			DriveKey context = actionContext.ActionArguments.Values.OfType<DriveKey>().FirstOrDefault();
			val2 = (IItemKey)(object)itemKeySerializer.Deserialize(text, context);
		}
		if (val2 == null)
		{
			throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The provided item id is invalid")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(24126667u));
		}
		return val2;
	}
}
