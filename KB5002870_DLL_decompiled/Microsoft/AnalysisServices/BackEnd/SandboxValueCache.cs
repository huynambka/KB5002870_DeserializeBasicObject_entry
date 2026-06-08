using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Microsoft.AnalysisServices.AdomdClient;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public class SandboxValueCache
{
	public class Evaluation
	{
		public EvaluationState State { get; private set; }

		public object Value { get; private set; }

		public SandboxError Error { get; private set; }

		public Evaluation(EvaluationState state, object value, SandboxError error)
		{
			State = state;
			Value = value;
			Error = error;
		}
	}

	public enum EvaluationState
	{
		NotStarted,
		Disabled,
		Waiting,
		InProgress,
		Successful,
		Failed
	}

	private class TaskDescription
	{
		public string[] MeasureNames { get; private set; }

		public SandboxValueContext Context { get; private set; }

		public bool ForceEvaluation { get; private set; }

		public TaskDescription(string[] names, SandboxValueContext context, bool forceEvaluation)
		{
			MeasureNames = names;
			Context = context;
			ForceEvaluation = forceEvaluation;
		}
	}

	private const int MAXIMUM_PARALLEL_QUERIES_PER_DOCUMENT = 1;

	private object syncCache = new object();

	private DataModelingSandbox sandbox;

	private Dictionary<SandboxValueContext, Dictionary<string, Evaluation>> cache;

	private readonly SandboxValueContext DEFAULT_CONTEXT = new SandboxValueContext(string.Empty);

	private object adomdConnectionLock;

	private bool evaluationsEnabled;

	private AdomdConnection AdomdConnection
	{
		get
		{
			if (sandbox != null && sandbox.SandboxConnection != null)
			{
				return sandbox.SandboxConnection.ValueCacheConnection;
			}
			return null;
		}
	}

	internal bool EvaluationsEnabled
	{
		get
		{
			lock (syncCache)
			{
				return evaluationsEnabled;
			}
		}
		set
		{
			List<Tuple<SandboxValueContext, List<string>>> list = new List<Tuple<SandboxValueContext, List<string>>>();
			lock (syncCache)
			{
				if (evaluationsEnabled == value)
				{
					return;
				}
				evaluationsEnabled = value;
				list = EnablePendingEvaluations();
			}
			if (list.Any())
			{
				OnCacheUpdated();
				QueueEnabledEvaluations(list, forceEvaluation: false);
			}
		}
	}

	public event EventHandler CacheUpdated;

	internal SandboxValueCache(DataModelingSandbox parentSandbox)
	{
		cache = new Dictionary<SandboxValueContext, Dictionary<string, Evaluation>>();
		sandbox = parentSandbox;
		adomdConnectionLock = new object();
		evaluationsEnabled = true;
	}

	public void QueueEvaluation(IEnumerable<string> measureNames, SandboxValueContext context)
	{
		if (context == null)
		{
			context = DEFAULT_CONTEXT;
		}
		if (!measureNames.Any())
		{
			return;
		}
		List<string> list = new List<string>();
		EvaluationState evaluationState = EvaluationState.Waiting;
		lock (syncCache)
		{
			if (!cache.TryGetValue(context, out var value))
			{
				value = new Dictionary<string, Evaluation>();
				cache.Add(context, value);
			}
			evaluationState = ((!evaluationsEnabled) ? EvaluationState.Disabled : EvaluationState.Waiting);
			foreach (string measureName in measureNames)
			{
				if (!value.TryGetValue(measureName, out var value2) || value2.State == EvaluationState.NotStarted)
				{
					list.Add(measureName);
					Evaluation value3 = new Evaluation(evaluationState, null, null);
					value[measureName] = value3;
				}
			}
		}
		if (list.Any())
		{
			OnCacheUpdated();
			if (evaluationState == EvaluationState.Waiting)
			{
				ThreadPool.QueueUserWorkItem(EvaluateMeasuresTask, new TaskDescription(list.ToArray(), context, forceEvaluation: false));
			}
		}
	}

	public Evaluation GetEvaluationResult(string measureName, SandboxValueContext context)
	{
		if (context == null)
		{
			context = DEFAULT_CONTEXT;
		}
		lock (syncCache)
		{
			if (!cache.TryGetValue(context, out var value))
			{
				return new Evaluation(EvaluationState.NotStarted, null, null);
			}
			if (!value.TryGetValue(measureName, out var value2))
			{
				return new Evaluation(EvaluationState.NotStarted, null, null);
			}
			return value2;
		}
	}

	internal void ForceEvaluations()
	{
		List<Tuple<SandboxValueContext, List<string>>> list = new List<Tuple<SandboxValueContext, List<string>>>();
		lock (syncCache)
		{
			if (evaluationsEnabled)
			{
				return;
			}
			list = EnablePendingEvaluations();
		}
		if (list.Count > 0)
		{
			OnCacheUpdated();
			QueueEnabledEvaluations(list, forceEvaluation: true);
		}
	}

	internal void Clear()
	{
		lock (syncCache)
		{
			cache.Clear();
		}
		OnCacheUpdated();
	}

	private List<Tuple<SandboxValueContext, List<string>>> EnablePendingEvaluations()
	{
		List<Tuple<SandboxValueContext, List<string>>> list = new List<Tuple<SandboxValueContext, List<string>>>();
		foreach (KeyValuePair<SandboxValueContext, Dictionary<string, Evaluation>> item in cache)
		{
			List<string> list2 = new List<string>();
			foreach (KeyValuePair<string, Evaluation> item2 in item.Value)
			{
				if (item2.Value.State == EvaluationState.Disabled)
				{
					list2.Add(item2.Key);
				}
			}
			if (list2.Count > 0)
			{
				list.Add(Tuple.Create<SandboxValueContext, List<string>>(item.Key, list2));
			}
		}
		foreach (Tuple<SandboxValueContext, List<string>> item3 in list)
		{
			foreach (string item4 in item3.Item2)
			{
				cache[item3.Item1][item4] = new Evaluation(EvaluationState.Waiting, null, null);
			}
		}
		return list;
	}

	private void QueueEnabledEvaluations(List<Tuple<SandboxValueContext, List<string>>> enabledMeasures, bool forceEvaluation)
	{
		foreach (Tuple<SandboxValueContext, List<string>> enabledMeasure in enabledMeasures)
		{
			ThreadPool.QueueUserWorkItem(EvaluateMeasuresTask, new TaskDescription(enabledMeasure.Item2.ToArray(), enabledMeasure.Item1, forceEvaluation));
		}
	}

	private void OnCacheUpdated()
	{
		if (this.CacheUpdated != null)
		{
			this.CacheUpdated(this, EventArgs.Empty);
		}
	}

	private void EvaluateMeasuresTask(object objWork)
	{
		TaskDescription input = (TaskDescription)objWork;
		EvaluationState evaluationState = EvaluationState.InProgress;
		lock (syncCache)
		{
			if (!evaluationsEnabled && !input.ForceEvaluation)
			{
				evaluationState = EvaluationState.Disabled;
			}
			for (int i = 0; i < input.MeasureNames.Length; i++)
			{
				SetCacheResult(input.MeasureNames[i], input.Context, new Evaluation(evaluationState, null, null));
			}
		}
		OnCacheUpdated();
		if (evaluationState == EvaluationState.Disabled)
		{
			return;
		}
		Evaluation[] array;
		try
		{
			array = EvaluateMeasures(input.MeasureNames, input.Context);
		}
		catch
		{
			if (input.MeasureNames.Count() <= 1)
			{
				return;
			}
			lock (syncCache)
			{
				string[] measureNames = input.MeasureNames;
				foreach (string measureName in measureNames)
				{
					SetCacheResult(measureName, input.Context, new Evaluation(EvaluationState.Waiting, null, null));
				}
			}
			OnCacheUpdated();
			QueueEnabledEvaluations(input.MeasureNames.Select((string name) => new Tuple<SandboxValueContext, List<string>>(input.Context, new List<string>(new string[1] { name }))).ToList(), input.ForceEvaluation);
			return;
		}
		if (array == null)
		{
			return;
		}
		lock (syncCache)
		{
			for (int num = 0; num < input.MeasureNames.Length; num++)
			{
				SetCacheResult(input.MeasureNames[num], input.Context, array[num]);
			}
		}
		OnCacheUpdated();
	}

	private Evaluation[] EvaluateMeasures(string[] names, SandboxValueContext sandboxValueContext)
	{
		//IL_0039: Expected O, but got Unknown
		lock (adomdConnectionLock)
		{
			AdomdCommand val = AdomdConnection.CreateCommand();
			try
			{
				val.CommandText = BuildEvaluateDAXQuery(names, sandboxValueContext);
				AdomdDataReader val2 = val.ExecuteReader();
				try
				{
					try
					{
						val2.Read();
					}
					catch (AdomdErrorResponseException ex)
					{
						AdomdErrorResponseException ex2 = ex;
						if (names.Length == 1)
						{
							return new Evaluation[1]
							{
								new Evaluation(EvaluationState.Failed, null, new SandboxError(((Exception)(object)ex2).Message))
							};
						}
						throw;
					}
					Evaluation[] array = new Evaluation[names.Length];
					for (int i = 0; i < names.Length; i++)
					{
						object value = val2.GetValue(i);
						sandbox.Measures.TryGetObject(names[i], out var dataModelingObject);
						if (dataModelingObject != null && dataModelingObject.FormatInformation != null && FormattingUtils.TryFormatValue(value, dataModelingObject.FormatInformation, out var formattedValue))
						{
							array[i] = new Evaluation(EvaluationState.Successful, formattedValue, null);
						}
						else if (value != null)
						{
							array[i] = new Evaluation(EvaluationState.Successful, val2.GetString(i), null);
						}
						else
						{
							array[i] = new Evaluation(EvaluationState.Successful, null, null);
						}
					}
					return array;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private string BuildEvaluateDAXQuery(string[] measureNames, SandboxValueContext sandboxValueContext)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EVALUATE CALCULATETABLE(ROW(");
		for (int i = 0; i < measureNames.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(", ");
			}
			string name = measureNames[i];
			stringBuilder.AppendFormat("\"{0}\", ", SandboxNameValidators.EscapeCharacters(name, '"'));
			sandbox.Measures.TryGetObject(name, out var dataModelingObject);
			if (dataModelingObject == null)
			{
				stringBuilder.Append("0");
			}
			else
			{
				stringBuilder.AppendFormat("[{0}]", SandboxNameValidators.EscapeSpecialCharacters(name));
			}
		}
		stringBuilder.Append(")");
		if (!string.IsNullOrEmpty(sandboxValueContext.DAXFilters))
		{
			stringBuilder.Append(", ");
			stringBuilder.Append(sandboxValueContext.DAXFilters);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}

	private void SetCacheResult(string measureName, SandboxValueContext context, Evaluation result)
	{
		if (!cache.TryGetValue(context, out var value))
		{
			value = new Dictionary<string, Evaluation>();
			cache.Add(context, value);
		}
		value[measureName] = result;
	}
}
