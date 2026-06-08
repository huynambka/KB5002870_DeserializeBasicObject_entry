using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DataModelingMeasureCollectionAmo : DataModelingMeasureCollection
{
	private const string CREATE_DAX_MEASURE = "CREATE MEASURE [{0}].{1}[{2}]={3};";

	internal const string MEASURE_COMMAND_HEADER_EXPLICIT = "----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n";

	internal const string XL_MEASURE_COMMAND_HEADER = "-- Excel measure command (do not modify manually) --\n";

	internal DataModelingSandboxAmo SandboxImpl => (DataModelingSandboxAmo)base.Sandbox.Impl;

	public DataModelingMeasureCollectionAmo(DataModelingSandboxAmo impl)
		: base(impl.Sandbox)
	{
		base.Sandbox.SuspendImpact();
		Load();
		base.Sandbox.ResumeImpact();
	}

	protected override IEnumerable<DataModelingMeasure> ReadFromServer()
	{
		int clientCompatLevel = base.Sandbox.ClientCompatLevel;
		IReader<DataModelingMeasureCollection, DataModelingMeasure> measureCollectionReader = DMMeasureReaderWriterFactory.GetMeasureCollectionReader(clientCompatLevel, (CompatibilityType)0);
		return measureCollectionReader.ReadFromServer(this, base.Sandbox);
	}

	private void WriteImplicitMeasureToServer(bool updateAmo)
	{
		if (SandboxImpl.Cube == null)
		{
			return;
		}
		MdxScript script = GetDefaultMdxScript(createIfNotFound: true);
		ClearMeasureCommands(script);
		WriteCommandText(script);
		WriteCalculationProperties(script);
		if (updateAmo)
		{
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.AlwaysExecute, delegate
			{
				((MajorObject)script).Update((UpdateOptions)1);
			});
		}
		else
		{
			base.Sandbox.DeferredUpdates.RegisterMdxScript();
		}
		base.Sandbox.RequireProcessRecalc();
		base.Sandbox.RequireMetadataDirty();
	}

	protected override void WriteToServer(bool updateAmo)
	{
		if (SandboxImpl.Cube != null)
		{
			if (DataModelingSandbox.IsCalledFromExcel)
			{
				WriteImplicitMeasureToServer(updateAmo);
			}
			else
			{
				int clientCompatLevel = base.Sandbox.ClientCompatLevel;
				IWriter<ICollection<DataModelingMeasure>, DataModelingMeasure> measureCollectionWriter = DMMeasureReaderWriterFactory.GetMeasureCollectionWriter(clientCompatLevel, (CompatibilityType)0);
				measureCollectionWriter.WriteToServer(this, base.Sandbox);
			}
			base.Sandbox.RequireProcessRecalc();
			base.Sandbox.RequireMetadataDirty();
		}
	}

	public override void UpdateNowOrLater()
	{
		if (SandboxImpl.Cube != null)
		{
			MdxScript script = GetDefaultMdxScript(createIfNotFound: true);
			base.Sandbox.ExecuteEngineCode(DataModelingSandbox.OperationType.Update, DataModelingSandbox.OperationCancellability.Cancellable, delegate
			{
				((MajorObject)script).Update((UpdateOptions)1);
			});
		}
	}

	public override void CopyExplicitMeasures(IDataModelingMeasureCollection srcMeasures, Dictionary<string, string> tableMap, List<string> skippedMeasures)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		MdxScript val = (MdxScript)srcMeasures.GetDefaultScript(createIfNotFound: false);
		MdxScript val2 = null;
		if (val == null)
		{
			return;
		}
		foreach (DataModelingMeasure srcMeasure in srcMeasures)
		{
			if (srcMeasure is DataModelingImplicitMeasure || !tableMap.ContainsKey(srcMeasure.Table))
			{
				continue;
			}
			if (Contains(srcMeasure.Name))
			{
				skippedMeasures.Add(srcMeasure.Name);
				continue;
			}
			string text = tableMap[srcMeasure.Table];
			if (!text.Equals(srcMeasure.Table, StringComparison.Ordinal))
			{
				skippedMeasures.Add(srcMeasure.Name);
				continue;
			}
			Command commandByMeasureName = GetCommandByMeasureName(val.Commands, srcMeasure.Name);
			Command val3 = commandByMeasureName.Clone();
			if (val2 == null)
			{
				val2 = GetDefaultMdxScript(createIfNotFound: true);
			}
			val2.Commands.Add(val3);
			Add(new DataModelingUserMeasure(new DataModelingMeasureDescription
			{
				Name = srcMeasure.Name,
				TableName = text
			}));
			CopyCalcProperties(srcMeasure, val, val2);
		}
	}

	private void CopyCalcProperties(DataModelingMeasure srcMeasure, MdxScript srcScript, MdxScript destScript)
	{
		string[] array = CalcRefsForMeasureName(srcMeasure.Name);
		string[] array2 = array;
		foreach (string text in array2)
		{
			CalculationProperty val = srcScript.CalculationProperties.Find(text);
			if (val != null)
			{
				CalculationProperty val2 = val.Clone();
				destScript.CalculationProperties.Add(val2);
			}
		}
	}

	private void WriteCommandText(MdxScript script)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		foreach (DataModelingMeasure item in base.Items)
		{
			if (item is DataModelingImplicitMeasure dataModelingImplicitMeasure)
			{
				Command val = new Command();
				val.Text = GenerateImplicitMeasureCommandText(dataModelingImplicitMeasure);
				dataModelingImplicitMeasure.SetCommandAnnotations(val);
				script.Commands.Add(val);
			}
		}
	}

	private void WriteCalculationProperties(MdxScript script)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		foreach (DataModelingMeasure item in base.Items)
		{
			if (item is DataModelingImplicitMeasure)
			{
				CalculationProperty val = new CalculationProperty();
				val.CalculationReference = MainCalcRefForMeasureName(item.Name);
				val.CalculationType = (CalculationType)0;
				val.Visible = item.Visible;
				val.Description = item.Description;
				val.VisualizationProperties = new CalculationPropertyVisualizationProperties();
				val.VisualizationProperties.IsSimpleMeasure = true;
				try
				{
					val.FormatString = GetMeasureFormatString((DataModelingImplicitMeasure)item);
				}
				catch (Exception)
				{
				}
				script.CalculationProperties.Add(val);
			}
		}
	}

	public override object GetDefaultScript(bool createIfNotFound)
	{
		return GetDefaultMdxScript(createIfNotFound);
	}

	private MdxScript GetDefaultMdxScript(bool createIfNotFound)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		Cube cube = SandboxImpl.Cube;
		foreach (MdxScript item in (ModelComponentCollection)cube.MdxScripts)
		{
			MdxScript val = item;
			if (val.DefaultScript)
			{
				return val;
			}
		}
		if (createIfNotFound)
		{
			MdxScript val2 = cube.MdxScripts.Add();
			val2.DefaultScript = true;
			return val2;
		}
		return null;
	}

	private string GenerateImplicitMeasureCommandText(DataModelingMeasure measure)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("-- Excel measure command (do not modify manually) --\n");
		stringBuilder.AppendLine();
		AppendCommandForMeasure(measure, stringBuilder);
		return stringBuilder.ToString();
	}

	private void AppendCommandForMeasure(DataModelingMeasure measure, StringBuilder builder)
	{
		builder.AppendFormat(CultureInfo.InvariantCulture, "CREATE MEASURE [{0}].{1}[{2}]={3};", base.Sandbox.ModelName, DataModelingTable.QuoteTableName(measure.Table), SandboxNameValidators.EscapeSpecialCharacters(measure.Name), measure.Formula);
		builder.AppendLine();
	}

	private static string MainCalcRefForMeasureName(string measureName)
	{
		return BracketMeasureName(SandboxNameValidators.EscapeSpecialCharacters(measureName));
	}

	private static string[] CalcRefsForMeasureName(string measureName)
	{
		string text = SandboxNameValidators.EscapeSpecialCharacters(measureName);
		return new string[4]
		{
			MainCalcRefForMeasureName(measureName),
			string.Format(CultureInfo.InvariantCulture, "KPIs.{0}", BracketMeasureName(text)),
			BracketMeasureName(string.Format(CultureInfo.InvariantCulture, "_{0} Goal", text)),
			BracketMeasureName(string.Format(CultureInfo.InvariantCulture, "_{0} Status", text))
		};
	}

	private static Command GetCommandByMeasureName(CommandCollection commands, string measureName)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (Command item in (IEnumerable)commands)
		{
			Command val = item;
			string strA = ((val.Annotations != null) ? val.Annotations.GetText("FullName") : null);
			if (string.CompareOrdinal(strA, measureName) == 0)
			{
				return val;
			}
		}
		throw new Exception("no command corresponding to measure " + measureName);
	}

	private static string BracketMeasureName(string measureName)
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}]", measureName);
	}

	private static string MeasureNameFromCommand(Command command)
	{
		if (command.Annotations == null)
		{
			return null;
		}
		return command.Annotations.GetText("FullName");
	}

	private bool IsExcelOrDeletedMeasureCommand(Command command)
	{
		if (DataModelingImplicitMeasure.IsImplicitMeasureCommand(command))
		{
			return true;
		}
		string text = MeasureNameFromCommand(command);
		if (!string.IsNullOrEmpty(text) && !Contains(text))
		{
			return true;
		}
		return false;
	}

	private void ClearMeasureCommands(MdxScript script)
	{
		for (int num = script.Commands.Count - 1; num >= 0; num--)
		{
			Command command = script.Commands[num];
			if (IsExcelOrDeletedMeasureCommand(command))
			{
				string measureName = MeasureNameFromCommand(command);
				string[] array = CalcRefsForMeasureName(measureName);
				script.Commands.RemoveAt(num);
				string[] array2 = array;
				foreach (string text in array2)
				{
					if (script.CalculationProperties.Contains(text))
					{
						script.CalculationProperties.Remove(text);
					}
				}
			}
		}
	}
}
