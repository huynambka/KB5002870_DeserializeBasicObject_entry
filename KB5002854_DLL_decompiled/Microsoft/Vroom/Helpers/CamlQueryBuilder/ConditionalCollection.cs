using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal class ConditionalCollection : ICamlQueryMember
{
	private readonly List<ComparisonStatement> comparisonStatements;

	public IEnumerable<ComparisonStatement> ComparisonStatements => comparisonStatements;

	public ConditionalType ConditionalType { get; private set; }

	public ConditionalCollection(params ComparisonStatement[] comparisonStatements)
		: this(ConditionalType.And, comparisonStatements)
	{
	}

	public ConditionalCollection(ConditionalType conditionalType, params ComparisonStatement[] comparisonStatements)
	{
		ConditionalType = conditionalType;
		this.comparisonStatements = comparisonStatements.ToList();
	}

	public void AddToXmlWriter(XmlWriter xmlWriter)
	{
		if (comparisonStatements.Count > 1)
		{
			xmlWriter.WriteStartElement(ConditionalType switch
			{
				ConditionalType.And => "And", 
				ConditionalType.Or => "Or", 
				_ => throw new ArgumentException($"The conditional type {ConditionalType} is not supported."), 
			});
		}
		foreach (ComparisonStatement comparisonStatement in ComparisonStatements)
		{
			comparisonStatement.AddToXmlWriter(xmlWriter);
		}
		if (comparisonStatements.Count > 1)
		{
			xmlWriter.WriteEndElement();
		}
	}
}
