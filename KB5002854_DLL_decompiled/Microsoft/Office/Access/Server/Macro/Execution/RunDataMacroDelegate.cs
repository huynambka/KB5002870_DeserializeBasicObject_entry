using System;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal delegate void RunDataMacroDelegate(string parameter, Guid parentSiteId, string webUrl, string listName, string macroName, WorkflowInitiationData workflowInitiationData);
