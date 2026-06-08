using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class DMHierarchyUtils
{
	public const string EMPTY_HIERARCHY_NAMES_O15 = "UnnamedHierarchies";

	public const string EMPTY_HIERARCHY_NAMES_DENALI = "EmptyHierarchyNames";

	public const string NODE_HIERARCHY_NAME_COLLECTION = "HierarchyNames";

	public const string NODE_HIERARCHY_NAME = "Value";

	public const char HIERARCHY_NAMES_DELIMITER = ',';

	public static IEnumerable<DataModelingHierarchy> ReadNonEmptyHierarchies(DataModelingHierarchyCollection parent, DataModelingTableAmo table)
	{
		foreach (Hierarchy item in (ModelComponentCollection)table.Dimension.Hierarchies)
		{
			Hierarchy h = item;
			yield return LoadHierarchy(parent, h);
		}
	}

	public static void WriteNonEmptyHierarchies(DataModelingTableAmo table, ICollection<DataModelingHierarchy> hierarchies)
	{
		HierarchyCollection hierarchies2 = table.Dimension.Hierarchies;
		((ModelComponentCollection)hierarchies2).Clear();
		foreach (DataModelingHierarchy hierarchy in hierarchies)
		{
			if (hierarchy.Levels.Count() != 0)
			{
				Hierarchy val = BuildAMOHierarchy(hierarchies2, hierarchy, table.Sandbox);
				hierarchies2.Add(val);
			}
		}
		table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.Dimension, (UpdateOptions)1);
		table.SandboxImpl.UpdateServerObject((MajorObject)(object)table.SandboxImpl.Cube, (UpdateOptions)1);
		table.Sandbox.RequireProcessRecalc();
		table.Sandbox.RequireMetadataDirty();
	}

	public static IEnumerable<string> GetEmptyHierarchies(ICollection<DataModelingHierarchy> hierarchies)
	{
		foreach (DataModelingHierarchy hierarchy in hierarchies)
		{
			if (hierarchy.Levels.Count() == 0)
			{
				yield return hierarchy.Name;
			}
		}
	}

	private static Hierarchy BuildAMOHierarchy(HierarchyCollection hierarchyCollection, DataModelingHierarchy modelingHierarchy, DataModelingSandbox sandbox)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		string name = modelingHierarchy.Name;
		Hierarchy val = new Hierarchy(((NamedComponentCollection)hierarchyCollection).GetNewName(name), ((NamedComponentCollection)hierarchyCollection).GetNewID(name));
		((NamedComponent)val).Description = modelingHierarchy.Description;
		modelingHierarchy.Translations.CopyTo(val.Translations);
		foreach (DataModelingHierarchyLevel level in modelingHierarchy.Levels)
		{
			val.Levels.Add(BuildAMOLevel(level, ((NamedComponentCollection)val.Levels).GetNewID(level.Name), sandbox));
		}
		return val;
	}

	private static Level BuildAMOLevel(DataModelingHierarchyLevel modelingLevel, string id, DataModelingSandbox sandbox)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ColumnRef columnRef = modelingLevel.ColumnRef;
		DataModelingColumnAmo dataModelingColumnAmo = (DataModelingColumnAmo)columnRef.Resolve(sandbox);
		Level val = new Level(modelingLevel.Name, id);
		val.SourceAttribute = dataModelingColumnAmo.Attribute;
		val.HideMemberIf = modelingLevel.HideValueIf;
		((NamedComponent)val).Description = modelingLevel.Description;
		modelingLevel.Translations.CopyTo(val.Translations);
		return val;
	}

	private static DataModelingHierarchy LoadHierarchy(DataModelingHierarchyCollection parentCollection, Hierarchy h)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		DataModelingHierarchy dataModelingHierarchy = new DataModelingHierarchy(parentCollection, ((NamedComponent)h.Parent).Name, ((NamedComponent)h).ID);
		dataModelingHierarchy.Name = ((NamedComponent)h).Name;
		dataModelingHierarchy.Description = ((NamedComponent)h).Description;
		dataModelingHierarchy.Translations.CopyFrom(h.Translations);
		foreach (Level item in (ModelComponentCollection)h.Levels)
		{
			Level val = item;
			DataModelingHierarchyLevel dataModelingHierarchyLevel = new DataModelingHierarchyLevel(dataModelingHierarchy);
			dataModelingHierarchyLevel.Name = ((NamedComponent)val).Name;
			dataModelingHierarchyLevel.Description = ((NamedComponent)val).Description;
			dataModelingHierarchyLevel.ColumnRef = new ColumnRef(((NamedComponent)val.ParentDimension).Name, ((NamedComponent)val.SourceAttribute).Name);
			dataModelingHierarchyLevel.HideValueIf = val.HideMemberIf;
			dataModelingHierarchyLevel.Translations.CopyFrom(val.Translations);
			dataModelingHierarchy.AddLevel(dataModelingHierarchyLevel);
		}
		return dataModelingHierarchy;
	}

	public static DataModelingHierarchy LoadEmptyHierarchy(DataModelingHierarchyCollection collection, string emptyHierarchyName, DataModelingTable table)
	{
		DataModelingHierarchy dataModelingHierarchy = new DataModelingHierarchy(collection, table.Name);
		dataModelingHierarchy.Name = emptyHierarchyName;
		dataModelingHierarchy.Description = string.Empty;
		return dataModelingHierarchy;
	}

	public static DataModelingHierarchy LoadEmptyHierarchy(string emptyHierarchyName, DataModelingTable table)
	{
		DataModelingHierarchy dataModelingHierarchy = new DataModelingHierarchy(table.Hierarchies, table.Name);
		dataModelingHierarchy.Name = emptyHierarchyName;
		dataModelingHierarchy.Description = string.Empty;
		return dataModelingHierarchy;
	}
}
