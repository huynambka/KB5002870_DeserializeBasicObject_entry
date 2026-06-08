using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectFormula
{
	private ProjectMain _project;

	private bool _rollupToSummaries;

	public ProjectFormula(ProjectMain project)
	{
		_project = project;
		_rollupToSummaries = false;
		Dictionary<Guid, Dictionary<int, DataRow>>[] guidPropertyMapping = _project.SchedulingData.GuidPropertyMapping;
		InitGuidPropertyMapping(_project.SchedulingData.UserData, ref guidPropertyMapping);
		_project.SchedulingData.GuidPropertyMapping = guidPropertyMapping;
	}

	public void Evaluate(IPlatformContext context)
	{
		ULS.SendTraceTag(8450465u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Performing project formula evaluations for Project:{0}", _project.Existence.projectUid);
		TextConverter textConverter = new TextConverter(new TranslationFormulaDataProvider.HardwiredEnglishCultureProvider());
		string text = textConverter.Configuration.CurrencyCode;
		if (_project.SchedulingData.UserData.Project.Count > 0)
		{
			ProjectDataSet.ProjectRow row = (ProjectDataSet.ProjectRow)_project.SchedulingData.UserData.Project.Rows[0];
			text = row.Field<string>("PROJ_OPT_CURRENCY_CODE");
		}
		textConverter.SetCurrency(string.IsNullOrEmpty(text) ? "USD" : text);
		string projectName = "";
		if (_project.SchedulingData.UserData.Project.Count > 0 && _project.SchedulingData.UserData.Project[0].PROJ_UID == _project.Existence.projectUid && !_project.SchedulingData.UserData.Project[0].IsPROJ_NAMENull())
		{
			projectName = _project.SchedulingData.UserData.Project[0].PROJ_NAME;
		}
		using FormulaDataProvider formulaDataProvider = new FormulaDataProvider(_project.Context, _project.Existence.projectUid, projectName, _project.SchedulingData.EngineData, _project.SchedulingData, _rollupToSummaries, textConverter);
		FormulaEvaluator formulaEvaluator = new FormulaEvaluator(formulaDataProvider);
		if (formulaDataProvider.Init(formulaEvaluator))
		{
			formulaEvaluator.Evaluate(context);
			_project.FormulaCalcedData = formulaDataProvider.Results;
		}
	}

	public static void InitGuidPropertyMapping(ProjectDataSet dataset, ref Dictionary<Guid, Dictionary<int, DataRow>>[] guidPropertyMapping)
	{
		FormulaDataProvider.InitGuidPropertyMapping(dataset, ref guidPropertyMapping);
	}
}
