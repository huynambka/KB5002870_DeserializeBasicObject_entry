using System;

namespace Microsoft.Online.ServiceExtensions.ExtensibilitySchema;

[Serializable]
public enum DownloadType
{
	None = 0,
	Office2010 = 1,
	Office2012 = 3,
	OfficeMAC = 2,
	Project = 4,
	Visio = 5
}
