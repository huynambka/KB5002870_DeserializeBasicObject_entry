using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void DeleteDataDelegate(string parameter, string moniker, string listName, KeyValuePair[] keys, KeyValuePair[] oldValues, IMSysAso msysAso);
