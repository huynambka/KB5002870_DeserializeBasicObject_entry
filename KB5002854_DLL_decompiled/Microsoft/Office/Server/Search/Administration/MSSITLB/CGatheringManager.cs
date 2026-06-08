using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[CoClass(typeof(CGatheringManagerClass))]
[ComImport]
[Guid("0FF1CE16-0138-0000-0000-000000000000")]
public interface CGatheringManager : IGatherManagerAdmin
{
}
