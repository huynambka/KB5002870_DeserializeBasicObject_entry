using System;
using System.Collections.Generic;

namespace Microsoft.OData;

internal class DuplicatePropertyNameChecker : IDuplicatePropertyNameChecker
{
	[Flags]
	private enum State
	{
		NonNestedResource = 0,
		NestedResource = 1,
		AssociationLink = 2
	}

	private IDictionary<string, State> propertyState = new Dictionary<string, State>();

	public void ValidatePropertyUniqueness(ODataProperty property)
	{
		try
		{
			propertyState.Add(property.Name, State.NonNestedResource);
		}
		catch (ArgumentException)
		{
			throw new ODataException(Strings.DuplicatePropertyNamesNotAllowed(property.Name));
		}
	}

	public void ValidatePropertyUniqueness(ODataNestedResourceInfo property)
	{
		if (!propertyState.TryGetValue(property.Name, out var value))
		{
			propertyState[property.Name] = State.NestedResource;
			return;
		}
		if (value != State.AssociationLink)
		{
			throw new ODataException(Strings.DuplicatePropertyNamesNotAllowed(property.Name));
		}
		propertyState[property.Name] = State.NestedResource | State.AssociationLink;
	}

	public void ValidatePropertyOpenForAssociationLink(string propertyName)
	{
		if (!propertyState.TryGetValue(propertyName, out var value))
		{
			propertyState[propertyName] = State.AssociationLink;
			return;
		}
		if (value != State.NestedResource)
		{
			throw new ODataException(Strings.DuplicatePropertyNamesNotAllowed(propertyName));
		}
		propertyState[propertyName] = State.NestedResource | State.AssociationLink;
	}

	public void Reset()
	{
		propertyState.Clear();
	}
}
