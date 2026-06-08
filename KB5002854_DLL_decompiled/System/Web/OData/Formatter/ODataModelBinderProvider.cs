using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ValueProviders;
using System.Web.OData.Extensions;
using System.Web.OData.Formatter.Deserialization;
using System.Web.OData.Properties;
using System.Web.OData.Routing;
using Microsoft.OData;
using Microsoft.OData.Edm;

namespace System.Web.OData.Formatter;

public class ODataModelBinderProvider : ModelBinderProvider
{
	internal class ODataModelBinder : IModelBinder
	{
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			//IL_00d9: Expected O, but got Unknown
			if (bindingContext == null)
			{
				throw Error.ArgumentNull("bindingContext");
			}
			if (bindingContext.ModelMetadata == null)
			{
				throw Error.Argument("bindingContext", SRResources.ModelBinderUtil_ModelMetadataCannotBeNull);
			}
			string text = "DF908045-6922-46A0-82F2-2F6E7F43D1B1_" + bindingContext.ModelName;
			ValueProviderResult value = bindingContext.ValueProvider.GetValue(text);
			if (value == null)
			{
				value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
				if (value == null)
				{
					return false;
				}
			}
			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
			try
			{
				if (value.RawValue is ODataParameterValue parameterValue)
				{
					bindingContext.Model = ConvertTo(parameterValue, actionContext, bindingContext, actionContext.Request.GetRequestContainer());
					return true;
				}
				if (value.RawValue is string valueString)
				{
					bindingContext.Model = ODataModelBinderConverter.ConvertTo(valueString, bindingContext.ModelType);
					return true;
				}
				return false;
			}
			catch (ODataException ex)
			{
				ODataException ex2 = ex;
				bindingContext.ModelState.AddModelError(bindingContext.ModelName, ((Exception)(object)ex2).Message);
				return false;
			}
			catch (ValidationException ex3)
			{
				bindingContext.ModelState.AddModelError(bindingContext.ModelName, Error.Format(SRResources.ValueIsInvalid, value.RawValue, ex3.Message));
				return false;
			}
			catch (FormatException ex4)
			{
				bindingContext.ModelState.AddModelError(bindingContext.ModelName, Error.Format(SRResources.ValueIsInvalid, value.RawValue, ex4.Message));
				return false;
			}
			catch (Exception ex5)
			{
				bindingContext.ModelState.AddModelError(bindingContext.ModelName, ex5);
				return false;
			}
		}

		internal static object ConvertTo(ODataParameterValue parameterValue, HttpActionContext actionContext, ModelBindingContext bindingContext, IServiceProvider requestContainer)
		{
			object value = parameterValue.Value;
			if (value == null || value is ODataNullValue)
			{
				return null;
			}
			IEdmTypeReference edmType = parameterValue.EdmType;
			ODataDeserializerContext readContext = BuildDeserializerContext(actionContext, bindingContext, edmType);
			return ODataModelBinderConverter.Convert(value, edmType, bindingContext.ModelType, bindingContext.ModelName, readContext, requestContainer);
		}

		internal static ODataDeserializerContext BuildDeserializerContext(HttpActionContext actionContext, ModelBindingContext bindingContext, IEdmTypeReference edmTypeReference)
		{
			HttpRequestMessage request = actionContext.Request;
			ODataPath path = request.ODataProperties().Path;
			IEdmModel model = request.GetModel();
			ODataDeserializerContext oDataDeserializerContext = new ODataDeserializerContext();
			oDataDeserializerContext.Path = path;
			oDataDeserializerContext.Model = model;
			oDataDeserializerContext.Request = request;
			oDataDeserializerContext.ResourceType = bindingContext.ModelType;
			oDataDeserializerContext.ResourceEdmType = edmTypeReference;
			oDataDeserializerContext.RequestContext = HttpRequestMessageExtensions.GetRequestContext(request);
			return oDataDeserializerContext;
		}
	}

	public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (modelType == null)
		{
			throw Error.ArgumentNull("modelType");
		}
		return (IModelBinder)(object)new ODataModelBinder();
	}
}
