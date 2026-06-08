using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

public delegate ConversionType? PJConversionTypeGenerator(string fieldKey, string dsTableName);
