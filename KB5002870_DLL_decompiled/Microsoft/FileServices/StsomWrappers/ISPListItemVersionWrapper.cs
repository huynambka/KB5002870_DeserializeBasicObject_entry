using System;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPListItemVersionWrapper : ISPFieldWrapperValueSource
{
	bool IsCurrent { get; }

	ISPUserWrapper LastModifiedBy { get; }

	DateTime LastModifiedDateTime { get; }

	SPFileLevel Level { get; }

	ISPListItemWrapper ListItem { get; }

	int VersionId { get; }

	string VersionLabel { get; }

	void Delete();

	void Restore();
}
