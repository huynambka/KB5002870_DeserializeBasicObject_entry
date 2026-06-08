using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Formatting;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.Validation;
using System.Web.Http.Validation.Providers;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding;

public static class FormDataCollectionExtensions
{
	internal class ServicesContainerWrapper : ServicesContainer
	{
		private HttpConfiguration _originalConfig;

		private ModelValidatorProvider _requiredMemberModelValidatorProvider;

		public ServicesContainerWrapper(HttpConfiguration originalConfig, ModelValidatorProvider requiredMemberModelValidatorProvider)
		{
			_originalConfig = originalConfig;
			_requiredMemberModelValidatorProvider = requiredMemberModelValidatorProvider;
		}

		public override object GetService(Type serviceType)
		{
			if (serviceType == typeof(IModelValidatorCache))
			{
				return new ModelValidatorCache(new Lazy<IEnumerable<ModelValidatorProvider>>(() => this.GetServices<ModelValidatorProvider>()));
			}
			if (serviceType == typeof(ModelValidatorProvider))
			{
				return _requiredMemberModelValidatorProvider;
			}
			return _originalConfig.Services.GetService(serviceType);
		}

		public override IEnumerable<object> GetServices(Type serviceType)
		{
			if (serviceType == typeof(ModelValidatorProvider))
			{
				return new ModelValidatorProvider[1] { _requiredMemberModelValidatorProvider };
			}
			return _originalConfig.Services.GetServices(serviceType);
		}

		protected override List<object> GetServiceInstances(Type serviceType)
		{
			throw new NotImplementedException();
		}

		public override bool IsSingleService(Type serviceType)
		{
			return _originalConfig.Services.IsSingleService(serviceType);
		}

		protected override void ClearSingle(Type serviceType)
		{
			_originalConfig.Services.Clear(serviceType);
		}

		protected override void ReplaceSingle(Type serviceType, object service)
		{
			_originalConfig.Services.Replace(serviceType, service);
		}
	}

