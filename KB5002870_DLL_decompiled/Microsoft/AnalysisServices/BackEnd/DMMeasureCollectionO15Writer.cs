using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMMeasureCollectionO15Writer : DMMeasureCollectionWriter
{
	private const string DefaultCommandText_O15 = "CALCULATE; \r\nCREATE MEMBER CURRENTCUBE.Measures.[__No measures defined] AS 1, VISIBLE = 0; \r\nALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [__No measures defined]; ";

	private const string CREATE_DAX_MEASURE_HEAD = "CREATE MEASURE";

	private const string CREATE_DAX_MEASURE = "CREATE MEASURE {0}[{1}]={2};";

	private const string CREATE_DAX_SUPPORT_MEASURE = "CREATE MEASURE '{2}'[{0}] = {1}; ";

	private const string CREATE_MDX_KPI = "CREATE KPI CURRENTCUBE.[{1}] AS Measures.[{1}], ASSOCIATED_MEASURE_GROUP = {0}";

	private const string CREATE_MDX_KPI_GOAL = ", GOAL = {0}";

	private const string CREATE_MDX_KPI_STATUS = ", STATUS = {0}";

	private const string CREATE_MDX_KPI_STATUS_GRAPHIC = ", STATUS_GRAPHIC = '{0}'";

	public override void WriteToServer(ICollection<DataModelingMeasure> objectCollection, DataModelingSandbox sandbox)
	{
		base.WriteToServer(objectCollection, sandbox);
		AddCubeDefaultMeasureAnnotation((DataModelingSandboxAmo)sandbox.Impl);
		HideOlapDefaultMeasures(((DataModelingSandboxAmo)sandbox.Impl).Cube);
	}

	protected override MajorObject WriteServerObjects(ICollection<DataModelingMeasure> measureCollection, DataModelingSandboxAmo sandboxImpl)
	{
		DataModelingSandbox sandbox = sandboxImpl.Sandbox;
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandboxImpl, createIfNotFound: true);
		bool isUpgrading = IsUpgradingInExcel(sandbox);
		WriteCommandText(defaultScript, measureCollection, sandbox, isUpgrading);
		WriteCalculationProperties(defaultScript, measureCollection, sandboxImpl);
		if (RemoveCTP3SupportKpis(sandboxImpl.Cube))
		{
			return (MajorObject)(object)sandboxImpl.Cube;
		}
		return (MajorObject)(object)defaultScript;
	}

	private bool IsUpgradingInExcel(DataModelingSandbox sandbox)
	{
		return base.IsUpgrading;
	}

	private bool RemoveCTP3SupportKpis(Cube cube)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		bool result = false;
		List<Kpi> list = new List<Kpi>();
		foreach (Kpi item in (ModelComponentCollection)cube.Kpis)
		{
			Kpi val = item;
			string text = ((ModelComponent)val).Annotations.GetText("Type");
			if (!string.IsNullOrEmpty(text) && string.CompareOrdinal(text, "SupportKpi") == 0)
			{
				list.Add(val);
				result = true;
			}
		}
		foreach (Kpi item2 in list)
		{
			cube.Kpis.Remove(item2);
		}
		return result;
	}

	private void ClearExplcitMeasureCommands(MdxScript script)
	{
		for (int num = script.Commands.Count - 1; num >= 0; num--)
		{
			Command val = script.Commands[num];
			if (val.Text.StartsWith("----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n", StringComparison.Ordinal))
			{
				script.Commands.Remove(val);
			}
		}
	}

	private void ClearDeletedImplicitMeasureCommands(MdxScript script, ICollection<DataModelingMeasure> measures)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (DataModelingMeasure measure in measures)
		{
			hashSet.Add(measure.Name);
		}
		for (int num = script.Commands.Count - 1; num >= 0; num--)
		{
			Command val = script.Commands[num];
			string text = "Implicit";
			if (val.Annotations.Contains("Type"))
			{
				text = val.Annotations["Type"].Value.InnerText;
			}
			if (text.Equals("Implicit") && val.Annotations.Contains("FullName"))
			{
				string innerText = val.Annotations["FullName"].Value.InnerText;
				if (!Enumerable.Contains(hashSet, innerText))
				{
					script.Commands.Remove(val);
				}
			}
		}
	}

	private void WriteCommandText(MdxScript script, ICollection<DataModelingMeasure> measures, DataModelingSandbox sandbox, bool isUpgrading)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (isUpgrading)
		{
			script.Commands.Clear();
			script.Commands.Add(new Command("CALCULATE; \r\nCREATE MEMBER CURRENTCUBE.Measures.[__No measures defined] AS 1, VISIBLE = 0; \r\nALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [__No measures defined]; "));
		}
		else
		{
			ClearExplcitMeasureCommands(script);
			ClearDeletedImplicitMeasureCommands(script, measures);
		}
		GenerateMeasureCommands(script, measures, sandbox, isUpgrading);
	}

	private void GenerateMeasureCommands(MdxScript script, ICollection<DataModelingMeasure> measures, DataModelingSandbox sandbox, bool upgrading)
	{
		sandbox.ErrorCache.ClearMeasureLocations();
		foreach (DataModelingMeasure measure in measures)
		{
			DataModelingImplicitMeasure dataModelingImplicitMeasure = measure as DataModelingImplicitMeasure;
			DataModelingUserMeasure dataModelingUserMeasure = measure as DataModelingUserMeasure;
			if (upgrading && dataModelingImplicitMeasure != null)
			{
				Command val = GenerateImplictMeasureCommand(dataModelingImplicitMeasure);
				script.Commands.Add(val);
			}
			if (dataModelingUserMeasure != null)
			{
				Command val2 = GenerateExplicitMeasureCommand(dataModelingUserMeasure);
				script.Commands.Add(val2);
				UpdateMeasureInformationForErrors(sandbox, val2.Text);
			}
		}
	}

	private void UpdateMeasureInformationForErrors(DataModelingSandbox sandbox, string commandText)
	{
		sandbox.ErrorCache.ClearMeasureLocations();
		if (string.IsNullOrEmpty(commandText))
		{
			return;
		}
		IEnumerable<CodeCalculatedMeasure> parserCalculatedMeasures = GetParserCalculatedMeasures(commandText, sandbox);
		if (parserCalculatedMeasures == null || parserCalculatedMeasures.Count() == 0)
		{
			return;
		}
		foreach (CodeCalculatedMeasure item in parserCalculatedMeasures)
		{
			string text = StripMeasureNameBrackets(item.Name);
			string table = item.Table;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(table))
			{
				sandbox.ErrorCache.AddMeasureLocation(text, table, item.ExpressionStartOffset, item.ExpressionEndOffset);
			}
		}
	}

	private static string StripMeasureNameBrackets(string name)
	{
		if (!name.StartsWith("[", StringComparison.Ordinal) || !name.EndsWith("]", StringComparison.Ordinal))
		{
			return name;
		}
		return name.Substring(1, name.Length - 2);
	}

	private Command GenerateExplicitMeasureCommand(DataModelingUserMeasure explicitMeasure)
	{
		return GenerateExplicitMeasureCommand(explicitMeasure, explicitMeasure.Formula);
	}

	private static Command GenerateExplicitMeasureCommand(DataModelingUserMeasure explicitMeasure, string formulaOverride)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Command val = new Command();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("----------------------------------------------------------\n-- PowerPivot measures command (do not modify manually) --\n----------------------------------------------------------\n");
		stringBuilder.AppendLine();
		AppendCommandForMeasure(explicitMeasure, stringBuilder, formulaOverride);
		val.Text = stringBuilder.ToString();
		AnnotationCollection annotations = val.Annotations;
		annotations.Add("FullName", explicitMeasure.Name);
		annotations.Add("Table", explicitMeasure.Table);
		return val;
	}

	private static Command GenerateImplictMeasureCommand(DataModelingImplicitMeasure measure)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Command val = new Command();
		StringBuilder stringBuilder = new StringBuilder();
		AppendCommandForMeasure(measure, stringBuilder);
		val.Text = stringBuilder.ToString();
		AnnotationCollection annotations = val.Annotations;
		annotations.Add("Type", "Implicit");
		annotations.Add("Application", "Excel");
		annotations.Add("Column", measure.AggregatedColumn.ColumnName);
		annotations.Add("Aggregation", measure.Aggregation.ToString());
		annotations.Add("FullName", measure.Name);
		annotations.Add("Table", measure.Table);
		return val;
	}

	private void WriteCalculationProperties(MdxScript script, ICollection<DataModelingMeasure> measures, DataModelingSandboxAmo sandboxImpl)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		DataModelingSandbox sandbox = sandboxImpl.Sandbox;
		((ModelComponentCollection)script.CalculationProperties).Clear();
		bool flag = false;
		foreach (DataModelingMeasure measure in measures)
		{
			if (WriteCalculationPropertiesForMeasure(sandbox, measure, script))
			{
				flag = true;
			}
		}
		CalculationProperty val = new CalculationProperty();
		val.CalculationReference = string.Format(CultureInfo.InvariantCulture, "Measures.[{0}]", sandboxImpl.DefaultMeasureName);
		val.CalculationType = (CalculationType)0;
		flag = true;
		val.Visible = !flag;
		script.CalculationProperties.Add(val);
	}

	internal static void UpdateMeasureFormula(DataModelingSandboxAmo sandbox, DataModelingUserMeasure measure, string newFormula)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		Command val = null;
		foreach (Command item in (IEnumerable)defaultScript.Commands)
		{
			Command val2 = item;
			if (val2.Annotations.Contains("FullName") && string.CompareOrdinal(val2.Annotations["FullName"].Value.InnerText, measure.Name) == 0)
			{
				val = val2;
				break;
			}
		}
		int num = defaultScript.Commands.IndexOf(val);
		defaultScript.Commands.RemoveAt(num);
		defaultScript.Commands.Insert(num, GenerateExplicitMeasureCommand(measure, newFormula));
		sandbox.UpdateServerObject((MajorObject)(object)defaultScript, (UpdateOptions)1);
	}

	internal static void UpdateMeasureAnnotationsMeasureName(DataModelingSandboxAmo sandbox, DataModelingMeasure measure, string newName)
	{
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		UpdateMeasureCollectionAnnotations(defaultScript, new DataModelingMeasure[1] { measure }, delegate(DataModelingMeasure m, AnnotationCollection annotations)
		{
			annotations["FullName"].Value.InnerText = newName;
		});
		sandbox.UpdateServerObject((MajorObject)(object)defaultScript, (UpdateOptions)1);
	}

	internal static void UpdateMeasureAnnotationsKPIGoalMeasure(DataModelingSandboxAmo sandbox, ICollection<DataModelingMeasure> measureCollection, string oldName, string newName)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		foreach (CalculationProperty item in (ModelComponentCollection)defaultScript.CalculationProperties)
		{
			CalculationProperty val = item;
			AnnotationCollection annotations = ((ModelComponent)val).Annotations;
			if (annotations.Contains("GoalMeasure") && string.CompareOrdinal(annotations["GoalMeasure"].Value.InnerText, oldName) == 0)
			{
				annotations["GoalMeasure"].Value.InnerText = newName;
			}
		}
		sandbox.UpdateServerObject((MajorObject)(object)defaultScript, (UpdateOptions)1);
	}

	internal static void UpdateMeasureAnnotationsKPIMainObjectMeasureName(DataModelingSandboxAmo sandbox, DataModelingKpi kpi, string newName)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		foreach (CalculationProperty item in (ModelComponentCollection)defaultScript.CalculationProperties)
		{
			CalculationProperty val = item;
			AnnotationCollection annotations = ((ModelComponent)val).Annotations;
			if (annotations.Contains("MainObjectType") && annotations.Contains("MainObjectName") && string.CompareOrdinal(annotations["MainObjectType"].Value.InnerText, "Measure") == 0 && string.CompareOrdinal(annotations["MainObjectName"].Value.InnerText, kpi.Name) == 0)
			{
				annotations["MainObjectName"].Value.InnerText = newName;
			}
		}
		sandbox.UpdateServerObject((MajorObject)(object)defaultScript, (UpdateOptions)1);
	}

	internal static void UpdateMeasureAnnotationsTableName(DataModelingSandboxAmo sandbox, ICollection<DataModelingMeasure> measureCollection, string newTableName)
	{
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		UpdateMeasureCollectionAnnotations(defaultScript, measureCollection, delegate(DataModelingMeasure measure, AnnotationCollection annotations)
		{
			annotations["Table"].Value.InnerText = newTableName;
		});
		sandbox.UpdateServerObject((MajorObject)(object)defaultScript, (UpdateOptions)1);
	}

	private static void UpdateMeasureCollectionAnnotations(MdxScript mdxScript, ICollection<DataModelingMeasure> measureCollection, Action<DataModelingMeasure, AnnotationCollection> action)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		foreach (DataModelingMeasure item in measureCollection)
		{
			foreach (Command item2 in (IEnumerable)mdxScript.Commands)
			{
				Command val = item2;
				if (val.Annotations.Contains("FullName") && string.CompareOrdinal(val.Annotations["FullName"].Value.InnerText, item.Name) == 0)
				{
					action(item, val.Annotations);
					break;
				}
			}
		}
	}

	private bool WriteCalculationPropertiesForMeasure(DataModelingSandbox sandbox, DataModelingMeasure measure, MdxScript script)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		DMMeasureCollectionWriter.BracketMeasureName(measure.Name);
		CalculationProperty val = new CalculationProperty();
		val.CalculationReference = DMMeasureCollectionWriter.BracketMeasureName(measure.Name);
		val.CalculationType = (CalculationType)0;
		if (!sandbox.Tables.ContainsName(measure.Table))
		{
			val.Visible = false;
		}
		else
		{
			val.Visible = !measure.IsPrivate && !sandbox.Tables[measure.Table].IsPrivate;
		}
		val.Description = measure.Description;
		if (measure.TableDetailsPosition.HasValue || measure.IsSimple)
		{
			val.VisualizationProperties = new CalculationPropertyVisualizationProperties();
			if (measure.IsSimple)
			{
				val.VisualizationProperties.IsSimpleMeasure = true;
			}
			if (measure.TableDetailsPosition.HasValue)
			{
				val.VisualizationProperties.DefaultDetailsPosition = measure.TableDetailsPosition.Value;
			}
		}
		((ModelComponent)val).Annotations.Add(new Annotation("Type", measure.GetAnnotationTypeString()));
		((ModelComponent)val).Annotations.Add(new Annotation("IsPrivate", Convert.ToString(measure.IsPrivate, CultureInfo.InvariantCulture)));
		if (measure.FormatInformation != null)
		{
			val.FormatString = measure.FormatInformation.FormatStringForMeasures;
			FormatInformation.WriteToAnnotation(((ModelComponent)val).Annotations, measure.FormatInformation);
		}
		foreach (KeyValuePair<string, string> item in measure.EnumerateAnnotations())
		{
			if (!((ModelComponent)val).Annotations.Contains(item.Key))
			{
				((ModelComponent)val).Annotations.Add(new Annotation(item.Key, item.Value));
			}
		}
		measure.Translations.CopyTo(val.Translations);
		script.CalculationProperties.Add(val);
		WriteSupportMeasureCalculationProperties(script, measure);
		WriteSupportKpiCalculationProperties(script, measure);
		return val.Visible;
	}

	private static void WriteSupportMeasureCalculationProperties(MdxScript script, DataModelingMeasure measure)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (measure.MdxSupportMeasures == null)
		{
			return;
		}
		foreach (MdxSupportMeasure mdxSupportMeasure in measure.MdxSupportMeasures)
		{
			CalculationProperty val = new CalculationProperty();
			val.CalculationReference = DMMeasureCollectionWriter.BracketMeasureName(mdxSupportMeasure.Name);
			val.CalculationType = (CalculationType)0;
			val.Visible = false;
			((ModelComponent)val).Annotations.Add("Type", "SupportMdx");
			((ModelComponent)val).Annotations.Add("MainObjectType", "Measure");
			((ModelComponent)val).Annotations.Add("MainObjectName", measure.Name);
			script.CalculationProperties.Add(val);
		}
	}

	private static void WriteSupportKpiCalculationProperties(MdxScript script, DataModelingMeasure measure)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		MdxSupportKpi mdxSupportKpi = measure.GetMdxSupportKpi();
		if (mdxSupportKpi != null)
		{
			CalculationProperty val = new CalculationProperty();
			val.CalculationType = (CalculationType)0;
			val.CalculationReference = MdxSupportKpi.MdxKpiReference(measure.Name);
			val.Description = measure.Description;
			((ModelComponent)val).Annotations.Add("Type", "SupportKpi");
			((ModelComponent)val).Annotations.Add("MainObjectType", "Measure");
			((ModelComponent)val).Annotations.Add("MainObjectName", measure.Name);
			script.CalculationProperties.Add(val);
		}
	}

	private static void AppendCommandForMeasure(DataModelingMeasure measure, StringBuilder builder)
	{
		AppendCommandForMeasure(measure, builder, measure.Formula);
	}

	private static void AppendCommandForMeasure(DataModelingMeasure measure, StringBuilder builder, string formulaOverride)
	{
		builder.AppendFormat(CultureInfo.InvariantCulture, "CREATE MEASURE {0}[{1}]={2};", DataModelingTable.QuoteTableName(measure.Table), SandboxNameValidators.EscapeSpecialCharacters(measure.Name), formulaOverride);
		builder.AppendLine();
		if (measure.MdxSupportMeasures != null)
		{
			foreach (MdxSupportMeasure mdxSupportMeasure in measure.MdxSupportMeasures)
			{
				builder.AppendFormat(CultureInfo.InvariantCulture, "CREATE MEASURE '{2}'[{0}] = {1}; ", SandboxNameValidators.EscapeSpecialCharacters(mdxSupportMeasure.Name), mdxSupportMeasure.MdxFormula, measure.Table);
				builder.AppendLine();
			}
		}
		if (measure is DataModelingKpi dataModelingKpi)
		{
			builder.AppendFormat(CultureInfo.InvariantCulture, "CREATE KPI CURRENTCUBE.[{1}] AS Measures.[{1}], ASSOCIATED_MEASURE_GROUP = {0}", DataModelingTable.QuoteTableName(measure.Table), SandboxNameValidators.EscapeSpecialCharacters(measure.Name));
			builder.AppendFormat(CultureInfo.InvariantCulture, ", GOAL = {0}", MdxSupportMeasure.MdxMeasureReference(SandboxNameValidators.EscapeSpecialCharacters(dataModelingKpi.GoalMeasureName)));
			builder.AppendFormat(CultureInfo.InvariantCulture, ", STATUS = {0}", MdxSupportMeasure.MdxMeasureReference(SandboxNameValidators.EscapeSpecialCharacters(dataModelingKpi.StatusMeasureName)));
			string value = null;
			if (DataModelingKpi.KpiServerDescriptorsMappingTable == null || (dataModelingKpi.StatusGraphicSet != null && !DataModelingKpi.KpiServerDescriptorsMappingTable.TryGetValue(dataModelingKpi.StatusGraphicSet.ServerDescriptor, out value)))
			{
				value = dataModelingKpi.StatusGraphicSet.ServerDescriptor;
			}
			builder.AppendFormat(CultureInfo.InvariantCulture, ", STATUS_GRAPHIC = '{0}'", value);
			builder.AppendLine(";");
		}
	}

	private IEnumerable<CodeCalculatedMeasure> GetParserCalculatedMeasures(string commandText, DataModelingSandbox sandbox)
	{
		if (string.IsNullOrEmpty(commandText))
		{
			return null;
		}
		CodeScript command = sandbox.DAX.Parser.Parse(commandText);
		return GetParserCalculatedMeasures(command);
	}

	private IEnumerable<CodeCalculatedMeasure> GetParserCalculatedMeasures(CodeScript command)
	{
		foreach (string parsedStatement in command.Statements)
		{
			if (!string.IsNullOrEmpty(parsedStatement) && parsedStatement.StartsWith("CREATE MEASURE", StringComparison.Ordinal))
			{
				yield return CodeCalculatedMeasure.ParseMeasure(parsedStatement);
			}
		}
	}

	private void HideOlapDefaultMeasures(Cube cube)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		foreach (MeasureGroup item in (ModelComponentCollection)cube.MeasureGroups)
		{
			MeasureGroup val = item;
			foreach (Measure item2 in (ModelComponentCollection)val.Measures)
			{
				Measure val2 = item2;
				if (string.CompareOrdinal(((NamedComponent)val2).ID, ((NamedComponent)val).ID) == 0)
				{
					val2.Visible = false;
					break;
				}
			}
		}
	}

	private void AddCubeDefaultMeasureAnnotation(DataModelingSandboxAmo sandbox)
	{
		if (!((ModelComponent)sandbox.Cube).Annotations.Contains("DefaultMeasure"))
		{
			((ModelComponent)sandbox.Cube).Annotations.Add("DefaultMeasure", sandbox.DefaultMeasureName);
		}
	}
}
