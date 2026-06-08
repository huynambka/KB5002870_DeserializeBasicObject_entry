using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal class SelectClause : ClauseBase
{
	private bool? hasScorePredicateField = null;

	public bool HasScorePredicate
	{
		get
		{
			if (hasScorePredicateField.HasValue)
			{
				return hasScorePredicateField.Value;
			}
			for (StateUnit stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
			{
				if (stateUnit.Key.Equals("score", StringComparison.OrdinalIgnoreCase))
				{
					hasScorePredicateField = true;
					return hasScorePredicateField.Value;
				}
			}
			hasScorePredicateField = false;
			return hasScorePredicateField.Value;
		}
	}

	public SelectClause(string clause, SQLParser sqlParser)
		: base(clause, sqlParser)
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Select Clause: ");
		stringBuilder.Append(base.ToString());
		return stringBuilder.ToString();
	}

	public override Exception CreateException(string message)
	{
		string message2 = CMISResourcesHelper.GetResourceString("ExceptionIsThrownInSelectClause") + message;
		return new SelectClauseSyntaxException(message2);
	}

	public override void CheckSyntax()
	{
		base.CheckSyntax();
		bool flag = false;
		int num = 0;
		char[] anyOf = new char[8] { ' ', ',', '"', '\'', '\\', '.', '(', ')' };
		StateUnit stateUnit;
		for (stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
		{
			num = checked(num + 1);
			if (stateUnit.Key.Trim().IndexOfAny(anyOf) != -1)
			{
				ULS.SendTraceTag(373389u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::CheckSyntax - Unit contains illegal chars: '{0}'. Throwing.", stateUnit.Key.Trim());
				throw new SelectClauseSyntaxException();
			}
			if (stateUnit.Key == "*")
			{
				flag = true;
			}
		}
		if (flag && num > 1)
		{
			ULS.SendTraceTag(373390u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::CheckSyntax - (hasAsterisk && unitCount > 1) - Throwing.");
			throw new SelectClauseSyntaxException();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
		{
			string item = stateUnit.Key.ToUpperInvariant();
			if (hashSet.Contains(item))
			{
				ULS.SendTraceTag(373391u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::CheckSyntax() - 2 select columns are the same. Throwing.");
				throw new SelectClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisTwoSelectColumnIsTheSame"));
			}
			hashSet.Add(item);
		}
		if (parentSQLParser.SQLFromClause == null)
		{
			return;
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		StateUnit stateUnit2 = parentSQLParser.SQLFromClause.RootUnit;
		while (stateUnit2 != null)
		{
			string tableAlias = ((FromStateUnit)stateUnit2).TableAlias;
			if (string.IsNullOrEmpty(tableAlias))
			{
				stateUnit2 = stateUnit2.nextSibbling;
				continue;
			}
			hashSet2.Add(tableAlias.ToUpperInvariant());
			stateUnit2 = stateUnit2.nextSibbling;
		}
		stateUnit = base.RootUnit;
		while (stateUnit != null)
		{
			string tableQualifier = ((SelectStateUnit)stateUnit).TableQualifier;
			if (string.IsNullOrEmpty(tableQualifier))
			{
				stateUnit = stateUnit.nextSibbling;
				continue;
			}
			if (!hashSet2.Contains(tableQualifier.ToUpperInvariant()))
			{
				ULS.SendTraceTag(373392u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::CheckSyntax() - Qualifier not valid. Throwing.");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisSelectStateQualifierNotValid"));
			}
			stateUnit = stateUnit.nextSibbling;
		}
	}

	protected override StateUnit ExtractStateUnit()
	{
		if (root != null)
		{
			return root;
		}
		if (string.IsNullOrEmpty(SqlSentenceStatement))
		{
			ULS.SendTraceTag(373393u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - statement is empty. Throwing.");
			throw new SelectClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementIsEmpty"));
		}
		string text = NormalizeQuotaAndPredicate(SqlSentenceStatement);
		if (!text.StartsWith("select ", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373394u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - normalized statement does not start with select. Throwing.");
			throw CreateException(string.Empty);
		}
		int num = text.IndexOf(" from ", 0, StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			ULS.SendTraceTag(373395u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - normalized statement does not contain from. Throwing.");
			throw CreateException(string.Empty);
		}
		string text2 = text.Substring(0, num);
		text2 = text2.Replace("select ", "").Trim();
		if (text2.StartsWith(",", StringComparison.OrdinalIgnoreCase) || text2.EndsWith(",", StringComparison.OrdinalIgnoreCase) || text2.Equals("select", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(373396u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - invalid ',;' Throwing.");
			throw CreateException(string.Empty);
		}
		Dictionary<string, string> normalizeDictionary = new Dictionary<string, string>();
		string sentence = ClauseBase.TryNormalizeQuotaAndPredicateAndParenthese(text2, normalizeDictionary);
		sentence = StringHelper.GetOuterMostParenthese(sentence);
		if (!string.IsNullOrEmpty(sentence))
		{
			ULS.SendTraceTag(373397u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtracStateUnit() - mismatched paranthesis in select statement. Throwing.");
			throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisSelectStatementParentheseError"));
		}
		string[] array = text2.Split(',');
		List<StateUnit> list = new List<StateUnit>();
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string text4 = text3.Trim();
			if (text4.ToLowerInvariant().Contains(" as "))
			{
				text4 = text4.ToLowerInvariant().Replace(" as ", " ");
			}
			string[] array3 = text4.Trim().Split(' ');
			if (array3.Length > 2 || array3.Length < 1)
			{
				ULS.SendTraceTag(373398u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - error with aliases. Throwing.");
				throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
			}
			if (parentSQLParser.normalizeDictionary.ContainsKey(array3[0]) && parentSQLParser.normalizeDictionary[array3[0]].Equals("score", StringComparison.OrdinalIgnoreCase))
			{
				hasScorePredicateField = true;
				continue;
			}
			StateUnit stateUnit = new SelectStateUnit(this);
			stateUnit.Key = array3[0];
			if (array3.Length == 2)
			{
				stateUnit.Value = array3[1];
			}
			stateUnit.CheckSyntax();
			list.Add(stateUnit);
		}
		if (list.Count < 1 && hasScorePredicateField.HasValue && !hasScorePredicateField.Value)
		{
			ULS.SendTraceTag(373399u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "SelectClause::ExtractStateUnit() - syntax erorr with scorepredicate field. Throwing.");
			throw new SQLParserSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
		}
		if (list.Count > 0)
		{
			base.RootUnit = list[0];
			StateUnit stateUnit2 = base.RootUnit;
			for (int j = 1; j < list.Count; j = checked(j + 1))
			{
				stateUnit2.nextSibbling = list[j];
				stateUnit2 = stateUnit2.nextSibbling;
			}
		}
		return base.RootUnit;
	}
}
