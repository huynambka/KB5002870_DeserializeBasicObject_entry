using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FileVersionEventType", ServerTypeId = "{44282FBA-E69B-4928-8306-4957E5FB2AA3}")]
[SubsetCallableType]
internal enum SPFileVersionEventType : short
{
	Share = 1,
	Rename = 2,
	Restore = 3,
	MaxServerType = 28671,
	FromClient = 28672
}
