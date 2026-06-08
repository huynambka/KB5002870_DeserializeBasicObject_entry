using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Core;

[Guid("3C586F85-9994-4FDF-8DD8-31BB0D583C59")]
public interface IQueryBinding : IBinding, IComponent, IDisposable
{
	string DataSourceID { get; set; }

	string QueryDefinition { get; set; }
}
