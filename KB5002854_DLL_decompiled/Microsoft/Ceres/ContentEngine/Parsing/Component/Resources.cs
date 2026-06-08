using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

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
				ResourceManager resourceManager = new ResourceManager("Microsoft.Ceres.ContentEngine.Parsing.Component.Resources", typeof(Resources).Assembly);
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

	internal static string SF_CannotRemoveBuiltInFormat => ResourceManager.GetString("SF_CannotRemoveBuiltInFormat", resourceCulture);

	internal static string SF_CannotRemoveFormatBindToBuiltInFormatHandler => ResourceManager.GetString("SF_CannotRemoveFormatBindToBuiltInFormatHandler", resourceCulture);

	internal static string SF_CannotUpdateBuiltInFomatHandler => ResourceManager.GetString("SF_CannotUpdateBuiltInFomatHandler", resourceCulture);

	internal static string SF_ComponentNotConfigured => ResourceManager.GetString("SF_ComponentNotConfigured", resourceCulture);

	internal static string SF_ComponentNotOnPrimaryAdminNode => ResourceManager.GetString("SF_ComponentNotOnPrimaryAdminNode", resourceCulture);

	internal static string SF_DocumentParserError => ResourceManager.GetString("SF_DocumentParserError", resourceCulture);

	internal static string SF_DocumentParserErrorInvalidEncodingName => ResourceManager.GetString("SF_DocumentParserErrorInvalidEncodingName", resourceCulture);

	internal static string SF_EnableParsingNotSupported => ResourceManager.GetString("SF_EnableParsingNotSupported", resourceCulture);

	internal static string SF_EndlessParsingError => ResourceManager.GetString("SF_EndlessParsingError", resourceCulture);

	internal static string SF_FailedToDeployConfig => ResourceManager.GetString("SF_FailedToDeployConfig", resourceCulture);

	internal static string SF_FailedToLoadClientView => ResourceManager.GetString("SF_FailedToLoadClientView", resourceCulture);

	internal static string SF_PackageNotFountInClientView => ResourceManager.GetString("SF_PackageNotFountInClientView", resourceCulture);

	internal static string SF_TimeOut => ResourceManager.GetString("SF_TimeOut", resourceCulture);

	internal static string SF_TooMuchInvalidCodePoint => ResourceManager.GetString("SF_TooMuchInvalidCodePoint", resourceCulture);

	internal static string SF_UnknownFormat => ResourceManager.GetString("SF_UnknownFormat", resourceCulture);

	internal Resources()
	{
	}
}
