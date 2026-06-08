using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class QueryObjectAssembler
{
	private delegate void ModifyOutputDelegate(QueryObjectOutputDirect outputParam);

	private Dictionary<string, BaseCompiler> m_compilers = new Dictionary<string, BaseCompiler>(StringComparer.Ordinal);

	internal QueryObjectAssembler()
	{
		RegisterCompiler(new QueryCompiler());
		RegisterCompiler(new ReferencesCompiler());
		RegisterCompiler(new RestrictionCompiler());
		RegisterCompiler(new ResultsCompiler());
		RegisterCompiler(new JoinsCompiler());
		RegisterCompiler(new OrderingCompiler());
		RegisterCompiler(new OrderExpressionCompiler());
		RegisterCompiler(new GroupsCompiler());
		RegisterCompiler(new GroupExpressionCompiler());
		RegisterCompiler(new GroupRestrictionCompiler());
		RegisterCompiler(new ParametersCompiler());
		RegisterCompiler(new TopRowsCompiler());
		RegisterCompiler(new TopPercentCompiler());
	}

	internal Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject CompileTest(string name, string caption, string markup)
	{
		return Compile(name, caption, markup, schemaValidate: false);
	}

	internal Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject Compile(string name, string caption, string markup)
	{
		return Compile(name, caption, markup, schemaValidate: true);
	}

	private static void ValidateQueryObject(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		CheckForAmbiguousJoins(queryObject);
		CheckIfDirectOutputsInGroupBy(queryObject);
	}

	private static void PostProcessQueryObject(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		QualifyAmbiguousReferences(queryObject);
	}

	private static void CheckForAmbiguousJoins(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		if (!queryObject.Joins.OuterJoinsExist)
		{
			return;
		}
		bool flag = true;
		foreach (QueryObjectSource source in queryObject.Sources)
		{
			if (source.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.None))
			{
				ULS.SendTraceTag(291031u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "QueryObjectAssembler.CheckForAmbiguousJoins:Caught Cross Products trying to compile markup.");
				throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
			}
			if (source.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Left) || source.JoinPosition.Equals(QueryObjectSource.SourceJoinPosition.Inner))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(291032u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "QueryObjectAssembler.CheckForAmbiguousJoins: LOJs form a cycle.");
			throw new QueryException(AccessServerMessageId.QueryException_AmbiguousJoins);
		}
	}

	private static void QualifyAmbiguousReferences(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		Dictionary<QueryObjectSource, QueryObjectOutputDirect> dictionary = new Dictionary<QueryObjectSource, QueryObjectOutputDirect>();
		List<QueryObjectOutputDirect> list = new List<QueryObjectOutputDirect>();
		List<QueryObjectOutputDirect> list2 = new List<QueryObjectOutputDirect>();
		foreach (KeyValuePair<string, ICollection<QueryObjectOutputDirect>> item in queryObject.Outputs.UnaliasedFieldNameMap)
		{
			if (item.Value.Count <= 1 && !queryObject.Outputs.AliasMap.ContainsKey(item.Key))
			{
				continue;
			}
			dictionary.Clear();
			foreach (QueryObjectOutputDirect item2 in item.Value)
			{
				if (dictionary.TryGetValue(item2.Source, out var _))
				{
					list2.Add(item2);
					continue;
				}
				list.Add(item2);
				dictionary.Add(item2.Source, item2);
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
		RemoveOutputsFromUnaliasedMap(list, queryObject);
		RemoveOutputsFromUnaliasedMap(list2, queryObject);
		QualifyOutputsAndAddToAliasedMap(list, patchDelegate, queryObject);
		AutonameOutputsAndAddToAliasedMap(list2, patchDelegate2, queryObject);
	}

	private static void RemoveOutputsFromUnaliasedMap(IEnumerable<QueryObjectOutputDirect> outputs, Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectOutputDirect output in outputs)
		{
			queryObject.Outputs.UnaliasedFieldNameMap.Remove(output.DisplayName, output);
		}
	}

	private static void QualifyOutputsAndAddToAliasedMap(IEnumerable<QueryObjectOutputDirect> fieldsToQualify, ModifyOutputDelegate patchDelegate, Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectOutputDirect item in fieldsToQualify)
		{
			ModifyOutputAndAddToAliasedMap(item, patchDelegate, queryObject, retryPatch: false);
		}
	}

	private static void AutonameOutputsAndAddToAliasedMap(List<QueryObjectOutputDirect> fieldsToAutoname, ModifyOutputDelegate patchDelegate, Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		foreach (QueryObjectOutputDirect directOutput in queryObject.Outputs.DirectOutputs)
		{
			if (fieldsToAutoname.Contains(directOutput))
			{
				ModifyOutputAndAddToAliasedMap(directOutput, patchDelegate, queryObject, retryPatch: true);
			}
		}
	}

	private static void ModifyOutputAndAddToAliasedMap(QueryObjectOutputDirect output, ModifyOutputDelegate patchDelegate, Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject, bool retryPatch)
	{
		patchDelegate(output);
		while (queryObject.Outputs.UnaliasedFieldNameMap.ContainsKey(output.Alias) || queryObject.Outputs.AliasMap.ContainsKey(output.Alias))
		{
			if (!retryPatch)
			{
				ULS.SendTraceTag(844375u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectAssembler.ModifyOutputsAndAddToAliasedMap: duplicate alias provided. Alias:{0}", output.Alias);
				throw new QueryException(AccessServerMessageId.QueryException_AmbiguousAliasProvided, output.Alias);
			}
			patchDelegate(output);
		}
		queryObject.Outputs.AliasMap.Add(output.DisplayName, output);
	}

	private static void CheckIfDirectOutputsInGroupBy(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		if (queryObject.Groups.Count < 1)
		{
			return;
		}
		foreach (QueryObjectOutputDirect directOutput in queryObject.Outputs.DirectOutputs)
		{
			string displayName = directOutput.Source.DisplayName;
			string name = directOutput.Name;
			if (queryObject.Groups.FindDirectGroup(displayName, name) == null)
			{
				string text = QueryUtilities.QualifyField(displayName, name);
				ULS.SendTraceTag(262853u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryObjectAssembler.CheckIfOutputsInGroupByOrAggregate: Direct output doesn't appear inside an aggregate function or inside group by statement. Output: {0}", text);
				throw new QueryException(AccessServerMessageId.QueryException_OutputNotInGroupsOrPartOfAggregate, text);
			}
		}
	}

	private Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject Compile(string name, string caption, string markup, bool schemaValidate)
	{
		if (string.IsNullOrEmpty(markup))
		{
			throw new ArgumentNullException("markup");
		}
		Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject = new Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject();
		queryObject.Name = name;
		queryObject.Caption = caption;
		XmlReader xmlReader = null;
		try
		{
			xmlReader = Axl.CreateAxlReader(markup, schemaValidate);
			while (xmlReader.Read())
			{
				if (xmlReader.IsStartElement())
				{
					ProcessNode(xmlReader, queryObject);
				}
			}
			PostProcessQueryObject(queryObject);
			ValidateQueryObject(queryObject);
			return queryObject;
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(139990u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Caught InvalidOperationException trying to compile markup: {0}, Exception: {1}", markup, ex);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		catch (XmlSchemaException ex2)
		{
			ULS.SendTraceTag(139991u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Caught XmlSchemaException trying to compile markup: {0}, Exception: {1}", markup, ex2);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		catch (XmlException ex3)
		{
			ULS.SendTraceTag(139992u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.High, "Caught XmlException trying to compile markup: {0}, Exception: {1}", markup, ex3);
			throw new QueryException(AccessServerMessageId.QueryException_GenericAXLValidation, queryObject.Name);
		}
		finally
		{
			xmlReader?.Close();
		}
	}

	private bool ProcessNode(XmlReader xmlReader, Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		if (string.IsNullOrEmpty(xmlReader.LocalName))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(xmlReader.Prefix) && !string.Equals(xmlReader.NamespaceURI, "http://schemas.microsoft.com/office/accessservices/2010/12/application", StringComparison.Ordinal))
		{
			return false;
		}
		if (!m_compilers.TryGetValue(xmlReader.LocalName, out var value))
		{
			return false;
		}
		value.ExecuteCompilation(queryObject, xmlReader);
		return true;
	}

	private void RegisterCompiler(BaseCompiler compiler)
	{
		m_compilers.Add(compiler.NodeName, compiler);
	}
}
