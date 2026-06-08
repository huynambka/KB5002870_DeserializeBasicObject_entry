using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Use SPDiagnosticsServiceBase")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IDiagnosticsManager
{
	IEnumerable<IDiagnosticsLevel> GetItems();

	IDiagnosticsLevel GetItem(string name);

	void ResetItem(IDiagnosticsLevel item);

	void SetAll(TraceSeverity traceSeverity, EventSeverity eventSeverity);

	void SetAll(TraceSeverity traceSeverity);

	void ResetAll();

	void Update();
}
