using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class SandboxErrorCache : IDisposable
{
	private class MeasureFormulaLocation
	{
		public int StartOffset { get; private set; }

		public int EndOffset { get; private set; }

		public MeasureFormulaLocation(int startOffset, int endOffset)
		{
			StartOffset = startOffset;
			EndOffset = endOffset;
		}
	}

	private Dictionary<string, SandboxError> warningsDictionary = new Dictionary<string, SandboxError>(StringComparer.Ordinal);

	private Dictionary<string, MeasureFormulaLocation> measureLocationDictionary = new Dictionary<string, MeasureFormulaLocation>(StringComparer.Ordinal);

	private DataModelingSandbox sandbox;

	private bool disposed;

	public IEnumerable<SandboxError> AllWarnings => warningsDictionary.Values;

	public SandboxErrorCache(DataModelingSandbox sandbox)
	{
		this.sandbox = sandbox;
	}

	internal Dictionary<string, SandboxError> GetWarningDictionary()
	{
		return warningsDictionary;
	}

	internal void SetWarningDictionary(Dictionary<string, SandboxError> preloadedErrors)
	{
		warningsDictionary = preloadedErrors;
	}

	internal void UpdateWarnings(IEnumerable xmlaWarningCollection)
	{
		if (sandbox.CurrentTransaction != null && sandbox.CurrentTransaction.RecalcDone)
		{
			ClearErrors(SandboxError.ReferenceType.Measure);
			ClearErrors(SandboxError.ReferenceType.KPI);
			ClearErrors(SandboxError.ReferenceType.Role);
		}
		if (sandbox.ClientCompatLevel >= 400)
		{
			ClearAllErrors();
		}
		foreach (object item in xmlaWarningCollection)
		{
			XmlaWarning val = (XmlaWarning)((item is XmlaWarning) ? item : null);
			if (val != null && ((XmlaMessage)val).Location != null && ((XmlaMessage)val).Location.SourceObject != null)
			{
				SandboxError.Reference reference = CreateReference(((XmlaMessage)val).Location.SourceObject);
				string key = GenerateDictionaryKey(reference.Table, reference.Name, reference.Type);
				SandboxError.Reference errDependency = CreateReference(((XmlaMessage)val).Location.DependsOnObject);
				SandboxError.ErrorLocation errLocation = null;
				MeasureFormulaLocation value;
				if (reference.Type == SandboxError.ReferenceType.CalculatedColumn || reference.Type == SandboxError.ReferenceType.CalculatedTable)
				{
					errLocation = new SandboxError.ErrorLocation(((XmlaMessage)val).Location.LineOffset + ((XmlaMessage)val).Location.StartColumn, ((XmlaMessage)val).Location.TextLength);
				}
				else if (reference.Type == SandboxError.ReferenceType.Measure && measureLocationDictionary.TryGetValue(key, out value))
				{
					int start = Math.Max(((XmlaMessage)val).Location.LineOffset + ((XmlaMessage)val).Location.StartColumn - 1 - value.StartOffset, 0);
					int len = Math.Min(((XmlaMessage)val).Location.TextLength, value.EndOffset - value.StartOffset + 1);
					errLocation = new SandboxError.ErrorLocation(start, len);
				}
				long row = 0L;
				if (((XmlaMessage)val).Location != null)
				{
					row = ((XmlaMessage)val).Location.RowNumber;
				}
				SandboxError value2 = new SandboxError(reference, errDependency, errLocation, ((XmlaMessage)val).Description, row);
				if (warningsDictionary.ContainsKey(key))
				{
					warningsDictionary[key] = value2;
				}
				else
				{
					warningsDictionary.Add(key, value2);
				}
			}
		}
		RefreshKpiWarnings(clearErrors: false);
	}

	internal void RefreshKpiWarnings(bool clearErrors = true)
	{
		if (clearErrors)
		{
			ClearErrors(SandboxError.ReferenceType.KPI);
		}
		if (sandbox.Measures == null || sandbox.Measures.Count <= 0)
		{
			return;
		}
		foreach (DataModelingKpi item in sandbox.Measures.Kpis())
		{
			string key = GenerateDictionaryKey(item.Table, item.Name, SandboxError.ReferenceType.KPI);
			KpiError warningForKpi = GetWarningForKpi(item.Name);
			if (warningForKpi != null)
			{
				warningsDictionary.Add(key, warningForKpi);
			}
		}
	}

	public SandboxError GetWarning(string table, string referenceName, SandboxError.ReferenceType type)
	{
		warningsDictionary.TryGetValue(GenerateDictionaryKey(table, referenceName, type), out var value);
		return value;
	}

	public SandboxError GetWarning(string table, SandboxError.ReferenceType type)
	{
		warningsDictionary.TryGetValue(GenerateDictionaryKey(table, type), out var value);
		return value;
	}

	public SandboxError GetWarning(string key)
	{
		warningsDictionary.TryGetValue(key, out var value);
		return value;
	}

	public KpiError GetWarningForKpi(string kpiName)
	{
		List<KpiError> warningsForKpi = GetWarningsForKpi(kpiName, returnAtMostOneError: true);
		if (warningsForKpi != null && warningsForKpi.Count > 0)
		{
			return warningsForKpi[0];
		}
		return null;
	}

	public List<KpiError> GetWarningsForKpi(string kpiName)
	{
		return GetWarningsForKpi(kpiName, returnAtMostOneError: false);
	}

	private List<KpiError> GetWarningsForKpi(string kpiName, bool returnAtMostOneError)
	{
		if (string.IsNullOrEmpty(kpiName))
		{
			throw new ArgumentNullException("kpiName");
		}
		List<KpiError> list = new List<KpiError>();
		if (!sandbox.Measures.Kpis().TryGetObject(kpiName, out var dataModelingObject))
		{
			return list;
		}
		SandboxError warning = GetWarning(dataModelingObject.Table, dataModelingObject.Name, SandboxError.ReferenceType.KPI);
		if (warning != null)
		{
			list.Add(new KpiError(KpiErrorType.ValueError, dataModelingObject.Table, dataModelingObject.Name, warning));
			if (returnAtMostOneError)
			{
				return list;
			}
		}
		if (dataModelingObject.GoalType == KpiGoalType.Measure)
		{
			if (!dataModelingObject.GoalMeasure.IsValid(sandbox))
			{
				SandboxError measureError = new SandboxError(StorageSR.Kpi_GoalMeasureMissing_Advanced);
				list.Add(new KpiError(KpiErrorType.MissingGoalMeasure, dataModelingObject.Table, dataModelingObject.Name, measureError));
				if (returnAtMostOneError)
				{
					return list;
				}
			}
			else
			{
				DataModelingUserMeasure dataModelingUserMeasure = (DataModelingUserMeasure)dataModelingObject.GoalMeasure.Resolve(sandbox);
				SandboxError warning2 = GetWarning(dataModelingUserMeasure.Table, dataModelingUserMeasure.Name, SandboxError.ReferenceType.Measure);
				if (warning2 != null)
				{
					list.Add(new KpiError(KpiErrorType.GoalError, dataModelingObject.Table, dataModelingObject.Name, warning2));
					if (returnAtMostOneError)
					{
						return list;
					}
				}
			}
		}
		return list;
	}

	public ReadOnlyCollection<string> GetWarningTaskKeys(string prefixFilter)
	{
		List<string> list = new List<string>();
		foreach (string key in warningsDictionary.Keys)
		{
			if (key.StartsWith(prefixFilter, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(key);
			}
		}
		return new ReadOnlyCollection<string>(list);
	}

	public void AddWarning(string table, string referenceName, string errorMessage, SandboxError.ReferenceType type)
	{
		if (string.IsNullOrEmpty(table))
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(referenceName))
		{
			throw new ArgumentNullException("referenceName");
		}
		SandboxError value = new SandboxError(new SandboxError.Reference(type, table, referenceName), null, null, errorMessage, 0L);
		warningsDictionary.Add(GenerateDictionaryKey(table, referenceName, type), value);
	}

	public void AddWarning(string table, string errorMessage, SandboxError.ReferenceType type)
	{
		if (string.IsNullOrEmpty(table))
		{
			throw new ArgumentNullException("table");
		}
		SandboxError value = new SandboxError(new SandboxError.Reference(type, table), null, null, errorMessage, 0L);
		warningsDictionary.Add(GenerateDictionaryKey(table, type), value);
	}

	internal void AddMeasureLocation(string measureName, string tableName, int startOffset, int endOffset)
	{
		string key = GenerateDictionaryKey(tableName, measureName, SandboxError.ReferenceType.Measure);
		measureLocationDictionary.Add(key, new MeasureFormulaLocation(startOffset, endOffset));
	}

	public void RemoveWarning(string table, string referenceName, SandboxError.ReferenceType type)
	{
		if (string.IsNullOrEmpty(table))
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(referenceName))
		{
			throw new ArgumentNullException("referenceName");
		}
		string key = GenerateDictionaryKey(table, referenceName, type);
		warningsDictionary.Remove(key);
	}

	public void RemoveWarning(string table, SandboxError.ReferenceType type)
	{
		if (string.IsNullOrEmpty(table))
		{
			throw new ArgumentNullException("table");
		}
		string key = GenerateDictionaryKey(table, type);
		warningsDictionary.Remove(key);
	}

	private void ClearErrors(SandboxError.ReferenceType type)
	{
		if (type == SandboxError.ReferenceType.Measure)
		{
			foreach (string key in measureLocationDictionary.Keys)
			{
				warningsDictionary.Remove(key);
			}
		}
		ReadOnlyCollection<string> warningTaskKeys = GetWarningTaskKeys(type.ToString());
		foreach (string item in warningTaskKeys)
		{
			warningsDictionary.Remove(item);
		}
	}

	private void ClearAllErrors()
	{
		warningsDictionary.Clear();
	}

	internal void ClearMeasureLocations()
	{
		measureLocationDictionary.Clear();
	}

	internal void CleanCalculatedTablesErrorCache(DimensionCollection dimensionCollection)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		List<string> list = new List<string>();
		foreach (string key in warningsDictionary.Keys)
		{
			SandboxError sandboxError = warningsDictionary[key];
			if (sandboxError.Source.Type != SandboxError.ReferenceType.CalculatedTable)
			{
				continue;
			}
			string table = sandboxError.Source.Table;
			if (!((NamedComponentCollection)dimensionCollection).ContainsName(table))
			{
				list.Add(key);
				continue;
			}
			Dimension byName = dimensionCollection.GetByName(table);
			ProcessingState processingState = byName.ProcessingState;
			switch ((int)processingState)
			{
			case 0:
			case 1:
				list.Add(key);
				break;
			}
		}
		foreach (string item in list)
		{
			warningsDictionary.Remove(item);
		}
	}

	internal void CleanCalculatedColumnsErrorCache(DimensionCollection dimensionCollection)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected I4, but got Unknown
		List<string> list = new List<string>();
		foreach (string key in warningsDictionary.Keys)
		{
			SandboxError sandboxError = warningsDictionary[key];
			if (sandboxError.Source.Type != SandboxError.ReferenceType.CalculatedColumn)
			{
				continue;
			}
			string table = sandboxError.Source.Table;
			string name = sandboxError.Source.Name;
			if (!((NamedComponentCollection)dimensionCollection).ContainsName(table))
			{
				list.Add(key);
				continue;
			}
			Dimension byName = dimensionCollection.GetByName(table);
			if (!((NamedComponentCollection)byName.Attributes).ContainsName(name))
			{
				list.Add(key);
				continue;
			}
			DimensionAttribute byName2 = byName.Attributes.GetByName(name);
			ProcessingState processingState = byName2.ProcessingState;
			switch ((int)processingState)
			{
			case 0:
			case 1:
				list.Add(key);
				break;
			}
		}
		foreach (string item in list)
		{
			warningsDictionary.Remove(item);
		}
	}

	private static SandboxError.Reference CreateReference(XmlaLocationReference xmlaLocationReference)
	{
		if (xmlaLocationReference == null)
		{
			return null;
		}
		SandboxError.Reference result = null;
		if (!string.IsNullOrEmpty(xmlaLocationReference.Dimension) && !string.IsNullOrEmpty(xmlaLocationReference.Attribute))
		{
			result = new SandboxError.Reference(SandboxError.ReferenceType.CalculatedColumn, xmlaLocationReference.Dimension, xmlaLocationReference.Attribute);
		}
		else if (!string.IsNullOrEmpty(xmlaLocationReference.MeasureGroup) && !string.IsNullOrEmpty(xmlaLocationReference.MemberName))
		{
			result = new SandboxError.Reference(SandboxError.ReferenceType.Measure, xmlaLocationReference.MeasureGroup, xmlaLocationReference.MemberName);
		}
		else if (!string.IsNullOrEmpty(xmlaLocationReference.Dimension) && !string.IsNullOrEmpty(xmlaLocationReference.Role))
		{
			result = new SandboxError.Reference(SandboxError.ReferenceType.Role, xmlaLocationReference.Dimension, xmlaLocationReference.Role);
		}
		else if (!string.IsNullOrEmpty(xmlaLocationReference.Dimension) && !string.IsNullOrEmpty(xmlaLocationReference.Hierarchy))
		{
			result = new SandboxError.Reference(SandboxError.ReferenceType.Hierarchy, xmlaLocationReference.Dimension, xmlaLocationReference.Hierarchy);
		}
		else if (!string.IsNullOrEmpty(xmlaLocationReference.Dimension))
		{
			result = new SandboxError.Reference(SandboxError.ReferenceType.CalculatedTable, xmlaLocationReference.Dimension);
		}
		else if (!string.IsNullOrEmpty(xmlaLocationReference.TableName))
		{
			string empty = string.Empty;
			SandboxError.ReferenceType refType = SandboxError.ReferenceType.CalculatedTable;
			if (!string.IsNullOrEmpty(xmlaLocationReference.MeasureName))
			{
				empty = xmlaLocationReference.MeasureName;
				refType = SandboxError.ReferenceType.Measure;
			}
			else if (!string.IsNullOrEmpty(xmlaLocationReference.ColumnName))
			{
				empty = xmlaLocationReference.ColumnName;
				refType = SandboxError.ReferenceType.CalculatedColumn;
			}
			else if (!string.IsNullOrEmpty(xmlaLocationReference.Hierarchy))
			{
				empty = xmlaLocationReference.Hierarchy;
				refType = SandboxError.ReferenceType.Hierarchy;
			}
			else if (!string.IsNullOrEmpty(xmlaLocationReference.RoleName))
			{
				empty = xmlaLocationReference.RoleName;
				refType = SandboxError.ReferenceType.Role;
			}
			else
			{
				empty = xmlaLocationReference.TableName;
			}
			result = new SandboxError.Reference(refType, xmlaLocationReference.TableName, empty);
		}
		return result;
	}

	private static string GenerateDictionaryKey(string table, string referenceObjectName, SandboxError.ReferenceType referenceType)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}[{2}]", referenceType, table, referenceObjectName);
	}

	private static string GenerateDictionaryKey(string table, SandboxError.ReferenceType referenceType)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}", referenceType, table);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				warningsDictionary.Clear();
				measureLocationDictionary.Clear();
			}
			disposed = true;
		}
	}
}
