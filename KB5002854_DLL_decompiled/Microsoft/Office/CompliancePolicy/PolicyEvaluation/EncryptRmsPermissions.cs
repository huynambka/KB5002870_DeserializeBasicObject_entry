using System;

namespace Microsoft.Office.CompliancePolicy.PolicyEvaluation;

[Flags]
public enum EncryptRmsPermissions
{
	None = 0,
	EncryptDocumentBrowserView = 1,
	EncryptAllowPrinting = 2,
	EncryptAllowScripts = 4,
	EncryptAllowWriteCopy = 8
}
