using System;
using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt;

public class EditorsTableUpdate
{
	private readonly List<EditorsTableEditor> _addedEditors = new List<EditorsTableEditor>();

	private readonly HashSet<ArrayGuid> _removedEditors = new HashSet<ArrayGuid>();

	private readonly List<Tuple<ArrayGuid, string, PropertyValue>> _addedProperties = new List<Tuple<ArrayGuid, string, PropertyValue>>();

	private readonly List<Tuple<ArrayGuid, string>> _removedProperties = new List<Tuple<ArrayGuid, string>>();

	public void AddEditor(CobaltUser user, ArrayGuid clientId, DateTime timeout, bool hasEditPermission)
	{
		_removedEditors.Remove(clientId);
		_addedEditors.Add(new EditorsTableEditor(user, clientId, timeout, hasEditPermission));
	}

	public void RemoveEditor(ArrayGuid clientId)
	{
		_addedEditors.RemoveAll((EditorsTableEditor x) => x.ClientId == clientId);
		_removedEditors.Add(clientId);
	}

	public void AddProperty(ArrayGuid clientId, string key, PropertyValue value)
	{
		_addedProperties.Add(new Tuple<ArrayGuid, string, PropertyValue>(clientId, key, value));
		_removedProperties.RemoveAll((Tuple<ArrayGuid, string> x) => x.Item1 == clientId && x.Item2 == key);
	}

	public void RemoveProperty(ArrayGuid clientId, string key)
	{
		_removedProperties.Add(new Tuple<ArrayGuid, string>(clientId, key));
		_addedProperties.RemoveAll((Tuple<ArrayGuid, string, PropertyValue> x) => x.Item1 == clientId && x.Item2 == key);
	}

	public void ApplyToEditorsTable(EditorsTable editorsTable)
	{
		foreach (EditorsTableEditor addedEditor in _addedEditors)
		{
			editorsTable.AddEditor(addedEditor.User, addedEditor.ClientId, addedEditor.Timeout, addedEditor.HasEditPermission);
		}
		foreach (ArrayGuid removedEditor in _removedEditors)
		{
			editorsTable.RemoveEditor(removedEditor);
		}
		foreach (Tuple<ArrayGuid, string, PropertyValue> addedProperty in _addedProperties)
		{
			editorsTable.AddProperty(addedProperty.Item1, addedProperty.Item2, addedProperty.Item3);
		}
		foreach (Tuple<ArrayGuid, string> removedProperty in _removedProperties)
		{
			editorsTable.RemoveProperty(removedProperty.Item1, removedProperty.Item2);
		}
	}
}
