using System;

namespace Microsoft.Office.Access.SharedClient.Logic;

[Imported]
[NumericValues]
public enum ActionType
{
	None = -1,
	EditRecord,
	SendEmail,
	ShowErrorMessage,
	SendTextMessage
}
