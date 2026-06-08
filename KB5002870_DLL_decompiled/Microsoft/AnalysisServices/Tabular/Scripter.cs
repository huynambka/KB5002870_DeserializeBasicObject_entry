using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.AnalysisServices.Tabular;

public static class Scripter
{
	public static IEnumerable<XElement> ScriptCreateModelAsXElements(Model model, string databaseId, int dbCompatibilityLevel = 1200)
	{
		if (string.IsNullOrEmpty(databaseId))
		{
			throw new ArgumentNullException("databaseId");
		}
		if (dbCompatibilityLevel < 1200)
		{
			throw new ArgumentOutOfRangeException("dbCompatibilityLevel");
		}
		if (dbCompatibilityLevel < model.CompatLevelRequirement)
		{
			throw new InvalidOperationException(TomSR.Exception_CompatLevelIsNotSupported(dbCompatibilityLevel.ToString(), model.CompatLevelRequirement.ToString(), model.CompatLevelRequestingPath));
		}
		XElement alterModelStatement = DdlUtil.FormatAlterSingleObject(databaseId, dbCompatibilityLevel, model);
		XElement createChildrenObjectsStatementElement = null;
		if (model.GetAllDescendants().Any())
		{
			createChildrenObjectsStatementElement = DdlUtil.FormatCreate(databaseId, dbCompatibilityLevel, model.GetAllDescendants().ToList(), WriteOptions.ForceWriteObjectPath);
		}
		yield return alterModelStatement;
		if (createChildrenObjectsStatementElement != null)
		{
			yield return createChildrenObjectsStatementElement;
		}
	}

	public static XElement ScriptUpgradeModelAsXElement(Model model, string databaseId)
	{
		if (string.IsNullOrEmpty(databaseId))
		{
			throw new ArgumentNullException("databaseId");
		}
		List<MetadataObject> list = new List<MetadataObject>();
		list.Add(model);
		list.AddRange(model.GetAllDescendants());
		XElement result = null;
		if (list.Any())
		{
			result = DdlUtil.FormatUpgrade(databaseId, 1200, list, WriteOptions.ForceWriteObjectPath);
		}
		return result;
	}

	public static XElement ScriptBatchAsXElement(bool isTransactional)
	{
		return DdlUtil.GetBatchElement(isTransactional);
	}
}
