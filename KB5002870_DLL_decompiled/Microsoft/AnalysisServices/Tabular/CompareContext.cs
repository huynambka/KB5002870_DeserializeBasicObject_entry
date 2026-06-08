using System;
using System.Collections.Generic;

namespace Microsoft.AnalysisServices.Tabular;

internal class CompareContext
{
	private List<PropertyChangeEntry> allPropChanges = new List<PropertyChangeEntry>();

	internal IEnumerable<PropertyChangeEntry> AllPropChanges => allPropChanges;

	internal void RegisterPropertyChange(MetadataObject obj, string propertyName, Type type, PropertyFlags propertyFlags, object origValue, object newValue)
	{
		RegisterPropertyChange(obj, propertyName, type, propertyFlags, origValue, null, newValue, null);
	}

	internal void RegisterPropertyChange(MetadataObject obj, string propertyName, Type type, PropertyFlags propertyFlags, object origValue, ObjectPath origPath, object newValue, ObjectPath newPath)
	{
		allPropChanges.Add(new PropertyChangeEntry
		{
			Object = obj,
			PropertyName = propertyName,
			PropertyType = type,
			Flags = propertyFlags,
			NewValue = newValue,
			OriginalValue = origValue,
			NewPath = newPath,
			OriginalPath = origPath
		});
	}
}
