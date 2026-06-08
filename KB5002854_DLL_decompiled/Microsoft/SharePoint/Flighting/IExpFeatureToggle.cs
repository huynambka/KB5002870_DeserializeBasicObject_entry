using System.CodeDom.Compiler;

namespace Microsoft.SharePoint.Flighting;

[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
public interface IExpFeatureToggle : IExpFeature
{
	bool Enabled { get; }

	string ActiveFlight { get; }
}
