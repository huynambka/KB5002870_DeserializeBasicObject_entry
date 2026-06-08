using Microsoft.Ceres.CoreServices.Services.DependencyInjection;
using Microsoft.Ceres.CoreServices.Services.Package;

namespace Microsoft.Ceres.ContentEngine.NlpEvaluators;

internal interface IPackageManagerHolder
{
	[Injected(Optional = true)]
	IPackageManager PackageManager { get; set; }
}
