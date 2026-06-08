using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class QueryObjectAssembler
{
	private delegate void ModifyOutputDelegate(QueryObjectOutputDirect outputParam);

	private struct SourceSchemaFieldOutputSet
	{
		public QueryObjectSource Source;

		public SchemaField SchemaField;

		public QueryObjectOutputDirect DependentOutput;
	}

	private Dictionary<string, BaseCompiler> m_compilers = new Dictionary<string, BaseCompiler>(StringComparer.Ordinal);

	internal QueryObjectAssembler()
	{
		RegisterCompiler(new QueryCompiler());
		RegisterCompiler(new ReferencesCompiler());
		RegisterCompiler(new ParametersCompiler());
		RegisterCompiler(new RestrictionCompiler());
		RegisterCompiler(new ResultsCompiler());
		RegisterCompiler(new OrderingCompiler());
		RegisterCompiler(new JoinsCompiler());
	}

	internal QueryObject Compile(ISchemaProvider schema, MetaDataCache metaDataCache, QueryAstIndexer astIndexer, string markup)
	{
		if (schema == null)
		{
			throw new ArgumentNullException("schema");
		}
		if (metaDataCache == null)
		{
			throw new ArgumentNullException("metaDataCache");
		}
		if (string.IsNullOrEmpty(markup))
		{
			throw new ArgumentNullException("markup");
		}
		QueryObject queryObject = new QueryObject();
		CompilerContext context = new CompilerContext(metaDataCache, astIndexer);
		XmlReader xmlReader = null;
		try
		{
			xmlReader = Axl.CreateAxlReader(markup, validate: true);
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement())
				{
					ProcessNode(xmlReader, context, queryObject);
				}
			}
		}
		catch (InvalidOperationException)
		{
			ULS.SendTraceTag(897087281u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Caught InvalidOperationException trying to compile markup: {0}", markup);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidAxlEncoding, queryObject.Name);
		}
		catch (XmlSchemaException ex2)
		{
			ULS.SendTraceTag(897087282u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Caught XmlSchemaException trying to compile markup: {0}, Exception: {1}", markup, ex2);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidAxlEncoding, queryObject.Name);
		}
		catch (XmlException ex3)
		{
			ULS.SendTraceTag(897087283u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Caught XmlException trying to compile markup: {0}, Exception: {1}", markup, ex3);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidAxlEncoding, queryObject.Name);
		}
		finally
		{
			xmlReader?.Close();
		}
		PostCompile(queryObject, context);
		return queryObject;
	}

	private static void PostCompile(QueryObject queryObject, CompilerContext context)
	{
		QualifyAmbiguousReferences(context);
		QualifyExpressionReferences(queryObject, context);
		EnsureIDFieldOnUpdatableSources(queryObject, context);
		EnsureProjectedIDColumnsForAttachmentFields(queryObject, context);
		EnsureQueryName(queryObject);
		queryObject.Validate();
	}

	private static void QualifyAmbiguousReferences(CompilerContext context)
	{
		Dictionary<QueryObjectSource, QueryObjectOutputDirect> dictionary = new Dictionary<QueryObjectSource, QueryObjectOutputDirect>();
		List<QueryObjectOutputDirect> list = new List<QueryObjectOutputDirect>();
		List<QueryObjectOutputDirect> list2 = new List<QueryObjectOutputDirect>();
		foreach (KeyValuePair<string, ICollection<QueryObjectOutputDirect>> item in context.UnaliasedFieldNameMap)
		{
			if (item.Value.Count <= 1 && !context.AliasMap.ContainsKey(item.Key))
			{
				continue;
			}
			dictionary.Clear();
			foreach (QueryObjectOutputDirect item2 in item.Value)
			{
				if (dictionary.TryGetValue(item2.SourceField.Source, out var _))
				{
					list2.Add(item2);
					continue;
				}
				list.Add(item2);
				dictionary.Add(item2.SourceField.Source, item2);
			}
		}
		int autoGenFieldNumber = 0;
		ModifyOutputDelegate patchDelegate = delegate(QueryObjectOutputDirect outputParm)
		{
			outputParm.Alias = outputParm.QualifiedName;
		};
		ModifyOutputDelegate patchDelegate2 = delegate(QueryObjectOutputDirect outputParam)
		{
			outputParam.Alias = string.Format(CultureInfo.InvariantCulture, "Field{0}", new object[1] { autoGenFieldNumber++ });
		};
		RemoveOutputsFromUnaliasedMap(list, context);
		RemoveOutputsFromUnaliasedMap(list2, context);
		ModifyOutputsAndAddToAliasedMap(list, patchDelegate, context, retryPatch: false);
		ModifyOutputsAndAddToAliasedMap(list2, patchDelegate2, context, retryPatch: true);
	}

	private static void RemoveOutputsFromUnaliasedMap(IEnumerable<QueryObjectOutputDirect> outputs, CompilerContext context)
	{
		foreach (QueryObjectOutputDirect output in outputs)
		{
			context.UnaliasedFieldNameMap.Remove(output.DisplayName, output);
		}
	}

	private static void ModifyOutputsAndAddToAliasedMap(IEnumerable<QueryObjectOutputDirect> outputs, ModifyOutputDelegate patchDelegate, CompilerContext context, bool retryPatch)
	{
		foreach (QueryObjectOutputDirect output in outputs)
		{
			patchDelegate(output);
			while (context.UnaliasedFieldNameMap.ContainsKey(output.Alias) || context.AliasMap.ContainsKey(output.Alias))
			{
				if (!retryPatch)
				{
					throw new QueryException(AccessServerMessageId.QueryException_DuplicateResultAliases, output.Alias);
				}
				patchDelegate(output);
			}
			context.AliasMap.Add(output.DisplayName, output);
		}
	}

	private static void QualifyExpressionReferences(QueryObject queryObject, CompilerContext context)
	{
		QueryObjectReferenceResolver referenceResolver = new QueryObjectReferenceResolver(queryObject, context);
		foreach (QueryExpression item in queryObject.Restriction)
		{
			QualifyQueryExpression(referenceResolver, item);
		}
		foreach (QueryObjectCalculation calculation in queryObject.Calculations)
		{
			QualifyQueryExpression(referenceResolver, calculation.Expression);
		}
	}

	private static void QualifyQueryExpression(QueryObjectReferenceResolver referenceResolver, QueryExpression expression)
	{
		AbstractSyntaxTreeNode astExpression = expression.AstExpression;
		QueryUtilities.ResolveAstReferences(referenceResolver, astExpression);
		expression.AstExpression = astExpression;
	}

	private static void EnsureIDFieldOnUpdatableSources(QueryObject queryObject, CompilerContext context)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Invalid comparison between Unknown and I4
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Invalid comparison between Unknown and I4
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Invalid comparison between Unknown and I4
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Invalid comparison between Unknown and I4
		List<QueryObjectSource> list = new List<QueryObjectSource>(queryObject.Sources.Count);
		foreach (QueryObjectSource source in queryObject.Sources)
		{
			if (context.MetaDataCache[source.Name].Fields.FindBySPInternalName("ID") != null)
			{
				list.Add(source);
			}
		}
		foreach (QueryObjectJoin join in queryObject.Joins)
		{
			foreach (QueryObjectJoin.JoinKeyPair keyPair in join.KeyPairs)
			{
				if ((int)keyPair.LeftProperty.Type == 5 && (int)keyPair.RightProperty.Type != 5)
				{
					list.Remove(join.Left);
				}
				else if ((int)keyPair.LeftProperty.Type != 5 && (int)keyPair.RightProperty.Type == 5)
				{
					list.Remove(join.Right);
				}
				else if ((int)keyPair.LeftProperty.Type != 5 && (int)keyPair.RightProperty.Type != 5)
				{
					list.Remove(join.Left);
					list.Remove(join.Right);
				}
				switch (join.Type)
				{
				case QueryObjectJoinType.LeftOuter:
					list.Remove(join.Right);
					break;
				case QueryObjectJoinType.RightOuter:
					list.Remove(join.Left);
					break;
				}
			}
		}
		foreach (QueryObjectSource item in list)
		{
			EnsureIDFieldFromList(queryObject, context, item);
		}
	}

	private static void EnsureProjectedIDColumnsForAttachmentFields(QueryObject queryObject, CompilerContext context)
	{
		List<SourceSchemaFieldOutputSet> list = new List<SourceSchemaFieldOutputSet>();
		foreach (QueryObjectOutputDirect directOutput in queryObject.Outputs.DirectOutputs)
		{
			QueryObjectSourceField sourceField = directOutput.SourceField;
			QueryObjectSource source = sourceField.Source;
			SchemaField schemaField = null;
			string supportingField = sourceField.SupportingField;
			if (supportingField != null)
			{
				schemaField = context.MetaDataCache.FindFieldByDisplayName(source.Name, supportingField);
			}
			else if (sourceField.NeedsIDFieldOfList)
			{
				schemaField = context.MetaDataCache.FindFieldBySPInternalName(source.Name, "ID");
			}
			if (schemaField != null)
			{
				list.Add(new SourceSchemaFieldOutputSet
				{
					Source = source,
					SchemaField = schemaField,
					DependentOutput = directOutput
				});
			}
		}
		foreach (SourceSchemaFieldOutputSet item in list)
		{
			EnsureSchemaFieldFromSource(queryObject, item.Source, item.SchemaField, out var ensuredOutput);
			if (ensuredOutput != null)
			{
				item.DependentOutput.IdColumn = ensuredOutput.DisplayName;
			}
		}
	}

	private static void EnsureIDFieldFromList(QueryObject queryObject, CompilerContext context, QueryObjectSource source)
	{
		SchemaField schemaField = context.MetaDataCache.FindFieldBySPInternalName(source.Name, "ID");
		EnsureSchemaFieldFromSource(queryObject, source, schemaField, out var _);
	}

	private static void EnsureSchemaFieldFromSource(QueryObject queryObject, QueryObjectSource source, SchemaField schemaField, out QueryObjectOutputDirect ensuredOutput)
	{
		ensuredOutput = null;
		if (schemaField == null)
		{
			ULS.SendTraceTag(1667576377u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Trying to ensure unavailable ID field on source {0}.", source.Name);
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		foreach (QueryObjectOutputDirect directOutput in queryObject.Outputs.DirectOutputs)
		{
			if (directOutput.SourceField.SchemaField == schemaField && directOutput.SourceField.Source == source)
			{
				ensuredOutput = directOutput;
				break;
			}
		}
		if (ensuredOutput == null)
		{
			QueryObjectSourceField queryObjectSourceField = new QueryObjectSourceField(schemaField, source);
			string uniqueOutputName = queryObject.Outputs.GetUniqueOutputName(queryObjectSourceField);
			ensuredOutput = new QueryObjectOutputDirect(queryObjectSourceField, uniqueOutputName, hidden: true);
			queryObject.Outputs.Add(ensuredOutput);
		}
	}

	private static void EnsureQueryName(QueryObject queryObject)
	{
		if (queryObject.Name != null)
		{
			return;
		}
		if (queryObject.Sources.Count != 1)
		{
			ULS.SendTraceTag(1718628718u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "QueryObjectAssembler.EnsureQueryName: Could auto-name query because it has more than one source.");
			return;
		}
		QueryObjectSource queryObjectSource = queryObject.Sources.Single();
		if (!queryObjectSource.Alias.Equals(queryObjectSource.Name, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1718628719u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "QueryObjectAssembler.EnsureQueryName: Could auto-name query because it has more than one source.");
		}
		else
		{
			queryObject.Name = queryObjectSource.Name;
		}
	}

	private bool ProcessNode(XmlReader xmlReader, CompilerContext context, QueryObject queryObject)
	{
		if (string.IsNullOrEmpty(xmlReader.LocalName))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(xmlReader.Prefix) && !string.Equals(xmlReader.NamespaceURI, "http://schemas.microsoft.com/office/accessservices/2009/11/application", StringComparison.Ordinal))
		{
			return false;
		}
		if (!m_compilers.TryGetValue(xmlReader.LocalName, out var value))
		{
			return false;
		}
		value.ExecuteCompilation(context, queryObject, xmlReader);
		return true;
	}

	private void RegisterCompiler(BaseCompiler compiler)
	{
		m_compilers.Add(compiler.NodeName, compiler);
	}
}
