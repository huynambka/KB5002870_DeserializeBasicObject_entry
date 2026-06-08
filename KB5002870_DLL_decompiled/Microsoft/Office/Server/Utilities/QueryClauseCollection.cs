using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Xml;

namespace Microsoft.Office.Server.Utilities;

internal sealed class QueryClauseCollection : Collection<QueryClause>, IComparable<QueryClauseCollection>
{
	private const string ClauseJoiningOperator = " AND ";

	public override string ToString()
	{
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		using (IEnumerator<QueryClause> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				QueryClause current = enumerator.Current;
				if (current != null)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(" AND ");
					}
					stringBuilder.Append(current.ToString());
				}
			}
		}
		return stringBuilder.ToString();
	}

	public string GenerateAndedQueryXml()
	{
		return GenerateClauseCollectionQueryXml("And");
	}

	internal string GenerateClauseCollectionQueryXml(string joinOperator)
	{
		if (base.Count == 0)
		{
			return string.Empty;
		}
		if (1 == base.Count)
		{
			return base[0].ClauseXml;
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		xmlWriterSettings.NewLineHandling = NewLineHandling.None;
		xmlWriterSettings.NewLineOnAttributes = false;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, xmlWriterSettings))
			{
				int num = 0;
				using (IEnumerator<QueryClause> enumerator = GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						QueryClause current = enumerator.Current;
						if (current != null)
						{
							if (num < base.Count - 1)
							{
								xmlWriter.WriteStartElement(joinOperator);
								num++;
							}
							xmlWriter.WriteRaw(current.ClauseXml);
						}
					}
				}
				while (num > 0)
				{
					xmlWriter.WriteEndElement();
					num--;
				}
				xmlWriter.Flush();
			}
			return stringBuilder.ToString();
		}
	}

	public int CompareTo(QueryClauseCollection other)
	{
		QueryClauseCollectionComparer queryClauseCollectionComparer = new QueryClauseCollectionComparer();
		return queryClauseCollectionComparer.Compare(this, other);
	}
}
