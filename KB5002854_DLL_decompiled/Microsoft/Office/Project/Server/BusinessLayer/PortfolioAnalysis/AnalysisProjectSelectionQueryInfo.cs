using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer.PortfolioAnalysis;

internal class AnalysisProjectSelectionQueryInfo : AnalysisViewQueryInfo
{
	private Guid[] forcedProjectUids;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "PROJ_NAME" });

	protected override ViewConstants.ViewType ViewType => ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION;

	private AnalysisProjectSelectionQueryInfo(IPlatformContext context, IEnumerable<Guid> projectUids, Guid[] forcedProjectUids, Filter filter, TimeSpan utcOffset)
		: base(context, projectUids, filter, utcOffset)
	{
		this.forcedProjectUids = forcedProjectUids;
	}

	public AnalysisProjectSelectionQueryInfo(IPlatformContext context, Guid[] forcedProjectUids, Filter filter, TimeSpan utcOffset)
		: this(context, null, forcedProjectUids, filter, utcOffset)
	{
	}

	protected override IEnumerable<GridColumn> InitializeGridColumns(IEnumerable<PWAViewReportField> viewFields)
	{
		return base.InitializeGridColumns(viewFields).Apply(delegate(GridColumn column)
		{
			column.IsHidable = column.FieldKey != "PROJ_NAME";
		});
	}

	public override DataSet Query()
	{
		DataSet dataSet = base.Query();
		base.ProjectUids = (from dr in dataSet.Tables[Name].Rows.OfType<DataRow>()
			select dr.Field<Guid>("PROJ_UID")).ToArray();
		if (forcedProjectUids != null && forcedProjectUids.Length != 0)
		{
			Guid[] array = forcedProjectUids.Where((Guid projUid) => dataSet.Tables[Name].Rows.Find(projUid) == null).ToArray();
			if (array.Length != 0 && base.Filter.Criteria != null)
			{
				Filter filter = base.Filter.Clone();
				filter.Criteria = null;
				AnalysisProjectSelectionQueryInfo analysisProjectSelectionQueryInfo = new AnalysisProjectSelectionQueryInfo(base.Context, array, null, filter, base.UtcOffset);
				analysisProjectSelectionQueryInfo.ShouldMoveCustomFieldToPostSlicePopulation = base.ShouldMoveCustomFieldToPostSlicePopulation;
				analysisProjectSelectionQueryInfo.ShouldMoveIntrinsicFieldToPostSlicePopulation = base.ShouldMoveIntrinsicFieldToPostSlicePopulation;
				DataSet dataSet2 = analysisProjectSelectionQueryInfo.Query();
				foreach (DataRow row in dataSet2.Tables[Name].Rows)
				{
					dataSet.Tables[Name].ImportRow(row);
				}
				array = forcedProjectUids.Where((Guid projUid) => dataSet.Tables[Name].Rows.Find(projUid) == null).ToArray();
			}
			if (array.Length != 0)
			{
				Guid[] array2 = array;
				foreach (Guid guid in array2)
				{
					DataRow dataRow = dataSet.Tables[Name].NewRow();
					dataRow["PROJ_UID"] = guid;
					dataRow["PROJ_NAME"] = PSResourceManager.PSI.GetString("OPTIMIZER_TAG_DELETED_PROJECT", base.Context.LanguageCulture);
					dataSet.Tables[Name].Rows.Add(dataRow);
				}
				deletedProjects = new HashSet<Guid>(array);
			}
		}
		return dataSet;
	}
}
