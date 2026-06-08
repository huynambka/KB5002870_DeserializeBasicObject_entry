using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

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
				ResourceManager resourceManager = new ResourceManager("Microsoft.Ceres.ContentEngine.Parsing.Evaluators.Resources", typeof(Resources).Assembly);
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

	internal static string SF_DocumentParserError => ResourceManager.GetString("SF_DocumentParserError", resourceCulture);

	internal static string SF_DocumentParserErrorInvalidEncodingName => ResourceManager.GetString("SF_DocumentParserErrorInvalidEncodingName", resourceCulture);

	internal static string SF_DocumentParserErrorOutputSizeBeyondLimit => ResourceManager.GetString("SF_DocumentParserErrorOutputSizeBeyondLimit", resourceCulture);

	internal static string SF_DocumentPartiallyProcessed => ResourceManager.GetString("SF_DocumentPartiallyProcessed", resourceCulture);

	internal static string SF_EndlessParsingError => ResourceManager.GetString("SF_EndlessParsingError", resourceCulture);

	internal static string SF_MoreThanOneXmlElementInField => ResourceManager.GetString("SF_MoreThanOneXmlElementInField", resourceCulture);

	internal static string SF_TimeOut => ResourceManager.GetString("SF_TimeOut", resourceCulture);

	internal static string SF_TooMuchInvalidCodePoint => ResourceManager.GetString("SF_TooMuchInvalidCodePoint", resourceCulture);

	internal Resources()
	{
	}
}
