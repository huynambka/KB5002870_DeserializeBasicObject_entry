using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal delegate FormulaToken EvaluateFunctionWithContextMethod(EntryContext context, params FormulaToken[] args);
