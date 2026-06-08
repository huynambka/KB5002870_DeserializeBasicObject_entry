namespace Microsoft.SharePoint.Portal.WebControls;

internal class WSRPConstants
{
	internal class PortletMode
	{
		internal const string Edit = "wsrp:edit";

		internal const string View = "wsrp:view";

		internal const string Help = "wsrp:help";

		internal const string Preview = "wsrp:preview";
	}

	internal class WindowState
	{
		internal const string Normal = "wsrp:normal";

		internal const string Minimized = "wsrp:minimized";
	}

	internal class Authentication
	{
		internal const string None = "wsrp:none";

		internal const string Password = "wsrp:password";
	}

	internal const string WSRPIsAnonymous = "WSRPIsAnonymous";

	internal const string WSRPPortletHandle = "WSRPPortletHandle";

	internal const string WSRPPortletState = "WSRPPortletState";

	internal const string WSRPRegistrationHandle = "WSRPRegistrationHandle";

	internal const string WSRPRegistrationState = "WSRPRegistrationState";

	internal const string WSRPSessionId = "WSRPSessionId";

	internal const string WSRPSessionExpiry = "WSRPSessionExpiry";

	internal const string ControlIdTemplate = "{0}_{1}";

	internal const string WSRPContentContainer = "WSRPContentContainer";

	internal const string WSRPSsoApplicationName = "WSRPSsoApplication";

	internal const string WSRPMarkupUrl = "WSRPMarkupUrl";

	internal const string WSRPModeParameter = "WSRPMode";

	internal const string WSRPWindowStateParameter = "WSRPWindowState";

	internal const string WSRPQualifiedName = "WSRPQualifiedName";

	internal const string WSRPAllowScripts = "WSRPAllowScripts";

	internal const string WSRPAction = "WSRPAction";

	internal const string NamespaceDelimiter = "_";

	internal const string WSRPIFrameNamePrefix = "WSRPIFrame";

	internal const string WSRPPlaceHolderDivName = "WSRPPlaceHolderDiv";

	internal const string WSRPRewriteBegin = "wsrp_rewrite?";

	internal const string WSRPRewriteEnd = "/wsrp_rewrite";

	internal const string WSRPBlockingAction = "blockingAction";

	internal const string WSRPRender = "render";

	internal const string WSRPResource = "resource";

	internal const string WSRPUrlType = "wsrp-urlType";

	internal const string WSRPMode = "wsrp-mode";

	internal const string WSRPWindowState = "wsrp-windowState";

	internal const string WSRPNavigationalState = "wsrp-navigationalState";

	internal const string WSRPInteractionState = "wsrp-interactionState";

	internal const string WSRPUrl = "wsrp-url";

	internal const string WSRPRequiresRewrite = "wsrp-requiresRewrite";

	internal const string WSRPFragmentId = "wsrp-fragmentID";

	internal const string WSRPSecureUrl = "wsrp-secureURL";

	internal const string WSRPMarkupProxyPage = "WSRPMarkupProxy.aspx";

	internal const string WSRPCookiePrefix = "WSRPCookie";

	internal const string WSRPProducerName = "WSRPProducer";

	internal const string Template = "wsrp_rewrite?wsrp-urlType={wsrp-urlType}&wsrp-url={wsrp-url}&wsrp-requiresRewrite={wsrp-requiresRewrite}&wsrp-navigationalState={wsrp-navigationalState}&wsrp-interactionState={wsrp-interactionState}&wsrp-mode={wsrp-mode}&wsrp-windowState={wsrp-windowState}&wsrp-fragmentID={wsrp-fragmentID}&wsrp-secureURL={wsrp-secureURL}/wsrp_rewrite";

	internal const string Namespace = "urn:oasis:names:tc:wsrp:v1:types";

	internal const string AccessDenied = "AccessDenied";

	internal const string InconsistentParameters = "InconsistentParameters";

	internal const string InvalidRegistration = "InvalidRegistration";

	internal const string InvalidCookie = "InvalidCookie";

	internal const string InvalidHandle = "InvalidHandle";

	internal const string InvalidSession = "InvalidSession";

	internal const string InvalidUserCategory = "InvalidUserCategory";

	internal const string MissingParameters = "MissingParameters";

	internal const string OperationFailed = "OperationFailed";

	internal const string PortletStateChangeRequired = "PortletStateChangeRequired";

	internal const string UnsupportedLocale = "UnsupportedLocale";

	internal const string UnsupportedMimeType = "UnsupportedMimeType";

	internal const string UnsupportedMode = "UnsupportedMode";

	internal const string UnsupportedWindowState = "UnsupportedWindowState";
}
