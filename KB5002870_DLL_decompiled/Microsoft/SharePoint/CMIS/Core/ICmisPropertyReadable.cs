using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

public interface ICmisPropertyReadable
{
	string LocalName { get; }

	string DisplayName { get; }

	string QueryName { get; }

	cmisProperty OriginalCmisObject { get; set; }

	SPListItemVersion TargetListItemVersion { get; set; }

	object[] GetValue();
}
