using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Owin.Host.SystemWeb;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class Resources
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
				ResourceManager resourceManager = new ResourceManager("Microsoft.Owin.Host.SystemWeb.Resources", typeof(Resources).Assembly);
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

	internal static string Exception_AppLoderFailure => ResourceManager.GetString("Exception_AppLoderFailure", resourceCulture);

	internal static string Exception_CannotRegisterAfterHeadersSent => ResourceManager.GetString("Exception_CannotRegisterAfterHeadersSent", resourceCulture);

	internal static string Exception_DuplicateKey => ResourceManager.GetString("Exception_DuplicateKey", resourceCulture);

	internal static string Exception_HowToDisableAutoAppStartup => ResourceManager.GetString("Exception_HowToDisableAutoAppStartup", resourceCulture);

	internal static string Exception_HowToSpecifyAppStartup => ResourceManager.GetString("Exception_HowToSpecifyAppStartup", resourceCulture);

	internal static string Exception_UnsupportedPipelineStage => ResourceManager.GetString("Exception_UnsupportedPipelineStage", resourceCulture);

	internal static string HttpContext_OwinEnvironmentNotFound => ResourceManager.GetString("HttpContext_OwinEnvironmentNotFound", resourceCulture);

	internal static string Trace_ClientCertException => ResourceManager.GetString("Trace_ClientCertException", resourceCulture);

	internal static string Trace_EntryPointException => ResourceManager.GetString("Trace_EntryPointException", resourceCulture);

	internal static string Trace_OwinCallContextCallbackException => ResourceManager.GetString("Trace_OwinCallContextCallbackException", resourceCulture);

	internal static string Trace_RegisterModuleException => ResourceManager.GetString("Trace_RegisterModuleException", resourceCulture);

	internal static string Trace_RequestDisconnectCallbackExceptions => ResourceManager.GetString("Trace_RequestDisconnectCallbackExceptions", resourceCulture);

	internal static string Trace_ShutdownDetectionSetupException => ResourceManager.GetString("Trace_ShutdownDetectionSetupException", resourceCulture);

	internal static string Trace_ShutdownException => ResourceManager.GetString("Trace_ShutdownException", resourceCulture);

	internal static string Trace_TimerCallbackException => ResourceManager.GetString("Trace_TimerCallbackException", resourceCulture);

	internal static string Trace_WebSocketException => ResourceManager.GetString("Trace_WebSocketException", resourceCulture);

	internal static string Trace_WebSocketsSupportDetected => ResourceManager.GetString("Trace_WebSocketsSupportDetected", resourceCulture);

	internal static string Trace_WebSocketsSupportNotDetected => ResourceManager.GetString("Trace_WebSocketsSupportNotDetected", resourceCulture);

	internal Resources()
	{
	}
}
