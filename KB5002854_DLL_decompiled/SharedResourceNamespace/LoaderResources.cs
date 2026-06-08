using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SharedResourceNamespace;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
internal class LoaderResources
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
				ResourceManager resourceManager = new ResourceManager("Microsoft.Owin.Host.SystemWeb.App_Packages.Owin.Loader.LoaderResources", typeof(LoaderResources).Assembly);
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

	internal static string AssemblyNotFound => ResourceManager.GetString("AssemblyNotFound", resourceCulture);

	internal static string ClassNotFoundInAssembly => ResourceManager.GetString("ClassNotFoundInAssembly", resourceCulture);

	internal static string Exception_AttributeNameConflict => ResourceManager.GetString("Exception_AttributeNameConflict", resourceCulture);

	internal static string Exception_StartupTypeConflict => ResourceManager.GetString("Exception_StartupTypeConflict", resourceCulture);

	internal static string FriendlyNameMismatch => ResourceManager.GetString("FriendlyNameMismatch", resourceCulture);

	internal static string MethodNotFoundInClass => ResourceManager.GetString("MethodNotFoundInClass", resourceCulture);

	internal static string NoAssemblyWithStartupClass => ResourceManager.GetString("NoAssemblyWithStartupClass", resourceCulture);

	internal static string NoOwinStartupAttribute => ResourceManager.GetString("NoOwinStartupAttribute", resourceCulture);

	internal static string StartupTypePropertyEmpty => ResourceManager.GetString("StartupTypePropertyEmpty", resourceCulture);

	internal static string StartupTypePropertyMissing => ResourceManager.GetString("StartupTypePropertyMissing", resourceCulture);

	internal static string TypeOrMethodNotFound => ResourceManager.GetString("TypeOrMethodNotFound", resourceCulture);

	internal static string UnexpectedMethodSignature => ResourceManager.GetString("UnexpectedMethodSignature", resourceCulture);

	internal LoaderResources()
	{
	}
}
