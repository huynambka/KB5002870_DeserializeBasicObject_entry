using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[CoClass(typeof(CTripoliPiMgrClass))]
[ComImport]
[Guid("88DCF6D1-B636-4459-80A6-6B376F44B339")]
public interface CTripoliPiMgr : IFTEPluginManager
{
}
