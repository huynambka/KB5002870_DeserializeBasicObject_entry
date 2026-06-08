using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Access.Server.Calculation;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal sealed class CamlBuilder : ExpressionBuilder
{
	public const int MaximumIdListCount = 50;

	private const int EstimateFieldRef = 100;

	private const int EstimateCamlBuilderSize = 4096;

	internal CamlBuilder(int fieldCount)
		: base(fieldCount * 100)
	{
	}

	internal CamlBuilder()
		: base(4096)
	{
	}

	internal static string GetViewFields(ICollection<string> fieldNames)
	{
		StringBuilder stringBuilder = new StringBuilder(fieldNames.Count * 10);
		foreach (string fieldName in fieldNames)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<FieldRef Name='{0}'/>", new object[1] { fieldName });
		}
		return stringBuilder.ToString();
	}

	internal void WriteBeginOr()
	{
		base.Sb.Append("<Or>");
	}

	internal void WriteEndOr()
	{
		base.Sb.Append("</Or>");
	}

	internal void WriteBeginEq()
	{
		base.Sb.Append("<Eq>");
	}

	internal void WriteEndEq()
	{
		base.Sb.Append("</Eq>");
	}

	internal void WriteBeginAnd()
	{
		base.Sb.Append("<And>");
	}

	internal void WriteEndAnd()
	{
		base.Sb.Append("</And>");
	}

	internal void WriteEq(string fieldName, SPFieldType valueType, object value)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append("<Eq>");
		WriteFieldRef(fieldName, valueType);
		WriteValue(valueType, value);
		base.Sb.Append("</Eq>");
	}

	internal void WriteNeq(string fieldName, SPFieldType valueType, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append("<Neq>");
		WriteFieldRef(fieldName);
		WriteValue(valueType, value);
		base.Sb.Append("</Neq>");
	}

	internal void WriteContains(string fieldName, SPFieldType valueType, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append("<Contains>");
		WriteFieldRef(fieldName);
		WriteValue(valueType, value);
		base.Sb.Append("</Contains>");
	}

	internal void WriteIn(string fieldName, SPFieldType valueType, ICollection<object> values)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (values.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < values.Count - 1; i++)
		{
			WriteBeginOr();
		}
		bool flag = true;
		foreach (object value in values)
		{
			WriteEq(fieldName, valueType, value);
			if (flag)
			{
				flag = false;
			}
			else
			{
				WriteEndOr();
			}
		}
	}

	internal void WriteIdListQuery(ICollection<int> ids)
	{
		if (ids.Count > 50)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "A maximum of {0} ids can be passed at any time.", new object[1] { 50 }), "ids");
		}
		if (ids.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < ids.Count - 1; i++)
		{
			WriteBeginOr();
		}
		bool flag = true;
		foreach (int id in ids)
		{
			WriteEq("ID", (SPFieldType)1, id);
			if (flag)
			{
				flag = false;
			}
			else
			{
				WriteEndOr();
			}
		}
	}

	internal void WriteBeginsWith(string fieldName, SPFieldType valueType, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append("<BeginsWith>");
		WriteFieldRef(fieldName);
		WriteValue(valueType, value);
		base.Sb.Append("</BeginsWith>");
	}

	internal void WriteFieldRef(string fieldName, SPFieldType fieldType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append(Caml.GetFieldRef(fieldName, fieldType));
	}

	internal void WriteFieldRef(string fieldName)
	{
		base.Sb.Append(Caml.GetFieldRef(fieldName));
	}

	internal void WriteLookupFieldRef(string fieldName)
	{
		base.Sb.Append(Caml.GetLookupFieldRef(fieldName));
	}

	internal void WriteStandAloneBoolRef(string fieldName, bool value)
	{
		WriteBeginEq();
		WriteFieldRef(fieldName, (SPFieldType)8);
		if (value)
		{
			WriteValue((SPFieldType)8, 1);
		}
		else
		{
			WriteValue((SPFieldType)8, 0);
		}
		WriteEndEq();
	}

	internal void WriteValue(SPFieldType valueType, object value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.Append(Caml.GetValue(valueType, value));
	}

	internal void WriteNegativeValue(SPFieldType valueType, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		base.Sb.AppendFormat(CultureInfo.InvariantCulture, "<Value Type='{0}'>-{1}</Value>", new object[2]
		{
			((object)Caml.GetCamlType(valueType)).ToString(),
			value
		});
	}

	internal void WriteBeginWhere()
	{
		base.Sb.Append("<Where>");
	}

	internal void WriteEndWhere()
	{
		base.Sb.Append("</Where>");
	}

	internal void WriteOrderByClause(string orderByBlock)
	{
		base.Sb.AppendFormat(CultureInfo.InvariantCulture, "<OrderBy>{0}</OrderBy>", new object[1] { orderByBlock });
	}

	internal void Append(string block)
	{
		base.Sb.Append(block);
	}

	internal void WriteBeginAstOperation(AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction)
	{
		base.Sb.AppendFormat(CultureInfo.InvariantCulture, "<{0}>", new object[1] { GetCamlFromAstOperation(astCamlFunction) });
	}

	internal void WriteEndAstOperation(AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction)
	{
		base.Sb.AppendFormat(CultureInfo.InvariantCulture, "</{0}>", new object[1] { GetCamlFromAstOperation(astCamlFunction) });
	}

	private static string GetCamlFromAstOperation(AbstractSyntaxTreeNode.AstCamlFunction astCamlFunction)
	{
		return astCamlFunction switch
		{
			AbstractSyntaxTreeNode.AstCamlFunction.GE => "Geq", 
			AbstractSyntaxTreeNode.AstCamlFunction.NE => "Neq", 
			AbstractSyntaxTreeNode.AstCamlFunction.EQ => "Eq", 
			AbstractSyntaxTreeNode.AstCamlFunction.GT => "Gt", 
			AbstractSyntaxTreeNode.AstCamlFunction.LE => "Leq", 
			AbstractSyntaxTreeNode.AstCamlFunction.LT => "Lt", 
			AbstractSyntaxTreeNode.AstCamlFunction.And => "And", 
			AbstractSyntaxTreeNode.AstCamlFunction.Or => "Or", 
			AbstractSyntaxTreeNode.AstCamlFunction.IsNull => "IsNull", 
			AbstractSyntaxTreeNode.AstCamlFunction.IsNotNull => "IsNotNull", 
			_ => throw new NotImplementedException(), 
		};
	}
}
