using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Hosting;

[Guid("8DC885C2-F3F9-4a99-BCC9-70401560E952")]
public interface IHostOnDemandLoader
{
	bool LoadCollectionOnDemand(object loadableCollection, object context);
}
