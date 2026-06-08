using System;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

public delegate TextConverter PJTextConvGenerator(Guid? recordKey);
