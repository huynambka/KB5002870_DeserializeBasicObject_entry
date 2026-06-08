using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.Http.Owin.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class OwinResources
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
				ResourceManager resourceManager = new ResourceManager("System.Web.Http.Owin.Properties.OwinResources", typeof(OwinResources).Assembly);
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

	internal static string HttpAuthenticationChallengeContext_RequestMustNotBeNull => ResourceManager.GetString("HttpAuthenticationChallengeContext_RequestMustNotBeNull", resourceCulture);

	internal static string HttpAuthenticationContext_RequestMustNotBeNull => ResourceManager.GetString("HttpAuthenticationContext_RequestMustNotBeNull", resourceCulture);

	internal static string IAuthenticationManagerNotAvailable => ResourceManager.GetString("IAuthenticationManagerNotAvailable", resourceCulture);

	internal static string OwinContext_NullRequest => ResourceManager.GetString("OwinContext_NullRequest", resourceCulture);

	internal static string OwinContext_NullResponse => ResourceManager.GetString("OwinContext_NullResponse", resourceCulture);

	internal static string Request_RequestContextMustNotBeNull => ResourceManager.GetString("Request_RequestContextMustNotBeNull", resourceCulture);

	internal static string SendAsync_ReturnedNull => ResourceManager.GetString("SendAsync_ReturnedNull", resourceCulture);

	internal static string TypePropertyMustNotBeNull => ResourceManager.GetString("TypePropertyMustNotBeNull", resourceCulture);

	internal OwinResources()
	{
	}
}
