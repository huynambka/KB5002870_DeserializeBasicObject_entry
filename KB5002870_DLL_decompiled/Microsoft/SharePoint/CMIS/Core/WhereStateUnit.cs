using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

internal class WhereStateUnit : StateUnit
{
	private const int MaxSearchRank = 20307886;

	protected bool isDateValue;

	protected StateUnit previousSibblingField;

	public override string Value
	{
		get
		{
			return base.Value;
		}
		set
		{
			string value2 = value;
			if (string.Equals("cmis:document", value, StringComparison.OrdinalIgnoreCase))
			{
				value2 = CoreServiceHelper.GetSPDocumentContentTypeId(base.ParentClause.parentSQLParser.targetList);
			}
			else if (string.Equals("cmis:folder", value, StringComparison.OrdinalIgnoreCase))
			{
				value2 = CoreServiceHelper.GetSPFolderContentTypeId(base.ParentClause.parentSQLParser.targetList);
			}
			else if (value != null && value.IndexOf("timestamp") != -1)
			{
				value2 = StringHelper.TrimString(value.Substring(checked(value.IndexOf("timestamp") + "timestamp".Length)));
				isDateValue = true;
			}
			base.Value = value2;
		}
	}

	public StateUnit PreviousSibbling => previousSibblingField;

	public override StateUnit nextSibbling
	{
		get
		{
			return base.nextSibbling;
		}
		set
		{
			base.nextSibbling = value;
			if (nextSibbling != null)
			{
				((WhereStateUnit)nextSibbling).previousSibblingField = this;
			}
		}
	}

