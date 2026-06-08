using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Flighting;

[GeneratedCode("microsoft.search.platform.parallax.tools.codegenerator.exe", "1.0.0.0")]
public interface IFlight
{
	string Name { get; }

	string NumberLine { get; }

	bool Enabled { get; }

	string Rotate { get; }

	IList<string> RotateOn { get; }

	bool IsCrossWorkload { get; }

	DateTime StartTimeUtc { get; }
}
