using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[CoClass(typeof(ManageLangResClass))]
[ComImport]
[Guid("0FF1CE16-0145-0000-0000-000000000000")]
public interface ManageLangRes : IManageLanguageResources
{
}
