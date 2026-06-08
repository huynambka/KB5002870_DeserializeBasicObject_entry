using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal delegate PropertyRef[] ImplicitFunctionReferenceMethod(EntryContext context, FormulaToken[] args, CellRefToken lastCellRefToken);
