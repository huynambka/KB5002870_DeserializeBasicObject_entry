using System;

namespace Microsoft.Office.Access.Server.Host;

[Flags]
internal enum ExcelServerFeature
{
	None = 0,
	GetImageAllowSize = 1,
	RestApi = 2,
	ExternalData = 4,
	LoadBIFF8 = 8,
	Editing = 0x10,
	ScratchPad = 0x20,
	JSOM = 0x40,
	API = 0x80,
	ResourceThrottling = 0x100,
	LiveIdReAuthentication = 0x200,
	PrivacyStatementAndTermsOfUse = 0x400,
	Evaluation = 0x800,
	WebPart = 0x1000,
	DataCenterUpgrade = 0x2000
}
