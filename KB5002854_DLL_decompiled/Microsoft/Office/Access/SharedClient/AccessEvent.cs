using System;

namespace Microsoft.Office.Access.SharedClient;

[NamedValues]
[PreserveCase]
public enum AccessEvent
{
	onclick,
	ondblclick,
	afterupdate,
	ondirty,
	onchange,
	oncurrent,
	onload,
	onapplyfilter
}
