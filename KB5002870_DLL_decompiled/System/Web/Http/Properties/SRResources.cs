using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.Http.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class SRResources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("System.Web.Http.Properties.SRResources", typeof(SRResources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string ActionExecutor_UnexpectedTaskInstance => ResourceManager.GetString("ActionExecutor_UnexpectedTaskInstance", resourceCulture);

	internal static string ActionExecutor_WrappedTaskInstance => ResourceManager.GetString("ActionExecutor_WrappedTaskInstance", resourceCulture);

	internal static string ActionFilterAttribute_MustSupplyResponseOrException => ResourceManager.GetString("ActionFilterAttribute_MustSupplyResponseOrException", resourceCulture);

	internal static string ActionSelector_AmbiguousMatchType => ResourceManager.GetString("ActionSelector_AmbiguousMatchType", resourceCulture);

	internal static string ApiController_RequestMustNotBeNull => ResourceManager.GetString("ApiController_RequestMustNotBeNull", resourceCulture);

	internal static string ApiControllerActionInvoker_InvalidHttpActionResult => ResourceManager.GetString("ApiControllerActionInvoker_InvalidHttpActionResult", resourceCulture);

	internal static string ApiControllerActionInvoker_NullHttpActionResult => ResourceManager.GetString("ApiControllerActionInvoker_NullHttpActionResult", resourceCulture);

	internal static string ApiControllerActionSelector_ActionNameNotFound => ResourceManager.GetString("ApiControllerActionSelector_ActionNameNotFound", resourceCulture);

	internal static string ApiControllerActionSelector_ActionNotFound => ResourceManager.GetString("ApiControllerActionSelector_ActionNotFound", resourceCulture);

	internal static string ApiControllerActionSelector_AmbiguousMatch => ResourceManager.GetString("ApiControllerActionSelector_AmbiguousMatch", resourceCulture);

	internal static string ApiControllerActionSelector_HttpMethodNotSupported => ResourceManager.GetString("ApiControllerActionSelector_HttpMethodNotSupported", resourceCulture);

	internal static string AttributeRoutes_InvalidPrefix => ResourceManager.GetString("AttributeRoutes_InvalidPrefix", resourceCulture);

	internal static string AttributeRoutes_InvalidTemplate => ResourceManager.GetString("AttributeRoutes_InvalidTemplate", resourceCulture);

	internal static string AuthenticationFilterDidNothing => ResourceManager.GetString("AuthenticationFilterDidNothing", resourceCulture);

	internal static string AuthenticationFilterErrorResult => ResourceManager.GetString("AuthenticationFilterErrorResult", resourceCulture);

	internal static string AuthenticationFilterSetPrincipalToKnownIdentity => ResourceManager.GetString("AuthenticationFilterSetPrincipalToKnownIdentity", resourceCulture);

	internal static string AuthenticationFilterSetPrincipalToUnknownIdentity => ResourceManager.GetString("AuthenticationFilterSetPrincipalToUnknownIdentity", resourceCulture);

	internal static string BadRequest => ResourceManager.GetString("BadRequest", resourceCulture);

	internal static string BatchContentTypeMissing => ResourceManager.GetString("BatchContentTypeMissing", resourceCulture);

	internal static string BatchMediaTypeNotSupported => ResourceManager.GetString("BatchMediaTypeNotSupported", resourceCulture);

	internal static string BatchRequestMissingContent => ResourceManager.GetString("BatchRequestMissingContent", resourceCulture);

	internal static string CannotSupportSingletonInstance => ResourceManager.GetString("CannotSupportSingletonInstance", resourceCulture);

	internal static string CollectionParameterContainsNullElement => ResourceManager.GetString("CollectionParameterContainsNullElement", resourceCulture);

	internal static string Common_PropertyNotFound => ResourceManager.GetString("Common_PropertyNotFound", resourceCulture);

	internal static string Common_TypeMustDriveFromType => ResourceManager.GetString("Common_TypeMustDriveFromType", resourceCulture);

	internal static string ControllerNameNotFound => ResourceManager.GetString("ControllerNameNotFound", resourceCulture);

	internal static string DataAnnotationsModelValidatorProvider_ConstructorRequirements => ResourceManager.GetString("DataAnnotationsModelValidatorProvider_ConstructorRequirements", resourceCulture);

	internal static string DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements => ResourceManager.GetString("DataAnnotationsModelValidatorProvider_ValidatableConstructorRequirements", resourceCulture);

	internal static string DefaultControllerFactory_ControllerNameAmbiguous_WithRouteTemplate => ResourceManager.GetString("DefaultControllerFactory_ControllerNameAmbiguous_WithRouteTemplate", resourceCulture);

	internal static string DefaultControllerFactory_ControllerNameNotFound => ResourceManager.GetString("DefaultControllerFactory_ControllerNameNotFound", resourceCulture);

	internal static string DefaultControllerFactory_ErrorCreatingController => ResourceManager.GetString("DefaultControllerFactory_ErrorCreatingController", resourceCulture);

	internal static string DefaultInlineConstraintResolver_AmbiguousCtors => ResourceManager.GetString("DefaultInlineConstraintResolver_AmbiguousCtors", resourceCulture);

	internal static string DefaultInlineConstraintResolver_CouldNotFindCtor => ResourceManager.GetString("DefaultInlineConstraintResolver_CouldNotFindCtor", resourceCulture);

	internal static string DefaultInlineConstraintResolver_TypeNotConstraint => ResourceManager.GetString("DefaultInlineConstraintResolver_TypeNotConstraint", resourceCulture);

	internal static string DefaultServices_InvalidServiceType => ResourceManager.GetString("DefaultServices_InvalidServiceType", resourceCulture);

	internal static string DependencyResolver_BeginScopeReturnsNull => ResourceManager.GetString("DependencyResolver_BeginScopeReturnsNull", resourceCulture);

	internal static string DependencyResolverNoService => ResourceManager.GetString("DependencyResolverNoService", resourceCulture);

	internal static string DirectRoute_AmbiguousController => ResourceManager.GetString("DirectRoute_AmbiguousController", resourceCulture);

	internal static string DirectRoute_HandlerNotSupported => ResourceManager.GetString("DirectRoute_HandlerNotSupported", resourceCulture);

	internal static string DirectRoute_InvalidParameter_Action => ResourceManager.GetString("DirectRoute_InvalidParameter_Action", resourceCulture);

	internal static string DirectRoute_InvalidParameter_Controller => ResourceManager.GetString("DirectRoute_InvalidParameter_Controller", resourceCulture);

	internal static string DirectRoute_MissingActionDescriptors => ResourceManager.GetString("DirectRoute_MissingActionDescriptors", resourceCulture);

	internal static string ErrorOccurred => ResourceManager.GetString("ErrorOccurred", resourceCulture);

	internal static string HttpActionDescriptor_NoConverterForGenericParamterTypeExists => ResourceManager.GetString("HttpActionDescriptor_NoConverterForGenericParamterTypeExists", resourceCulture);

	internal static string HttpControllerContext_ConfigurationMustNotBeNull => ResourceManager.GetString("HttpControllerContext_ConfigurationMustNotBeNull", resourceCulture);

	internal static string HttpRequestMessageExtensions_NoConfiguration => ResourceManager.GetString("HttpRequestMessageExtensions_NoConfiguration", resourceCulture);

	internal static string HttpRequestMessageExtensions_NoContentNegotiator => ResourceManager.GetString("HttpRequestMessageExtensions_NoContentNegotiator", resourceCulture);

	internal static string HttpRequestMessageExtensions_NoMatchingFormatter => ResourceManager.GetString("HttpRequestMessageExtensions_NoMatchingFormatter", resourceCulture);

	internal static string HttpResponseExceptionMessage => ResourceManager.GetString("HttpResponseExceptionMessage", resourceCulture);

	internal static string HttpRouteBuilder_CouldNotResolveConstraint => ResourceManager.GetString("HttpRouteBuilder_CouldNotResolveConstraint", resourceCulture);

	internal static string HttpServerDisposed => ResourceManager.GetString("HttpServerDisposed", resourceCulture);

	internal static string JQuerySyntaxMissingClosingBracket => ResourceManager.GetString("JQuerySyntaxMissingClosingBracket", resourceCulture);

	internal static string MaxHttpCollectionKeyLimitReached => ResourceManager.GetString("MaxHttpCollectionKeyLimitReached", resourceCulture);

	internal static string MissingDataMemberIsRequired => ResourceManager.GetString("MissingDataMemberIsRequired", resourceCulture);

	internal static string MissingRequiredMember => ResourceManager.GetString("MissingRequiredMember", resourceCulture);

	internal static string ModelBinderConfig_ValueInvalid => ResourceManager.GetString("ModelBinderConfig_ValueInvalid", resourceCulture);

	internal static string ModelBinderConfig_ValueRequired => ResourceManager.GetString("ModelBinderConfig_ValueRequired", resourceCulture);

	internal static string ModelBinderProviderCollection_InvalidBinderType => ResourceManager.GetString("ModelBinderProviderCollection_InvalidBinderType", resourceCulture);

	internal static string ModelBinderUtil_ModelCannotBeNull => ResourceManager.GetString("ModelBinderUtil_ModelCannotBeNull", resourceCulture);

	internal static string ModelBinderUtil_ModelInstanceIsWrong => ResourceManager.GetString("ModelBinderUtil_ModelInstanceIsWrong", resourceCulture);

	internal static string ModelBinderUtil_ModelMetadataCannotBeNull => ResourceManager.GetString("ModelBinderUtil_ModelMetadataCannotBeNull", resourceCulture);

	internal static string ModelBinderUtil_ModelTypeIsWrong => ResourceManager.GetString("ModelBinderUtil_ModelTypeIsWrong", resourceCulture);

	internal static string ModelBindingContext_ModelMetadataMustBeSet => ResourceManager.GetString("ModelBindingContext_ModelMetadataMustBeSet", resourceCulture);

	internal static string NoControllerCreated => ResourceManager.GetString("NoControllerCreated", resourceCulture);

	internal static string NoControllerSelected => ResourceManager.GetString("NoControllerSelected", resourceCulture);

	internal static string NoRouteData => ResourceManager.GetString("NoRouteData", resourceCulture);

	internal static string Object_NotYetInitialized => ResourceManager.GetString("Object_NotYetInitialized", resourceCulture);

	internal static string OptionalBodyParameterNotSupported => ResourceManager.GetString("OptionalBodyParameterNotSupported", resourceCulture);

	internal static string ParameterBindingCantHaveMultipleBodyParameters => ResourceManager.GetString("ParameterBindingCantHaveMultipleBodyParameters", resourceCulture);

	internal static string ParameterBindingConflictingAttributes => ResourceManager.GetString("ParameterBindingConflictingAttributes", resourceCulture);

	internal static string ParameterBindingIllegalType => ResourceManager.GetString("ParameterBindingIllegalType", resourceCulture);

	internal static string ReflectedActionDescriptor_ParameterCannotBeNull => ResourceManager.GetString("ReflectedActionDescriptor_ParameterCannotBeNull", resourceCulture);

	internal static string ReflectedActionDescriptor_ParameterNotInDictionary => ResourceManager.GetString("ReflectedActionDescriptor_ParameterNotInDictionary", resourceCulture);

	internal static string ReflectedActionDescriptor_ParameterValueHasWrongType => ResourceManager.GetString("ReflectedActionDescriptor_ParameterValueHasWrongType", resourceCulture);

	internal static string ReflectedHttpActionDescriptor_CannotCallOpenGenericMethods => ResourceManager.GetString("ReflectedHttpActionDescriptor_CannotCallOpenGenericMethods", resourceCulture);

	internal static string Request_RequestContextMustNotBeNull => ResourceManager.GetString("Request_RequestContextMustNotBeNull", resourceCulture);

	internal static string RequestContextConflict => ResourceManager.GetString("RequestContextConflict", resourceCulture);

	internal static string RequestIsNull => ResourceManager.GetString("RequestIsNull", resourceCulture);

	internal static string RequestNotAuthorized => ResourceManager.GetString("RequestNotAuthorized", resourceCulture);

	internal static string ResourceNotFound => ResourceManager.GetString("ResourceNotFound", resourceCulture);

	internal static string ResponseMessageResultConverter_NullHttpResponseMessage => ResourceManager.GetString("ResponseMessageResultConverter_NullHttpResponseMessage", resourceCulture);

	internal static string Route_AddRemoveWithNoKeyNotSupported => ResourceManager.GetString("Route_AddRemoveWithNoKeyNotSupported", resourceCulture);

	internal static string Route_CannotHaveCatchAllInMultiSegment => ResourceManager.GetString("Route_CannotHaveCatchAllInMultiSegment", resourceCulture);

	internal static string Route_CannotHaveConsecutiveParameters => ResourceManager.GetString("Route_CannotHaveConsecutiveParameters", resourceCulture);

	internal static string Route_CannotHaveConsecutiveSeparators => ResourceManager.GetString("Route_CannotHaveConsecutiveSeparators", resourceCulture);

	internal static string Route_CatchAllMustBeLast => ResourceManager.GetString("Route_CatchAllMustBeLast", resourceCulture);

	internal static string Route_InvalidParameterName => ResourceManager.GetString("Route_InvalidParameterName", resourceCulture);

	internal static string Route_InvalidRouteTemplate => ResourceManager.GetString("Route_InvalidRouteTemplate", resourceCulture);

	internal static string Route_MismatchedParameter => ResourceManager.GetString("Route_MismatchedParameter", resourceCulture);

	internal static string Route_RepeatedParameter => ResourceManager.GetString("Route_RepeatedParameter", resourceCulture);

	internal static string Route_ValidationMustBeStringOrCustomConstraint => ResourceManager.GetString("Route_ValidationMustBeStringOrCustomConstraint", resourceCulture);

	internal static string RouteCollection_NameNotFound => ResourceManager.GetString("RouteCollection_NameNotFound", resourceCulture);

	internal static string RoutePrefix_CannotSupportMultiRoutePrefix => ResourceManager.GetString("RoutePrefix_CannotSupportMultiRoutePrefix", resourceCulture);

	internal static string RoutePrefix_PrefixCannotBeNull => ResourceManager.GetString("RoutePrefix_PrefixCannotBeNull", resourceCulture);

	internal static string SubRouteCollection_DuplicateRouteName => ResourceManager.GetString("SubRouteCollection_DuplicateRouteName", resourceCulture);

	internal static string TraceActionFilterMessage => ResourceManager.GetString("TraceActionFilterMessage", resourceCulture);

	internal static string TraceActionInvokeMessage => ResourceManager.GetString("TraceActionInvokeMessage", resourceCulture);

	internal static string TraceActionReturnValue => ResourceManager.GetString("TraceActionReturnValue", resourceCulture);

	internal static string TraceActionSelectedMessage => ResourceManager.GetString("TraceActionSelectedMessage", resourceCulture);

	internal static string TraceBeginParameterBind => ResourceManager.GetString("TraceBeginParameterBind", resourceCulture);

	internal static string TraceCancelledMessage => ResourceManager.GetString("TraceCancelledMessage", resourceCulture);

	internal static string TraceEndParameterBind => ResourceManager.GetString("TraceEndParameterBind", resourceCulture);

	internal static string TraceEndParameterBindNoBind => ResourceManager.GetString("TraceEndParameterBindNoBind", resourceCulture);

	internal static string TraceGetPerRequestFormatterEndMessage => ResourceManager.GetString("TraceGetPerRequestFormatterEndMessage", resourceCulture);

	internal static string TraceGetPerRequestFormatterEndMessageNew => ResourceManager.GetString("TraceGetPerRequestFormatterEndMessageNew", resourceCulture);

	internal static string TraceGetPerRequestFormatterMessage => ResourceManager.GetString("TraceGetPerRequestFormatterMessage", resourceCulture);

	internal static string TraceGetPerRequestNullFormatterEndMessage => ResourceManager.GetString("TraceGetPerRequestNullFormatterEndMessage", resourceCulture);

	internal static string TraceHttpControllerTypeResolverError => ResourceManager.GetString("TraceHttpControllerTypeResolverError", resourceCulture);

	internal static string TraceInvokingAction => ResourceManager.GetString("TraceInvokingAction", resourceCulture);

	internal static string TraceModelStateErrorMessage => ResourceManager.GetString("TraceModelStateErrorMessage", resourceCulture);

	internal static string TraceModelStateInvalidMessage => ResourceManager.GetString("TraceModelStateInvalidMessage", resourceCulture);

	internal static string TraceNegotiateFormatter => ResourceManager.GetString("TraceNegotiateFormatter", resourceCulture);

	internal static string TraceNoneObjectMessage => ResourceManager.GetString("TraceNoneObjectMessage", resourceCulture);

	internal static string TraceReadFromStreamMessage => ResourceManager.GetString("TraceReadFromStreamMessage", resourceCulture);

	internal static string TraceReadFromStreamValueMessage => ResourceManager.GetString("TraceReadFromStreamValueMessage", resourceCulture);

	internal static string TraceRequestCompleteMessage => ResourceManager.GetString("TraceRequestCompleteMessage", resourceCulture);

	internal static string TraceRouteMessage => ResourceManager.GetString("TraceRouteMessage", resourceCulture);

	internal static string TraceSelectedFormatter => ResourceManager.GetString("TraceSelectedFormatter", resourceCulture);

	internal static string TraceUnknownMessage => ResourceManager.GetString("TraceUnknownMessage", resourceCulture);

	internal static string TraceValidModelState => ResourceManager.GetString("TraceValidModelState", resourceCulture);

	internal static string TraceWriteToStreamMessage => ResourceManager.GetString("TraceWriteToStreamMessage", resourceCulture);

	internal static string TypeInstanceMustNotBeNull => ResourceManager.GetString("TypeInstanceMustNotBeNull", resourceCulture);

	internal static string TypeMethodMustNotReturnNull => ResourceManager.GetString("TypeMethodMustNotReturnNull", resourceCulture);

	internal static string TypePropertyMustNotBeNull => ResourceManager.GetString("TypePropertyMustNotBeNull", resourceCulture);

	internal static string UnsupportedMediaType => ResourceManager.GetString("UnsupportedMediaType", resourceCulture);

	internal static string UnsupportedMediaTypeNoContentType => ResourceManager.GetString("UnsupportedMediaTypeNoContentType", resourceCulture);

	internal static string UrlHelper_LinkMustNotReturnNull => ResourceManager.GetString("UrlHelper_LinkMustNotReturnNull", resourceCulture);

	internal static string ValidatableObjectAdapter_IncompatibleType => ResourceManager.GetString("ValidatableObjectAdapter_IncompatibleType", resourceCulture);

	internal static string Validation_ValueNotFound => ResourceManager.GetString("Validation_ValueNotFound", resourceCulture);

	internal static string ValidationAttributeOnField => ResourceManager.GetString("ValidationAttributeOnField", resourceCulture);

	internal static string ValidationAttributeOnNonPublicProperty => ResourceManager.GetString("ValidationAttributeOnNonPublicProperty", resourceCulture);

	internal static string ValidModelState => ResourceManager.GetString("ValidModelState", resourceCulture);

	internal static string ValueProviderFactory_Cannot_Create => ResourceManager.GetString("ValueProviderFactory_Cannot_Create", resourceCulture);

	internal static string ValueProviderResult_ConversionThrew => ResourceManager.GetString("ValueProviderResult_ConversionThrew", resourceCulture);

	internal static string ValueProviderResult_NoConverterExists => ResourceManager.GetString("ValueProviderResult_NoConverterExists", resourceCulture);

	internal SRResources()
	{
	}
}
