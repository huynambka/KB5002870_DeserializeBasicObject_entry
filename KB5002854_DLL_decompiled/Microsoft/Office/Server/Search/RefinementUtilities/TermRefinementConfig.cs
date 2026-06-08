using System.Globalization;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

internal class TermRefinementConfig
{
	private InheritanceMode inheritanceMode;

	private RefinementConfiguration refinementConfiguration;

	private Term configurationSource;

	internal InheritanceMode InheritanceMode
	{
		get
		{
			return inheritanceMode;
		}
		set
		{
			inheritanceMode = value;
		}
	}

	public Term ConfigurationSource
	{
		get
		{
			return configurationSource;
		}
		set
		{
			configurationSource = value;
		}
	}

	internal RefinerConfiguration[] RefinerConfigurations
	{
		get
		{
			if (refinementConfiguration == null)
			{
				return null;
			}
			return refinementConfiguration.refinerConfigurations;
		}
	}

	public RefinementConfiguration RefinementConfiguration
	{
		get
		{
			return refinementConfiguration;
		}
		set
		{
			refinementConfiguration = value;
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "InheritanceMode: {0}, RefinerConfigs: {1}", new object[2] { inheritanceMode, refinementConfiguration });
	}
}
