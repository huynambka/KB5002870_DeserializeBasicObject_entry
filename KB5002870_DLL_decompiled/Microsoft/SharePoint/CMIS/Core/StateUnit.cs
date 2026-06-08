using System;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.CMIS.Data;
using Microsoft.SharePoint.CMIS.Data.Exception;

namespace Microsoft.SharePoint.CMIS.Core;

internal abstract class StateUnit
{
	public enum StateSource
	{
		NotSet,
		ClauseSelect,
		ClauseFrom,
		ClauseWhere,
		ClauseOrderBy
	}

	public enum StateUnitLogic
	{
		NotSet,
		And,
		Or
	}

	public class Operator
	{
		private string valueField;

		private string camlTagField;

		public static string[] allOperator => new string[14]
		{
			" not like ", " not in ", " like ", " in ", "<>", "<=*", ">=*", ">=", "<=", "<*",
			">*", "=", ">", "<"
		};

		public string Value => valueField;

		public bool IsValid
		{
			get
			{
				if (string.IsNullOrEmpty(valueField) || string.IsNullOrEmpty(valueField.Trim()))
				{
					ULS.SendTraceTag(373278u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisStatementHasOperatorError"));
					return false;
				}
				string text = valueField.ToLowerInvariant().Trim();
				string[] array = allOperator;
				foreach (string text2 in array)
				{
					if (text == text2.Trim())
					{
						return true;
					}
				}
				ULS.SendTraceTag(373279u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, CMISResourcesHelper.GetResourceString("CmisStatementHasOperatorError"));
				return false;
			}
		}

		protected string CamlTag
		{
			get
			{
				//IL_021d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0185: Unknown result type (might be due to invalid IL or missing references)
				if (!string.IsNullOrEmpty(camlTagField))
				{
					return camlTagField;
				}
				switch (Value.ToLowerInvariant())
				{
				case " not like ":
				case " like ":
				case " not in ":
				case " in ":
					ULS.SendTraceTag(373280u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StateUnit.Operator::CamlTag - The value is not supported:'{0}'. Throwing.", Value);
					throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisThisNotSupport") + Value);
				case "<>":
					camlTagField = "Neq";
					break;
				case ">=":
				case ">=*":
					camlTagField = "Geq";
					break;
				case "<=":
				case "<=*":
					camlTagField = "Leq";
					break;
				case "=":
					camlTagField = "Eq";
					break;
				case ">":
				case ">*":
					camlTagField = "Gt";
					break;
				case "<":
				case "<*":
					camlTagField = "Lt";
					break;
				default:
					ULS.SendTraceTag(373281u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StateUnit.Operator::CamlTag - The value is not supported:'{0}'. Throwing.", Value);
					throw new InvalidArgumentException("statement", CMISResourcesHelper.GetResourceString("CmisThisNotExpect") + Value);
				}
				return camlTagField;
			}
		}

		public string CamlStartTag => "<" + CamlTag + ">";

		public string CamlEndTag => "</" + CamlTag + ">";

		public Operator(string operatorSymbol)
		{
			valueField = operatorSymbol;
		}

		public static string ExtractFirstOperator(string state)
		{
			string result = null;
			int num = int.MaxValue;
			string[] array = allOperator;
			foreach (string text in array)
			{
				int num2 = state.IndexOf(text, StringComparison.OrdinalIgnoreCase);
				if (num2 != -1 && num2 < num)
				{
					num = num2;
					result = text;
				}
			}
			return result;
		}

		public static bool ContainsOperator(string state)
		{
			string text = state.ToLowerInvariant();
			string[] array = allOperator;
			foreach (string value in array)
			{
				if (text.Contains(value))
				{
					return true;
				}
			}
			return false;
		}
	}

	protected ClauseBase parentClauseField;

	public StateUnit child;

	public StateUnitLogic logicWithNext;

	private StateSource sourceField;

	private string keyField;

	private string denormalizedKeyField;

	private string valueField;

	private string normalizedValueField;

	public ClauseBase ParentClause => parentClauseField;

	public virtual StateUnit nextSibbling { get; set; }

	public StateSource source
	{
		get
		{
			return sourceField;
		}
		protected set
		{
			sourceField = value;
		}
	}

	public virtual string Key
	{
		get
		{
			if (string.IsNullOrEmpty(keyField))
			{
				ULS.SendTraceTag(373282u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StateUnit::Key - Key IsNullOrEmpty. Throwing.");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisKeyIsNull"));
			}
			if (string.IsNullOrEmpty(denormalizedKeyField))
			{
				denormalizedKeyField = ParentClause.DeNormalize(keyField);
			}
			return denormalizedKeyField;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(373283u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StateUnit::Key - Value IsNullOrEmpty. Throwing.");
				throw CreateException(CMISResourcesHelper.GetResourceString("CmisKeyIsNull"));
			}
			keyField = value.Trim();
			denormalizedKeyField = null;
		}
	}

	public virtual string Value
	{
		get
		{
			if (string.IsNullOrEmpty(valueField))
			{
				return null;
			}
			if (string.IsNullOrEmpty(normalizedValueField))
			{
				normalizedValueField = ParentClause.DeNormalize(valueField);
			}
			return StringHelper.TrimString(normalizedValueField);
		}
		set
		{
			valueField = value;
		}
	}

	public StateUnit(ClauseBase parent)
	{
		parentClauseField = parent;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Key: " + Key);
		stringBuilder.AppendLine("Value: " + Value);
		stringBuilder.AppendLine("logicWithNext: " + logicWithNext);
		return stringBuilder.ToString();
	}

	public Exception CreateException()
	{
		return CreateException(CMISResourcesHelper.GetResourceString("ExceptionIsThrownInStateUnit"));
	}

	public Exception CreateException(string message)
	{
		return ParentClause.CreateException(message);
	}

	public virtual void CheckSyntax()
	{
		if (string.IsNullOrEmpty(Key))
		{
			ULS.SendTraceTag(373312u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - Key is null or empty. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("InnerErrorKeyIsNull"));
		}
		if (nextSibbling != null && logicWithNext == StateUnitLogic.NotSet)
		{
			ULS.SendTraceTag(373313u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - logicWithNext is not set. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("LogicWithNextIsNotSet"));
		}
		switch (source)
		{
		case StateSource.NotSet:
			ULS.SendTraceTag(373314u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - source is not set. Throwing.");
			throw CreateException(CMISResourcesHelper.GetResourceString("SourceClauseIsNotSet"));
		case StateSource.ClauseSelect:
		case StateSource.ClauseFrom:
			if (child != null)
			{
				ULS.SendTraceTag(373315u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - This child is set. this.source='{0}'. this.child.value='{1}'.", source.ToString(), (child.Value != null) ? child.Value : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("ChildIsNotNull"));
			}
			if (nextSibbling != null && logicWithNext != StateUnitLogic.And)
			{
				ULS.SendTraceTag(373316u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - logic with next is invalid. this.logicWithNext='{0}'. this.nextsibling.value='{1}'.", logicWithNext.ToString(), (nextSibbling.Value != null) ? nextSibbling.Value : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("LogicWithNextIsNotValid"));
			}
			if (nextSibbling != null)
			{
				nextSibbling.CheckSyntax();
			}
			break;
		case StateSource.ClauseWhere:
			if (string.IsNullOrEmpty(Value))
			{
				ULS.SendTraceTag(373317u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - Where is null. Throwing.");
				throw CreateException(CMISResourcesHelper.GetResourceString("ValueIsNull"));
			}
			if (nextSibbling != null && logicWithNext == StateUnitLogic.NotSet)
			{
				ULS.SendTraceTag(373318u, ULSCat.msoulscat_CMIS_Connectors, ULSTraceLevel.Medium, "StatsUnit::CheckSyntax - logic with next is invalid. this.logicWithNext='{0}'. this.nextsibling.value='{1}'.", logicWithNext.ToString(), (nextSibbling.Value != null) ? nextSibbling.Value : "NULL");
				throw CreateException(CMISResourcesHelper.GetResourceString("LWNNotSet"));
			}
			if (child != null)
			{
				child.CheckSyntax();
			}
			if (nextSibbling != null)
			{
				nextSibbling.CheckSyntax();
			}
			break;
		}
	}
}
