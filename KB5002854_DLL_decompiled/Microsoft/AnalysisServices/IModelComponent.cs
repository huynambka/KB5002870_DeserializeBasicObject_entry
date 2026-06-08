using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("3DA9FC8D-5AEA-404e-9C73-F9F393B9FFD3")]
public interface IModelComponent : IComponent, IDisposable
{
	IModelComponentCollection OwningCollection { get; set; }

	IModelComponent Parent { get; }

	string FriendlyPath { get; }
}