	internal static string NormalizeJQueryToMvc(string key)
	{
		if (key == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = null;
		int num = 0;
		do
		{
			int num2 = key.IndexOf('[', num);
			if (num2 < 0)
			{
				if (num == 0)
				{
					return key;
				}
				stringBuilder = stringBuilder ?? new StringBuilder();
				stringBuilder.Append(key, num, key.Length - num);
				break;
			}
			stringBuilder = stringBuilder ?? new StringBuilder();
			stringBuilder.Append(key, num, num2 - num);
			int num3 = key.IndexOf(']', num2);
			if (num3 == -1)
			{
				throw Error.Argument("key", SRResources.JQuerySyntaxMissingClosingBracket);
			}
			if (num3 != num2 + 1)
			{
				if (char.IsDigit(key[num2 + 1]))
				{
					stringBuilder.Append(key, num2, num3 - num2 + 1);
				}
				else
				{
					stringBuilder.Append('.');
					stringBuilder.Append(key, num2 + 1, num3 - num2 - 1);
				}
			}
			num = num3 + 1;
		}
		while (num < key.Length);
		return stringBuilder.ToString();
	}

	internal static IEnumerable<KeyValuePair<string, string>> GetJQueryNameValuePairs(this FormDataCollection formData)
	{
		if (formData == null)
		{
			throw Error.ArgumentNull("formData");
		}
		int count = 0;
		foreach (KeyValuePair<string, string> kv in formData)
		{
			ThrowIfMaxHttpCollectionKeysExceeded(count);
			KeyValuePair<string, string> keyValuePair = kv;
			string key = NormalizeJQueryToMvc(keyValuePair.Key);
			KeyValuePair<string, string> keyValuePair2 = kv;
			string value = keyValuePair2.Value ?? string.Empty;
			yield return new KeyValuePair<string, string>(key, value);
			count++;
		}
	}

	private static void ThrowIfMaxHttpCollectionKeysExceeded(int count)
	{
		if (count >= MediaTypeFormatter.MaxHttpCollectionKeys)
		{
			throw Error.InvalidOperation(SRResources.MaxHttpCollectionKeyLimitReached, MediaTypeFormatter.MaxHttpCollectionKeys, typeof(MediaTypeFormatter));
		}
	}

	internal static IValueProvider GetJQueryValueProvider(this FormDataCollection formData)
	{
		if (formData == null)
		{
			throw Error.ArgumentNull("formData");
		}
		IEnumerable<KeyValuePair<string, string>> jQueryNameValuePairs = formData.GetJQueryNameValuePairs();
		return new NameValuePairsValueProvider(jQueryNameValuePairs, CultureInfo.InvariantCulture);
	}

	public static T ReadAs<T>(this FormDataCollection formData)
	{
		return (T)formData.ReadAs(typeof(T));
	}

	public static T ReadAs<T>(this FormDataCollection formData, HttpActionContext actionContext)
	{
		return (T)formData.ReadAs(typeof(T), string.Empty, actionContext);
	}

	public static object ReadAs(this FormDataCollection formData, Type type)
	{
		return formData.ReadAs(type, string.Empty, null, null);
	}

	public static object ReadAs(this FormDataCollection formData, Type type, HttpActionContext actionContext)
	{
		return formData.ReadAs(type, string.Empty, actionContext);
	}

	public static T ReadAs<T>(this FormDataCollection formData, string modelName, IRequiredMemberSelector requiredMemberSelector, IFormatterLogger formatterLogger)
	{
		return (T)formData.ReadAs(typeof(T), modelName, requiredMemberSelector, formatterLogger);
	}

	public static T ReadAs<T>(this FormDataCollection formData, string modelName, HttpActionContext actionContext)
	{
		return (T)formData.ReadAs(typeof(T), modelName, actionContext);
	}

	public static object ReadAs(this FormDataCollection formData, Type type, string modelName, HttpActionContext actionContext)
	{
		if (formData == null)
		{
			throw Error.ArgumentNull("formData");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		if (actionContext == null)
		{
			throw Error.ArgumentNull("actionContext");
		}
		return formData.ReadAsInternal(type, modelName, actionContext);
	}

	public static object ReadAs(this FormDataCollection formData, Type type, string modelName, IRequiredMemberSelector requiredMemberSelector, IFormatterLogger formatterLogger)
	{
		return formData.ReadAs(type, modelName, requiredMemberSelector, formatterLogger, null);
	}

	public static object ReadAs(this FormDataCollection formData, Type type, string modelName, IRequiredMemberSelector requiredMemberSelector, IFormatterLogger formatterLogger, HttpConfiguration config)
	{
		if (formData == null)
		{
			throw Error.ArgumentNull("formData");
		}
		if (type == null)
		{
			throw Error.ArgumentNull("type");
		}
		object result = null;
		HttpActionContext httpActionContext = null;
		if (requiredMemberSelector != null && formatterLogger != null)
		{
			using HttpConfiguration httpConfiguration = new HttpConfiguration();
			config = ((config == null) ? httpConfiguration : config);
			httpConfiguration.Services = new ServicesContainerWrapper(config, new RequiredMemberModelValidatorProvider(requiredMemberSelector));
			httpActionContext = CreateActionContextForModelBinding(httpConfiguration);
			result = formData.ReadAs(type, modelName, httpActionContext);
		}
		else if (config == null)
		{
			using (config = new HttpConfiguration())
			{
				httpActionContext = CreateActionContextForModelBinding(config);
				result = formData.ReadAs(type, modelName, httpActionContext);
			}
		}
		else
		{
			httpActionContext = CreateActionContextForModelBinding(config);
			result = formData.ReadAs(type, modelName, httpActionContext);
		}
		if (formatterLogger != null)
		{
			foreach (KeyValuePair<string, ModelState> item in httpActionContext.ModelState)
			{
				foreach (ModelError error in item.Value.Errors)
				{
					if (error.Exception != null)
					{
						formatterLogger.LogError(item.Key, error.Exception);
					}
					else
					{
						formatterLogger.LogError(item.Key, error.ErrorMessage);
					}
				}
			}
		}
		return result;
	}

	private static object ReadAsInternal(this FormDataCollection formData, Type type, string modelName, HttpActionContext actionContext)
	{
		IValueProvider jQueryValueProvider = formData.GetJQueryValueProvider();
		ModelBindingContext modelBindingContext = CreateModelBindingContext(actionContext, modelName ?? string.Empty, type, jQueryValueProvider);
		ModelBinderProvider modelBinderProvider = CreateModelBindingProvider(actionContext);
		IModelBinder binder = modelBinderProvider.GetBinder(actionContext.ControllerContext.Configuration, type);
		if (binder.BindModel(actionContext, modelBindingContext))
		{
			return modelBindingContext.Model;
		}
		return MediaTypeFormatter.GetDefaultValueForType(type);
	}

	private static ModelBinderProvider CreateModelBindingProvider(HttpActionContext actionContext)
	{
		ServicesContainer services = actionContext.ControllerContext.Configuration.Services;
		IEnumerable<ModelBinderProvider> modelBinderProviders = services.GetModelBinderProviders();
		return new CompositeModelBinderProvider(modelBinderProviders);
	}

	private static ModelBindingContext CreateModelBindingContext(HttpActionContext actionContext, string modelName, Type type, IValueProvider vp)
	{
		ServicesContainer services = actionContext.ControllerContext.Configuration.Services;
		ModelMetadataProvider modelMetadataProvider = services.GetModelMetadataProvider();
		ModelBindingContext modelBindingContext = new ModelBindingContext();
		modelBindingContext.ModelName = modelName;
		modelBindingContext.FallbackToEmptyPrefix = false;
		modelBindingContext.ModelMetadata = modelMetadataProvider.GetMetadataForType(null, type);
		modelBindingContext.ModelState = actionContext.ModelState;
		modelBindingContext.ValueProvider = vp;
		return modelBindingContext;
	}

	private static HttpActionContext CreateActionContextForModelBinding(HttpConfiguration config)
	{
		HttpControllerContext httpControllerContext = new HttpControllerContext();
		httpControllerContext.Configuration = config;
		HttpControllerContext httpControllerContext2 = httpControllerContext;
		httpControllerContext2.ControllerDescriptor = new HttpControllerDescriptor(config);
		HttpActionContext httpActionContext = new HttpActionContext();
		httpActionContext.ControllerContext = httpControllerContext2;
		return httpActionContext;
	}
}
