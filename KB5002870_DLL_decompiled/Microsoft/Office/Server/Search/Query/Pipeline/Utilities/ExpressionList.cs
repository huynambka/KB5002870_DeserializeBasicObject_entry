using System;
using System.Collections.Generic;
using Microsoft.Ceres.Evaluation.DataModel;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class ExpressionList<TResultType> : ExpressionBaseCompatibleRec<TResultType>
{
	private sealed class FuncRec
	{
		internal TResultType id;

		internal Func<IFieldTuple, bool?> func;

		internal FuncRec(TResultType id, Func<IFieldTuple, bool?> func)
		{
			this.id = id;
			this.func = func;
		}
	}

	private const string logprefix = "ExpressionList: ";

	private List<Tuple<FuncRec, bool>> _Funcs;

	public ExpressionList()
	{
		_Funcs = null;
	}

	protected ExpressionList(ExpressionList<TResultType> master)
		: base((ExpressionBaseCompatibleRec<TResultType>)master)
	{
		_Funcs = master._Funcs;
	}

	internal void Compile(List<KeyValuePair<TResultType, Tuple<string, bool>>> rules, ExpressionCompiler<TResultType>.GetFieldType gettype)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (KeyValuePair<TResultType, Tuple<string, bool>> rule in rules)
		{
			HashSet<string> identifiers = ExpressionCompiler<TResultType>.GetIdentifiers(rule.Value.Item1);
			hashSet.UnionWith(identifiers);
		}
		IRecordTypeDescriptor descriptor = (base.CompatibleRecDescr = ExpressionCompiler<TResultType>.BuildDescriptor(hashSet, gettype));
		_Funcs = new List<Tuple<FuncRec, bool>>();
		foreach (KeyValuePair<TResultType, Tuple<string, bool>> rule2 in rules)
		{
			Func<IFieldTuple, bool?> func = null;
			try
			{
				func = ExpressionCompiler<bool?>.Compile(rule2.Value.Item1, descriptor);
			}
			catch (SearchObjectExpressionException)
			{
				func = null;
			}
			if (func != null)
			{
				FuncRec item = new FuncRec(rule2.Key, func);
				_Funcs.Add(Tuple.Create(item, rule2.Value.Item2));
			}
		}
	}

	internal void Compile(List<KeyValuePair<TResultType, string>> rules, ExpressionCompiler<TResultType>.GetFieldType gettype)
	{
		List<KeyValuePair<TResultType, Tuple<string, bool>>> list = new List<KeyValuePair<TResultType, Tuple<string, bool>>>();
		for (int i = 0; i < rules.Count; i++)
		{
			KeyValuePair<TResultType, string> keyValuePair = rules[i];
			Tuple<string, bool> value = new Tuple<string, bool>(keyValuePair.Value, item2: true);
			KeyValuePair<TResultType, Tuple<string, bool>> item = new KeyValuePair<TResultType, Tuple<string, bool>>(keyValuePair.Key, value);
			list.Add(item);
		}
		Compile(list, gettype);
	}

	protected override IExpression<TResultType> CreateWorkerImpl()
	{
		return new ExpressionList<TResultType>(this);
	}

	protected override TResultType Execute()
	{
		for (int i = 0; i < _Funcs.Count; i++)
		{
			FuncRec item = _Funcs[i].Item1;
			try
			{
				if (item.func((IFieldTuple)(object)base.CompatibleRec) ?? false)
				{
					return item.id;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2479755u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionList: Rule did not execute throwing exception {0}", ex.Message);
			}
		}
		throw new NoMatchFoundException();
	}

	public bool Execute(IRecord data, out TResultType result)
	{
		if (!PrepareExecution(data))
		{
			result = default(TResultType);
			return false;
		}
		return ExecuteInternal(out result);
	}

	protected bool ExecuteInternal(out TResultType result)
	{
		for (int i = 0; i < _Funcs.Count; i++)
		{
			FuncRec item = _Funcs[i].Item1;
			try
			{
				if (item.func((IFieldTuple)(object)base.CompatibleRec) ?? false)
				{
					result = item.id;
					return true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2479756u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionList: Rule did not execute throwing exception {0}", ex.Message);
			}
		}
		result = default(TResultType);
		return false;
	}

	public bool ExecuteAll(IRecord data, out TResultType firstresult, IList<TResultType> allresults)
	{
		bool flag = false;
		firstresult = default(TResultType);
		if (!PrepareExecution(data))
		{
			return false;
		}
		for (int i = 0; i < _Funcs.Count; i++)
		{
			FuncRec item = _Funcs[i].Item1;
			bool item2 = _Funcs[i].Item2;
			if (flag && !item2)
			{
				continue;
			}
			try
			{
				if (item.func((IFieldTuple)(object)base.CompatibleRec) ?? false)
				{
					if (!flag)
					{
						flag = true;
						firstresult = item.id;
					}
					allresults.Add(item.id);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2479757u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "ExpressionList: Rule did not execute throwing exception {0}", ex.Message);
			}
		}
		return flag;
	}
}
