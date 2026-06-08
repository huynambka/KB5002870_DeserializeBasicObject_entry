using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Drawing;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeControlsContainer
{
	private List<SafeControlConfigEntry> _safeControlConfigEntries;

	private string _safeControlsHash;

	private Type[] _wellKnownTypes = new Type[21]
	{
		typeof(object),
		typeof(string),
		typeof(bool),
		typeof(short),
		typeof(ushort),
		typeof(int),
		typeof(uint),
		typeof(Guid),
		typeof(byte),
		typeof(char),
		typeof(long),
		typeof(ulong),
		typeof(float),
		typeof(decimal),
		typeof(double),
		typeof(DateTime),
		typeof(Uri),
		typeof(StringDictionary),
		typeof(Color),
		typeof(RowToParametersTransformer),
		typeof(RowToFieldTransformer)
	};

	internal List<SafeControlConfigEntry> SafeControlConfigEntries => _safeControlConfigEntries;

	internal string SafeControlsHash
	{
		get
		{
			return _safeControlsHash;
		}
		set
		{
			_safeControlsHash = value;
		}
	}

	internal SafeControlsContainer()
	{
		_safeControlConfigEntries = new List<SafeControlConfigEntry>();
		Type[] wellKnownTypes = _wellKnownTypes;
		foreach (Type type in wellKnownTypes)
		{
			AddConfigEntry(new SafeControlConfigTypeEntry(type.Assembly.FullName, type.Namespace, type.Name, null, isSafe: true, isSafeForAppWeb: true, allowRemoteDesigner: true, safeAgainstScript: true, allowPropertiesTraversal: true));
		}
		string fullName = typeof(CollectionBase).Assembly.FullName;
		AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections", "*", null, isSafe: true, isSafeForAppWeb: true, allowRemoteDesigner: true, safeAgainstScript: true, allowPropertiesTraversal: true));
		AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections.ObjectModel", "*", null, isSafe: true, isSafeForAppWeb: true, allowRemoteDesigner: true, safeAgainstScript: true, allowPropertiesTraversal: true));
		AddConfigEntry(new SafeControlConfigTypeEntry(fullName, "System.Collections.Generic", "*", null, isSafe: true, isSafeForAppWeb: true, allowRemoteDesigner: true, safeAgainstScript: true, allowPropertiesTraversal: true));
	}

	internal SafeControlsContainer Clone(bool includeUserControlEntries)
	{
		SafeControlsContainer safeControlsContainer = new SafeControlsContainer();
		safeControlsContainer._safeControlsHash = _safeControlsHash;
		foreach (SafeControlConfigEntry safeControlConfigEntry2 in SafeControlConfigEntries)
		{
			if (includeUserControlEntries || !(safeControlConfigEntry2 is SafeControlConfigUserControlEntry))
			{
				SafeControlConfigEntry safeControlConfigEntry = safeControlConfigEntry2.Clone();
				safeControlsContainer.AddConfigEntry(safeControlConfigEntry);
			}
		}
		return safeControlsContainer;
	}

	internal void AddConfigEntry(SafeControlConfigEntry safeControlConfigEntry)
	{
		_safeControlConfigEntries.Add(safeControlConfigEntry);
	}
}
