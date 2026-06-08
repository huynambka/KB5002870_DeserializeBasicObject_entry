using System;

namespace Microsoft.Office.Access.Services.Data;

[Imported]
[Serializable]
public class DataMacroInstance
{
	[IntrinsicProperty]
	[PreserveCase]
	public KeyValuePair[] ReturnVars { get; set; }

	[IntrinsicProperty]
	[PreserveCase]
	public string SessionId { get; set; }
}
