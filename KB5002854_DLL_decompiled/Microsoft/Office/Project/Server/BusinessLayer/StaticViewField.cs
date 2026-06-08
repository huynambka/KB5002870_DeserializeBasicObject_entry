using System;
using System.Data;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
public class StaticViewField : ViewField
{
	public bool FieldInProjectView { get; set; }

	public bool FieldInPortfolioView { get; set; }

	public bool FieldInWebclientView { get; set; }

	public bool FieldInResplanView { get; set; }

	public bool FieldIsGanttDefault { get; set; }

	public bool FieldIsEntresField { get; set; }

	public int FieldGroup { get; set; }

	internal StaticViewField(StaticViewFieldsData.StaticViewFieldData field, IPlatformContext context)
		: base(field)
	{
		FieldInProjectView = field.InProjectView == 1;
		FieldInPortfolioView = field.InPortfolioView == 1;
		FieldInWebclientView = field.InWebClientView == 1;
		FieldInResplanView = field.InResPlanView == 1;
		FieldIsGanttDefault = field.IsGanttDefault == 1;
		FieldIsEntresField = field.IsEntresField == 1;
		FieldGroup = field.Group;
		base.ConvString = PrjAdminResourceManager.GetString(field.NameToken, context);
	}

	public override void PopulateDataRow(DataRow dr)
	{
		base.PopulateDataRow(dr);
		ViewField.TryAssignValue(dr, "WFIELD_IN_PROJECT_VIEW", FieldInProjectView);
		ViewField.TryAssignValue(dr, "WFIELD_IN_PORTFOLIO_VIEW", FieldInPortfolioView);
		ViewField.TryAssignValue(dr, "WFIELD_IN_WEBCLIENT_VIEW", FieldInWebclientView);
		ViewField.TryAssignValue(dr, "WFIELD_IN_RESPLAN_VIEW", FieldInResplanView);
		ViewField.TryAssignValue(dr, "WFIELD_IS_GANTT_DEFAULT", FieldIsGanttDefault);
		ViewField.TryAssignValue(dr, "WFIELD_IS_ENTRES_FIELD", FieldIsEntresField);
		ViewField.TryAssignValue(dr, "WFIELD_GROUP", FieldGroup);
	}
}
