using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("BBCC5A46-0217-4a45-ACAE-189239F101BF")]
public interface INamedComponent : IModelComponent, IComponent, IDisposable
{
	string ID { get; set; }

	string Name { get; set; }

	string Description { get; set; }
}
