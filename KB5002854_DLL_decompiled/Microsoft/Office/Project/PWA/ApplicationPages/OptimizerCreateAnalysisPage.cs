using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Exceptions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class OptimizerCreateAnalysisPage : AnalysisWizardPage
{
	internal class OptimizerCreateAnalysis : PJServerCallBack
	{
		private TimeScaleClass.TimeScale granularity;

		private TimeScaleClass.TimeScale prevGranularity;

		private int prevStartPeriod;

		private int prevEndPeriod;

		private static List<string> monthList = new List<string>(12);

		private static List<string> quarterList = new List<string>(4);

		private AnalysisDataSet _analysisDataset;

		private int StartPeriod;

		private int EndPeriod;

		private string prioritizationUidStr;

		private string hardConstraintUidStr;

		private string departmentUidStr;

		private string RBSUidStr;

		private string projUseScheduleDates;

		private string projStartDateCFUID;

		private string projEndDateCFUID;

		private string bookingTypeFlag;

		private string filterResByDepFlag;

		private string filterResByRBSFlag;

		private string sGranularity;

		private string roleCFStr;

		private string projectsUids;

		private bool newAnalysis;

		private Guid AnalysisUid;

		private int StartYear;

		private int EndYear;

		private int AnalysisType;

		private int PrioritizationType;

		private bool bprojectsHavePriorities = true;

		private string strLtForceOutUID;

		private string strLtForceInUID;

		private void UpdateAnalysisDataSet()
		{
			AnalysisDataSet.AnalysisRow analysisRow = null;
			if (_analysisDataset != null)
			{
				AnalysisUid = _analysisDataset.Analysis[0].ANALYSIS_UID;
				analysisRow = _analysisDataset.Analysis[0];
			}
			if (analysisRow == null)
			{
				throw new ProjectServerUnauthorizedAccessException();
			}
			analysisRow.ANALYSIS_TYPE = AnalysisType;
			analysisRow.PRIORITIZATION_TYPE = PrioritizationType;
			if (analysisRow.PRIORITIZATION_TYPE == 0 && prioritizationUidStr.Length >= 0)
			{
				analysisRow.PRIORITIZATION_UID = ((prioritizationUidStr.Length > 0) ? new Guid(prioritizationUidStr) : Guid.Empty);
			}
			else
			{
				analysisRow.SetPRIORITIZATION_UIDNull();
			}
			if (analysisRow.PRIORITIZATION_TYPE == 0)
			{
				analysisRow.PROJECT_IMPACT_CF_UID = CustomField.PROJECT_IMPACT_MD_PROP_UID;
			}
			else
			{
				analysisRow.SetPROJECT_IMPACT_CF_UIDNull();
			}
			analysisRow.HARD_CONSTRAINT_CF_UID = ((hardConstraintUidStr.Length > 0) ? new Guid(hardConstraintUidStr) : Guid.Empty);
			if (!string.IsNullOrEmpty(departmentUidStr))
			{
				analysisRow.DEPARTMENT_UID = new Guid(departmentUidStr);
			}
			else
			{
				analysisRow.SetDEPARTMENT_UIDNull();
			}
			if (!string.IsNullOrEmpty(strLtForceInUID))
			{
				analysisRow.FORCE_IN_ALIAS_LT_UID = new Guid(strLtForceInUID);
			}
			else
			{
				analysisRow.SetFORCE_IN_ALIAS_LT_UIDNull();
			}
			if (!string.IsNullOrEmpty(strLtForceOutUID))
			{
				analysisRow.FORCE_OUT_ALIAS_LT_UID = new Guid(strLtForceOutUID);
			}
			else
			{
				analysisRow.SetFORCE_OUT_ALIAS_LT_UIDNull();
			}
			if (analysisRow.ANALYSIS_TYPE != 0)
			{
				if (!string.IsNullOrEmpty(sGranularity))
				{
					analysisRow.TIME_SCALE = Convert.ToByte(sGranularity, CultureInfo.InvariantCulture);
					if (StartYear > 0 && StartPeriod >= 0)
					{
						analysisRow.HORIZON_START_DATE = new DateTime(StartYear, GetStartMonth(analysisRow.TIME_SCALE, StartPeriod), 1);
					}
					if (EndYear > 0 && EndPeriod >= 0)
					{
						analysisRow.HORIZON_END_DATE = new DateTime(EndYear, GetEndMonth(analysisRow.TIME_SCALE, EndPeriod), 1).AddMonths(1).AddDays(-1.0);
					}
				}
				if (!string.IsNullOrEmpty(roleCFStr))
				{
					analysisRow.ROLE_CUSTOM_FIELD_UID = new Guid(roleCFStr);
				}
				if (!string.IsNullOrEmpty(RBSUidStr))
				{
					analysisRow.FILTER_RESOURCES_RBS_VAL = new Guid(RBSUidStr);
				}
				else
				{
					analysisRow.SetFILTER_RESOURCES_RBS_VALNull();
				}
				analysisRow.BOOKING_TYPE = ((!string.IsNullOrEmpty(bookingTypeFlag)) ? Convert.ToInt32(bookingTypeFlag, CultureInfo.InvariantCulture) : 0);
				analysisRow.FILTER_RESOURCES_BY_DEP = !string.IsNullOrEmpty(filterResByDepFlag) && Convert.ToInt32(filterResByDepFlag, CultureInfo.InvariantCulture) != 0;
				analysisRow.FILTER_RESOURCES_BY_RBS = !string.IsNullOrEmpty(filterResByRBSFlag) && Convert.ToInt32(filterResByRBSFlag, CultureInfo.InvariantCulture) != 0;
				analysisRow.USE_ALT_PROJ_DATES_FOR_RES_PLAN = !string.IsNullOrEmpty(projUseScheduleDates) && Convert.ToInt32(projUseScheduleDates, CultureInfo.InvariantCulture) == 0;
				if (analysisRow.USE_ALT_PROJ_DATES_FOR_RES_PLAN && !string.IsNullOrEmpty(projStartDateCFUID))
				{
					analysisRow.ALT_PROJ_START_DATE_CF_UID = new Guid(projStartDateCFUID);
				}
				else
				{
					analysisRow.SetALT_PROJ_START_DATE_CF_UIDNull();
				}
				if (analysisRow.USE_ALT_PROJ_DATES_FOR_RES_PLAN && !string.IsNullOrEmpty(projEndDateCFUID))
				{
					analysisRow.ALT_PROJ_END_DATE_CF_UID = new Guid(projEndDateCFUID);
				}
				else
				{
					analysisRow.SetALT_PROJ_END_DATE_CF_UIDNull();
				}
			}
			else
			{
				analysisRow.SetHORIZON_START_DATENull();
				analysisRow.SetHORIZON_END_DATENull();
				analysisRow.SetROLE_CUSTOM_FIELD_UIDNull();
			}
			string[] array = projectsUids.Split(',');
			List<string> list = new List<string>(array);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!string.IsNullOrEmpty(text))
				{
					Guid pROJ_UID = new Guid(text);
					AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow = _analysisDataset.AnalysisProjects.FindByANALYSIS_UIDPROJ_UID(AnalysisUid, pROJ_UID);
					if (analysisProjectsRow == null)
					{
						AnalysisDataSet.AnalysisProjectsRow analysisProjectsRow2 = _analysisDataset.AnalysisProjects.NewAnalysisProjectsRow();
						analysisProjectsRow2.ANALYSIS_UID = AnalysisUid;
						analysisProjectsRow2.PROJ_UID = pROJ_UID;
						_analysisDataset.AnalysisProjects.AddAnalysisProjectsRow(analysisProjectsRow2);
					}
				}
			}
			if (newAnalysis)
			{
				return;
			}
			List<string> list2 = new List<string>();
			DataTable changes = _analysisDataset.AnalysisProjects.GetChanges(DataRowState.Unchanged);
			using AnalysisDataSet analysisDataSet = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			if (analysisDataSet.Analysis.Count == 0)
			{
				return;
			}
			_analysisDataset.AnalysisProjects.Merge(analysisDataSet.AnalysisProjects, preserveChanges: false);
			foreach (AnalysisDataSet.AnalysisProjectsRow analysisProject in _analysisDataset.AnalysisProjects)
			{
				if (analysisProject.RowState != DataRowState.Added)
				{
					string item = analysisProject.PROJ_UID.ToString();
					if (!list.Contains(item))
					{
						analysisProject.Delete();
						list2.Add(item);
					}
				}
			}
			if (list2.Count > 0)
			{
				foreach (AnalysisDataSet.AnalysisProjectImpactRow row in analysisDataSet.AnalysisProjectImpact.Rows)
				{
					if (list2.Contains(row.PROJ_UID.ToString()))
					{
						row.Delete();
						_analysisDataset.AnalysisProjectImpact.ImportRow(row);
					}
				}
				foreach (AnalysisDataSet.AnalysisProjectRequirementsByRoleRow row2 in analysisDataSet.AnalysisProjectRequirementsByRole.Rows)
				{
					if (list2.Contains(row2.PROJ_UID.ToString()))
					{
						row2.Delete();
						_analysisDataset.AnalysisProjectRequirementsByRole.ImportRow(row2);
					}
				}
			}
			if (analysisDataSet.Analysis[0].PRIORITIZATION_TYPE == 0)
			{
				DataTable changes2 = analysisDataSet.AnalysisProjectImpact.GetChanges(DataRowState.Unchanged);
				if (changes2 == null || changes2.Rows.Count == 0)
				{
					bprojectsHavePriorities = false;
				}
			}
			else if (changes == null || changes.Rows.Count == 0 || analysisDataSet.AnalysisPriorityData.Count == 0)
			{
				bprojectsHavePriorities = false;
			}
		}

		private static int GetStartMonth(int granularity, int period)
		{
			if (granularity == 6)
			{
				return (period - 1) * 3 + 1;
			}
			return period;
		}

		private static int GetEndMonth(int granularity, int period)
		{
			if (granularity == 6)
			{
				return period * 3;
			}
			return period;
		}

		private static TimeScaleClass.TimeScale GetGranularity(string sGranularity)
		{
			return ((sGranularity.Length > 0) ? Convert.ToInt32(sGranularity, CultureInfo.InvariantCulture) : (-1)) switch
			{
				5 => TimeScaleClass.TimeScale.Months, 
				6 => TimeScaleClass.TimeScale.Quarters, 
				_ => TimeScaleClass.TimeScale.Months, 
			};
		}

		protected void ExtractFormValuesToFillCostControls()
		{
			try
			{
				string inputAsString = GetInputAsString("idXmlAnalysis");
				string inputAsString2 = GetInputAsString("idIsNewAnalysis");
				departmentUidStr = GetInputAsString("idDepartmentUid");
				newAnalysis = inputAsString2 == "true";
				if (!string.IsNullOrEmpty(inputAsString))
				{
					_analysisDataset = new AnalysisDataSet();
					using StringReader reader = new StringReader(inputAsString);
					_analysisDataset.ReadXml(reader);
					_analysisDataset.AcceptChanges();
					return;
				}
			}
			catch (Exception ex)
			{
				PJUtility.SendTraceTag(1715038324u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "AddModifyAnalysis.ExtractFormValuesToFillCostControls: An unexpected exception occurred: {0}", ex);
				throw;
			}
		}

		protected void ExtractFormValuesToSave()
		{
			try
			{
				sGranularity = GetInputAsString("idGranularity");
				string inputAsString = GetInputAsString("idXmlAnalysis");
				string inputAsString2 = GetInputAsString("idIsNewAnalysis");
				newAnalysis = inputAsString2 == "true";
				StartPeriod = GetInputAsInt("idStPeriod");
				EndPeriod = GetInputAsInt("idEdPeriod");
				StartYear = GetInputAsInt("idStYear");
				EndYear = GetInputAsInt("idEdYear");
				PrioritizationType = GetInputAsInt("idPrioritizationTypeValue");
				AnalysisType = GetInputAsInt("idAnalysisType");
				prioritizationUidStr = GetInputAsString("idPrioritizationUid");
				hardConstraintUidStr = GetInputAsString("idhardConstraintUid");
				roleCFStr = GetInputAsString("idRoleCustomField");
				projectsUids = GetInputAsString("idAllProjects");
				departmentUidStr = GetInputAsString("idDepartmentUid");
				RBSUidStr = GetInputAsString("idRBSUID");
				filterResByDepFlag = GetInputAsString("idFilterResByDepFlag");
				filterResByRBSFlag = GetInputAsString("idFilterResByRBSFlag");
				bookingTypeFlag = GetInputAsString("idBookingTypeFlag");
				projUseScheduleDates = GetInputAsString("idProjScheduleDatesFlag");
				projStartDateCFUID = GetInputAsString("idStartDateCFUID");
				projEndDateCFUID = GetInputAsString("idEndDateCFUID");
				strLtForceOutUID = GetInputAsString("idLtForceOutUID");
				strLtForceInUID = GetInputAsString("idLtForceInUID");
				if (!string.IsNullOrEmpty(inputAsString))
				{
					_analysisDataset = new AnalysisDataSet();
					using StringReader reader = new StringReader(inputAsString);
					_analysisDataset.ReadXml(reader);
					_analysisDataset.AcceptChanges();
					return;
				}
			}
			catch (Exception ex)
			{
				PJUtility.SendTraceTag(1715038326u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "AddModifyAnalysis.ExtractFormValuesToSave: An unexpected exception occurred: {0}", ex);
				throw;
			}
		}

		protected void ExtractFormValuesToFillPlannerDropdowns()
		{
			try
			{
				sGranularity = GetInputAsString("idGranularity");
				string inputAsString = GetInputAsString("idPrevGranularity");
				string inputAsString2 = GetInputAsString("idPrevStartPeriod");
				string inputAsString3 = GetInputAsString("idPrevEndPeriod");
				prevStartPeriod = ((inputAsString2.Length > 0) ? Convert.ToInt32(inputAsString2, CultureInfo.InvariantCulture) : (-1));
				prevEndPeriod = ((inputAsString3.Length > 0) ? Convert.ToInt32(inputAsString3, CultureInfo.InvariantCulture) : (-1));
				granularity = GetGranularity(sGranularity);
				prevGranularity = GetGranularity(inputAsString);
			}
			catch (Exception ex)
			{
				PJUtility.SendTraceTag(1715038328u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, ULSTraceLevel.High, "AddModifyAnalysis.ExtractFormValuesToFillPlannerDropdowns: An unexpected exception occurred: {0}", ex);
				throw;
			}
		}

		protected void FillDropDownControls()
		{
			Guid guid = ((departmentUidStr.Length > 0) ? new Guid(departmentUidStr) : Guid.Empty);
			DriverPrioritizationDataSet driverPrioritizationDataSet = base.PjContext.PSI.DriverWebService.ReadPrioritizationList();
			driverPrioritizationDataSet.Prioritization.DefaultView.Sort = "PRIORITIZATION_NAME";
			string empty = string.Empty;
			ArrayList arrayList = new ArrayList();
			foreach (DataRowView item in driverPrioritizationDataSet.Prioritization.DefaultView)
			{
				if ((bool)item["PRIORITIZATION_IS_COMPLETE"] && (string.IsNullOrEmpty(item["DEPARTMENT_UID"].ToString()) || (Guid)item["DEPARTMENT_UID"] == guid || (!_analysisDataset.Analysis[0].IsPRIORITIZATION_UIDNull() && (Guid)item["PRIORITIZATION_UID"] == _analysisDataset.Analysis[0].PRIORITIZATION_UID)))
				{
					AddItemToList(arrayList, item["PRIORITIZATION_NAME"].ToString(), item["PRIORITIZATION_UID"], _analysisDataset.Analysis[0].IsPRIORITIZATION_UIDNull() ? Guid.Empty : _analysisDataset.Analysis[0].PRIORITIZATION_UID);
				}
			}
			empty = Serializer.Shared.SerializeToJson((object)arrayList);
			string empty2 = string.Empty;
			ArrayList arrayList2 = new ArrayList();
			Guid entityUid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);
			CustomFieldDataSet customFieldDataSet = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(entityUid);
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(_analysisDataset.Analysis[0].HARD_CONSTRAINT_CF_UID);
			if (customFieldsRow == null && !newAnalysis)
			{
				AddItemToList(arrayList2, PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD"), _analysisDataset.Analysis[0].HARD_CONSTRAINT_CF_UID, newAnalysis ? Guid.Empty : _analysisDataset.Analysis[0].HARD_CONSTRAINT_CF_UID);
			}
			foreach (CustomFieldDataSet.CustomFieldsRow row in customFieldDataSet.CustomFields.Rows)
			{
				if ((row.MD_PROP_TYPE_ENUM == 9 || row.MD_PROP_TYPE_ENUM == 15) && row.IsMD_LOOKUP_TABLE_UIDNull() && (row.IsMD_PROP_DEPARTMENT_UIDNull() || row.MD_PROP_DEPARTMENT_UID == guid || row.MD_PROP_UID == _analysisDataset.Analysis[0].HARD_CONSTRAINT_CF_UID))
				{
					AddItemToList(arrayList2, row.MD_PROP_NAME, row.MD_PROP_UID, newAnalysis ? Guid.Empty : _analysisDataset.Analysis[0].HARD_CONSTRAINT_CF_UID);
				}
			}
			empty2 = Serializer.Shared.SerializeToJson((object)arrayList2);
			SetData("prioritizationOptions", empty);
			SetData("hardConstraintOptions", empty2);
		}

		protected override void ProcessRequest()
		{
			SetData("idOperation", GetInputAsString("idOperation"));
			string inputAsString = GetInputAsString("idOperation");
			try
			{
				switch (inputAsString)
				{
				case "ChangeDepartment":
					ExtractFormValuesToFillCostControls();
					FillDropDownControls();
					break;
				case "UpdatePlannerDropdowns":
					ExtractFormValuesToFillPlannerDropdowns();
					PerformAction();
					break;
				case "SaveNext":
					ExtractFormValuesToSave();
					UpdateAnalysisDataSet();
					PerformPSIAction();
					break;
				}
			}
			catch (SoapException e)
			{
				AppendErrorList(new PSClientError(e).GetAllErrors());
			}
			catch
			{
				AppendErrorList("-1");
			}
		}

		private static void AddItemToList(ArrayList strList, string lbl, object val, object prevVal)
		{
			string[] array = new string[3]
			{
				val.ToString(),
				lbl,
				(prevVal.ToString() == val.ToString()) ? "1" : "0"
			};
			string value = Serializer.Shared.SerializeToJson((object)array);
			strList.Add(value);
		}

		private static void FillMonthList()
		{
			DateTimeFormatInfo dateTimeFormat = new CultureInfo(PJContext.Current.PageLCID).DateTimeFormat;
			monthList.Clear();
			string[] monthNames = dateTimeFormat.MonthNames;
			for (int i = 0; i < 12 && i < monthNames.Length; i++)
			{
				monthList.Add(monthNames[i]);
			}
		}

		private static void FillQuarterList()
		{
			quarterList.Clear();
			quarterList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q1"));
			quarterList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q2"));
			quarterList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q3"));
			quarterList.Add(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_Q4"));
		}

		private static int ConvertPeriod(int period, TimeScaleClass.TimeScale granularity, TimeScaleClass.TimeScale prevGranularity)
		{
			if (granularity == prevGranularity)
			{
				return period;
			}
			if (granularity == TimeScaleClass.TimeScale.Months)
			{
				return (period - 1) * 3 + 1;
			}
			return (period - 1) / 3 + 1;
		}

		protected void PerformPSIAction()
		{
			Guid jobUid = PSUtility.NewSequentialUid();
			try
			{
				base.PjContext.TryPSITag(1048593u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
				{
					if (newAnalysis)
					{
						_analysisDataset.Analysis[0].AcceptChanges();
						_analysisDataset.Analysis[0].SetAdded();
						bprojectsHavePriorities = false;
						psi.PortfolioAnalysesWebService.QueueCreateAnalysis(_analysisDataset, jobUid);
					}
					else
					{
						psi.PortfolioAnalysesWebService.QueueUpdateAnalysis(_analysisDataset, forceRefreshPlannerData: false, jobUid);
						AnalysisDataSet.AnalysisRow analysisRow = _analysisDataset.Analysis[0];
						if (analysisRow.RowState == DataRowState.Modified)
						{
							if (!analysisRow.PRIORITIZATION_TYPE.Equals(analysisRow[_analysisDataset.Analysis.PRIORITIZATION_TYPEColumn.ColumnName, DataRowVersion.Original]))
							{
								bprojectsHavePriorities = false;
							}
							else if (!analysisRow.IsPRIORITIZATION_UIDNull() && !analysisRow.PRIORITIZATION_UID.Equals(analysisRow[_analysisDataset.Analysis.PRIORITIZATION_UIDColumn.ColumnName, DataRowVersion.Original]))
							{
								bprojectsHavePriorities = false;
							}
						}
					}
					_analysisDataset.AcceptChanges();
					string aNALYSIS_NAME = _analysisDataset.Analysis[0].ANALYSIS_NAME;
					SetData("idAnalysis", GetAnalysisXml());
					SetData("title", aNALYSIS_NAME);
					SetData("projectsHavePriorities", bprojectsHavePriorities ? "true" : "false");
					SetData("jobUid", jobUid.ToString());
				}, delegate(PSI psi, PSClientError err)
				{
					List<PSErrorInfo> list = new List<PSErrorInfo>(err.GetAllErrors());
					AppendErrorList(list.ToArray());
				}, () => false);
			}
			catch
			{
				AppendErrorList("-1");
			}
		}

		private void PerformAction()
		{
			try
			{
				string empty = string.Empty;
				FillMonthList();
				FillQuarterList();
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				if (granularity == TimeScaleClass.TimeScale.Quarters)
				{
					for (int i = 0; i < quarterList.Count; i++)
					{
						AddItemToList(arrayList, quarterList[i], i + 1, ConvertPeriod(prevStartPeriod, granularity, prevGranularity));
						AddItemToList(arrayList2, quarterList[i], i + 1, ConvertPeriod(prevEndPeriod, granularity, prevGranularity));
					}
				}
				else
				{
					for (int j = 0; j < monthList.Count; j++)
					{
						AddItemToList(arrayList, monthList[j], j + 1, ConvertPeriod(prevStartPeriod, granularity, prevGranularity));
						AddItemToList(arrayList2, monthList[j], j + 1, ConvertPeriod(prevEndPeriod, granularity, prevGranularity));
					}
				}
				string data = Serializer.Shared.SerializeToJson((object)arrayList);
				empty = Serializer.Shared.SerializeToJson((object)arrayList2);
				SetData("startPeriodOptions", data);
				SetData("endPeriodOptions", empty);
			}
			catch (SoapException e)
			{
				PSClientError pSClientError = new PSClientError(e);
				List<PSErrorInfo> list = new List<PSErrorInfo>(pSClientError.GetAllErrors());
				AppendErrorList(list.ToArray());
			}
			catch
			{
				AppendErrorList("-1");
			}
		}

		protected string GetAnalysisXml()
		{
			string empty = string.Empty;
			using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
			stringWriter.Write("<ROOT>");
			_analysisDataset.Analysis.WriteXml(stringWriter);
			_analysisDataset.AnalysisProjects.WriteXml(stringWriter);
			stringWriter.Write("</ROOT>");
			return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
		}
	}

	private const int _startYear = 1984;

	private const int _finishYear = 2150;

	private const int _maxPeriodValue = 12;

	protected InputFormSection idFormSectionNameDescription;

	protected InputFormSection idFormSectionPriority;

	protected InputFormSection idFormSectionPlanningHorizon;

	protected InputFormSection idFormSectionResourceRoleCustomField;

	protected InputFormSection idFormSectionResourceFiltering;

	protected InputFormSection idFormSectionResourceCapacityImpact;

	protected InputFormSection idFormSectionProjStartDates;

	protected InputFormSection idFormSectionResourceCapacityImpactWithEngagements;

	protected InputFormSection idFormSectionProjStartDatesWithEngagements;

	protected InputFormSection idFormSectionTimePhaseResPlanning;

	protected InputFormSection idFormSectionAliasLookupTables;

	protected PageProperty idPageProperty;

	protected DropDownList idDdlDriverPrioritization;

	protected DropDownList idDdlPrimaryCostraint;

	protected HtmlInputHidden idPrioritizationType;

	protected HtmlSelect idStartPeriod;

	protected HtmlSelect idEndPeriod;

	protected DropDownList idGranularity;

	protected DropDownList idStartYear;

	protected DropDownList idEndYear;

	protected RadioButtonList idCapacityImpactRadioList;

	protected RadioButtonList idCapacityImpactRadioListWithEngagements;

	protected DropDownList idRoleCF;

	protected CheckBox idFilterResByDep;

	protected CheckBox idFilterResByRBS;

	protected DropDownList idStartDateCF;

	protected DropDownList idEndDateCF;

	protected DropDownList idStartDateCFWithEngagements;

	protected DropDownList idEndDateCFWithEngagements;

	protected DropDownList idForceInDropdown;

	protected DropDownList idForceOutDropdown;

	protected CheckBox chkAliasForceIn;

	protected CheckBox chkAliasForceOut;

	protected Label numberOfProjectsSelectedLabel;

	protected TreePickerDropper DepartmentTreePicker;

	protected TreePickerDropper RbsTreePicker;

	protected HtmlInputHidden idError;

	protected HtmlInputHidden idAnalysisXmlData;

	protected AnalysisDataSet dsAnalyses;

	protected int analysisNameDBFieldLength;

	protected int _PrioritizationType;

	protected int _AnalysisType;

	protected string _DepartmentName;

	protected string _RBSName;

	protected Guid _DepartmentUID;

	protected Guid _RBSUID;

	protected string currency;

	protected bool bUseProjScheduleDates = true;

	protected string _projUids;

	protected bool _showEngagementStrings;

	protected bool newAnalysis;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CreateAnalysis;
		}
	}

	internal override ClientApi? JsApiType => ClientApi.AddModifyAnalysis;

	protected Guid AnalysisUid { get; private set; }

	protected Guid CostSolutionUid { get; private set; }

	protected Guid ResourceSolutionUid { get; private set; }

	protected bool HasPriorities
	{
		get
		{
			if (newAnalysis)
			{
				return false;
			}
			if (_PrioritizationType == 0)
			{
				return dsAnalyses.AnalysisProjectImpact.Count != 0;
			}
			return dsAnalyses.AnalysisPriorityData.Count != 0;
		}
	}

	protected string AnalysisName => dsAnalyses.Analysis[0].ANALYSIS_NAME;

	protected string AnalysisDescription => dsAnalyses.Analysis[0].ANALYSIS_DESCRIPTION;

	protected string MakeDelayMessage()
	{
		if (newAnalysis)
		{
			return PJUtility.GetLocalizedString("ANALYSIS_PROPERTIES_CREATE_TIMEOUT_MESSAGE", PJUtility.FormatString("<a href=\"{0}\">{1}</a>", base.PjContext.GetWebPartPageUrl("MyJobs.aspx"), PJUtility.GetLocalizedString("HOME_PERSONALSETTINGS_MY_JOBS_LINK")), PJUtility.FormatString("<a href=\"Analyses.aspx\">{0}</a>", PJUtility.GetLocalizedString("OPTIMIZER_SETTINGS_ANALYSESCENTER_PAGE_TITLE")));
		}
		return PJUtility.GetLocalizedString("ANALYSIS_PROPERTIES_SAVE_TIMEOUT_MESSAGE", PJUtility.FormatString("<a href=\"{0}\">{1}</a>", base.PjContext.GetWebPartPageUrl("MyJobs.aspx"), PJUtility.GetLocalizedString("HOME_PERSONALSETTINGS_MY_JOBS_LINK")));
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		_showEngagementStrings = base.PjContext.PSI.PWAWebService.IsResourceEngagementsFeatureEnabled();
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_ADDMODIFYANALYSIS");
		ScriptLink.RegisterScriptAfterUI((Page)(object)this, PJUtility.PWALibraryPath("PortfolioAnalysis.js"), false, false);
		analysisNameDBFieldLength = Microsoft.Office.Project.Server.Library.Project.MAX_PROJECT_NAME_LEN;
		AddClientIDReferences();
		ProcessParameters();
		FillControls();
		InitializeTreePickers();
		RibbonItem[] trimmedItems = ((_AnalysisType == 0) ? new RibbonItem[1] { RibbonItem.Ribbon_Tabs_AddModifyAnalysis_Home_Navigate_AnalyzeResources } : null);
		PJContext.Current.RibbonScriptManager.ClientIDs.Add("RibbonReady");
		InitRibbon(RibbonTab.Ribbon_Tabs_AddModifyAnalysis_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_AddModifyAnalysis_Home }, null, trimmedItems);
		currency = base.PjContext.ServerCurrency;
		idAnalysisXmlData.Value = GetAnalysisXml();
		LogUserEngagement("AddModifyAnalysis");
	}

	private void ProcessParameters()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		AnalysisUid = GetQSGuid("analysisUid");
		CostSolutionUid = GetQSGuid("costSolutionUid");
		ResourceSolutionUid = GetQSGuid("resourceSolutionUid");
		if (AnalysisUid == Guid.Empty && !string.IsNullOrEmpty(GetQS("analysisUid")))
		{
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALREQUESTINVALIDPARAMETER"));
		}
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(idError);
		AddClientIDReference(idPrioritizationType);
		AddClientIDReference(idDdlDriverPrioritization);
		AddClientIDReference(idDdlPrimaryCostraint);
		AddClientIDReference(idAnalysisXmlData);
		if (!_showEngagementStrings)
		{
			AddClientIDReference((Control)(object)idFormSectionResourceCapacityImpact);
			AddClientIDReference((Control)(object)idFormSectionProjStartDates);
			AddClientIDReference(idCapacityImpactRadioList);
			AddClientIDReference(idStartDateCF);
			AddClientIDReference(idEndDateCF);
		}
		else
		{
			AddClientIDReference((Control)(object)idFormSectionResourceCapacityImpactWithEngagements);
			AddClientIDReference((Control)(object)idFormSectionProjStartDatesWithEngagements);
			AddClientIDReference(idCapacityImpactRadioListWithEngagements);
			AddClientIDReference(idStartDateCFWithEngagements);
			AddClientIDReference(idEndDateCFWithEngagements);
		}
		AddClientIDReference((Control)(object)idFormSectionPlanningHorizon);
		AddClientIDReference((Control)(object)idFormSectionResourceRoleCustomField);
		AddClientIDReference((Control)(object)idFormSectionResourceFiltering);
		AddClientIDReference(idGranularity);
		AddClientIDReference(idStartYear);
		AddClientIDReference(idStartPeriod);
		AddClientIDReference(idEndYear);
		AddClientIDReference(idEndPeriod);
		AddClientIDReference(idRoleCF);
		AddClientIDReference(idFilterResByDep);
		AddClientIDReference(idFilterResByRBS);
		AddClientIDReference(numberOfProjectsSelectedLabel);
		AddClientIDReference(idPageProperty);
		AddClientIDReference(idForceInDropdown);
		AddClientIDReference(idForceOutDropdown);
		AddClientIDReference(chkAliasForceIn);
		AddClientIDReference(chkAliasForceOut);
	}

	protected int GetTimePeriod(int period)
	{
		if (newAnalysis || dsAnalyses.Analysis[0].IsHORIZON_START_DATENull() || dsAnalyses.Analysis[0].IsHORIZON_END_DATENull())
		{
			return -1;
		}
		int tIME_SCALE = dsAnalyses.Analysis[0].TIME_SCALE;
		DateTime dateTime = ((period != 1) ? dsAnalyses.Analysis[0].HORIZON_END_DATE : dsAnalyses.Analysis[0].HORIZON_START_DATE);
		if (tIME_SCALE == 6)
		{
			return (dateTime.Month - 1) / 3 + 1;
		}
		return dateTime.Month;
	}

	private void LoadAllFiscalYears()
	{
		for (int i = 1984; i < 2150; i++)
		{
			idStartYear.Items.Add(new ListItem(i.ToString(CultureInfo.InvariantCulture), i.ToString(CultureInfo.InvariantCulture)));
			idEndYear.Items.Add(new ListItem(i.ToString(CultureInfo.InvariantCulture), i.ToString(CultureInfo.InvariantCulture)));
		}
		int year;
		int num;
		if (!newAnalysis && !dsAnalyses.Analysis[0].IsHORIZON_START_DATENull() && !dsAnalyses.Analysis[0].IsHORIZON_END_DATENull())
		{
			year = dsAnalyses.Analysis[0].HORIZON_START_DATE.Year;
			num = dsAnalyses.Analysis[0].HORIZON_END_DATE.Year;
		}
		else
		{
			year = PJUtility.GetTodaysLocalDate().Year;
			num = year + 1;
		}
		ListItem listItem = idStartYear.Items.FindByValue(year.ToString(CultureInfo.InvariantCulture));
		if (listItem != null)
		{
			listItem.Selected = true;
		}
		listItem = idEndYear.Items.FindByValue(num.ToString(CultureInfo.InvariantCulture));
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	protected void FillControls()
	{
		_DepartmentName = (_RBSName = string.Empty);
		_DepartmentUID = (_RBSUID = Guid.Empty);
		FillForcedLookupTables();
		if (AnalysisUid != Guid.Empty)
		{
			dsAnalyses = base.PjContext.PSI.PortfolioAnalysesWebService.ReadAnalysis(AnalysisUid);
			if (dsAnalyses.Analysis.Count == 0)
			{
				throw new ProjectServerUnauthorizedAccessException();
			}
			AnalysisDataSet.AnalysisRow analysisRow = dsAnalyses.Analysis[0];
			if (analysisRow.PRIORITIZATION_TYPE == 0)
			{
				_PrioritizationType = 0;
			}
			if (analysisRow.PRIORITIZATION_TYPE == 1)
			{
				_PrioritizationType = 1;
			}
			if (analysisRow.IsANALYSIS_DESCRIPTIONNull())
			{
				analysisRow.ANALYSIS_DESCRIPTION = string.Empty;
			}
			if (!analysisRow.IsDEPARTMENT_UIDNull())
			{
				_DepartmentName = (analysisRow.IsDEPARTMENT_NAMENull() ? string.Empty : analysisRow.DEPARTMENT_NAME);
				_DepartmentUID = analysisRow.DEPARTMENT_UID;
				if (string.IsNullOrEmpty(_DepartmentName))
				{
					_DepartmentUID = Guid.Empty;
				}
			}
			if (!analysisRow.IsFILTER_RESOURCES_RBS_VALNull())
			{
				_RBSName = (analysisRow.IsFILTER_RESOURCES_RBS_NAMENull() ? string.Empty : analysisRow.FILTER_RESOURCES_RBS_NAME);
				_RBSUID = analysisRow.FILTER_RESOURCES_RBS_VAL;
				if (string.IsNullOrEmpty(_RBSName))
				{
					_RBSUID = Guid.Empty;
				}
			}
			idPageProperty.Title = string.Format(null, PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PAGE_TITLE_EDIT"), new object[1] { analysisRow.ANALYSIS_NAME });
			newAnalysis = false;
			_projUids = PSDBUtility.GuidArrayToCommaDelimitedString(PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dsAnalyses.AnalysisProjects, "PROJ_UID"));
			if (analysisRow.IsFORCE_IN_ALIAS_LT_UIDNull() || idForceInDropdown.Items.FindByValue(analysisRow.FORCE_IN_ALIAS_LT_UID.ToString()) == null)
			{
				idForceInDropdown.SelectedIndex = -1;
				CheckBox checkBox = chkAliasForceIn;
				bool flag = (idForceInDropdown.Enabled = false);
				checkBox.Checked = flag;
			}
			else
			{
				idForceInDropdown.SelectedValue = analysisRow.FORCE_IN_ALIAS_LT_UID.ToString();
				CheckBox checkBox2 = chkAliasForceIn;
				bool flag3 = (idForceInDropdown.Enabled = true);
				checkBox2.Checked = flag3;
			}
			if (analysisRow.IsFORCE_OUT_ALIAS_LT_UIDNull() || idForceOutDropdown.Items.FindByValue(analysisRow.FORCE_OUT_ALIAS_LT_UID.ToString()) == null)
			{
				idForceOutDropdown.SelectedIndex = -1;
				CheckBox checkBox3 = chkAliasForceOut;
				bool flag5 = (idForceOutDropdown.Enabled = false);
				checkBox3.Checked = flag5;
			}
			else
			{
				idForceOutDropdown.SelectedValue = analysisRow.FORCE_OUT_ALIAS_LT_UID.ToString();
				CheckBox checkBox4 = chkAliasForceOut;
				bool flag7 = (idForceOutDropdown.Enabled = true);
				checkBox4.Checked = flag7;
			}
			numberOfProjectsSelectedLabel.Text = PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_NUMBER_OF_PROJECTS_SELECTED", dsAnalyses.AnalysisProjects.Count);
		}
		else
		{
			AnalysisUid = PSUtility.NewSequentialUid();
			dsAnalyses = new AnalysisDataSet();
			AnalysisDataSet.AnalysisRow analysisRow2 = dsAnalyses.Analysis.NewAnalysisRow();
			analysisRow2.ANALYSIS_UID = AnalysisUid;
			analysisRow2.ANALYSIS_NAME = "";
			analysisRow2.ANALYSIS_DESCRIPTION = "";
			analysisRow2.PRIORITIZATION_TYPE = 0;
			analysisRow2.ANALYSIS_TYPE = 0;
			analysisRow2.HARD_CONSTRAINT_CF_UID = Guid.Empty;
			dsAnalyses.Analysis.Rows.Add(analysisRow2);
			_PrioritizationType = 0;
			idPageProperty.Title = PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PAGE_TITLE_NEW");
			newAnalysis = true;
			_projUids = string.Empty;
			DropDownList dropDownList = idForceInDropdown;
			bool enabled = (idForceOutDropdown.Enabled = false);
			dropDownList.Enabled = enabled;
			CheckBox checkBox5 = chkAliasForceIn;
			bool flag10 = (chkAliasForceOut.Checked = false);
			checkBox5.Checked = flag10;
			numberOfProjectsSelectedLabel.Text = PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_NUMBER_OF_PROJECTS_SELECTED", 0);
		}
		_AnalysisType = dsAnalyses.Analysis[0].ANALYSIS_TYPE;
		idPrioritizationType.Value = _PrioritizationType.ToString(CultureInfo.InvariantCulture);
		FillPlannerControls();
		idFormSectionAliasLookupTables.Collapsed = !chkAliasForceOut.Checked && !chkAliasForceIn.Checked;
	}

	private void InitializeTreePickers()
	{
		DepartmentTreePicker.TargetDivID = "idDivDepartmentTree";
		DepartmentTreePicker.FieldName = PJUtility.GetLocalizedString("OPTIMIZER_SHARED_DEPARTMENT_LABEL");
		DepartmentTreePicker.Model = new TreePickerLookupTableModelDropper("idDivDepartmentTree", LookupTables.DEPARTMENTS_LT_UID);
		DepartmentTreePicker.SelectionMode = SelectionModel.SingleSelect;
		DepartmentTreePicker.SelectionOptions = SelectionOptions.AllNodes;
		if (_DepartmentUID != Guid.Empty)
		{
			DepartmentTreePicker.Preselected = new ArrayList();
			DepartmentTreePicker.Preselected.Add(_DepartmentUID);
		}
		RbsTreePicker.TargetDivID = "idDivRBSTree";
		RbsTreePicker.FieldName = PJUtility.GetLocalizedString("ADMIN_USERS_RBS_LBL");
		RbsTreePicker.Model = new TreePickerLookupTableModelDropper("idDivRBSTree", LookupTables.RBS_LT_UID);
		RbsTreePicker.SelectionMode = SelectionModel.SingleSelect;
		RbsTreePicker.SelectionOptions = SelectionOptions.AllNodes;
		if (_RBSUID != Guid.Empty)
		{
			RbsTreePicker.Preselected = new ArrayList();
			RbsTreePicker.Preselected.Add(_RBSUID);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("idDivRBSTree", "txtRBSName");
		dictionary.Add("idDivDepartmentTree", "txtDepartment");
		CustomFieldUtil.WriteDefaultTreePickerCallback(((Control)(object)this).Page, dictionary, base.PjContext);
	}

	protected void FillPlannerControls()
	{
		idGranularity.Items.Add(new ListItem(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_GRANULARITY_MONTHS_LABEL"), 5.ToString(CultureInfo.InvariantCulture)));
		idGranularity.Items.Add(new ListItem(PJUtility.GetLocalizedString("OPTIMIZER_ANALYSIS_PROPERTIES_PLANNING_GRANULARITY_QUARTERS_LABEL"), 6.ToString(CultureInfo.InvariantCulture)));
		LoadAllFiscalYears();
		AnalysisDataSet.AnalysisRow analysisRow = dsAnalyses.Analysis[0];
		if (!newAnalysis)
		{
			ListItem listItem = idGranularity.Items.FindByValue(analysisRow.TIME_SCALE.ToString(CultureInfo.InvariantCulture));
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}
		CustomFieldDataSet customFieldDataSet = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		CustomFieldDataSet.CustomFieldsDataTable customFieldsDataTable = new CustomFieldDataSet.CustomFieldsDataTable();
		foreach (CustomFieldDataSet.CustomFieldsRow row in customFieldDataSet.CustomFields.Rows)
		{
			if (!row.IsMD_LOOKUP_TABLE_UIDNull() && !row.IsMD_PROP_MAX_VALUESNull() && row.MD_PROP_MAX_VALUES == 1 && row.MD_PROP_TYPE_ENUM == 21)
			{
				customFieldsDataTable.ImportRow(row);
			}
		}
		idRoleCF.DataSource = customFieldsDataTable;
		idRoleCF.DataTextField = "MD_PROP_NAME";
		idRoleCF.DataValueField = "MD_PROP_UID";
		idRoleCF.DataBind();
		if (!newAnalysis && !analysisRow.IsROLE_CUSTOM_FIELD_UIDNull())
		{
			ListItem listItem2 = idRoleCF.Items.FindByValue(analysisRow.ROLE_CUSTOM_FIELD_UID.ToString());
			if (listItem2 != null)
			{
				listItem2.Selected = true;
			}
			else
			{
				ListItem listItem3 = new ListItem(PJUtility.GetLocalizedString("OPTIMIZER_SHARED_TAG_DELETED_FIELD"), analysisRow.ROLE_CUSTOM_FIELD_UID.ToString());
				listItem3.Selected = true;
				idRoleCF.Items.Add(listItem3);
			}
		}
		if (!newAnalysis)
		{
			if (!_showEngagementStrings)
			{
				idCapacityImpactRadioList.SelectedIndex = analysisRow.BOOKING_TYPE;
			}
			else
			{
				idCapacityImpactRadioListWithEngagements.SelectedIndex = analysisRow.BOOKING_TYPE;
			}
			idFilterResByDep.Checked = !analysisRow.IsFILTER_RESOURCES_BY_DEPNull() && analysisRow.FILTER_RESOURCES_BY_DEP;
			idFilterResByRBS.Checked = !analysisRow.IsFILTER_RESOURCES_BY_RBSNull() && analysisRow.FILTER_RESOURCES_BY_RBS;
			bUseProjScheduleDates = analysisRow.IsUSE_ALT_PROJ_DATES_FOR_RES_PLANNull() || !analysisRow.USE_ALT_PROJ_DATES_FOR_RES_PLAN;
		}
		CustomFieldDataSet customFieldDataSet2 = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity2(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId));
		DataView dataView = new DataView(customFieldDataSet2.CustomFields, "MD_PROP_TYPE_ENUM=" + Convert.ToString((byte)4, (IFormatProvider)CultureInfo.InvariantCulture), "MD_PROP_NAME", DataViewRowState.CurrentRows);
		try
		{
			if (!_showEngagementStrings)
			{
				idStartDateCF.DataSource = dataView;
				idStartDateCF.DataTextField = "MD_PROP_NAME";
				idStartDateCF.DataValueField = "MD_PROP_UID";
				idStartDateCF.DataBind();
				if (!newAnalysis && !analysisRow.IsALT_PROJ_START_DATE_CF_UIDNull())
				{
					idStartDateCF.SelectedValue = analysisRow.ALT_PROJ_START_DATE_CF_UID.ToString();
				}
				idEndDateCF.DataSource = dataView;
				idEndDateCF.DataTextField = "MD_PROP_NAME";
				idEndDateCF.DataValueField = "MD_PROP_UID";
				idEndDateCF.DataBind();
				if (!newAnalysis && !analysisRow.IsALT_PROJ_END_DATE_CF_UIDNull())
				{
					idEndDateCF.SelectedValue = analysisRow.ALT_PROJ_END_DATE_CF_UID.ToString();
				}
			}
			else
			{
				idStartDateCFWithEngagements.DataSource = dataView;
				idStartDateCFWithEngagements.DataTextField = "MD_PROP_NAME";
				idStartDateCFWithEngagements.DataValueField = "MD_PROP_UID";
				idStartDateCFWithEngagements.DataBind();
				if (!newAnalysis && !analysisRow.IsALT_PROJ_START_DATE_CF_UIDNull())
				{
					idStartDateCFWithEngagements.SelectedValue = analysisRow.ALT_PROJ_START_DATE_CF_UID.ToString();
				}
				idEndDateCFWithEngagements.DataSource = dataView;
				idEndDateCFWithEngagements.DataTextField = "MD_PROP_NAME";
				idEndDateCFWithEngagements.DataValueField = "MD_PROP_UID";
				idEndDateCFWithEngagements.DataBind();
				if (!newAnalysis && !analysisRow.IsALT_PROJ_END_DATE_CF_UIDNull())
				{
					idEndDateCFWithEngagements.SelectedValue = analysisRow.ALT_PROJ_END_DATE_CF_UID.ToString();
				}
			}
		}
		finally
		{
			dataView.Dispose();
		}
	}

	private void FillForcedLookupTables()
	{
		LookupTableMultiLangDataSet lookupTableMultiLangDataSet = base.PjContext.PSI.LookupTableWebService.ReadLookupTablesMultiLang(string.Empty, autoCheckOut: false);
		LookupTableMultiLangDataSet.LookupTablesDataTable lookupTablesDataTable = new LookupTableMultiLangDataSet.LookupTablesDataTable();
		foreach (LookupTableMultiLangDataSet.LookupTablesRow lookupTable in lookupTableMultiLangDataSet.LookupTables)
		{
			if (LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)lookupTableMultiLangDataSet.LookupTableMaskStructures.FindByLT_UIDLT_MASK_STRUCT_LEVEL(lookupTable.LT_UID, 1).LT_MASK_STRUCT_TYPE_ENUM) && !lookupTable.LT_UID.Equals(LookupTables.PROJECT_IMPACT_LT_UID) && !lookupTable.LT_UID.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
			{
				lookupTablesDataTable.ImportRow(lookupTable);
			}
		}
		using DataView dataView = new DataView(lookupTablesDataTable, "", lookupTableMultiLangDataSet.LookupTables.LT_NAMEColumn.ColumnName, DataViewRowState.CurrentRows);
		DropDownList dropDownList = idForceInDropdown;
		object dataSource = (idForceOutDropdown.DataSource = dataView);
		dropDownList.DataSource = dataSource;
		DropDownList dropDownList2 = idForceOutDropdown;
		string dataTextField = (idForceInDropdown.DataTextField = "LT_NAME");
		dropDownList2.DataTextField = dataTextField;
		DropDownList dropDownList3 = idForceOutDropdown;
		string dataValueField = (idForceInDropdown.DataValueField = "LT_UID");
		dropDownList3.DataValueField = dataValueField;
		idForceInDropdown.DataBind();
		idForceOutDropdown.DataBind();
	}

	private string GetAnalysisXml()
	{
		string empty = string.Empty;
		using StringWriter stringWriter = new StringWriter(Thread.CurrentThread.CurrentCulture);
		stringWriter.Write("<ROOT>");
		dsAnalyses.Analysis.WriteXml(stringWriter);
		dsAnalyses.AnalysisProjects.WriteXml(stringWriter);
		stringWriter.Write("</ROOT>");
		return stringWriter.ToString().Replace("xml:space=\"preserve\"", "");
	}

	protected override string ProcessCallback(string arg)
	{
		return new OptimizerCreateAnalysis().ProcessCallBack(arg);
	}
}
