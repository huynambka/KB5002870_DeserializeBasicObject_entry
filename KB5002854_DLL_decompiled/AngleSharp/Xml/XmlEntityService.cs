using System.Collections.Generic;
using System.Diagnostics;
using AngleSharp.Services;

namespace AngleSharp.Xml;

[DebuggerStepThrough]
public sealed class XmlEntityService : IEntityProvider
{
	private readonly Dictionary<string, string> _entities = new Dictionary<string, string>
	{
		{ "amp", "&" },
		{ "lt", "<" },
		{ "gt", ">" },
		{ "apos", "'" },
		{ "quot", "\"" }
	};

	public static readonly IEntityProvider Resolver = new XmlEntityService();

	private XmlEntityService()
	{
	}

	public string GetSymbol(string name)
	{
		string value = null;
		if (!string.IsNullOrEmpty(name))
		{
			_entities.TryGetValue(name, out value);
		}
		return value;
	}
}
