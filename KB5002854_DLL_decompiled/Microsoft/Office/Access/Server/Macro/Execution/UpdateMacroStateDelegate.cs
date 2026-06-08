using Microsoft.Office.Access.Server.Data;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void UpdateMacroStateDelegate(string parameter, string macroId, DataMacroInstanceState instance);