	public override string Key
	{
		get
		{
			return base.Key;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				base.Key = value;
			}
			else
			{
				string state = base.ParentClause.NormalizeQuota(value);
				if (Operator.ContainsOperator(state))
				{
					base.Key = value;
				}
				else
				{
					string[] array = value.Split(new char[1] { '.' }, StringSplitOptions.RemoveEmptyEntries);
					if (array.Length == 2)
					{
						base.Key = array[1];
					}
					else
					{
						base.Key = value;
					}
				}
			}
			Initialize();
		}
	}

	public bool IsPredicate
	{
		get
		{
			bool flag = false;
			if (IsLeaf)
			{
				if (SQLParser.IsPredicateKeyword(Key))
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	public Operator Op { get; set; }

	public bool IsLeaf
	{
		get
		{
			string key = Key;
			if (base.ParentClause == null || string.IsNullOrEmpty(key))
			{
				ULS.SendTraceTag(373345u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisInnerCodeError"));
				return false;
			}
			if (string.IsNullOrEmpty(Value))
			{
				return false;
			}
			return true;
		}
	}

	public WhereStateUnit(ClauseBase parent, string key, Operator op, string value)
		: base(parent)
	{
		base.source = StateSource.ClauseWhere;
		Op = op;
		Value = value;
		Key = key;
		isDateValue = false;
		Initialize();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Key: " + Key);
		stringBuilder.AppendLine("Value: " + Value);
		stringBuilder.AppendLine("logicWithNext: " + logicWithNext);
		stringBuilder.AppendLine("Op: " + Op.Value.ToString());
		stringBuilder.AppendLine("IsLeaf: " + IsLeaf);
		stringBuilder.AppendLine("IsPredicate: " + IsPredicate);
		return stringBuilder.ToString();
	}

	private void Initialize()
	{
		if (!string.IsNullOrEmpty(Value))
		{
			return;
		}
		string key = Key;
		key = WhereClause.TrimOutermostParenthese(key);
		string text = base.ParentClause.NormalizeQuotaAndPredicateAndParenthese(key);
		text = text.ToLowerInvariant();
		if (text.Contains(" and ") || text.Contains(" or ") || string.Equals(Key, "score", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		if (!Operator.ContainsOperator(text))
		{
			ULS.SendTraceTag(373327u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Initialize - operator error. normalized='{0}'. Key='{1}'.", (text != null) ? text : "NULL", (Key != null) ? Key : "NULL");
			throw CreateException(CMISResourcesHelper.GetResourceString("CmisStatementHasOperatorError"));
		}
		string text2 = Operator.ExtractFirstOperator(text);
		string[] array = text.Split(new string[1] { text2 }, StringSplitOptions.None);
		if (string.Equals("<*", text2, StringComparison.OrdinalIgnoreCase) || string.Equals("<=*", text2, StringComparison.OrdinalIgnoreCase) || string.Equals(">*", text2, StringComparison.OrdinalIgnoreCase) || string.Equals(">=*", text2, StringComparison.OrdinalIgnoreCase))
		{
			if (array.Length != 1 && (array.Length != 2 || !string.IsNullOrEmpty(array[1].Trim())))
			{
				ULS.SendTraceTag(373328u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Initialize - operator error. normalized='{0}'. myop='{1}'.", (text != null) ? text : "NULL", (text2 != null) ? text2 : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisStatementHasOperatorError"));
			}
			Value = DateTime.UtcNow.ToString("s", CultureInfo.InvariantCulture);
			Key = array[0].Trim();
			Op = new Operator(text2);
		}
		else
		{
			if (array.Length != 2)
			{
				ULS.SendTraceTag(373329u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Initialize - operator error. normalized='{0}'. myop='{1}'.", (text != null) ? text : "NULL", (text2 != null) ? text2 : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisStatementHasOperatorError"));
			}
			Value = array[1].Trim();
			Key = array[0].Trim();
			Op = new Operator(text2);
		}
	}

	private decimal NormalizeScore(int score)
	{
		InnerLogicErrorException.Assert(score >= 0);
		if (score > 20307886)
		{
			score = 20307886;
		}
		double num = score;
		double num2 = 20307886.0;
		num /= num2;
		return (decimal)num;
	}

	internal void Execute(string previousCaml, bool paramPreviousCamlSpecified, Dictionary<int, SPListItem> previousResult, bool paramPreviousResultSpecified, StateUnitLogic logicWithPrevious, out string thisCaml, out bool thisCamlSpecified, out Dictionary<int, SPListItem> thisResult, out bool thisResultSpecified)
	{
		//IL_01b1: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Expected O, but got Unknown
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bba: Expected O, but got Unknown
		//IL_0c7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c81: Expected O, but got Unknown
		//IL_0c17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1e: Expected O, but got Unknown
		bool flag = paramPreviousCamlSpecified;
		bool flag2 = paramPreviousResultSpecified;
		thisCaml = null;
		thisCamlSpecified = false;
		thisResult = null;
		thisResultSpecified = false;
		if ((flag || flag2) && logicWithPrevious == StateUnitLogic.NotSet)
		{
			ULS.SendTraceTag(373330u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - logicWithPrevious='{0}' is invalid. previousCamlSpecified='{1}', previousResultSpecified='{2}'. Throwing.", logicWithPrevious.ToString(), flag.ToString(), flag2.ToString());
			throw new SQLParserCodeBugException();
		}
		CheckSyntax();
		ReorderAllStateUnit(this);
		checked
		{
			if (IsLeaf && IsPredicate)
			{
				thisResult = new Dictionary<int, SPListItem>();
				if (Key.Equals("in_folder", StringComparison.OrdinalIgnoreCase) || Key.Equals("in_tree", StringComparison.OrdinalIgnoreCase))
				{
					SPQuery val = new SPQuery();
					val.IndividualProperties = true;
					val.RowLimit = 2000u;
					if (flag)
					{
						val.Query = previousCaml;
					}
					SPListItem val2 = null;
					if (string.IsNullOrEmpty(Value))
					{
						ULS.SendTraceTag(373331u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - this.Value='{0}' is invalid. Throwing.", (Value != null) ? Value : "NULL");
						throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisWhereClauseIsInvalid"));
					}
					Value = Value.Trim(' ', '"');
					bool flag3 = false;
					if (Value == "-1")
					{
						flag3 = true;
					}
					if (!flag3)
					{
						try
						{
							SPFolder sPFolderWithCheckConstraint = CoreServiceBase.GetSPFolderWithCheckConstraint(base.ParentClause.parentSQLParser.targetList, Value);
							if (sPFolderWithCheckConstraint != null)
							{
								val2 = sPFolderWithCheckConstraint.Item;
							}
						}
						catch (ConstraintException ex)
						{
							ConstraintException ex2 = ex;
							ULS.SendTraceTag(373332u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - caught exception:'{0}'.", ((object)ex2).ToString());
							throw new InvalidArgumentException("statement", ((Exception)(object)ex2).Message, (Exception)(object)ex2);
						}
						catch (FileNotFoundException ex3)
						{
							ULS.SendTraceTag(373333u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - this.Value='{0}'. caught exception:'{1}'.", Value, ex3.ToString());
						}
					}
					if (!flag3 && val2 == null)
					{
						switch (logicWithPrevious)
						{
						case StateUnitLogic.Or:
							thisCaml = previousCaml;
							thisCamlSpecified = flag;
							thisResult = previousResult;
							thisResultSpecified = flag2;
							if (thisCamlSpecified && thisResultSpecified)
							{
								CombineCamlAndResult(thisCaml, base.ParentClause, logicWithPrevious, thisResult, out thisResultSpecified, out thisCamlSpecified);
							}
							break;
						case StateUnitLogic.And:
							thisCaml = null;
							thisCamlSpecified = false;
							thisResult = null;
							thisResultSpecified = false;
							break;
						}
					}
					else
					{
						if (flag3)
						{
							val.Folder = base.ParentClause.parentSQLParser.targetList.RootFolder;
						}
						else
						{
							val.Folder = val2.Folder;
						}
						if (Key.Equals("in_tree", StringComparison.OrdinalIgnoreCase))
						{
							val.ViewAttributes = "Scope='RecursiveAll'";
						}
						((WhereClause)base.ParentClause).ValidateQueryCaml(val);
						SPListItemCollection items = base.ParentClause.parentSQLParser.targetList.GetItems(val);
						thisCamlSpecified = false;
						thisResultSpecified = true;
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val3 = item;
							thisResult.Add(((SPItem)val3).ID, val3);
						}
					}
				}
				else if (Key.Equals("any", StringComparison.OrdinalIgnoreCase))
				{
					string text = base.ParentClause.NormalizeQuota(Value);
					text = text.ToLowerInvariant();
					if (!text.Contains(" in "))
					{
						ULS.SendTraceTag(373334u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - Invalid 'any' caluse:'{0}'.", Value);
						throw CreateException(CMISResourcesHelper.GetResourceString("CmisAnySyntaxError"));
					}
					string[] array = text.Split(new string[1] { " any " }, StringSplitOptions.None);
					if (array.Length != 2)
					{
						ULS.SendTraceTag(373335u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - Invalid 'any' caluse:'{0}'.", Value);
						throw CreateException(CMISResourcesHelper.GetResourceString("CmisAnySyntaxError"));
					}
					string sentence = array[0];
					sentence = base.ParentClause.DeNormalize(sentence);
					string sentence2 = array[1];
					sentence2 = base.ParentClause.DeNormalize(sentence2);
					sentence2 = sentence2.Trim(' ', '(', ')');
					string text2 = base.ParentClause.NormalizeQuota(sentence2);
					string[] array2 = text2.Split(new char[1] { ',' }, StringSplitOptions.None);
					for (int i = 0; i < array2.Length; i++)
					{
						array2[i] = base.ParentClause.DeNormalize(array2[i]);
					}
					string text3 = null;
					for (int j = 0; j < array2.Length; j++)
					{
						string format = "<Eq>\r\n                            <FieldRef Name='{0}' />\r\n                            <Value Type='Text'>{1}</Value>\r\n                         </Eq>";
						string text4 = string.Format(CultureInfo.InvariantCulture, format, new object[2]
						{
							sentence,
							array2[j]
						});
						text3 = ((j != 0) ? ("<or>" + text3 + text4 + "</or>") : text4);
					}
					if (flag)
					{
						if (logicWithPrevious == StateUnitLogic.And)
						{
							thisCaml = "<and>" + previousCaml + text3 + "</and>";
						}
						else
						{
							thisCaml = "<or>" + previousCaml + text3 + "</or>";
						}
					}
					else
					{
						thisCaml = text3;
					}
					thisCamlSpecified = true;
				}
				else
				{
					if (!Key.Equals("contains", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(373344u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - unexpected predicate='{0}'. Throwing.", (Key != null) ? Key : "NULL");
						throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisPredicateIsNotSupportedError") + Key);
					}
					SPList targetList = base.ParentClause.parentSQLParser.targetList;
					SPWeb parentWeb = targetList.ParentWeb;
					ResultTableCollection val4 = null;
					KeywordQuery val5 = new KeywordQuery(base.ParentClause.parentSQLParser.targetList.ParentWeb.Site);
					try
					{
						((Query)val5).TrimDuplicates = true;
						val5.SelectProperties.Add("ListItemID");
						((Query)val5).RowLimit = base.ParentClause.parentSQLParser.maxItems + 1;
						((Query)val5).StartRow = base.ParentClause.parentSQLParser.skipCount;
						string value = Value;
						if (!string.IsNullOrEmpty(value))
						{
							value = value.Replace("\\'", "").Replace("\\\\", "");
							if (value.Contains('\\'))
							{
								ULS.SendTraceTag(373337u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WhereStateUnit::Execute - where caluse is invalid:'{0}'. Throwing.", value);
								throw new WhereClauseSyntaxException();
							}
						}
						string text5 = Value;
						if (!string.IsNullOrEmpty(text5))
						{
							text5 = text5.Replace("\\'", "'").Replace("\\\\", "\\");
						}
						string text6 = (((Query)val5).QueryText = string.Format(CultureInfo.InvariantCulture, "{0} path:{1}", new object[2]
						{
							text5,
							Uri.EscapeUriString(parentWeb.Site.MakeFullUrl(targetList.RootFolder.ServerRelativeUrl))
						}));
						ULS.SendTraceTag(373338u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisSearchTextIs") + text6);
						SearchExecutor val6 = new SearchExecutor();
						val4 = val6.ExecuteQuery((Query)(object)val5);
					}
					finally
					{
						((IDisposable)val5)?.Dispose();
					}
					ResultTable reader = val4.Filter("TableType", KnownTableTypes.RelevantResults).Single();
					using (DataTable dataTable = new DataTable())
					{
						dataTable.Locale = CultureInfo.InvariantCulture;
						dataTable.Load((IDataReader)reader, LoadOption.OverwriteChanges);
						ULS.SendTraceTag(373340u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Verbose, CMISResourcesHelper.GetResourceString("CmisFullTextSearchRowCount") + dataTable.Rows.Count);
						thisResultSpecified = true;
						bool hasScorePredicate = base.ParentClause.parentSQLParser.SQLSelectClause.HasScorePredicate;
						foreach (DataRow row in dataTable.Rows)
						{
							object obj = row["ListItemID"];
							if (obj == null || obj is DBNull)
							{
								ULS.SendTraceTag(373341u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisPathIsNull"));
								continue;
							}
							SPListItem val7 = null;
							try
							{
								val7 = targetList.GetItemById(int.Parse(obj.ToString(), CultureInfo.InvariantCulture));
							}
							catch (DirectoryNotFoundException ex4)
							{
								ULS.SendTraceTag(373342u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex4.ToString());
								continue;
							}
							catch (FileNotFoundException ex5)
							{
								ULS.SendTraceTag(373343u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "Caught Exception:'{0}'.", ex5.ToString());
								continue;
							}
							int iD = ((SPItem)val7).ID;
							thisResult.Add(iD, val7);
							if (hasScorePredicate)
							{
								object obj2 = row["Rank"];
								int score = int.Parse(obj2.ToString(), CultureInfo.InvariantCulture);
								decimal value2 = NormalizeScore(score);
								base.ParentClause.parentSQLParser.scoreDictionary.Add(iD, value2);
							}
						}
					}
					thisCaml = previousCaml;
					thisCamlSpecified = flag;
					if (thisCamlSpecified && thisResultSpecified)
					{
						CombineCamlAndResult(thisCaml, base.ParentClause, logicWithPrevious, thisResult, out thisResultSpecified, out thisCamlSpecified);
					}
				}
				if (flag2)
				{
					WhereClause.CombineResult(previousResult, logicWithPrevious, thisResult);
				}
			}
			else if (IsLeaf && !IsPredicate)
			{
				string text8 = null;
				if (isDateValue && DateTime.TryParse(Value, out var result))
				{
					text8 = ((result.Hour != 0 || result.Minute != 0 || result.Second != 0) ? "{0}\r\n                            <FieldRef Name='{1}' />\r\n                            <Value Type='DateTime' IncludeTimeValue='True'>{2}</Value>\r\n                         {3}" : "{0}\r\n                            <FieldRef Name='{1}' />\r\n                            <Value Type='DateTime' IncludeTimeValue='False'>{2}</Value>\r\n                         {3}");
				}
				else
				{
					if (isDateValue)
					{
						throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisWhereClauseIsInvalid"));
					}
					text8 = "{0}\r\n                            <FieldRef Name='{1}' />\r\n                            <Value Type='Text'>{2}</Value>\r\n                         {3}";
				}
				string text9 = string.Format(CultureInfo.InvariantCulture, text8, Op.CamlStartTag, Key, Value, Op.CamlEndTag);
				if (flag)
				{
					if (logicWithPrevious == StateUnitLogic.And)
					{
						thisCaml = "<and>" + previousCaml + text9 + "</and>";
					}
					else
					{
						thisCaml = "<or>" + previousCaml + text9 + "</or>";
					}
				}
				else
				{
					thisCaml = text9;
				}
				thisCamlSpecified = true;
				if (flag2)
				{
					thisResult = previousResult;
					thisResultSpecified = true;
				}
			}
			else
			{
				SQLParserCodeBugException.Assert(!IsLeaf);
				SQLParserCodeBugException.Assert(child != null && child is WhereStateUnit);
				((WhereStateUnit)child).Execute(null, paramPreviousCamlSpecified: false, null, paramPreviousResultSpecified: false, StateUnitLogic.NotSet, out var thisCaml2, out var thisCamlSpecified2, out var thisResult2, out var thisResultSpecified2);
				SQLParserCodeBugException.Assert(!thisCamlSpecified2 || !thisResultSpecified2);
				if (flag2 || thisResultSpecified2)
				{
					thisResultSpecified = true;
					if (flag2 && thisResultSpecified2)
					{
						thisResult = thisResult2;
						WhereClause.CombineResult(previousResult, logicWithPrevious, thisResult);
					}
					else if (flag2)
					{
						thisResult = previousResult;
					}
					else
					{
						thisResult = thisResult2;
					}
				}
				if (flag)
				{
					if (thisCamlSpecified2)
					{
						if (logicWithPrevious == StateUnitLogic.And)
						{
							thisCaml = "<and>" + previousCaml + thisCaml2 + "</and>";
						}
						else
						{
							thisCaml = "<or>" + previousCaml + thisCaml2 + "</or>";
						}
						thisCamlSpecified = true;
					}
					else
					{
						SPQuery val8 = new SPQuery();
						val8.RowLimit = 2000u;
						val8.Query = previousCaml;
						((WhereClause)base.ParentClause).ValidateQueryCaml(val8);
						SPListItemCollection items2 = base.ParentClause.parentSQLParser.targetList.GetItems(val8);
						if (thisResultSpecified)
						{
							Dictionary<int, SPListItem> dictionary = new Dictionary<int, SPListItem>();
							foreach (SPListItem item2 in (SPBaseCollection)items2)
							{
								SPListItem val9 = item2;
								dictionary.Add(((SPItem)val9).ID, val9);
							}
							WhereClause.CombineResult(dictionary, logicWithPrevious, thisResult);
						}
						else
						{
							thisResultSpecified = true;
							thisResult = new Dictionary<int, SPListItem>();
							foreach (SPListItem item3 in (SPBaseCollection)items2)
							{
								SPListItem val10 = item3;
								thisResult.Add(((SPItem)val10).ID, val10);
							}
						}
					}
				}
				if (!flag && !flag2 && thisCamlSpecified2)
				{
					thisCaml = thisCaml2;
					thisCamlSpecified = thisCamlSpecified2;
				}
			}
			if (nextSibbling != null)
			{
				((WhereStateUnit)nextSibbling).Execute(thisCaml, thisCamlSpecified, thisResult, thisResultSpecified, logicWithNext, out thisCaml, out thisCamlSpecified, out thisResult, out thisResultSpecified);
			}
			else if (thisCamlSpecified && thisResultSpecified)
			{
				CombineCamlAndResult(thisCaml, base.ParentClause, logicWithPrevious, thisResult, out thisResultSpecified, out thisCamlSpecified);
			}
		}
	}

	private static void CombineCamlAndResult(string thisCaml, ClauseBase parentClause, StateUnitLogic logicWithPrevious, Dictionary<int, SPListItem> thisResult, out bool thisResultSpecified, out bool thisCamlSpecified)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = thisCaml;
		val.Folder = parentClause.parentSQLParser.targetList.RootFolder;
		val.RowLimit = 2000u;
		((WhereClause)parentClause).ValidateQueryCaml(val);
		SPListItemCollection items = parentClause.parentSQLParser.targetList.GetItems(val);
		Dictionary<int, SPListItem> dictionary = new Dictionary<int, SPListItem>();
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			dictionary.Add(((SPItem)val2).ID, val2);
		}
		WhereClause.CombineResult(dictionary, logicWithPrevious, thisResult);
		thisResultSpecified = true;
		thisCamlSpecified = false;
	}

	private static StateUnitLogic[] ExtractStateUnitLogics(string normalized)
	{
		List<StateUnitLogic> list = new List<StateUnitLogic>();
		normalized = normalized.ToLowerInvariant();
		checked
		{
			while (true)
			{
				int num = normalized.IndexOf(" and ", StringComparison.Ordinal);
				int num2 = normalized.IndexOf(" or ", StringComparison.Ordinal);
				if (num == -1 && num2 == -1)
				{
					break;
				}
				if (num == -1)
				{
					list.Add(StateUnitLogic.Or);
					normalized = normalized.Substring(num2 + " or ".Length);
				}
				else if (num2 == -1)
				{
					list.Add(StateUnitLogic.And);
					normalized = normalized.Substring(num + " and ".Length);
				}
				else if (num < num2)
				{
					list.Add(StateUnitLogic.And);
					normalized = normalized.Substring(num + " and ".Length);
				}
				else
				{
					list.Add(StateUnitLogic.Or);
					normalized = normalized.Substring(num2 + " or ".Length);
				}
			}
			return list.ToArray();
		}
	}

	public override void CheckSyntax()
	{
		if (string.IsNullOrEmpty(Key) || base.ParentClause == null)
		{
			ULS.SendTraceTag(373346u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WherestateUnit::CheckSyntax - Invalid state. this.key='{0}'; this.ParentClause='{1}'.", (Key != null) ? Key : "NULL", (base.ParentClause != null) ? base.ParentClause.ToString() : "NULL");
			throw CreateException();
		}
		if (IsLeaf)
		{
			if (child != null)
			{
				ULS.SendTraceTag(373347u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WherestateUnit::CheckSyntax - child present on a leaf. child='{0}'.", child.ToString());
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisLeafHasChildrenError"));
			}
			base.CheckSyntax();
			return;
		}
		if (child != null)
		{
			child.CheckSyntax();
			if (nextSibbling != null)
			{
				nextSibbling.CheckSyntax();
			}
			return;
		}
		string text = base.ParentClause.NormalizeQuotaAndPredicateAndParenthese(Key);
		string[] separator = new string[2] { " and ", " or " };
		string[] array = text.ToLowerInvariant().Split(separator, StringSplitOptions.None);
		List<WhereStateUnit> list = new List<WhereStateUnit>();
		string[] array2 = array;
		foreach (string state in array2)
		{
			WhereStateUnit whereStateUnit = CreateWhereStateUnit(state);
			if (whereStateUnit == null)
			{
				ULS.SendTraceTag(373376u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "WherestateUnit::CheckSyntax - where state unit is null.Throwing.");
				throw CreateException();
			}
			list.Add(whereStateUnit);
		}
		StateUnitLogic[] array3 = ExtractStateUnitLogics(text);
		checked
		{
			for (int j = 0; j < array3.Length; j++)
			{
				list[j].logicWithNext = array3[j];
			}
			StateUnit stateUnit = null;
			if (nextSibbling == null)
			{
				CopyFrom(list[0]);
				stateUnit = this;
			}
			else
			{
				child = list[0];
				stateUnit = child;
			}
			for (int k = 1; k < list.Count; k++)
			{
				stateUnit.nextSibbling = list[k];
				stateUnit = stateUnit.nextSibbling;
			}
			ReorderAllStateUnit(this);
		}
	}

	private void ReorderAllStateUnit(WhereStateUnit unit)
	{
		if (unit.child != null)
		{
			ReorderCurrentStateUnit((WhereStateUnit)unit.child);
			while (((WhereStateUnit)unit.child).PreviousSibbling != null)
			{
				unit.child = ((WhereStateUnit)unit.child).PreviousSibbling;
			}
		}
		WhereStateUnit whereStateUnit = (WhereStateUnit)unit.nextSibbling;
		ReorderCurrentStateUnit(unit);
		if (whereStateUnit != null)
		{
			ReorderCurrentStateUnit(whereStateUnit);
		}
	}

	private void ReorderCurrentStateUnit(WhereStateUnit unit)
	{
		if (unit.IsPredicate && unit.nextSibbling != null && unit.logicWithNext == StateUnitLogic.And)
		{
			WhereStateUnit whereStateUnit = (WhereStateUnit)unit.PreviousSibbling;
			WhereStateUnit whereStateUnit2 = (WhereStateUnit)unit.nextSibbling;
			WhereStateUnit whereStateUnit3 = (WhereStateUnit)unit.nextSibbling.nextSibbling;
			if (whereStateUnit != null)
			{
				whereStateUnit.nextSibbling = whereStateUnit2;
			}
			whereStateUnit2.nextSibbling = unit;
			unit.nextSibbling = whereStateUnit3;
			ReorderCurrentStateUnit(unit);
			if (whereStateUnit3 != null)
			{
				whereStateUnit3.previousSibblingField = unit;
			}
			unit.previousSibblingField = whereStateUnit2;
			whereStateUnit2.previousSibblingField = whereStateUnit;
			StateUnitLogic stateUnitLogic = unit.logicWithNext;
			unit.logicWithNext = whereStateUnit2.logicWithNext;
			whereStateUnit2.logicWithNext = stateUnitLogic;
		}
	}

	private void CopyFrom(WhereStateUnit unit)
	{
		Value = unit.Value;
		base.Key = unit.Key;
		child = unit.child;
		logicWithNext = unit.logicWithNext;
		nextSibbling = unit.nextSibbling;
		Op = unit.Op;
		parentClauseField = unit.parentClauseField;
		base.source = unit.source;
	}

	private WhereStateUnit CreateWhereStateUnit(string state)
	{
		string sentence = base.ParentClause.NormalizeQuotaAndPredicate(state);
		string statement = base.ParentClause.DeNormalize(sentence);
		statement = WhereClause.TrimOutermostParenthese(statement);
		WhereStateUnit whereStateUnit = new WhereStateUnit(base.ParentClause, statement, null, null);
		if (whereStateUnit.IsLeaf)
		{
			whereStateUnit.CheckSyntax();
			return whereStateUnit;
		}
		string text = base.ParentClause.NormalizeQuotaAndPredicateAndParenthese(statement);
		string[] array = text.ToLowerInvariant().Split(new string[2] { " and ", " or " }, StringSplitOptions.None);
		StateUnit stateUnit = null;
		StateUnitLogic[] array2 = ExtractStateUnitLogics(text);
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			WhereStateUnit whereStateUnit2 = new WhereStateUnit(base.ParentClause, array[i], null, null);
			if (i < array2.Length)
			{
				whereStateUnit2.logicWithNext = array2[i];
			}
			if (i == 0)
			{
				whereStateUnit.child = whereStateUnit2;
				stateUnit = whereStateUnit.child;
			}
			else
			{
				stateUnit.nextSibbling = whereStateUnit2;
				stateUnit = stateUnit.nextSibbling;
			}
		}
		return whereStateUnit;
	}
}
