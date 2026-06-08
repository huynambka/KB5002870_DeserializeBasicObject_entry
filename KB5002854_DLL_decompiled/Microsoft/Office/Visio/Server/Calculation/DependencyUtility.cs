using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Calculation;

internal static class DependencyUtility
{
	private static Dictionary<string, ImplicitFunctionReferenceMethod> ImplicitFunctionReferenceTable = CreateImplicitFunctionReferenceTable();

	internal static string TreeRefToString(TreeRef treeRef)
	{
		switch (treeRef.TypeCode)
		{
		case 0:
			return string.Empty;
		case 1:
			return "Document";
		case 4:
			return string.Format(CultureInfo.InvariantCulture, "Style{0}", new object[1] { treeRef.ID1 });
		case 2:
			if (treeRef.ID2 >= 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "Master{0}Shape{1}", new object[2] { treeRef.ID1, treeRef.ID2 });
			}
			return string.Format(CultureInfo.InvariantCulture, "Master{0}", new object[1] { treeRef.ID1 });
		case 3:
			if (treeRef.ID2 >= 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "Page{0}Shape{1}", new object[2] { treeRef.ID1, treeRef.ID2 });
			}
			return string.Format(CultureInfo.InvariantCulture, "Page{0}", new object[1] { treeRef.ID1 });
		default:
			throw new InvalidOperationException();
		}
	}

	internal static ImplicitFunctionReferenceMethod TryGetImplicitFunctionReferences(string functionName)
	{
		if (ImplicitFunctionReferenceTable.TryGetValue(functionName, out var value))
		{
			return value;
		}
		return null;
	}

	private static Dictionary<string, ImplicitFunctionReferenceMethod> CreateImplicitFunctionReferenceTable()
	{
		ImplicitFunctionReferenceTable = new Dictionary<string, ImplicitFunctionReferenceMethod>();
		ImplicitFunctionReferenceTable.Add("NOW", ImplicitRefFunctions.Now);
		ImplicitFunctionReferenceTable.Add("LOC", ImplicitRefFunctions.Loc);
		ImplicitFunctionReferenceTable.Add("PAR", ImplicitRefFunctions.Loc);
		ImplicitFunctionReferenceTable.Add("LOCTOLOC", ImplicitRefFunctions.LocToLoc);
		ImplicitFunctionReferenceTable.Add("LOCTOPAR", ImplicitRefFunctions.LocToLoc);
		ImplicitFunctionReferenceTable.Add("ANGLETOLOC", ImplicitRefFunctions.LocToLoc);
		ImplicitFunctionReferenceTable.Add("ANGLETOPAR", ImplicitRefFunctions.LocToLoc);
		ImplicitFunctionReferenceTable.Add("DOCLASTSAVE", ImplicitRefFunctions.DocLastSave);
		ImplicitFunctionReferenceTable.Add("DOCLASTEDIT", ImplicitRefFunctions.DocLastEdit);
		ImplicitFunctionReferenceTable.Add("DIRECTORY", ImplicitRefFunctions.DocPath);
		ImplicitFunctionReferenceTable.Add("FILENAME", ImplicitRefFunctions.DocPath);
		ImplicitFunctionReferenceTable.Add("HYPERLINKBASE", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("VERSION", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("CREATOR", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("DESCRIPTION", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("KEYWORDS", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("SUBJECT", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("TITLE", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("MANAGER", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("COMPANY", ImplicitRefFunctions.DocSummary);
		ImplicitFunctionReferenceTable.Add("CATEGORY", ImplicitRefFunctions.DocSummary);
		return ImplicitFunctionReferenceTable;
	}
}
