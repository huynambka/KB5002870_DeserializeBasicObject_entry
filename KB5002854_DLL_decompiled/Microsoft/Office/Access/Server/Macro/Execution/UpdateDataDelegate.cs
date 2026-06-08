using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void UpdateDataDelegate(string parameter, string moniker, string listName, KeyValuePair[] keys, KeyValuePair[] values, KeyValuePair[] oldValues, IMSysAso msysAso);
