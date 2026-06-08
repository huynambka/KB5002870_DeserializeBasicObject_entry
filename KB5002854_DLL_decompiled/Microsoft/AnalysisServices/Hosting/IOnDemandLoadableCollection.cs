using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Hosting;

[Guid("581524E3-A62D-4ce7-89D1-A8E2BA8D485C")]
public interface IOnDemandLoadableCollection
{
	bool Loaded { get; set; }

	int BlockOnDemandLoad(bool block);
}
