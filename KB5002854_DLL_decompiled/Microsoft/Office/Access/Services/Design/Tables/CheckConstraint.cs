using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Tables;

internal class CheckConstraint : AccessConstraint
{
	private AxlExpression m_checkConstraintExpression;

	internal bool IsColumnConstraint { get; set; }

	internal bool IsEnforced { get; set; }

	internal bool CheckData { get; set; }

	internal KeyValuePair<string, string> CheckConstraintObject { get; set; }

	internal string Message { get; set; }

	internal XElement AxlValue
	{
		get
		{
			return m_checkConstraintExpression.AxlValue;
		}
		set
		{
			m_checkConstraintExpression.AxlValue = value;
		}
	}

	internal Expression ConstraintExpression
	{
		get
		{
			try
			{
				return m_checkConstraintExpression.ExpressionValue;
			}
			catch (TableException ex)
			{
				ULS.SendTraceTag(1954831u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "CheckConstraint.AxlValue:Get: Compiling the expression for constraint {0}.", base.Name);
				if (ex.ExceptionMessage.Id == AccessServerMessageId.TableException_InvalidFieldInExpression)
				{
					throw new TableException(AccessServerMessageId.TableException_InvalidCheckConstraintExpression, CheckConstraintObject.Key);
				}
				throw;
			}
		}
	}

	internal CheckConstraint(Table table, string name = null, bool isColumnConstraint = false)
		: base(name)
	{
		IsColumnConstraint = isColumnConstraint;
		m_checkConstraintExpression = new AxlExpression(table);
	}

	internal override bool EqualsDefinition(AccessConstraint constraint)
	{
		if (constraint is CheckConstraint checkConstraint && IsEnforced == checkConstraint.IsEnforced && IsColumnConstraint == checkConstraint.IsColumnConstraint && string.Equals(CheckConstraintObject.Value, checkConstraint.CheckConstraintObject.Value, StringComparison.Ordinal) && string.Equals(Message, checkConstraint.Message, StringComparison.Ordinal))
		{
			return string.Equals(ConstraintExpression.GetSqlExpression().ToString(), checkConstraint.ConstraintExpression.GetSqlExpression().ToString(), StringComparison.Ordinal);
		}
		return false;
	}

	internal void UpdateObjectNameWithId(Table table)
	{
		if (IsColumnConstraint)
		{
			string iD = table.Columns[CheckConstraintObject.Key].ID;
			CheckConstraintObject = new KeyValuePair<string, string>(CheckConstraintObject.Key, iD ?? CheckConstraintObject.Key);
		}
		else
		{
			CheckConstraintObject = new KeyValuePair<string, string>(table.Name, table.Name);
		}
	}

	internal override bool IsDependent(string name)
	{
		return string.Equals(name, CheckConstraintObject.Key, StringComparison.Ordinal);
	}

	internal override bool ValidateConstraint(Table table, IValidateCsdl validator = null)
	{
		if (IsValidAxlName())
		{
			return IsValidDependentObject(table);
		}
		return false;
	}

	internal bool IsValidDependentObject(Table table)
	{
		if ((IsColumnConstraint && !table.Columns.ContainsKey(CheckConstraintObject.Key)) || (!IsColumnConstraint && !string.Equals(CheckConstraintObject.Key, table.Name, StringComparison.Ordinal)))
		{
			ULS.SendTraceTag(836696u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "CheckConstraint.IsValidDependentObject: Object '{0}' is undefined.", CheckConstraintObject);
			return false;
		}
		UpdateObjectNameWithId(table);
		return true;
	}
}
