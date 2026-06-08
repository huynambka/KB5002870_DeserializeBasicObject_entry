using System.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate DataRow ResyncRowDelegate(string parameter, string moniker, IMSysAso msysAso, int rowIndex);
