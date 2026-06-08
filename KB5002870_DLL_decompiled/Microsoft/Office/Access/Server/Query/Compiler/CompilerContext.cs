using System;
using System.Collections.Generic;
using Microsoft.Office.Access.Server.Calculation;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class CompilerContext
{
	internal const int SqlLikeRequiredArgumentCount = 2;

	internal const int SqlLikeOptionalArgumentCount = 0;

	internal const int SqlInRequiredArgumentCount = 2;

	internal const int SqlInOptionalArgumentCount = 63;

	private static AbstractSyntaxTreeExternalFunction[] s_functions = CreateFunctions();

	private IAbstractSyntaxTreeIndexer m_astIndexer;

	private MetaDataCache m_metaDataCache;

	private IDictionary<string, QueryObjectOutputBase> m_aliasMap;

	private IBag<string, QueryObjectOutputDirect> m_unaliasedFieldNameMap;

	internal static AbstractSyntaxTreeExternalFunction[] AstFunctions => s_functions;

	internal MetaDataCache MetaDataCache => m_metaDataCache;

	internal IAbstractSyntaxTreeIndexer AstIndexer => m_astIndexer;

	internal IDictionary<string, QueryObjectOutputBase> AliasMap => m_aliasMap;

	internal IBag<string, QueryObjectOutputDirect> UnaliasedFieldNameMap => m_unaliasedFieldNameMap;

	internal CompilerContext(MetaDataCache metaDataCache, IAbstractSyntaxTreeIndexer astIndexer)
	{
		if (metaDataCache == null)
		{
			throw new ArgumentNullException("metaDataCache");
		}
		if (astIndexer == null)
		{
			throw new ArgumentNullException("astIndexer");
		}
		m_metaDataCache = metaDataCache;
		m_astIndexer = astIndexer;
		m_aliasMap = new Dictionary<string, QueryObjectOutputBase>(QueryReferenceComparer.Default);
		m_unaliasedFieldNameMap = new DictionaryBag<string, QueryObjectOutputDirect>(QueryReferenceComparer.Default);
	}

	private static AbstractSyntaxTreeExternalFunction[] CreateFunctions()
	{
		AbstractSyntaxTreeExternalFunction[] array = new AbstractSyntaxTreeExternalFunction[2]
		{
			new AbstractSyntaxTreeExternalFunction(),
			null
		};
		array[0].Name = "SQL.LIKE";
		array[0].RequiredArgumentCount = 2;
		array[0].OptionalArgumentCount = 0;
		array[0].ReturnTypeInformation = AstNodeTypeInformation.Boolean;
		array[1] = new AbstractSyntaxTreeExternalFunction();
		array[1].Name = "SQL.IN";
		array[1].RequiredArgumentCount = 2;
		array[1].OptionalArgumentCount = 63;
		array[1].ReturnTypeInformation = AstNodeTypeInformation.Boolean;
		return array;
	}
}
