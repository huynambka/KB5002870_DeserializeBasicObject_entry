using System;
using System.Runtime.Serialization;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Office.Server.Search.Query.Pipeline;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class KeywordsInterpretation
{
	private string m_searchTerms;

	private Constraint m_richConstraints;

	private PropertyConstraintCollection m_propertyConstraints;

	[DataMember]
	internal Constraint RichConstraints
	{
		get
		{
			return m_richConstraints;
		}
		set
		{
			m_richConstraints = value;
		}
	}

	[DataMember]
	public string SearchTerms
	{
		get
		{
			return m_searchTerms;
		}
		internal set
		{
			m_searchTerms = value;
		}
	}

	[DataMember]
	[Obsolete("This property is deprecated.")]
	public PropertyConstraintCollection PropertyConstraints
	{
		get
		{
			return m_propertyConstraints;
		}
		internal set
		{
			m_propertyConstraints = value;
		}
	}

	public TreeNode IMSQueryTree { get; set; }

	internal bool DuplicatesQuery { get; set; }

	internal KeywordsInterpretation()
	{
		m_richConstraints = null;
		m_propertyConstraints = new PropertyConstraintCollection();
	}

	internal static KeywordsInterpretation CreateInstance()
	{
		return new KeywordsInterpretation();
	}

	internal void Parse(string keywords, SchemaInfoGetter schemaInfoGetter)
	{
		KeywordQueryParser keywordQueryParser = new KeywordQueryParser(keywords, schemaInfoGetter);
		keywordQueryParser.Parse(out m_richConstraints, out m_searchTerms);
	}

	internal void Parse(string keywords, ISchemaService schemaInfoGetter, Guid searchApplicationId, Guid siteId)
	{
		KeywordQueryImsTreeBuilder keywordQueryImsTreeBuilder = new KeywordQueryImsTreeBuilder(keywords, schemaInfoGetter, searchApplicationId, siteId);
		TreeNode queryTree = null;
		keywordQueryImsTreeBuilder.Parse(out queryTree, out m_searchTerms);
		IMSQueryTree = queryTree;
		DuplicatesQuery = keywordQueryImsTreeBuilder.DuplicatesQuery;
	}
}
