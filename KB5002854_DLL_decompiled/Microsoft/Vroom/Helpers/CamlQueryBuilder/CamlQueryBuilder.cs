using System;
using System.Text;
using System.Xml;

namespace Microsoft.Vroom.Helpers.CamlQueryBuilder;

internal class CamlQueryBuilder : IDisposable
{
	private readonly StringBuilder queryBuilder;

	private readonly XmlWriter xmlWriter;

	public OrderByClause OrderBy { get; set; }

	public WhereClause Where { get; set; }

	public CamlQueryBuilder()
	{
		queryBuilder = new StringBuilder();
		xmlWriter = XmlWriter.Create(queryBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		});
		OrderBy = new OrderByClause();
		Where = new WhereClause();
	}

	public override string ToString()
	{
		if (OrderBy == null)
		{
			throw new InvalidOperationException("Missing OrderBy");
		}
		if (Where == null)
		{
			throw new InvalidOperationException("Missing Where");
		}
		Where.AddToXmlWriter(xmlWriter);
		OrderBy.AddToXmlWriter(xmlWriter);
		xmlWriter.Flush();
		return queryBuilder.ToString();
	}

	public void Dispose()
	{
		xmlWriter.Dispose();
	}
}
