using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal static class ObjectTreeHelper
{
	private static List<ObjectType> allTypesInTopologicalOrder;

	private static List<ObjectType> AllObjectTypesInTopologicalOrder
	{
		get
		{
			if (allTypesInTopologicalOrder == null)
			{
				List<ObjectType> list = new List<ObjectType>(28);
				list.Add(ObjectType.Database);
				list.Add(ObjectType.Model);
				list.Add(ObjectType.Table);
				list.Add(ObjectType.Relationship);
				list.Add(ObjectType.DataSource);
				list.Add(ObjectType.Perspective);
				list.Add(ObjectType.Culture);
				list.Add(ObjectType.Role);
				list.Add(ObjectType.Column);
				list.Add(ObjectType.Partition);
				list.Add(ObjectType.Measure);
				list.Add(ObjectType.Hierarchy);
				list.Add(ObjectType.PerspectiveTable);
				list.Add(ObjectType.ObjectTranslation);
				list.Add(ObjectType.LinguisticMetadata);
				list.Add(ObjectType.RoleMembership);
				list.Add(ObjectType.TablePermission);
				list.Add(ObjectType.AttributeHierarchy);
				list.Add(ObjectType.KPI);
				list.Add(ObjectType.Level);
				list.Add(ObjectType.PerspectiveColumn);
				list.Add(ObjectType.PerspectiveMeasure);
				list.Add(ObjectType.PerspectiveHierarchy);
				list.Add(ObjectType.Annotation);
				allTypesInTopologicalOrder = list;
			}
			return allTypesInTopologicalOrder;
		}
	}

	public static int GetObjectTypeTopologicalOrder(ObjectType t)
	{
		return AllObjectTypesInTopologicalOrder.IndexOf(t);
	}

	public static bool IsObjectComplientWithCompatibilityLevel(ObjectType type, int dbCompatibilityLevel)
	{
		switch (type)
		{
		case ObjectType.Database:
			return true;
		case ObjectType.Model:
		case ObjectType.DataSource:
		case ObjectType.Table:
		case ObjectType.Column:
		case ObjectType.AttributeHierarchy:
		case ObjectType.Partition:
		case ObjectType.Relationship:
		case ObjectType.Measure:
		case ObjectType.Hierarchy:
		case ObjectType.Level:
		case ObjectType.Annotation:
		case ObjectType.KPI:
		case ObjectType.Culture:
		case ObjectType.ObjectTranslation:
		case ObjectType.LinguisticMetadata:
		case ObjectType.Perspective:
		case ObjectType.PerspectiveTable:
		case ObjectType.PerspectiveColumn:
		case ObjectType.PerspectiveHierarchy:
		case ObjectType.PerspectiveMeasure:
		case ObjectType.Role:
		case ObjectType.RoleMembership:
		case ObjectType.TablePermission:
			return true;
		default:
			throw Utils.CreateOopsException("Unknow object type");
		}
	}

	public static bool IsInferredObject(ObjectType type)
	{
		if (type == ObjectType.AttributeHierarchy)
		{
			return true;
		}
		return false;
	}

	public static bool IsInferredObject(MetadataObject obj)
	{
		switch (obj.ObjectType)
		{
		case ObjectType.AttributeHierarchy:
			return true;
		case ObjectType.Column:
		{
			ColumnType type = ((Column)obj).Type;
			if (type == ColumnType.RowNumber)
			{
				return true;
			}
			break;
		}
		}
		return false;
	}

	public static bool HasTranslatableDescendants(ObjectType type)
	{
		switch (type)
		{
		case ObjectType.Model:
		case ObjectType.Table:
		case ObjectType.Column:
		case ObjectType.Measure:
		case ObjectType.Hierarchy:
		case ObjectType.Level:
		case ObjectType.KPI:
		case ObjectType.Perspective:
		case ObjectType.Role:
			return true;
		default:
			return false;
		}
	}

	public static TranslatablePropertyInfo[] GetTranslatedProperties(ObjectType type)
	{
		return type switch
		{
			ObjectType.Model => new TranslatablePropertyInfo[2]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			ObjectType.Table => new TranslatablePropertyInfo[2]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			ObjectType.Column => new TranslatablePropertyInfo[3]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.DisplayFolder,
					IsMultiline = false
				}
			}, 
			ObjectType.Measure => new TranslatablePropertyInfo[3]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.DisplayFolder,
					IsMultiline = false
				}
			}, 
			ObjectType.Hierarchy => new TranslatablePropertyInfo[3]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.DisplayFolder,
					IsMultiline = false
				}
			}, 
			ObjectType.Level => new TranslatablePropertyInfo[2]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			ObjectType.KPI => new TranslatablePropertyInfo[1]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			ObjectType.Perspective => new TranslatablePropertyInfo[2]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Caption,
					IsMultiline = false
				},
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			ObjectType.Role => new TranslatablePropertyInfo[1]
			{
				new TranslatablePropertyInfo
				{
					Property = TranslatedProperty.Description,
					IsMultiline = true
				}
			}, 
			_ => new TranslatablePropertyInfo[0], 
		};
	}

	public static bool SupportsScriptOut(ObjectType type)
	{
		switch (type)
		{
		case ObjectType.Database:
			return true;
		case ObjectType.DataSource:
		case ObjectType.Table:
		case ObjectType.Partition:
		case ObjectType.Role:
			return true;
		default:
			return false;
		}
	}

	public static bool SupportsRefresh(ObjectType type)
	{
		if (type == ObjectType.Database)
		{
			type = ObjectType.Model;
		}
		switch (type)
		{
		case ObjectType.Model:
		case ObjectType.Table:
		case ObjectType.Partition:
			return true;
		default:
			return false;
		}
	}

	public static MetadataObject LocateObjectByPath(ObjectPath path, MetadataObject root)
	{
		Utils.Verify(path != null);
		for (int i = 0; i < path.Count; i++)
		{
			ObjectType objType = path[i].Key;
			string value = path[i].Value;
			if (i == 0 && objType == ObjectType.Database)
			{
				continue;
			}
			if (string.IsNullOrEmpty(value))
			{
				IObjectLink objectLink = (from link in root.GetChildLinks()
					where link.Object != null && link.Object.ObjectType == objType
					select link).SingleOrDefault();
				if (objectLink != null)
				{
					root = objectLink.Object;
				}
			}
			else
			{
				IMetadataObjectCollection metadataObjectCollection = (from coll in root.GetChildrenCollections()
					where coll.ItemType == objType
					select coll).SingleOrDefault();
				if (metadataObjectCollection == null)
				{
					return null;
				}
				root = ((INamedMetadataObjectCollection)metadataObjectCollection).Find(value);
			}
			if (root == null)
			{
				return null;
			}
		}
		return root;
	}
}
