using System.Data;
using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void OpenResultSetDelegate(string parameter, string source, string restriction, KeyValuePair[] queryParameters, string sortExpression, string moniker, out DataTable table);
