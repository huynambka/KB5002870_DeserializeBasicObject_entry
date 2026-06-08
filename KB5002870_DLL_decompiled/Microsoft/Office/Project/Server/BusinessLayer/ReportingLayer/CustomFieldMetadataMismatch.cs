using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[Flags]
internal enum CustomFieldMetadataMismatch
{
	NoMismatch = 0,
	NotFoundOnRDB = 1,
	StorageTypeMismatch = 2,
	NotFoundOnPublishedDB = 4,
	MustWait = 3
}
