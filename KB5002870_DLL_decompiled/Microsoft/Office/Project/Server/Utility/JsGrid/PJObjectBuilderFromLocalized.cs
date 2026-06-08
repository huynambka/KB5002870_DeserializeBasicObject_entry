using System;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

public delegate bool PJObjectBuilderFromLocalized(Guid? recordKey, string fieldKey, string locValue, out object createdObject);
