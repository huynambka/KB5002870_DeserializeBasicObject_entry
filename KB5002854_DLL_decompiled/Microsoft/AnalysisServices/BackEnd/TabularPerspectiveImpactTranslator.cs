using System.Collections.Generic;
using System.Reflection;
using Microsoft.AnalysisServices.Common;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularPerspectiveImpactTranslator : TabularObjectImpactTranslator
{
	private static readonly Dictionary<string, string> PerspectivePropertyMap = new Dictionary<string, string>
	{
		{ "Description", "Description" },
		{ "IsHidden", "PrivateState" }
	};

	public override ObjectPathImpactItem GetCreatedObjectImpact(MetadataObject metadataObject)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Perspective val = (Perspective)metadataObject;
		return ObjectPathImpactItem.CreateImpactCreated(new ObjectPath(new string[2]
		{
			"Perspectives",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetDeletedObjectImpact(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Perspective val = (Perspective)removedSubtreeEntry.RemovedObject;
		return ObjectPathImpactItem.CreateImpactDeleted(new ObjectPath(new string[2]
		{
			"Perspectives",
			((NamedMetadataObject)val).Name
		}));
	}

	public override ObjectPathImpactItem GetModifiedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		ObjectPathImpactItem result = null;
		if (PerspectivePropertyMap.TryGetValue(propertyChangeEntry.PropertyName, out var value))
		{
			Perspective val = (Perspective)propertyChangeEntry.Object;
			result = ObjectPathImpactItem.CreateImpactUpdated(new ObjectPath(new string[3]
			{
				"Perspectives",
				((NamedMetadataObject)val).Name,
				value
			}));
		}
		return result;
	}

	public override ObjectPathImpactItem GetMovedObjectImpact(PropertyChangeEntry propertyChangeEntry)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		ObjectPath val = new ObjectPath(new string[2]
		{
			"Perspectives",
			propertyChangeEntry.OriginalValue.ToString()
		});
		ObjectPath val2 = new ObjectPath(new string[2]
		{
			"Perspectives",
			propertyChangeEntry.NewValue.ToString()
		});
		return ObjectPathImpactItem.CreateImpactMoved(val, val2);
	}

	public static string GetPerspectiveName(RemovedSubtreeEntry removedSubtreeEntry)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		string result = string.Empty;
		try
		{
			if (removedSubtreeEntry.LastParent.Parent == null)
			{
				object value = ((object)removedSubtreeEntry.LastParent).GetType().GetProperty("LastParent", BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic).GetValue(removedSubtreeEntry.LastParent, null);
				if (value != null)
				{
					result = ((NamedMetadataObject)(Perspective)value).Name;
				}
			}
			else
			{
				result = ((NamedMetadataObject)(Perspective)removedSubtreeEntry.LastParent.Parent).Name;
			}
		}
		catch
		{
		}
		return result;
	}
}
