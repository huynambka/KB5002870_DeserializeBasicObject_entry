using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;

namespace Microsoft.SharePoint.CMIS.Core;

internal class FromClause : ClauseBase
{
	internal string Caml => ((FromStateUnit)base.RootUnit).Caml;

	public FromClause(string clause, SQLParser sqlParser)
		: base(clause, sqlParser)
	{
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("From Clause: ");
		stringBuilder.Append(base.ToString());
		return stringBuilder.ToString();
	}

	public override Exception CreateException(string message)
	{
		string message2 = CMISResourcesHelper.GetResourceString("ExceptionIsThrownInFromClause") + message;
		return new FromClauseSyntaxException(message2);
	}

	public bool IsItemConformToFromClause(SPListItem item)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SQLParserCodeBugException.Assert(item != null);
		SQLParserCodeBugException.Assert(base.RootUnit != null);
		for (StateUnit stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
		{
			if (CoreServiceHelper.IsContentTypeDescendant(parentSQLParser.targetList, stateUnit.Key, ((object)item.ContentType.Id/*cast due to .constrained prefix*/).ToString(), out var _))
			{
				return true;
			}
		}
		return false;
	}

	public override void CheckSyntax()
	{
		base.CheckSyntax();
		if (base.RootUnit == null)
		{
			ULS.SendTraceTag(373400u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::CheckSyntax() - RootUnit is null. Throwing.");
			throw new FromClauseSyntaxException();
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (StateUnit stateUnit = base.RootUnit; stateUnit != null; stateUnit = stateUnit.nextSibbling)
		{
			if (hashSet.Contains(stateUnit.Key))
			{
				ULS.SendTraceTag(373401u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::CheckSntax() - table names does not contain current. Throwing.");
				throw new FromClauseSyntaxException();
			}
			hashSet.Add(stateUnit.Key);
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
			ULS.SendTraceTag(373402u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::ExtractStateUnit() - statement is empty. Throwing.");
			throw new FromClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementIsEmpty"));
		}
		string text = NormalizeQuotaAndPredicate(SqlSentenceStatement);
		if (text.ToLowerInvariant().Contains(" join "))
		{
			ULS.SendTraceTag(373403u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::ExtractStateUnit() - normalized statement contains join. Throwing.");
			throw new FromClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisNormalizeSQLStatementError"));
		}
		int num = text.IndexOf(" from ", 0, StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			ULS.SendTraceTag(373404u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::ExtractStateUnit() - normalized sql statement does not contain from. Throwing.");
			throw new FromClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
		}
		checked
		{
			string text2 = text.Substring(num + " from ".Length);
			int num2 = text2.IndexOf(" where ", 0, StringComparison.OrdinalIgnoreCase);
			if (num2 != -1)
			{
				text2 = text2.Substring(0, num2);
			}
			int num3 = text2.IndexOf(" order by ", 0, StringComparison.OrdinalIgnoreCase);
			if (num3 != -1)
			{
				text2 = text2.Substring(0, num3);
			}
			text2 = text2.Trim();
			if (text2 == string.Empty || text2.StartsWith(",", StringComparison.OrdinalIgnoreCase) || text2.EndsWith(",", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(373405u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "FromClause::ExtractStateUnit() - invalid syntax with ',;'. Throwing.");
				throw new FromClauseSyntaxException(CMISResourcesHelper.GetResourceString("CmisStatementHasSyntaxError"));
			}
			string[] array = text2.Trim().Split(',');
			StateUnit stateUnit = new FromStateUnit(this);
			stateUnit.Key = array[0].Trim();
			stateUnit.CheckSyntax();
			base.RootUnit = stateUnit;
			StateUnit stateUnit2 = base.RootUnit;
			for (int i = 1; i < array.Length; i++)
			{
				StateUnit stateUnit3 = new FromStateUnit(this);
				stateUnit3.Key = array[i].Trim();
				stateUnit3.CheckSyntax();
				stateUnit2.nextSibbling = stateUnit3;
				stateUnit2 = stateUnit2.nextSibbling;
			}
			return base.RootUnit;
		}
	}
}
