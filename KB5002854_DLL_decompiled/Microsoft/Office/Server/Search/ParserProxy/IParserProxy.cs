using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.ParserProxy;

[Guid("0FF1CE16-0185-0000-0000-000000000000")]
[InterfaceType(ComInterfaceType.InterfaceIsDual)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IParserProxy
{
	ulong Parse(string filePath, uint docId, string formatId, out string fileParsedContent, out string fileFormat, out string errorMessage);
}
