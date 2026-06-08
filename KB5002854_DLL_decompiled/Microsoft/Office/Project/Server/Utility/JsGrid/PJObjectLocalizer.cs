using System;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

public delegate bool PJObjectLocalizer(Guid? recordKey, string fieldKey, object toLocalize, out string locValue);
