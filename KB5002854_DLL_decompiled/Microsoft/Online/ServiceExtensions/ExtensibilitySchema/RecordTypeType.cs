using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum RecordTypeType
{
	A = 4,
	AutoDiscoverCNAME = 3,
	CNAME = 0,
	MX = 1,
	SPF = 2
}
