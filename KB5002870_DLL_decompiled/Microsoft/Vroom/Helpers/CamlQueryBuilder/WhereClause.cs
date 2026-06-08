using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal class WhereClause : ICamlQueryMember
{
	private List<ConditionalCollection> conditionalCollections;

	public IEnumerable<ConditionalCollection> ConditionalCollections => conditionalCollections;

	public ConditionalType ConditionalType { get; private set; }

	public WhereClause(params ComparisonStatement[] comparisonStatements)
		: this(ConditionalType.And, new ConditionalCollection(comparisonStatements))
	{
	}

	public WhereClause(ConditionalType conditionalType, params ConditionalCollection[] conditionalCollections)
	{
		ConditionalType = conditionalType;
		this.conditionalCollections = conditionalCollections.ToList();
	}

	public void AddToXmlWriter(XmlWriter xmlWriter)
	{
		if (conditionalCollections.Count <= 0)
		{
			return;
		}
		xmlWriter.WriteStartElement("Where");
		if (conditionalCollections.Count > 1)
		{
			xmlWriter.WriteStartElement(ConditionalType switch
			{
				ConditionalType.And => "And", 
				ConditionalType.Or => "Or", 
				_ => throw new ArgumentException($"The conditional type {ConditionalType} is not supported."), 
			});
		}
		foreach (ConditionalCollection conditionalCollection in ConditionalCollections)
		{
			conditionalCollection.AddToXmlWriter(xmlWriter);
		}
		if (conditionalCollections.Count > 1)
		{
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}
}
