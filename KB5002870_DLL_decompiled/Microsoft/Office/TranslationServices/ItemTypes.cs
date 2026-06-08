using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "40F02E2A-4A30-472B-88D0-C6A3B73C0FEE", ValueObject = true)]
[Flags]
public enum ItemTypes
{
	Succeeded = 1,
	InProgress = 2,
	NotStarted = 4,
	Failed = 8,
	Canceled = 0x10
}
