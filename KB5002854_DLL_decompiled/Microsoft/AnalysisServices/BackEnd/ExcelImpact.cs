using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class ExcelImpact
{
	private static string[] hierarchiesPathPattern = new string[4] { "Tables", null, "Hierarchies", null };

	private static string[][] ignorablePatternsMatchStart = new string[1][] { new string[1] { "Perspectives" } };

	private static string[][] ignorablePatternsMatch = new string[7][]
	{
		new string[5] { "Tables", null, "Columns", null, "Description" },
		new string[5] { "Tables", null, "Columns", null, "Category" },
		new string[5] { "Tables", null, "Columns", null, "DefaultAggregation" },
		new string[5] { "Tables", null, "Columns", null, "DisplayKey" },
		new string[5] { "Tables", null, "Columns", null, "ImageUrl" },
		new string[5] { "Tables", null, "Columns", null, "TableDetails" },
		new string[5] { "Tables", null, "Columns", null, "DefaultImage" }
	};

	internal List<ImpactEntry> ImpactEntries { get; private set; }

	internal bool IsImpactAvailable { get; private set; }

	private bool IsExcelIgnorableFlagSet { get; set; }

	internal ExcelImpact(IEnumerable<ObjectPathImpactItem> impactItemList)
	{
		ImpactEntries = new List<ImpactEntry>();
		IsImpactAvailable = false;
		foreach (ObjectPathImpactItem impactItem in impactItemList)
		{
			AddImpactItem(impactItem);
		}
	}

	private void AddImpactItem(ObjectPathImpactItem impactItem)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		IsImpactAvailable = true;
		ImpactEntry impactEntry = new ImpactEntry();
		if (IsIgnorableItem(impactItem))
		{
			if (!IsExcelIgnorableFlagSet)
			{
				IsExcelIgnorableFlagSet = true;
				impactEntry.Type = (ImpactType)3;
				impactEntry.OldObject = new string[1] { "ExcelIgnorable" };
				impactEntry.NewObject = new string[1] { "ExcelIgnorable" };
				ImpactEntries.Add(impactEntry);
			}
		}
		else
		{
			if (impactItem.PreviousPath != (ObjectPath)null)
			{
				impactEntry.OldObject = ((impactItem.PreviousPath.ObjectPathArray == null || impactItem.PreviousPath.ObjectPathArray.Length == 0) ? null : impactItem.PreviousPath.ObjectPathArray);
			}
			if (impactItem.Path != (ObjectPath)null)
			{
				impactEntry.NewObject = ((impactItem.Path.ObjectPathArray == null || impactItem.Path.ObjectPathArray.Length == 0) ? null : impactItem.Path.ObjectPathArray);
			}
			ImpactType type = impactItem.Type;
			impactEntry.Type = type;
			ImpactEntries.Add(impactEntry);
		}
	}

	private bool IsIgnorableItem(ObjectPathImpactItem item)
	{
		string[] unused = default(string[]);
		if (item.Path != (ObjectPath)null)
		{
			if (!ignorablePatternsMatchStart.Any((string[] i) => item.Path.MatchStart(i, ref unused)))
			{
				return ignorablePatternsMatch.Any((string[] i) => item.Path.Match(i));
			}
			return true;
		}
		if (item.PreviousPath != (ObjectPath)null)
		{
			if (!ignorablePatternsMatchStart.Any((string[] i) => item.PreviousPath.MatchStart(i, ref unused)))
			{
				return ignorablePatternsMatch.Any((string[] i) => item.PreviousPath.Match(i));
			}
			return true;
		}
		return false;
	}
}
