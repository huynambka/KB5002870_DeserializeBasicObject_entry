using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Vroom.Models;

namespace Microsoft.Vroom.ModelBinders;

[ServiceImplementation(typeof(ModelBinderBase<IPreconditions>))]
internal class PreconditionsModelBinder : ModelBinderBase<IPreconditions>
{
	protected override IPreconditions BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext, ValueProviderResult valueProviderResult)
	{
		return (IPreconditions)(object)new Preconditions(actionContext.Request);
	}
}
