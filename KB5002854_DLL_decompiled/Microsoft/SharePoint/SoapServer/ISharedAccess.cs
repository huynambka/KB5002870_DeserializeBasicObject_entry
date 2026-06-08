using System;

namespace Microsoft.SharePoint.SoapServer;

public interface ISharedAccess
{
	bool IsOnlyClient(Guid id);
}
