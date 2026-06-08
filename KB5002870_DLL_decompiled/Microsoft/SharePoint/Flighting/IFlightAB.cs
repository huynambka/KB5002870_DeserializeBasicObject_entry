using System;
using System.CodeDom.Compiler;

namespace Microsoft.SharePoint.Flighting;

[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
public interface IFlightAB : IFlight
{
	DateTime EndTimeUtc { get; }

	string RotationSeed { get; }
}
