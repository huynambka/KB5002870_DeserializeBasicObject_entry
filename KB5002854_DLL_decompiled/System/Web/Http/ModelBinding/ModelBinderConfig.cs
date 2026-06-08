using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.Properties;

namespace System.Web.Http.ModelBinding;

public static class ModelBinderConfig
{
	private static string _resourceClassKey;

	private static ModelBinderErrorMessageProvider _typeConversionErrorMessageProvider;

	private static ModelBinderErrorMessageProvider _valueRequiredErrorMessageProvider;

	public static string ResourceClassKey
	{
		get
		{
			return _resourceClassKey ?? string.Empty;
		}
		set
		{
			_resourceClassKey = value;
		}
	}

	public static ModelBinderErrorMessageProvider TypeConversionErrorMessageProvider
	{
		get
		{
			if (_typeConversionErrorMessageProvider == null)
			{
				_typeConversionErrorMessageProvider = DefaultTypeConversionErrorMessageProvider;
			}
			return _typeConversionErrorMessageProvider;
		}
		set
		{
			_typeConversionErrorMessageProvider = value;
		}
	}

	public static ModelBinderErrorMessageProvider ValueRequiredErrorMessageProvider
	{
		get
		{
			if (_valueRequiredErrorMessageProvider == null)
			{
				_valueRequiredErrorMessageProvider = DefaultValueRequiredErrorMessageProvider;
			}
			return _valueRequiredErrorMessageProvider;
		}
		set
		{
			_valueRequiredErrorMessageProvider = value;
		}
	}

	private static string DefaultTypeConversionErrorMessageProvider(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue)
	{
		return GetResourceCommon(actionContext, modelMetadata, incomingValue, GetValueInvalidResource);
	}

	private static string DefaultValueRequiredErrorMessageProvider(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue)
	{
		return GetResourceCommon(actionContext, modelMetadata, incomingValue, GetValueRequiredResource);
	}

	private static string GetResourceCommon(HttpActionContext actionContext, ModelMetadata modelMetadata, object incomingValue, Func<HttpActionContext, string> resourceAccessor)
	{
		string displayName = modelMetadata.GetDisplayName();
		string format = resourceAccessor(actionContext);
		return Error.Format(format, incomingValue, displayName);
	}

	private static string GetUserResourceString(HttpActionContext actionContext, string resourceName)
	{
		return GetUserResourceString(actionContext, resourceName, ResourceClassKey);
	}

	internal static string GetUserResourceString(HttpActionContext actionContext, string resourceName, string resourceClassKey)
	{
		return null;
	}

	private static string GetValueInvalidResource(HttpActionContext actionContext)
	{
		return GetUserResourceString(actionContext, "PropertyValueInvalid") ?? SRResources.ModelBinderConfig_ValueInvalid;
	}

	private static string GetValueRequiredResource(HttpActionContext actionContext)
	{
		return GetUserResourceString(actionContext, "PropertyValueRequired") ?? SRResources.ModelBinderConfig_ValueRequired;
	}
}
