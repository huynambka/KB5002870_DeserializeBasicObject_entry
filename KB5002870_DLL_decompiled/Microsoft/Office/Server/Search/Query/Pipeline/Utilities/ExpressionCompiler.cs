using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.Evaluation.Operators.Expressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class ExpressionCompiler<TResultType>
{
	internal delegate ITypeDescriptor GetFieldType(string field);

	private static char[] _tokenDelimiters = new char[19]
	{
		' ', '\t', ',', '(', ')', ';', '=', '+', '-', '*',
		'/', '%', '!', '&', '|', '[', ']', '<', '>'
	};

	internal static Func<IFieldTuple, TResultType> Compile(string expression, IRecordTypeDescriptor descriptor)
	{
		Func<IFieldTuple, TResultType> func = null;
		string text = "";
		try
		{
			return FunctionBinder.BindFunction<TResultType>(expression, descriptor);
		}
		catch (Exception ex)
		{
			func = null;
			text = ex.Message;
			ULS.SendTraceTag(922531u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ExpressionCompiler: There was an error compiling the expression. Expression: {0}. Exception: {1}", expression, text);
			throw new SearchObjectExpressionException(LocStringId.SearchObjectExpressionCompileException);
		}
	}

	internal static HashSet<string> GetIdentifiers(string expression)
	{
		HashSet<string> hashSet = new HashSet<string>();
		string[] array = expression.Split(_tokenDelimiters);
		string[] array2 = array;
		foreach (string item in array2)
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	internal static IRecordTypeDescriptor BuildDescriptor(IEnumerable<string> fields, GetFieldType gettype)
	{
		RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
		if (fields != null)
		{
			foreach (string field in fields)
			{
				ITypeDescriptor val2 = null;
				try
				{
					val2 = gettype(field);
				}
				catch (Exception)
				{
					val2 = null;
				}
				if (val2 != null)
				{
					val.AddField(field, val2, false);
				}
			}
		}
		return val.Build();
	}

	internal static IRecordTypeDescriptor BuildDescriptor(string expression, GetFieldType gettype)
	{
		HashSet<string> identifiers = GetIdentifiers(expression);
		return BuildDescriptor(identifiers, gettype);
	}

	internal static IRecordTypeDescriptor BuildDescriptor(Dictionary<string, ITypeDescriptor> fields)
	{
		RecordTypeDescriptorBuilder val = RecordTypeDescriptors.Builder();
		if (fields != null)
		{
			foreach (KeyValuePair<string, ITypeDescriptor> field in fields)
			{
				val.AddField(field.Key, field.Value, false);
			}
		}
		return val.Build();
	}
}
