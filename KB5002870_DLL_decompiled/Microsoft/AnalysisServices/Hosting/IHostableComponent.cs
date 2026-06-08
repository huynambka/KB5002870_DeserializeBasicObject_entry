using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Hosting;

[Guid("6173411B-3BB9-476e-A94F-9F6BD3F2929D")]
public interface IHostableComponent
{
	IServiceProvider Host { get; set; }
}
