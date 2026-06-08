using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal class CustomFieldDefinitionCollection
{
	private Dictionary<Guid, Dictionary<Guid, CustomFieldDefinition>> _defs = new Dictionary<Guid, Dictionary<Guid, CustomFieldDefinition>> { 
	{
		Guid.Empty,
		new Dictionary<Guid, CustomFieldDefinition>()
	} };

	private IEnumerable<Tuple<Guid, CustomFieldDefinition>> Definitions => _defs.SelectMany((KeyValuePair<Guid, Dictionary<Guid, CustomFieldDefinition>> kv) => kv.Value.Values.Select((CustomFieldDefinition cfdef) => new Tuple<Guid, CustomFieldDefinition>(kv.Key, cfdef)));

	public void AddEnterpriseCFDefinitions(IEnumerable<CustomFieldDefinition> defs)
	{
		defs?.Apply(delegate(CustomFieldDefinition def)
		{
			_defs[Guid.Empty].Add(def.Uid, def);
		});
	}

	public void AddLocalCFDefinitions(IEnumerable<Tuple<Guid, CustomFieldDefinition>> defs)
	{
		defs?.Apply(delegate(Tuple<Guid, CustomFieldDefinition> def)
		{
			if (!_defs.TryGetValue(def.Item1, out var value))
			{
				value = (_defs[def.Item1] = new Dictionary<Guid, CustomFieldDefinition>());
			}
			value.Add(def.Item2.Uid, def.Item2);
		});
	}

	public CustomFieldDefinitionCollection AppendCollection(CustomFieldDefinitionCollection other)
	{
		AddLocalCFDefinitions(other.Definitions);
		return this;
	}

	public CustomFieldDefinition GetEnterpriseCFDefinition(Guid mdPropUid)
	{
		_defs[Guid.Empty].TryGetValue(mdPropUid, out var value);
		return value;
	}

	public IDictionary<Guid, CustomFieldDefinition> GetLocalCFDefinitions(Guid mdPropUid)
	{
		mdPropUid = GetPrimaryUid(mdPropUid);
		return (from kv in _defs
			where kv.Key != Guid.Empty
			where kv.Value.ContainsKey(mdPropUid)
			select kv).ToDictionary((KeyValuePair<Guid, Dictionary<Guid, CustomFieldDefinition>> kv) => kv.Key, (KeyValuePair<Guid, Dictionary<Guid, CustomFieldDefinition>> kv) => kv.Value[mdPropUid]);
	}

	public CustomFieldDefinition GetLocalCFDefinition(Guid projUid, Guid mdPropUid)
	{
		mdPropUid = GetPrimaryUid(mdPropUid);
		if (!_defs.TryGetValue(projUid, out var value) || !value.TryGetValue(mdPropUid, out var value2))
		{
			return null;
		}
		return value2;
	}

	private Guid GetPrimaryUid(Guid mdPropUid)
	{
		Guid? guid = CustomFields.GetLocalCFMdPropUidFromSeconaryUid(mdPropUid);
		if (!guid.HasValue)
		{
			guid = mdPropUid;
		}
		return guid.Value;
	}
}
