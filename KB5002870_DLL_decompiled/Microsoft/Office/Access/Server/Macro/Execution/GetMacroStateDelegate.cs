using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void GetMacroStateDelegate(string parameter, string macroId, out DataMacroInstanceState instance);
