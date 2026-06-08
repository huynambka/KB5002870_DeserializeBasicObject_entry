using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.Office.Project.Server.Utility.JsGrid.ScheduleWebPartEditUtil;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class Statusing : BusinessObject
{
	private class StatusApprovalsHistoryQueryInfo : TableQueryInfo
	{
		private enum HistoryRowStatus
		{
			Unpublished,
			Published,
			Pending
		}

		private string _pendingText;

		private string _reassignmentText;

		private string _completedText;

		private string _incompleteText;

		private Statusing _statusingBusinessObject;

		private TimeSpan _utcOffset;

		private ICollection<GridColumn> _gridColumns;

		private IEnumerable<FieldDataElement> _fields;

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		public override string Name => "StatusApprovals";

		public override string CustomFieldTableName => string.Empty;

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "ASSN_START_DATE" });

		protected override IEnumerable<Entity> Entities => new List<Entity>(new Entity[1] { EntityCollection.Entities.TaskEntity });

		protected override IEnumerable<string> TableNames => new List<string>(new string[1] { "StatusApprovals" });

		public ICollection<GridColumn> GridColumns => _gridColumns;

		private DateTime? FromDate { get; set; }

		private DateTime? ToDate { get; set; }

		public override IEnumerable<FieldDataElement> Fields
		{
			get
			{
				//IL_022f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0235: Expected O, but got Unknown
				//IL_026a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0270: Expected O, but got Unknown
				//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ab: Expected O, but got Unknown
				//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
				//IL_02e6: Expected O, but got Unknown
				//IL_031b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0321: Expected O, but got Unknown
				//IL_0356: Unknown result type (might be due to invalid IL or missing references)
				//IL_035c: Expected O, but got Unknown
				//IL_0391: Unknown result type (might be due to invalid IL or missing references)
				//IL_0397: Expected O, but got Unknown
				//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d2: Expected O, but got Unknown
				//IL_0407: Unknown result type (might be due to invalid IL or missing references)
				//IL_040d: Expected O, but got Unknown
				//IL_0442: Unknown result type (might be due to invalid IL or missing references)
				//IL_0448: Expected O, but got Unknown
				//IL_047d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0483: Expected O, but got Unknown
				//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
				//IL_04be: Expected O, but got Unknown
				//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
				//IL_04f9: Expected O, but got Unknown
				//IL_052e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0534: Expected O, but got Unknown
				if (_fields == null)
				{
					List<FieldDataElement> list = (List<FieldDataElement>)(_fields = new List<FieldDataElement>());
					list.Add(new FieldDataElement(Name, "ASSN_TRANS_UID", sendLocalized: true, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "ASSN_TRANS_UPDATE_DATE", sendLocalized: true, ConversionType.UTCDate));
					list.Add(new FieldDataElement(Name, "ASSN_TRANS_ACTION_ENUM", sendLocalized: true, ConversionType.Number));
					list.Add(new FieldDataElement(Name, "IS_PUBLISHED", sendLocalized: true, ConversionType.Number));
					list.Add(new FieldDataElement(Name, "ASSN_ERROR_TOOLTIP", sendLocalized: true, ConversionType.String));
					list.Add(new FieldDataElement(Name, "TASK_NAME", sendLocalized: true, ConversionType.String));
					list.Add(new FieldDataElement(Name, "PROJ_NAME", sendLocalized: true, ConversionType.String));
					list.Add(new FieldDataElement(Name, "ASSN_TRANS_TYPE_ENUM", sendLocalized: true, ConversionType.StatusUpdateType));
					list.Add(new FieldDataElement(Name, "ASSN_START_DATE", sendLocalized: true, ConversionType.StartDate));
					list.Add(new FieldDataElement(Name, "ASSN_FINISH_DATE", sendLocalized: true, ConversionType.FinishDate));
					list.Add(new FieldDataElement(Name, "ASSN_ACT_WORK", sendLocalized: true, ConversionType.Work));
					list.Add(new FieldDataElement(Name, "ASSN_REM_WORK", sendLocalized: true, ConversionType.Work));
					list.Add(new FieldDataElement(Name, "WASSN_PCT_COMP", sendLocalized: true, ConversionType.Percent));
					list.Add(new FieldDataElement(Name, "RES_NAME", sendLocalized: true, ConversionType.String));
					list.Add(new FieldDataElement(Name, "TLeadName", sendLocalized: true, ConversionType.String));
					list.Add(new FieldDataElement(Name, "PROJ_UID", sendLocalized: true, ConversionType.Guid));
					list.Add(new FieldDataElement(Name, "ASSN_ERROR_STATUS", sendLocalized: true, ConversionType.Number));
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
					_gridColumns = new List<GridColumn>();
					GridColumn val = new GridColumn();
					val.FieldKey = "ASSN_TRANS_UPDATE_DATE";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_TRANS_SUBMIT_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_TRANS_ACTION_ENUM";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_ACTION_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "IS_PUBLISHED";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_STATUS_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_ERROR_TOOLTIP";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_INFO_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "TASK_NAME";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_TASK_NAME_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "PROJ_NAME";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PROJ_NAME_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_TRANS_TYPE_ENUM";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_TRANS_TYPE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_START_DATE";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_START_DATE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_FINISH_DATE";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_FINISH_DATE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_ACT_WORK";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_ACT_WORK_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "ASSN_REM_WORK";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_REM_WORK_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "WASSN_PCT_COMP";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PCT_COMPLETE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "RES_NAME";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_RES_NAME_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
					val = new GridColumn();
					val.FieldKey = "TLeadName";
					((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_RES_NAME_OWNER_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val).Width = 100;
					_gridColumns.Add(val);
				}
				return _fields;
			}
		}

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Key,
							"ASSN_TRANS_UID"
						},
						{
							ImportantColumn.OutlineText,
							"PROJ_NAME"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public StatusApprovalsHistoryQueryInfo(IPlatformContext context, Statusing statusingBusinessObject, DateTime? fromDate, DateTime? toDate, TimeSpan utcOffset)
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			ValueLocalizer val = null;
			ValueLocalizer val2 = null;
			base._002Ector(context, DataStoreEnum.PublishedStore);
			FromDate = fromDate;
			ToDate = toDate;
			_utcOffset = utcOffset;
			IDictionary<string, ValueLocalizer> customValueLocalizers = base.CustomValueLocalizers;
			if (val == null)
			{
				val = (ValueLocalizer)delegate(DataRow row, object value)
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
					return (short)value switch
					{
						1 => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_TRANSACTION_TYPE_ACCEPTED", cultureInfo), 
						2 => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_TRANSACTION_TYPE_REJECTED", cultureInfo), 
						_ => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_TRANSACTION_TYPE_NONE", cultureInfo), 
					};
				};
			}
			customValueLocalizers["ASSN_TRANS_ACTION_ENUM"] = val;
			IDictionary<string, ValueLocalizer> customValueLocalizers2 = base.CustomValueLocalizers;
			if (val2 == null)
			{
				val2 = (ValueLocalizer)delegate(DataRow row, object value)
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
					return (row.Field<short>("ASSN_ERROR_STATUS") > 0) ? PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_STATUS_ERROR", cultureInfo) : ((HistoryRowStatus)value switch
					{
						HistoryRowStatus.Unpublished => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_PUBLISH_TYPE_UNPUBLISHED", cultureInfo), 
						HistoryRowStatus.Published => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_PUBLISH_TYPE_PUBLISHED", cultureInfo), 
						HistoryRowStatus.Pending => PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_PUBLISH_TYPE_PENDING", cultureInfo), 
						_ => "Unknown", 
					});
				};
			}
			customValueLocalizers2["IS_PUBLISHED"] = val2;
			_statusingBusinessObject = statusingBusinessObject;
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			TextConverter textConverter = new TextConverter(base.Context);
			textConverter.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
			return textConverter;
		}

		public override DataSet Query()
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
			PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_PENDING_INFO_TXT", cultureInfo);
			Guid resId = base.Context.ResId;
			DateTime? endDate = ToDate.Value.AddDays(1.0).AddSeconds(-1.0);
			StatusApprovalDataSet statusApprovalDataSet = _statusingBusinessObject.ReadStatusApprovalsHistoryCore(Guid.Empty, resId, StatusTransactionState.InProcess, StatusTransactionState.InProcess, forGrid: true, FromDate, endDate);
			statusApprovalDataSet.StatusApprovals.Columns["IS_PUBLISHED"].ReadOnly = false;
			statusApprovalDataSet.StatusApprovals.Columns["ASSN_ERROR_TOOLTIP"].ReadOnly = false;
			StatusApprovalDataSet statusApprovalDataSet2 = _statusingBusinessObject.ReadStatusApprovalsHistoryCore(Guid.Empty, resId, StatusTransactionState.ApplySuccessful, StatusTransactionState.ApplyFailed, forGrid: true, FromDate, endDate);
			statusApprovalDataSet2.StatusApprovals.Columns["IS_PUBLISHED"].ReadOnly = false;
			statusApprovalDataSet2.StatusApprovals.Columns["ASSN_ERROR_TOOLTIP"].ReadOnly = false;
			foreach (StatusApprovalDataSet.StatusApprovalsRow row in statusApprovalDataSet.StatusApprovals.Rows)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "ASSN_TRANS_UID='{0}'", new object[1] { row.ASSN_TRANS_UID });
				DataRow[] array = statusApprovalDataSet2.StatusApprovals.Select(text);
				if (array.Length != 1)
				{
					if (array.Length > 1)
					{
						throw new ArgumentException(text + " returned multiple rows. This indicates that a ASSN_TRANS_UID is duplicated in the dataset returned by ReadStatusApprovalsHistoryCore()");
					}
					row.IS_PUBLISHED = 2;
					statusApprovalDataSet2.StatusApprovals.Rows.Add(row.ItemArray);
				}
				statusApprovalDataSet2.AcceptChanges();
			}
			SetInfoText(statusApprovalDataSet2);
			return statusApprovalDataSet2;
		}

		private void SetInfoText(StatusApprovalDataSet approvalDataSet)
		{
			if (_completedText == null)
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
				_completedText = PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_INFO_COMPLETED_TXT", cultureInfo);
				_incompleteText = PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_INFO_INCOMPLETE_TXT", cultureInfo);
				_pendingText = PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_PENDING_INFO_TXT", cultureInfo);
				_reassignmentText = PSResourceManager.PSI.GetString("STATUS_APPROVAL_HISTORY_INFO_REASSIGNED_TXT", cultureInfo);
			}
			foreach (StatusApprovalDataSet.StatusApprovalsRow row in approvalDataSet.StatusApprovals.Rows)
			{
				if (row.ASSN_ERROR_STATUS > 0)
				{
					continue;
				}
				if (row.IS_PUBLISHED == 2)
				{
					row.ASSN_ERROR_TOOLTIP = _pendingText;
				}
				else if (row.ASSN_TRANS_TYPE_ENUM == 3)
				{
					row.ASSN_ERROR_TOOLTIP = _reassignmentText;
				}
				else if (!row.IsNull("WASSN_PCT_COMP"))
				{
					if ((int)row["WASSN_PCT_COMP"] == 100)
					{
						row.ASSN_ERROR_TOOLTIP = _completedText;
					}
					else
					{
						row.ASSN_ERROR_TOOLTIP = _incompleteText;
					}
				}
			}
		}
	}

	public enum TaskUpdatesFilterType
	{
		AllUpdates,
		AdminTime,
		StatusUpdates,
		TimesheetLines,
		Timesheets
	}

	internal enum ApprovalCenterTypes
	{
		StatusUpdate,
		Timesheet,
		AdminLine,
		TimesheetLine
	}

	internal class StatusApprovalsQueryInfo : TableQueryInfo
	{
		protected class TimePhasedHours
		{
			public decimal Actual;

			public decimal Planned;

			public decimal Overtime;

			public decimal NonBillable;

			public decimal NonBillableOvertime;

			public void Add(TimePhasedHours hoursToAdd)
			{
				Actual += hoursToAdd.Actual;
				Planned += hoursToAdd.Planned;
				Overtime += hoursToAdd.Overtime;
				NonBillable += hoursToAdd.NonBillable;
				NonBillableOvertime += hoursToAdd.NonBillableOvertime;
			}
		}

		protected class TimePhasedItem
		{
			public DataRow Row;

			public Dictionary<DateTime, TimePhasedHours> Hours = new Dictionary<DateTime, TimePhasedHours>();
		}

		private delegate object LoadApprovalType(ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates);

		private Statusing _statusing;

		private List<string> _timephasedFieldKeys;

		private bool _showTimeWithDates;

		public int TodayColPos;

		protected string _serverCurrency;

		private int _durationType;

		private int _workType;

		private TaskUpdatesFilterType _filter;

		private TimeSpan _utcOffset;

		private IDictionary<Guid, TextConverter> _textConvByProject;

		private ICollection<GridColumn> _gridColumns;

		private ICollection<PivotedGridColumn> _timephasedColumns;

		private HashSet<Guid> _projectUids;

		private Dictionary<Guid, string> _customFields;

		private IEnumerable<FieldDataElement> _fields;

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		private IDictionary<Guid, short> cannotApproveItems;

		private IDictionary<Guid, short> approvalItemTypes;

		private IList<LookupTypeItem> approvalTypeLookup;

		private IDictionary<Guid, string> _rowUnits;

		private Dictionary<Guid, Dictionary<string, int>> _ncChanges;

		public DateTime FromDate { get; set; }

		public DateTime ToDate { get; set; }

		public override string Name => "ApprovalCenter";

		public override string CustomFieldTableName => "MSP_WEB_WORKGROUP_FIELDS";

		public override bool HierarchyEnabled => false;

		public override bool GanttEnabled => false;

		public override bool LinksEnabled => false;

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "Name" });

		public override bool UseSecondaryCustomFieldUid => true;

		public override bool ShowGraphicalIndicators => false;

		protected override IEnumerable<Entity> Entities => new List<Entity>(new Entity[1] { EntityCollection.Entities.TaskEntity });

		protected override IEnumerable<string> TableNames => new List<string>(new string[1] { "ApprovalCenter" });

		public ICollection<GridColumn> GridColumns => _gridColumns;

		public ICollection<PivotedGridColumn> TimephasedColumns => _timephasedColumns;

		public override IEnumerable<FieldDataElement> Fields
		{
			get
			{
				//IL_0645: Unknown result type (might be due to invalid IL or missing references)
				//IL_064c: Expected O, but got Unknown
				//IL_0682: Unknown result type (might be due to invalid IL or missing references)
				//IL_0689: Expected O, but got Unknown
				//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_06c6: Expected O, but got Unknown
				//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
				//IL_0703: Expected O, but got Unknown
				//IL_0739: Unknown result type (might be due to invalid IL or missing references)
				//IL_0740: Expected O, but got Unknown
				//IL_0776: Unknown result type (might be due to invalid IL or missing references)
				//IL_077d: Expected O, but got Unknown
				//IL_07b3: Unknown result type (might be due to invalid IL or missing references)
				//IL_07ba: Expected O, but got Unknown
				//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_07f7: Expected O, but got Unknown
				//IL_082d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0834: Expected O, but got Unknown
				//IL_086a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0871: Expected O, but got Unknown
				//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_08ae: Expected O, but got Unknown
				//IL_08e4: Unknown result type (might be due to invalid IL or missing references)
				//IL_08eb: Expected O, but got Unknown
				//IL_0921: Unknown result type (might be due to invalid IL or missing references)
				//IL_0928: Expected O, but got Unknown
				//IL_095e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0965: Expected O, but got Unknown
				//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
				//IL_09cd: Expected O, but got Unknown
				if (_fields == null)
				{
					List<FieldDataElement> list = (List<FieldDataElement>)(_fields = new List<FieldDataElement>());
					list.Add(new FieldDataElement("ApprovalCenter", "ApprovalType")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "RowUid")
					{
						ConversionType = ConversionType.Guid,
						SendLocalized = false
					});
					list.Add(new FieldDataElement("ApprovalCenter", "TaskUid")
					{
						ConversionType = ConversionType.Guid,
						SendLocalized = false
					});
					list.Add(new FieldDataElement("ApprovalCenter", "ParentUid")
					{
						ConversionType = ConversionType.Guid,
						SendLocalized = false
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Name")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "ProjectName")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "UpdateType")
					{
						ConversionType = ConversionType.StatusUpdateType,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Resource")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Owner")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Comment")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "SentDate")
					{
						ConversionType = ConversionType.UTCDate,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Start")
					{
						ConversionType = ConversionType.StartDate,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Finish")
					{
						ConversionType = ConversionType.FinishDate,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "Total")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true,
						RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
					});
					list.Add(new FieldDataElement("ApprovalCenter", "PercentComplete")
					{
						ConversionType = ConversionType.Percent,
						SendLocalized = true
					});
					list.Add(new FieldDataElement("ApprovalCenter", "RemainingWork")
					{
						ConversionType = ConversionType.Work,
						SendLocalized = true,
						RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
					});
					list.Add(new FieldDataElement("ApprovalCenter", "TaskHierarchy")
					{
						ConversionType = ConversionType.String,
						SendLocalized = true
					});
					base.CustomValueLocalizers["TaskHierarchy"] = TaskHierarchyLocalizer.GetInstance(base.Context).Localizer;
					if (_customFields != null)
					{
						using Dictionary<Guid, string>.KeyCollection.Enumerator enumerator = _customFields.Keys.GetEnumerator();
						while (enumerator.MoveNext())
						{
							list.Add(new FieldDataElement("ApprovalCenter", enumerator.Current.ToString(string.Empty, CultureInfo.InvariantCulture))
							{
								IsCustomField = true,
								SendData = false,
								SendLocalized = true
							});
						}
					}
					if (_timephasedFieldKeys != null)
					{
						foreach (string timephasedFieldKey in _timephasedFieldKeys)
						{
							list.Add(new FieldDataElement("ApprovalCenter", timephasedFieldKey + "_A")
							{
								ConversionType = ConversionType.String,
								SendLocalized = true,
								SendData = false,
								RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
							});
							list.Add(new FieldDataElement("ApprovalCenter", timephasedFieldKey + "_P")
							{
								ConversionType = ConversionType.String,
								SendLocalized = true,
								SendData = false,
								RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
							});
							list.Add(new FieldDataElement("ApprovalCenter", timephasedFieldKey + "_O")
							{
								ConversionType = ConversionType.String,
								SendLocalized = true,
								SendData = false,
								RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
							});
							list.Add(new FieldDataElement("ApprovalCenter", timephasedFieldKey + "_N")
							{
								ConversionType = ConversionType.String,
								SendLocalized = true,
								SendData = false,
								RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
							});
							list.Add(new FieldDataElement("ApprovalCenter", timephasedFieldKey + "_NO")
							{
								ConversionType = ConversionType.String,
								SendLocalized = true,
								SendData = false,
								RollupType = Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum
							});
							IDictionary<string, ValueLocalizer> customValueLocalizers = base.CustomValueLocalizers;
							string key = timephasedFieldKey + "_A";
							IDictionary<string, ValueLocalizer> customValueLocalizers2 = base.CustomValueLocalizers;
							string key2 = timephasedFieldKey + "_P";
							IDictionary<string, ValueLocalizer> customValueLocalizers3 = base.CustomValueLocalizers;
							string key3 = timephasedFieldKey + "_O";
							IDictionary<string, ValueLocalizer> customValueLocalizers4 = base.CustomValueLocalizers;
							string key4 = timephasedFieldKey + "_N";
							ValueLocalizer val = (base.CustomValueLocalizers[timephasedFieldKey + "_NO"] = base.CustomValueLocalizers["Total"]);
							ValueLocalizer val3 = (customValueLocalizers4[key4] = val);
							ValueLocalizer val5 = (customValueLocalizers3[key3] = val3);
							ValueLocalizer value = (customValueLocalizers2[key2] = val5);
							customValueLocalizers[key] = value;
						}
					}
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
					List<GridColumn> list2 = new List<GridColumn>();
					GridColumn val8 = new GridColumn();
					val8.FieldKey = "ApprovalType";
					((BaseGridColumn)val8).Name = PSResourceManager.PSI.GetString("APPROVALS_CENTER_COLUMN_HEADER_APPROVAL_TYPE", cultureInfo);
					((BaseGridColumn)val8).Width = 100;
					list2.Add(val8);
					GridColumn val9 = new GridColumn();
					val9.FieldKey = "Name";
					((BaseGridColumn)val9).Name = PSResourceManager.PSI.GetString("APPROVALS_CENTER_COLUMN_HEADER_NAME", cultureInfo);
					((BaseGridColumn)val9).Width = 100;
					list2.Add(val9);
					GridColumn val10 = new GridColumn();
					val10.FieldKey = "ProjectName";
					((BaseGridColumn)val10).Name = PSResourceManager.PSI.GetString("PSI_LOC_PROJECT_TYPE_NAME_0", cultureInfo);
					((BaseGridColumn)val10).Width = 100;
					list2.Add(val10);
					GridColumn val11 = new GridColumn();
					val11.FieldKey = "UpdateType";
					((BaseGridColumn)val11).Name = PSResourceManager.PSI.GetString("APPROVALS_CENTER_COLUMN_HEADER_UPDATE_TYPE", cultureInfo);
					((BaseGridColumn)val11).Width = 100;
					list2.Add(val11);
					GridColumn val12 = new GridColumn();
					val12.FieldKey = "Resource";
					((BaseGridColumn)val12).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_RES_NAME_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val12).Width = 100;
					list2.Add(val12);
					GridColumn val13 = new GridColumn();
					val13.FieldKey = "Owner";
					((BaseGridColumn)val13).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_RES_NAME_OWNER_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val13).Width = 100;
					list2.Add(val13);
					GridColumn val14 = new GridColumn();
					val14.FieldKey = "Comment";
					((BaseGridColumn)val14).Name = PSResourceManager.PSI.GetString("APPROVAL_CENTER_COLUMN_HEADER_COMMENT", cultureInfo);
					((BaseGridColumn)val14).Width = 100;
					list2.Add(val14);
					GridColumn val15 = new GridColumn();
					val15.FieldKey = "SentDate";
					((BaseGridColumn)val15).Name = PSResourceManager.PSI.GetString("APPROVALS_CENTER_COLUMN_HEADER_SENT_DATE", cultureInfo);
					((BaseGridColumn)val15).Width = 100;
					list2.Add(val15);
					GridColumn val16 = new GridColumn();
					val16.FieldKey = "Start";
					((BaseGridColumn)val16).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_START_DATE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val16).Width = 100;
					list2.Add(val16);
					GridColumn val17 = new GridColumn();
					val17.FieldKey = "Finish";
					((BaseGridColumn)val17).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_FINISH_DATE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val17).Width = 100;
					list2.Add(val17);
					GridColumn val18 = new GridColumn();
					val18.FieldKey = "Total";
					((BaseGridColumn)val18).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_TOTAL_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val18).Width = 100;
					list2.Add(val18);
					GridColumn val19 = new GridColumn();
					val19.FieldKey = "PercentComplete";
					((BaseGridColumn)val19).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_PCT_COMPLETE_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val19).Width = 100;
					list2.Add(val19);
					GridColumn val20 = new GridColumn();
					val20.FieldKey = "RemainingWork";
					((BaseGridColumn)val20).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_REM_WORK_COLUMN_CAPTION", cultureInfo);
					((BaseGridColumn)val20).Width = 100;
					list2.Add(val20);
					GridColumn val21 = new GridColumn();
					val21.FieldKey = "TaskHierarchy";
					((BaseGridColumn)val21).Name = PSResourceManager.PSI.GetString("APPROVALS_CENTER_COLUMN_HEADER_TASK_HIERARCHY", cultureInfo);
					((BaseGridColumn)val21).Width = 100;
					list2.Add(val21);
					_gridColumns = list2;
					if (_customFields != null)
					{
						foreach (KeyValuePair<Guid, string> customField in _customFields)
						{
							ICollection<GridColumn> gridColumns = _gridColumns;
							GridColumn val22 = new GridColumn();
							val22.FieldKey = customField.Key.ToString(string.Empty, CultureInfo.InvariantCulture);
							((BaseGridColumn)val22).Name = customField.Value;
							((BaseGridColumn)val22).Width = 100;
							gridColumns.Add(val22);
						}
					}
				}
				return _fields;
			}
		}

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Finish,
							"Finish"
						},
						{
							ImportantColumn.OutlineText,
							"Name"
						},
						{
							ImportantColumn.Start,
							"Start"
						},
						{
							ImportantColumn.Key,
							"RowUid"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public IDictionary<Guid, short> CannotApproveItems
		{
			get
			{
				if (cannotApproveItems == null)
				{
					cannotApproveItems = new Dictionary<Guid, short>();
				}
				return cannotApproveItems;
			}
		}

		public IDictionary<Guid, short> ApprovalItemTypes
		{
			get
			{
				if (approvalItemTypes == null)
				{
					approvalItemTypes = new Dictionary<Guid, short>();
				}
				return approvalItemTypes;
			}
		}

		public IList<LookupTypeItem> ApprovalTypeLookup
		{
			get
			{
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Expected O, but got Unknown
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Expected O, but got Unknown
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0099: Expected O, but got Unknown
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Expected O, but got Unknown
				if (approvalTypeLookup == null)
				{
					CultureInfo culture = new CultureInfo(base.Context.LCID);
					approvalTypeLookup = new List<LookupTypeItem>();
					approvalTypeLookup.Add(new LookupTypeItem((object)ApprovalCenterTypes.StatusUpdate, PSResourceManager.PSI.GetString("APPROVALS_CENTER_TYPE_TASK_UPDATE", culture)));
					approvalTypeLookup.Add(new LookupTypeItem((object)ApprovalCenterTypes.Timesheet, PSResourceManager.PSI.GetString("APPROVALS_CENTER_TYPE_TIMESHEET", culture)));
					approvalTypeLookup.Add(new LookupTypeItem((object)ApprovalCenterTypes.AdminLine, PSResourceManager.PSI.GetString("APPROVALS_CENTER_TYPE_ADMINISTRATIVE_TIME", culture)));
					approvalTypeLookup.Add(new LookupTypeItem((object)ApprovalCenterTypes.TimesheetLine, PSResourceManager.PSI.GetString("APPROVALS_CENTER_TYPE_TIMESHEET_LINE", culture)));
				}
				return approvalTypeLookup;
			}
		}

		protected WebAdminDataSet ServerSettingsOverride { get; set; }

		public Dictionary<Guid, Dictionary<string, int>> NcChanges => _ncChanges;

		public bool HasErrors { get; set; }

		public override bool IncludeSummaryValuesInGroupRollup => true;

		public StatusApprovalsQueryInfo(IPlatformContext context, Statusing statusing, DateTime fromDate, DateTime toDate, bool showTimeWithDates, int durationType, int workType, int filter, TimeSpan utcOffset)
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Expected O, but got Unknown
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Expected O, but got Unknown
			ValueLocalizer val = null;
			ValueLocalizer val2 = null;
			TodayColPos = -1;
			_textConvByProject = new Dictionary<Guid, TextConverter>();
			_rowUnits = new Dictionary<Guid, string>();
			base._002Ector(context, DataStoreEnum.PublishedStore);
			_statusing = statusing;
			_showTimeWithDates = showTimeWithDates;
			FromDate = fromDate.Date;
			ToDate = toDate.Date;
			_durationType = durationType;
			_workType = workType;
			_filter = (TaskUpdatesFilterType)filter;
			_utcOffset = utcOffset;
			InitializeServerCurrency(context);
			IDictionary<string, ValueLocalizer> customValueLocalizers = base.CustomValueLocalizers;
			if (val == null)
			{
				val = (ValueLocalizer)delegate(DataRow row, object value)
				{
					string result = string.Empty;
					int? num = value as short?;
					if (num.HasValue)
					{
						result = ApprovalTypeLookup[num.Value].LocalString;
					}
					return result;
				};
			}
			customValueLocalizers["ApprovalType"] = val;
			IDictionary<string, ValueLocalizer> customValueLocalizers2 = base.CustomValueLocalizers;
			IDictionary<string, ValueLocalizer> customValueLocalizers3 = base.CustomValueLocalizers;
			if (val2 == null)
			{
				val2 = (ValueLocalizer)delegate(DataRow row, object value)
				{
					string result = string.Empty;
					if (value != null)
					{
						bool flag = IsGroupingRow(row);
						TextConverter textConvForRecord = GetTextConvForRecord(row);
						if (flag)
						{
							result = textConvForRecord.ToString(ConversionType.Work, value);
						}
						else
						{
							Guid key = row.Field<Guid>("RowUid");
							result = ((!_rowUnits.ContainsKey(key)) ? textConvForRecord.ToString(ConversionType.Work, value) : string.Format(CultureInfo.CurrentUICulture, textConvForRecord.UnitsFormat, new object[2]
							{
								textConvForRecord.Work.ToString(value, WorkFormatType.Material),
								_rowUnits[key]
							}));
						}
					}
					return result;
				};
			}
			customValueLocalizers2["RemainingWork"] = (customValueLocalizers3["Total"] = val2);
		}

		public override TextConverter GetTextConvForRecord(DataRow row)
		{
			return GetTextConvForProject(row.IsNull("ProjectUid") ? Guid.Empty : row.GetValue<Guid>("ProjectUid"));
		}

		public TextConverter GetTextConvForProject(Guid projectUid)
		{
			if (!_textConvByProject.ContainsKey(projectUid))
			{
				TextConverter textConverter = (_textConvByProject[projectUid] = new TextConverter(base.Context));
				TextConverter textConverter3 = textConverter;
				textConverter3.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
				textConverter3.Date.DefaultFormat = ((!_showTimeWithDates) ? DateFormatType.ShortDate : DateFormatType.ShortDateTime);
				DataRow dataRow = ReadProjectRow(projectUid);
				if (dataRow != null)
				{
					textConverter3.SetCurrency(dataRow.Field<string>("PROJ_OPT_CURRENCY_CODE"));
					SetTextConverterCalendarSettings(textConverter3, dataRow);
				}
				else
				{
					textConverter3.SetCurrency(_serverCurrency);
					DataSet enterpriseProjetCalendarOptions = base.Context.Dal.Operational.Project.GetEnterpriseProjetCalendarOptions();
					DataRow projectRow = enterpriseProjetCalendarOptions.Tables[0].Rows[0];
					SetTextConverterCalendarSettings(textConverter3, projectRow);
				}
				textConverter3.Cost.MultiplierEnabled = false;
				textConverter3.Date.RoundToMinute = false;
				if (IsWorkFormatValid())
				{
					textConverter3.Work.DefaultFormat = (WorkFormatType)_workType;
				}
				if (IsDurationFormatValid())
				{
					textConverter3.Duration.DefaultFormat = (DurationFormatType)_durationType;
				}
			}
			return _textConvByProject[projectUid];
		}

		private DataRow ReadProjectRow(Guid projectUid)
		{
			DataRow result = null;
			if (projectUid != Guid.Empty)
			{
				DataSet projectData = base.Context.Dal.Operational.Project.GetProjectData(projectUid, Guid.Empty, ProjectDataType.Project);
				if (projectData != null && projectData.Tables.Count > 0 && projectData.Tables[0].Rows.Count > 0)
				{
					result = projectData.Tables[0].Rows[0];
				}
			}
			return result;
		}

		private static void SetTextConverterCalendarSettings(TextConverter conv, DataRow projectRow)
		{
			int? num2;
			int? num = (num2 = projectRow.Field<int?>("PROJ_OPT_MINUTES_PER_DAY"));
			if (num.HasValue)
			{
				conv.MinutesPerDay = num2.Value;
			}
			int? num3 = (num2 = projectRow.Field<int?>("PROJ_OPT_MINUTES_PER_WEEK"));
			if (num3.HasValue)
			{
				conv.MinutesPerWeek = num2.Value;
			}
			int? num4 = (num2 = projectRow.GetValue<int?>("PROJ_OPT_DAYS_PER_MONTH"));
			if (num4.HasValue)
			{
				conv.DaysPerMonth = num2.Value;
			}
		}

		private bool IsDurationFormatValid()
		{
			if (_durationType != 1 && _durationType != 3 && _durationType != 5 && _durationType != 7 && _durationType != 9 && _durationType != 11)
			{
				return _durationType == 15;
			}
			return true;
		}

		private bool IsWorkFormatValid()
		{
			if (_workType != 0 && _workType != 1 && _workType != 2 && _workType != 3 && _workType != 4 && _workType != 5)
			{
				return _workType == 7;
			}
			return true;
		}

		protected virtual void InitializeServerCurrency(IPlatformContext context)
		{
			_serverCurrency = new Admin(context).GetServerCurrency();
		}

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(_projectUids, mdPropUids);
		}

		private static string TranslateColumnName(string oldColumnName)
		{
			return oldColumnName switch
			{
				"ASSN_PCT_WORK_COMPLETE" => "PercentComplete", 
				"ASSN_REM_WORK" => "RemainingWork", 
				"ASSN_START_DATE" => "Start", 
				"ASSN_FINISH_DATE" => "Finish", 
				"ASSN_ACT_WORK" => "Total", 
				"TASK_NAME" => "Name", 
				"RES_NAME" => "Resource", 
				"RES_NAME_OWNER" => "Owner", 
				"ASSN_WORK" => "RemainingWork", 
				_ => oldColumnName, 
			};
		}

		private void AddTimephasedChanges(DataRow changeRow, Dictionary<Guid, Dictionary<string, int>> changes, TextConverter tc)
		{
			string text = changeRow.Field<string>("COLUMN_NAME");
			Guid guid = changeRow.Field<Guid>("ASSN_UID");
			ULS.SendTraceTag(20744384u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Add timephased changes for assnUid:{0}", guid);
			if (!changeRow.IsNull("CHANGE_START"))
			{
				string text2 = tc.Date.ToString(changeRow.Field<DateTime>("CHANGE_START"), DateFormatType.ShortDate);
				if (text.Equals("ASSN_ACT_WORK", StringComparison.OrdinalIgnoreCase))
				{
					changes[guid][text2 + "_A"] = 1;
				}
				else if (text.Equals("ASSN_ACT_OVT_WORK", StringComparison.OrdinalIgnoreCase))
				{
					changes[guid][text2 + "_O"] = 1;
				}
			}
		}

		private DataTable AddAllStatusApprovals(ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates)
		{
			_customFields = new Dictionary<Guid, string>();
			_ncChanges = new Dictionary<Guid, Dictionary<string, int>>();
			TextConverter textConverter = new TextConverter(base.Context);
			textConverter.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
			StatusApprovalDataSet statusApprovalDataSet = _statusing.ReadAllStatusApprovalsCore(base.Context.ResId, Guid.Empty, (TaskManagement.StatusApprovalType)(-1), includeTasks: true, 0);
			ULS.SendTraceTag(20744385u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Get node consistency changes ");
			DataTable changedFieldsForGrid = _statusing.GetChangedFieldsForGrid(statusApprovalDataSet);
			foreach (DataRow row in changedFieldsForGrid.Rows)
			{
				Guid key = (Guid)row["ASSN_UID"];
				if (!_ncChanges.ContainsKey(key))
				{
					_ncChanges[key] = new Dictionary<string, int>();
				}
				_ncChanges[key][TranslateColumnName((string)row["COLUMN_NAME"])] = 1;
				AddTimephasedChanges(row, _ncChanges, textConverter);
			}
			Dictionary<Guid, ISvrDocEdit> docEditMap = new Dictionary<Guid, ISvrDocEdit>();
			_statusing.FillSvrDocEditMap(docEditMap, statusApprovalDataSet);
			DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(base.Context);
			ULS.SendTraceTag(20744386u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Add timephased data table");
			statusApprovalDataSet.Tables.Add(GetTimephasedDataForGrid(statusApprovalDataSet, docEditMap, currentDateTime.AddYears(-10), currentDateTime.AddYears(10)));
			DataTable dataTable = CreateCustomFieldTable(task: false);
			statusApprovalDataSet.Tables.Add(dataTable);
			DataTable dataTable2 = CreateCustomFieldSchemaTable();
			statusApprovalDataSet.Tables.Add(dataTable2);
			Dictionary<Tuple<Guid, Guid>, string> entLtTextVals = new Dictionary<Tuple<Guid, Guid>, string>();
			_statusing.FillCustomFieldSchemaForGrid(statusApprovalDataSet, docEditMap, dataTable2, entLtTextVals);
			ULS.SendTraceTag(20744387u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Add custom fields data ");
			_statusing.FillCustomFieldsForGrid(statusApprovalDataSet, docEditMap, dataTable);
			foreach (DataRow row2 in statusApprovalDataSet.Tables["MSP_WEB_WORKGROUP_SCHEMA"].Rows)
			{
				_customFields.Add((Guid)row2["MD_PROP_UID"], (string)row2["MD_PROP_NAME"]);
			}
			StringBuilder resUids = new StringBuilder();
			(from dr in statusApprovalDataSet.StatusApprovals.Rows.OfType<StatusApprovalDataSet.StatusApprovalsRow>()
				select dr.RES_UID).Distinct().Apply(delegate(Guid uid)
			{
				resUids.Append(uid.ToString("D", CultureInfo.InvariantCulture));
				resUids.Append(",");
			});
			Dictionary<Guid, string> dictionary = (from dr in base.Context.Dal.Operational.Resource.ReadResourcesWithoutFac(resUids.ToString()).Resources.Rows.OfType<ResourceDataSet.ResourcesRow>()
				where dr.RES_TYPE == 21
				select dr).ToDictionary((ResourceDataSet.ResourcesRow resourcesRow) => resourcesRow.RES_UID, (ResourceDataSet.ResourcesRow val) => (!val.IsRES_MATERIAL_LABELNull()) ? val.RES_MATERIAL_LABEL : string.Empty);
			IDictionary<Guid, IGrouping<Guid, DataRow>> dictionary2 = statusApprovalDataSet.Tables[1].BuildChainedIndex((DataRow row) => row.GetValue<Guid>("ASSN_UID"));
			ULS.SendTraceTag(20744388u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Build approvals tables for UI ");
			foreach (StatusApprovalDataSet.StatusApprovalsRow statusApproval in statusApprovalDataSet.StatusApprovals)
			{
				if (!statusApproval.IS_ASSN)
				{
					continue;
				}
				DataRow dataRow3 = dt.NewRow();
				dataRow3["ApprovalType"] = ApprovalCenterTypes.StatusUpdate;
				dataRow3["RowUid"] = statusApproval.ASSN_UID;
				ApprovalItemTypes.Add(statusApproval.ASSN_UID, 0);
				dataRow3["Name"] = (statusApproval.IsTASK_NAMENull() ? string.Empty : statusApproval.TASK_NAME);
				dataRow3["ProjectName"] = statusApproval.PROJ_NAME;
				dataRow3["ProjectUid"] = statusApproval.PROJ_UID;
				_projectUids.Add(statusApproval.PROJ_UID);
				if (dictionary.ContainsKey(statusApproval.RES_UID))
				{
					_rowUnits[statusApproval.ASSN_UID] = dictionary[statusApproval.RES_UID];
				}
				dataRow3["TaskUid"] = statusApproval.TASK_UID;
				dataRow3["Resource"] = statusApproval.RES_NAME;
				if (!statusApproval.IsASSN_PCT_WORK_COMPLETENull())
				{
					dataRow3["PercentComplete"] = statusApproval.ASSN_PCT_WORK_COMPLETE;
				}
				if (!statusApproval.IsASSN_REM_WORKNull())
				{
					dataRow3["RemainingWork"] = statusApproval.ASSN_REM_WORK;
				}
				dataRow3["Owner"] = ((!statusApproval.IsRES_NAME_OWNERNull()) ? statusApproval.RES_NAME_OWNER : statusApproval.RES_NAME);
				dataRow3["SentDate"] = statusApproval.ASSN_TRANS_SUBMIT_DATE;
				if (!statusApproval.IsASSN_START_DATENull())
				{
					dataRow3["Start"] = statusApproval.ASSN_START_DATE;
				}
				if (!statusApproval.IsASSN_FINISH_DATENull())
				{
					dataRow3["Finish"] = statusApproval.ASSN_FINISH_DATE;
				}
				dataRow3["Comment"] = ((!statusApproval.IsASSN_TRANS_COMMENTNull()) ? statusApproval.ASSN_TRANS_COMMENT : null);
				dataRow3["UpdateType"] = statusApproval.ASSN_TRANS_TYPE_ENUM;
				dataRow3["ParentUid"] = statusApproval.ASSN_TRANS_UID;
				if (statusApproval.ASSN_TRANS_TYPE_ENUM == 2 || statusApproval.ASSN_TRANS_TYPE_ENUM == 7)
				{
					if (statusApproval.ASSN_TRANS_TYPE_ENUM == 2)
					{
						object value = (dataRow3["PercentComplete"] = 0);
						dataRow3["Total"] = value;
						dataRow3["RemainingWork"] = statusApproval.ASSN_WORK;
					}
					if (!_ncChanges.ContainsKey(statusApproval.ASSN_UID))
					{
						_ncChanges[statusApproval.ASSN_UID] = new Dictionary<string, int>();
					}
					_ncChanges[statusApproval.ASSN_UID]["UpdateType"] = 1;
					dt.Rows.Add(dataRow3);
					continue;
				}
				if (!statusApproval.IsASSN_ACT_WORKNull())
				{
					dataRow3["Total"] = statusApproval.ASSN_ACT_WORK;
				}
				TimePhasedItem timePhasedItem = new TimePhasedItem();
				timePhasedItem.Row = dataRow3;
				if (dictionary2.ContainsKey(statusApproval.ASSN_UID))
				{
					foreach (DataRow item in dictionary2[statusApproval.ASSN_UID])
					{
						DateTime value2 = item.GetValue<DateTime>("WWORK_START");
						decimal num = System.Convert.ToDecimal(item.GetValue<double>("WWORK_VALUE"));
						if (!timePhasedItem.Hours.ContainsKey(value2))
						{
							timePhasedItem.Hours[value2] = new TimePhasedHours();
						}
						switch (item.GetValue<int>("WWORK_TYPE"))
						{
						case 1:
							timePhasedItem.Hours[value2].Actual += num;
							break;
						case 2:
							timePhasedItem.Hours[value2].Overtime += num;
							break;
						default:
							timePhasedItem.Hours[value2].Planned += num;
							break;
						}
						if (!actualDates.Contains(value2))
						{
							actualDates.Add(value2);
						}
					}
				}
				timephased[statusApproval.ASSN_UID] = timePhasedItem;
				if (!statusApproval.IsNull("TASK_HIERARCHY"))
				{
					dataRow3["TaskHierarchy"] = statusApproval["TASK_HIERARCHY"];
				}
				dt.Rows.Add(dataRow3);
			}
			DataTable dataTable3 = statusApprovalDataSet.Tables["MSP_WEB_WORKGROUP_FIELDS"];
			statusApprovalDataSet.Tables.Remove("MSP_WEB_WORKGROUP_FIELDS");
			dataTable3.Columns["ASSN_UID"].ColumnName = "RowUid";
			return dataTable3;
		}

		private object AddAllTimesheets(ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates)
		{
			TimeSheet timeSheet = new TimeSheet(base.Context);
			DateTime todaysDate = PlatformContextUtility.GetTodaysDate(base.Context);
			TimesheetListDataSet timesheetListDataSet = null;
			timesheetListDataSet = base.Context.Dal.Operational.Timesheet.ReadTimesheetsPendingApproval(base.Context.ResId, todaysDate.AddYears(-10), todaysDate.AddYears(10), new HashSet<Guid>(), dontFilter: true);
			Guid[] array = (from r in timesheetListDataSet.Timesheets.OfType<TimesheetListDataSet.TimesheetsRow>()
				select r.RES_UID).Distinct().ToArray();
			HashSet<Guid> hashSet = ((array.Length > 0) ? new Security(base.Context).FilterUserObjectListPermission(PSSecurityCategoryPermission.ApproveTimesheets, PSSecurityObjectType.Resource, array).ToSet() : new HashSet<Guid>());
			foreach (TimesheetListDataSet.TimesheetsRow timesheet in timesheetListDataSet.Timesheets)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["ApprovalType"] = ApprovalCenterTypes.Timesheet;
				object value = (dataRow["ParentUid"] = timesheet.TS_UID);
				dataRow["RowUid"] = value;
				if ((timesheet.RES_UID == base.Context.ResId && !timeSheet.HasApprovalAuthority(timesheet.RES_UID)) || !hashSet.Contains(timesheet.RES_UID))
				{
					CannotApproveItems.Add(timesheet.TS_UID, 0);
				}
				ApprovalItemTypes.Add(timesheet.TS_UID, 1);
				dataRow["Name"] = timesheet.TS_NAME;
				dataRow["Resource"] = timesheet.TS_CACHED_RES_NAME;
				if (!timesheet.IsNull("TS_ACTION_COMMENT"))
				{
					dataRow["Comment"] = timesheet["TS_ACTION_COMMENT"];
				}
				dataRow["Start"] = timesheet.WPRD_START_DATE;
				dataRow["Finish"] = timesheet.WPRD_FINISH_DATE;
				dataRow["Total"] = timesheet.TS_TOTAL_ACT_VALUE + timesheet.TS_TOTAL_ACT_OVT_VALUE + timesheet.TS_TOTAL_ACT_NON_BILLABLE_VALUE + timesheet.TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE;
				dataRow["ProjectUid"] = Guid.Empty;
				dataRow["TaskUid"] = Guid.Empty;
				TimesheetDataSet timesheetDataSet = timeSheet.ReadTimesheet(timesheet.TS_UID);
				if (timesheetDataSet != null)
				{
					TimePhasedItem timePhasedItem = new TimePhasedItem();
					timePhasedItem.Row = dataRow;
					foreach (TimesheetDataSet.ActualsRow actual in timesheetDataSet.Actuals)
					{
						if (!timePhasedItem.Hours.ContainsKey(actual.TS_ACT_START_DATE))
						{
							timePhasedItem.Hours[actual.TS_ACT_START_DATE] = new TimePhasedHours();
						}
						timePhasedItem.Hours[actual.TS_ACT_START_DATE].Actual += actual.TS_ACT_VALUE;
						timePhasedItem.Hours[actual.TS_ACT_START_DATE].Planned += actual.TS_ACT_PLAN_VALUE;
						timePhasedItem.Hours[actual.TS_ACT_START_DATE].Overtime += actual.TS_ACT_OVT_VALUE;
						timePhasedItem.Hours[actual.TS_ACT_START_DATE].NonBillable += actual.TS_ACT_NON_BILLABLE_VALUE;
						timePhasedItem.Hours[actual.TS_ACT_START_DATE].NonBillableOvertime += actual.TS_ACT_NON_BILLABLE_OVT_VALUE;
						if (!actualDates.Contains(actual.TS_ACT_START_DATE))
						{
							actualDates.Add(actual.TS_ACT_START_DATE);
						}
					}
					timephased[timesheet.TS_UID] = timePhasedItem;
				}
				if (timesheetDataSet.Actions.Rows.Count > 0)
				{
					dataRow["SentDate"] = (from dr in timesheetDataSet.Actions.Rows.OfType<TimesheetDataSet.ActionsRow>()
						where dr.TS_ACTION_ENUM == 0
						select dr.TS_ACTION_DATE).First();
				}
				dataRow["TaskHierarchy"] = string.Empty;
				dt.Rows.Add(dataRow);
			}
			return null;
		}

		private object AddAllAdminTime(ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates)
		{
			NonProjectTimesheetLinesDataSet nonProjectTimesheetLineByResUID = base.Context.Dal.Operational.Timesheet.GetNonProjectTimesheetLineByResUID(base.Context.ResId);
			if (nonProjectTimesheetLineByResUID != null)
			{
				foreach (NonProjectTimesheetLinesDataSet.NonProjectTimesheetLinesRow ntRow in nonProjectTimesheetLineByResUID.NonProjectTimesheetLines)
				{
					DataRow dataRow = dt.NewRow();
					dataRow["ApprovalType"] = ApprovalCenterTypes.AdminLine;
					dataRow["RowUid"] = ntRow.TS_LINE_UID;
					ApprovalItemTypes.Add(ntRow.TS_LINE_UID, 2);
					dataRow["ParentUid"] = ntRow.TS_UID;
					dataRow["Name"] = ntRow.Field<string>("TS_LINE_CACHED_ASSIGN_NAME");
					dataRow["Resource"] = ntRow.RES_NAME;
					dataRow["Comment"] = (ntRow.IsNull("TS_ACTION_COMMENT") ? string.Empty : ntRow.GetValue<string>("TS_ACTION_COMMENT"));
					dataRow["Start"] = ntRow.TS_ACT_START_DATE;
					dataRow["Finish"] = ntRow.TS_ACT_FINISH_DATE;
					object value = (dataRow["Total_A"] = ntRow.TS_ACT_VALUE);
					dataRow["Total"] = value;
					dataRow["ProjectUid"] = Guid.Empty;
					dataRow["TaskUid"] = Guid.Empty;
					dataRow["TaskHierarchy"] = (ntRow.IsTS_LINE_TASK_HIERARCHYNull() ? string.Empty : ntRow.TS_LINE_TASK_HIERARCHY);
					DataSet timesheetActualsByTSUID = base.Context.Dal.Operational.Timesheet.GetTimesheetActualsByTSUID(ntRow.TS_UID);
					if (timesheetActualsByTSUID != null && timesheetActualsByTSUID.Tables[0] != null)
					{
						var enumerable = from dr in timesheetActualsByTSUID.Tables[0].Rows.OfType<DataRow>()
							where (Guid)dr["TS_LINE_UID"] == ntRow.TS_LINE_UID
							select new
							{
								StartDate = (DateTime)dr["TS_ACT_START_DATE"],
								Hours = (decimal)dr["TS_ACT_VALUE"],
								Planned = (decimal)dr["TS_ACT_PLAN_VALUE"]
							};
						TimePhasedItem timePhasedItem = new TimePhasedItem();
						timePhasedItem.Row = dataRow;
						foreach (var item in enumerable)
						{
							if (!timePhasedItem.Hours.ContainsKey(item.StartDate))
							{
								timePhasedItem.Hours[item.StartDate] = new TimePhasedHours();
							}
							timePhasedItem.Hours[item.StartDate].Actual += item.Hours;
							timePhasedItem.Hours[item.StartDate].Planned += item.Planned;
							if (!actualDates.Contains(item.StartDate))
							{
								actualDates.Add(item.StartDate);
							}
						}
						timephased[ntRow.TS_LINE_UID] = timePhasedItem;
					}
					dt.Rows.Add(dataRow);
				}
			}
			return null;
		}

		protected object AddTimeSheetLineApprovals(ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates)
		{
			ReadOnlyServerSettings readOnlyServerSettings = GetReadOnlyServerSettings();
			if (!TimeSheet.IsTiedModeEnabled(readOnlyServerSettings) && TimeSheet.IsProjectManagerCoordinationRequired(readOnlyServerSettings))
			{
				AddStatusApprovalRowsForTimeSheetLines(dt, timephased, actualDates, TimesheetEnum.ProjectTimesheetLineQueryType.StatusManagerLineItems);
			}
			return null;
		}

		private ReadOnlyServerSettings GetReadOnlyServerSettings()
		{
			if (ServerSettingsOverride != null)
			{
				return new ReadOnlyServerSettings(ServerSettingsOverride);
			}
			return ServerSettings.GetReadOnlySettings(base.Context);
		}

		protected virtual void AddStatusApprovalRowsForTimeSheetLines(DataTable dt, Dictionary<Guid, TimePhasedItem> timephased, List<DateTime> actualDates, TimesheetEnum.ProjectTimesheetLineQueryType queryType)
		{
			ProjectTimesheetLinesDataSet projectTimesheetLinesDataSet = base.Context.Dal.Operational.Timesheet.ReadProjectTimesheetLines(base.Context.EncodedClaims, base.Context.ResId, LCID, Guid.Empty, (int)queryType);
			foreach (ProjectTimesheetLinesDataSet.ProjectTimesheetLinesRow projectTimesheetLine in projectTimesheetLinesDataSet.ProjectTimesheetLines)
			{
				DataRow dataRow = dt.NewRow();
				dataRow["ApprovalType"] = ApprovalCenterTypes.TimesheetLine;
				dataRow["RowUid"] = projectTimesheetLine.TS_LINE_UID;
				ApprovalItemTypes.Add(projectTimesheetLine.TS_LINE_UID, 3);
				dataRow["ParentUid"] = projectTimesheetLine.TS_UID;
				dataRow["Name"] = projectTimesheetLine.GetValue<string>("TASK_NAME");
				dataRow["ProjectName"] = projectTimesheetLine.PROJ_NAME;
				dataRow["Resource"] = projectTimesheetLine.RES_NAME;
				dataRow["ProjectUid"] = projectTimesheetLine.PROJ_UID;
				_projectUids.Add(projectTimesheetLine.PROJ_UID);
				dataRow["TaskUid"] = projectTimesheetLine.TASK_UID;
				dataRow["Comment"] = (projectTimesheetLine.IsNull("TS_ACTION_COMMENT") ? string.Empty : projectTimesheetLine.GetValue<string>("TS_ACTION_COMMENT"));
				dataRow["TaskHierarchy"] = (projectTimesheetLine.IsTS_LINE_TASK_HIERARCHYNull() ? string.Empty : projectTimesheetLine.TS_LINE_TASK_HIERARCHY);
				TimePhasedItem timePhasedItem = new TimePhasedItem();
				timePhasedItem.Row = dataRow;
				ProjectTimesheetLinesDataSet.ActualsRow[] actualsRows = projectTimesheetLine.GetActualsRows();
				if (actualsRows != null && actualsRows.Length > 0)
				{
					DateTime[] source = (from dr in actualsRows
						where dr.TS_ACT_PLAN_VALUE > 0m
						select dr.TS_ACT_START_DATE).ToArray();
					dataRow["Start"] = (source.Any() ? source.Min() : actualsRows.First().TS_ACT_START_DATE);
					dataRow["Finish"] = (source.Any() ? source.Max() : actualsRows.Last().TS_ACT_START_DATE);
					ProjectTimesheetLinesDataSet.ActualsRow[] array = actualsRows;
					foreach (ProjectTimesheetLinesDataSet.ActualsRow actualsRow in array)
					{
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE] = new TimePhasedHours();
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE].Actual = actualsRow.TS_ACT_VALUE;
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE].Planned = actualsRow.TS_ACT_PLAN_VALUE;
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE].Overtime = actualsRow.TS_ACT_OVT_VALUE;
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE].NonBillable = actualsRow.TS_ACT_NON_BILLABLE_VALUE;
						timePhasedItem.Hours[actualsRow.TS_ACT_START_DATE].NonBillableOvertime = actualsRow.TS_ACT_NON_BILLABLE_OVT_VALUE;
						if (!actualDates.Contains(actualsRow.TS_ACT_START_DATE))
						{
							actualDates.Add(actualsRow.TS_ACT_START_DATE);
						}
					}
					dataRow["Total"] = projectTimesheetLine.TS_LINE_ACT_SUM_VALUE;
					timephased[projectTimesheetLine.TS_LINE_UID] = timePhasedItem;
				}
				dt.Rows.Add(dataRow);
			}
		}

		private object TryLoad(LoadApprovalType method, ref DataTable dt, ref Dictionary<Guid, TimePhasedItem> timephased, ref List<DateTime> actualDates)
		{
			try
			{
				return method(ref dt, ref timephased, ref actualDates);
			}
			catch (Exception ex)
			{
				HasErrors = true;
				base.Context.Error.SendTraceTag(1664311918u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
				return null;
			}
		}

		public override DataSet Query()
		{
			Dictionary<Guid, TimePhasedItem> timephased = new Dictionary<Guid, TimePhasedItem>();
			List<DateTime> actualDates = new List<DateTime>();
			_timephasedFieldKeys = new List<string>();
			_projectUids = new HashSet<Guid>();
			_projectUids.Add(Guid.Empty);
			DataTable dt = new DataTable("ApprovalCenter");
			dt.Columns.Add("ApprovalType", typeof(short));
			dt.Columns.Add("RowUid", typeof(Guid));
			dt.Columns.Add("ParentUid", typeof(Guid));
			dt.Columns.Add("Name", typeof(string));
			dt.Columns.Add("ProjectName", typeof(string));
			dt.Columns.Add("UpdateType", typeof(int));
			dt.Columns.Add("Resource", typeof(string));
			dt.Columns.Add("Owner", typeof(string));
			dt.Columns.Add("Comment", typeof(string));
			dt.Columns.Add("SentDate", typeof(DateTime));
			dt.Columns.Add("Start", typeof(DateTime));
			dt.Columns.Add("Finish", typeof(DateTime));
			dt.Columns.Add("Total", typeof(double));
			dt.Columns.Add("PercentComplete", typeof(short));
			dt.Columns.Add("RemainingWork", typeof(double));
			dt.Columns.Add("ProjectUid", typeof(Guid));
			dt.Columns.Add("TaskUid", typeof(Guid));
			dt.Columns.Add("TaskHierarchy", typeof(string));
			dt.Columns.Add("Total_A", typeof(double));
			dt.Columns.Add("Total_P", typeof(double));
			dt.Columns.Add("Total_O", typeof(double));
			dt.Columns.Add("Total_N", typeof(double));
			dt.Columns.Add("Total_NO", typeof(double));
			DataTable dataTable = null;
			switch (_filter)
			{
			case TaskUpdatesFilterType.StatusUpdates:
				dataTable = (DataTable)TryLoad(AddAllStatusApprovals, ref dt, ref timephased, ref actualDates);
				break;
			case TaskUpdatesFilterType.Timesheets:
				TryLoad(AddAllTimesheets, ref dt, ref timephased, ref actualDates);
				break;
			case TaskUpdatesFilterType.TimesheetLines:
				TryLoad(AddTimeSheetLineApprovals, ref dt, ref timephased, ref actualDates);
				break;
			case TaskUpdatesFilterType.AdminTime:
				TryLoad(AddAllAdminTime, ref dt, ref timephased, ref actualDates);
				break;
			case TaskUpdatesFilterType.AllUpdates:
				dataTable = (DataTable)TryLoad(AddAllStatusApprovals, ref dt, ref timephased, ref actualDates);
				TryLoad(AddAllTimesheets, ref dt, ref timephased, ref actualDates);
				TryLoad(AddAllAdminTime, ref dt, ref timephased, ref actualDates);
				TryLoad(AddTimeSheetLineApprovals, ref dt, ref timephased, ref actualDates);
				break;
			}
			Dictionary<Guid, TimePhasedHours> dictionary = new Dictionary<Guid, TimePhasedHours>();
			foreach (KeyValuePair<Guid, TimePhasedItem> item in timephased)
			{
				dictionary[item.Key] = new TimePhasedHours();
			}
			if (actualDates.Any())
			{
				TextConverter textConverter = new TextConverter(base.Context);
				textConverter.Configuration.UtcOffsetTicks = _utcOffset.Ticks;
				_timephasedFieldKeys.Add("Total");
				actualDates.Sort();
				int count = actualDates.Count;
				for (int i = 0; i < count - 1; i++)
				{
					TimeSpan timeSpan = actualDates[i + 1] - actualDates[i];
					for (int j = 1; j < timeSpan.Days; j++)
					{
						actualDates.Add(actualDates[i].AddDays(j));
					}
				}
				actualDates.Sort();
				try
				{
					for (int k = 0; k < actualDates.Count; k++)
					{
						DateTime dateTime = actualDates[k];
						if (dateTime < FromDate)
						{
							continue;
						}
						if (dateTime > ToDate)
						{
							break;
						}
						string text = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
						if (TodayColPos < 0)
						{
							DateTime todaysDate = PlatformContextUtility.GetTodaysDate(base.Context);
							if (dateTime == todaysDate || (dateTime < todaysDate && (k >= actualDates.Count - 1 || actualDates[k + 1] > todaysDate)))
							{
								TodayColPos = k;
							}
						}
						string columnName = text + "_A";
						string columnName2 = text + "_P";
						string columnName3 = text + "_O";
						string columnName4 = text + "_N";
						string columnName5 = text + "_NO";
						dt.Columns.Add(columnName, typeof(decimal));
						dt.Columns.Add(columnName2, typeof(decimal));
						dt.Columns.Add(columnName3, typeof(decimal));
						dt.Columns.Add(columnName4, typeof(decimal));
						dt.Columns.Add(columnName5, typeof(decimal));
						foreach (KeyValuePair<Guid, TimePhasedItem> item2 in timephased)
						{
							TimePhasedItem value = item2.Value;
							if (value.Hours.ContainsKey(dateTime))
							{
								TimePhasedHours timePhasedHours = value.Hours[dateTime];
								value.Row[columnName] = timePhasedHours.Actual;
								value.Row[columnName2] = timePhasedHours.Planned;
								value.Row[columnName3] = timePhasedHours.Overtime;
								value.Row[columnName4] = timePhasedHours.NonBillable;
								value.Row[columnName5] = timePhasedHours.NonBillableOvertime;
								TimePhasedHours timePhasedHours2 = dictionary[item2.Key];
								timePhasedHours2.Add(timePhasedHours);
							}
						}
						_timephasedFieldKeys.Add(text);
					}
				}
				catch (Exception)
				{
					_timephasedFieldKeys.Clear();
				}
			}
			BuildTimephasedColumns();
			ApplyCalculatedTimephasedTotalsToRow(timephased, dictionary);
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dt);
			if (dataTable != null)
			{
				ConversionTypeManager.ConvertCustomFieldCosts(dataTable, toInternal: false);
				dataSet.Tables.Add(dataTable);
			}
			return dataSet;
		}

		private void BuildTimephasedColumns()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Expected O, but got Unknown
			_timephasedColumns = new List<PivotedGridColumn>();
			foreach (string timephasedFieldKey in _timephasedFieldKeys)
			{
				string name = timephasedFieldKey;
				if (timephasedFieldKey.Equals("Total", StringComparison.OrdinalIgnoreCase))
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(base.Context.LCID);
					name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_TOTAL_COLUMN_CAPTION", cultureInfo);
					if (TodayColPos > 0)
					{
						TodayColPos += 2;
					}
				}
				ICollection<PivotedGridColumn> timephasedColumns = _timephasedColumns;
				PivotedGridColumn val = new PivotedGridColumn();
				((BaseGridColumn)val).ColumnKey = timephasedFieldKey;
				((BaseGridColumn)val).Name = name;
				((BaseGridColumn)val).FieldKeys = new string[5]
				{
					timephasedFieldKey + "_A",
					timephasedFieldKey + "_P",
					timephasedFieldKey + "_O",
					timephasedFieldKey + "_N",
					timephasedFieldKey + "_NO"
				};
				((BaseGridColumn)val).Width = 100;
				timephasedColumns.Add(val);
			}
		}

		private static void ApplyCalculatedTimephasedTotalsToRow(Dictionary<Guid, TimePhasedItem> timePhasedData, Dictionary<Guid, TimePhasedHours> approvalsRowToRowTotal)
		{
			foreach (KeyValuePair<Guid, TimePhasedItem> timePhasedDatum in timePhasedData)
			{
				DataRow row = timePhasedDatum.Value.Row;
				TimePhasedHours timePhasedHours = approvalsRowToRowTotal[timePhasedDatum.Key];
				row["Total_A"] = timePhasedHours.Actual;
				row["Total_O"] = timePhasedHours.Overtime;
				row["Total_P"] = timePhasedHours.Planned;
				row["Total_N"] = timePhasedHours.NonBillable;
				row["Total_NO"] = timePhasedHours.NonBillableOvertime;
			}
		}
	}

	internal class StatusApprovalPreviewPropertyGroup : ViewPropertyGroup
	{
		private IDictionary<string, FieldEditType> _fieldEditInfo;

		private int _tableType;

		[PWAProperty(PersistenceType.Never)]
		public IDictionary<string, FieldEditType> FieldEditInfo
		{
			get
			{
				return _fieldEditInfo;
			}
			set
			{
				_fieldEditInfo = value;
			}
		}

		[PWAProperty(PersistenceType.Never)]
		public int TableType
		{
			get
			{
				return _tableType;
			}
			set
			{
				_tableType = value;
			}
		}
	}

	internal class StatusApprovalsPreviewQueryInfo : Project.ProjectQueryInfo
	{
		private Statusing _statusingBusinessObject;

		private bool _includeSummaryTasks;

		private Guid _viewUid;

		private Filter _viewFilter;

		private List<Guid> _acceptedAssignmentUids;

		private IEnumerable<FieldDataElement> _fields;

		private Dictionary<string, FieldDataElement> _fieldsDictionary;

		private IDictionary<ImportantColumn, string> _importantColumnMap;

		private DateTime _earliestStartDate = DateTime.MaxValue;

		private DateTime _latestFinishDate = DateTime.MinValue;

		public Guid ProjectUid { get; private set; }

		public List<Guid> AcceptedTaskUids { get; set; }

		public override string Name => "MSP_TASKS";

		public override string CustomFieldTableName => "MSP_WEB_WORKGROUP_FIELDS";

		public override bool HierarchyEnabled => true;

		public override bool GanttEnabled => true;

		public override GanttSourceType GanttSource => GanttSourceType.Task;

		public override bool LinksEnabled => true;

		public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "TASK_ID" });

		protected override IEnumerable<string> TableNames => new List<string>(new string[1] { "MSP_TASKS" });

		public override IEnumerable<FieldDataElement> Fields
		{
			get
			{
				if (_fields == null)
				{
					Dictionary<string, FieldDataElement> dictionary = new Dictionary<string, FieldDataElement>();
					AddField("TASK_UID", isLocalized: false, ConversionType.Guid, dictionary);
					AddField("PROJ_UID", isLocalized: false, ConversionType.Guid, dictionary);
					AddField("TASK_NAME", isLocalized: true, ConversionType.String, dictionary);
					AddField("TASK_PARENT_UID", isLocalized: false, ConversionType.Guid, dictionary);
					AddField("TASK_IS_MILESTONE", isLocalized: false, ConversionType.YesNo, dictionary);
					AddField("TASK_IS_MANUAL", isLocalized: false, ConversionType.TaskMode, dictionary);
					AddField("TASK_IS_SUMMARY", isLocalized: false, ConversionType.YesNo, dictionary);
					AddField("TASK_START_DATE", isLocalized: true, ConversionType.StartDate, dictionary);
					AddField(PreviousName("TASK_START_DATE"), isLocalized: true, ConversionType.StartDate, dictionary);
					AddField("TASK_FINISH_DATE", isLocalized: true, ConversionType.FinishDate, dictionary);
					AddField(PreviousName("TASK_FINISH_DATE"), isLocalized: true, ConversionType.FinishDate, dictionary);
					AddField("TASK_PCT_COMP", isLocalized: true, ConversionType.Percent, dictionary);
					AddField(PreviousName("TASK_PCT_COMP"), isLocalized: true, ConversionType.Percent, dictionary);
					AddField("TASK_DUR", isLocalized: true, ConversionType.Duration, dictionary);
					AddField(PreviousName("TASK_DUR"), isLocalized: true, ConversionType.Duration, dictionary);
					AddField("TASK_COMPLETE_THROUGH", isLocalized: true, ConversionType.Date, dictionary);
					AddField(PreviousName("TASK_COMPLETE_THROUGH"), isLocalized: true, ConversionType.Date, dictionary);
					AddField("TSpRowColor", isLocalized: false, ConversionType.Number, dictionary);
					foreach (Filter.FieldBase field in _viewFilter.Fields)
					{
						Filter.CustomField customField = field as Filter.CustomField;
						bool flag = customField != null;
						if ((flag || field.TableName == "Task") && (flag || !dictionary.ContainsKey(field.FieldName)))
						{
							FieldDataElement fieldDataElement = new FieldDataElement(Name, field.FieldName, sendLocalized: true, null);
							if (flag)
							{
								fieldDataElement.IsCustomField = true;
							}
							else
							{
								fieldDataElement.ConversionType = GetConversionType(field.FieldName);
							}
							dictionary[field.FieldName] = fieldDataElement;
						}
					}
					_fields = dictionary.Values;
					_fieldsDictionary = dictionary;
				}
				return _fields;
			}
		}

		public override IDictionary<ImportantColumn, string> ImportantColumnNames
		{
			get
			{
				if (_importantColumnMap == null)
				{
					_importantColumnMap = new Dictionary<ImportantColumn, string>
					{
						{
							ImportantColumn.Key,
							"TASK_UID"
						},
						{
							ImportantColumn.OutlineText,
							"TASK_NAME"
						},
						{
							ImportantColumn.ParentKey,
							"TASK_PARENT_UID"
						},
						{
							ImportantColumn.Start,
							"TASK_START_DATE"
						},
						{
							ImportantColumn.Finish,
							"TASK_FINISH_DATE"
						},
						{
							ImportantColumn.OutlineLevel,
							"TASK_OUTLINE_LEVEL"
						},
						{
							ImportantColumn.Predecessors,
							"PREDS"
						}
					};
				}
				return _importantColumnMap;
			}
		}

		public override bool ManualFieldsEnabled => true;

		public bool AnyAcceptedAssignments
		{
			get
			{
				if (_acceptedAssignmentUids != null)
				{
					return _acceptedAssignmentUids.Count > 0;
				}
				return false;
			}
		}

		public override string SQLName
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override IList<FieldDataElement> RequiredFields => new List<FieldDataElement>();

		protected override FilterDal.SelectQuery[] QueryTemplates
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override Dictionary<string, string> TableNamesMap
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override FilterDal.JoinClause[] Joins
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		protected override Guid? FilterCategoryPermission
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public override IEnumerable<Guid> ProjectTableQueryUids => base.ProjectUids;

		public StatusApprovalsPreviewQueryInfo(Guid projectUid, List<Guid> assignmentUids, IPlatformContext context, Statusing statusingBusinessObject, Filter viewFilter, bool includeSummaryTasks, TimeSpan utcOffset)
			: base(new Guid[1] { projectUid }, context, DataStoreEnum.PublishedStore, null, viewFilter, Guid.Empty, utcOffset)
		{
			_statusingBusinessObject = statusingBusinessObject;
			_acceptedAssignmentUids = assignmentUids;
			_viewUid = viewFilter.FilterViewUID.Value;
			_viewFilter = viewFilter;
			_includeSummaryTasks = includeSummaryTasks;
			ProjectUid = projectUid;
		}

		public override ConversionType GetConversionType(string fieldName)
		{
			ConversionType? conversionType = ConversionTypeManager.GetConversionType(base.Context, fieldName, ViewConstants.ViewType.PROJECT);
			if (!conversionType.HasValue)
			{
				return ConversionType.String;
			}
			return conversionType.Value;
		}

		public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
		{
			return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(new Guid[1] { ProjectUid }, mdPropUids);
		}

		private void AddField(string fieldName, bool isLocalized, ConversionType? conversionType, Dictionary<string, FieldDataElement> fields)
		{
			if (!fields.ContainsKey(fieldName))
			{
				fields.Add(fieldName, new FieldDataElement(Name, fieldName, isLocalized, conversionType));
			}
		}

		public override DataSet Query()
		{
			if (AnyAcceptedAssignments)
			{
				StatusApprovalDataSet statusApprovalDataSet = _statusingBusinessObject.ReadAllStatusApprovalsCore(base.Context.ResId, ProjectUid, (TaskManagement.StatusApprovalType)(-1), includeTasks: false, 65535);
				(from dr in statusApprovalDataSet.StatusApprovals.Rows.OfType<StatusApprovalDataSet.StatusApprovalsRow>()
					where _acceptedAssignmentUids.Contains(dr.ASSN_UID)
					select dr).Apply(delegate(StatusApprovalDataSet.StatusApprovalsRow dr)
				{
					dr.ASSN_TRANS_ACTION_ENUM = 1;
				});
				StatusApprovalDataSet statusApprovalDataSet2 = base.Context.Dal.Operational.Statusing.ReadStatusApprovalHistoryTyped(ProjectUid, Guid.Empty, 2, 2, manager_only: false, null, null, base.Context.LCID);
				if (statusApprovalDataSet2 != null && statusApprovalDataSet2.StatusApprovals.Rows.Count > 0)
				{
					statusApprovalDataSet2.StatusApprovals.Rows.OfType<StatusApprovalDataSet.StatusApprovalsRow>().Apply(delegate(StatusApprovalDataSet.StatusApprovalsRow dr)
					{
						dr.ASSN_TRANS_ACTION_ENUM = 1;
					});
					statusApprovalDataSet.StatusApprovals.Constraints.Clear();
					statusApprovalDataSet.Merge(statusApprovalDataSet2, preserveChanges: true, MissingSchemaAction.Ignore);
				}
				AcceptedTaskUids = (from dr in statusApprovalDataSet.StatusApprovals.Rows.OfType<StatusApprovalDataSet.StatusApprovalsRow>()
					where _acceptedAssignmentUids.Contains(dr.ASSN_UID)
					select dr.TASK_UID).ToList();
				DataSet dataSet = _statusingBusinessObject.PreviewStatusApprovalsCore(ProjectUid, statusApprovalDataSet, _viewUid, _includeSummaryTasks, RequiredFieldsForGantt);
				SetInvalidDatesToDbNull(dataSet);
				SetEarliestAndLatestDates(dataSet);
				return dataSet;
			}
			return null;
		}

		private static void SetInvalidDatesToDbNull(DataSet resultDataSet)
		{
			List<DataColumn> list = (from dc in resultDataSet.Tables["MSP_TASKS"].Columns.OfType<DataColumn>()
				where dc.DataType == typeof(DateTime)
				select dc).ToList();
			foreach (DataRow row in resultDataSet.Tables["MSP_TASKS"].Rows)
			{
				foreach (DataColumn item in list)
				{
					string columnName = item.ColumnName;
					if (row[columnName] != DBNull.Value && (DateTime)row[columnName] == DateTime.MinValue)
					{
						row[columnName] = DBNull.Value;
					}
				}
			}
		}

		public override DateTime[] GetEarliestAndLatestDates()
		{
			return new DateTime[2] { _earliestStartDate, _latestFinishDate };
		}

		private void SetEarliestAndLatestDates(DataSet unconvertedResultDataSet)
		{
			unconvertedResultDataSet.Tables["MSP_TASKS"].Rows.OfType<DataRow>().Apply(delegate(DataRow dr)
			{
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				if (!dr.IsNull("TASK_START_DATE"))
				{
					if (dr.Field<object>("TASK_START_DATE") is AbsDateTime)
					{
						AbsDateTime val = dr.Field<AbsDateTime>("TASK_START_DATE");
						dr["TASK_START_DATE"] = ((AbsDateTime)(ref val)).ToDateTime();
					}
					_earliestStartDate = ((dr.Field<DateTime>("TASK_START_DATE") < _earliestStartDate) ? dr.Field<DateTime>("TASK_START_DATE") : _earliestStartDate);
				}
				if (!dr.IsNull("TASK_FINISH_DATE"))
				{
					if (dr.Field<object>("TASK_FINISH_DATE") is AbsDateTime)
					{
						AbsDateTime val2 = dr.Field<AbsDateTime>("TASK_FINISH_DATE");
						dr["TASK_FINISH_DATE"] = ((AbsDateTime)(ref val2)).ToDateTime();
					}
					_latestFinishDate = ((dr.Field<DateTime>("TASK_FINISH_DATE") > _latestFinishDate) ? dr.Field<DateTime>("TASK_FINISH_DATE") : _latestFinishDate);
				}
				_earliestStartDate = (dr.IsNull(PreviousName("TASK_START_DATE")) ? _earliestStartDate : ((dr.Field<DateTime>(PreviousName("TASK_START_DATE")) < _earliestStartDate) ? dr.Field<DateTime>(PreviousName("TASK_START_DATE")) : _earliestStartDate));
				_latestFinishDate = (dr.IsNull(PreviousName("TASK_FINISH_DATE")) ? _latestFinishDate : ((dr.Field<DateTime>(PreviousName("TASK_FINISH_DATE")) > _latestFinishDate) ? dr.Field<DateTime>(PreviousName("TASK_FINISH_DATE")) : _latestFinishDate));
			});
		}

		protected override DataSet InstantiateDataSet()
		{
			throw new NotImplementedException();
		}
	}

	private enum UPDATE_TYPE
	{
		SETASSIGNMENTWORKDATA,
		UPDATESTATUS
	}

	internal class StatusingTimephasedPeriod
	{
		public string ColumnName { get; private set; }

		public string LocalizedName { get; private set; }

		public DateTime StartDate { get; private set; }

		public DateTime FinishDate { get; private set; }

		public bool IsOpen { get; private set; }

		public StatusingTimephasedPeriod(string ColumnName, string LocalizedName, DateTime StartDate, DateTime FinishDate, bool IsOpen)
		{
			this.ColumnName = ColumnName;
			this.LocalizedName = LocalizedName;
			this.StartDate = StartDate;
			this.FinishDate = FinishDate;
			this.IsOpen = IsOpen;
		}
	}

	[DataContract]
	internal class DelegateUpdate
	{
		[DataMember]
		public Guid ProjUid { get; set; }

		[DataMember]
		public Guid ResUid { get; set; }

		[DataMember]
		public string TaskName { get; set; }

		[DataMember]
		public string ResName { get; set; }

		[DataMember]
		public string ProjName { get; set; }

		[DataMember]
		public DateTime StartDate { get; set; }

		[DataMember]
		public DateTime FinishDate { get; set; }
	}

	private const string generalErrorType = "Statusing";

	private const string acceptRejectGridColumnName = "WTRANS_ACTION";

	private const string timephasedDataGridTableName = "MSP_WEB_WORK";

	private const string changedFieldsGridTableName = "MSP_CHANGE_DATA";

	private const string customFieldsSchemaGridTableName = "MSP_WEB_WORKGROUP_SCHEMA";

	private const string customFieldsGridTableName = "MSP_WEB_WORKGROUP_FIELDS";

	private const string deletedTaskColumnName = "WASSN_REMOVED_BY_RES";

	private const string deletedTaskGridColumnName = "WASSN_DELETED_IN_PROJ";

	private const string newTaskGridColumnName = "TNewTaskIndic";

	private const string managerColumnName = "RES_NAME_MANAGER";

	private const string managerGridColumnName = "TLeadName";

	private const int maxOutlineDepth = 65535;

	private const string submitterColumnName = "RES_NAME_SUBMITTER";

	private const string c_taskPreviousTableName = "TaskPrevious";

	internal const string TimephasedPrefix = "TPD_";

	internal const string TimephasedWorkPrefix = "TPD_WORK_";

	internal const string TimephasedActualWorkPrefix = "TPD_ACT_WORK_";

	internal const string TimephasedActualOvertimeWorkPrefix = "TPD_ACT_OVT_WORK_";

	internal const string TimephasedWeekPeriod = "WP_";

	internal const string TimephasedDayPeriod = "DP_";

	internal const string TimephasedTotalWorkPrefix = "TPD_TOTAL_WORK_";

	internal const string TimephasedTotalActualPrefix = "TPD_TOTAL_ACTUAL_";

	internal const string TimephasedTotalOvertimePrefix = "TPD_TOTAL_OVERTIME_";

	private const string sCompletedFilter = "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>ASSN_PCT_WORK_COMPLETE</Field><Operator>GreaterThanOrEqual</Operator><Operand>100</Operand></FieldComparison></Filter>";

	private const string sIncompleteFilter = "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>ASSN_PCT_WORK_COMPLETE</Field><Operator>LessThan</Operator><Operand>100</Operand></FieldComparison></Filter>";

	private const string sNewlyAssignedFilter = "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>WASSN_IS_NEW_ASSN</Field><Operator>Equals</Operator><Operand>true</Operand></FieldComparison></Filter>";

	private Security _securityWorkerObject;

	private static readonly HashSet<string> PreviousFieldNames = new HashSet<string> { "TASK_SCHED_START_PREVIOUS", "TASK_SCHED_FINISH_PREVIOUS", "TASK_PCT_COMP_PREVIOUS", "TASK_DUR_PREVIOUS", "TASK_COMPLETE_THROUGH_PREVIOUS" };

	private static readonly Guid TaskEntityTypeGuid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);

	private static readonly Guid EnterpriseResourceEntityTypeGuid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	private static XmlSchema UpdateChangeListSchema;

	private static XmlSchema setAssignmentWorkDataSchema;

	private string sOverdueFilter => string.Format(CultureInfo.InvariantCulture, "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><LogicalOperator Type=\"And\"><FieldComparison><Field>ASSN_PCT_WORK_COMPLETE</Field><Operator>LessThan</Operator><Operand>100</Operand></FieldComparison><FieldComparison><Field>ASSN_FINISH_DATE</Field><Operator>LessThan</Operator><Operand>{0}</Operand></FieldComparison></LogicalOperator></Filter>", new object[2]
	{
		JsonUtility.SerializeDateTime(PlatformContextUtility.GetTodaysDate(_context)),
		CultureInfo.InvariantCulture
	});

	public void DeleteStatusingInformationForProject(Guid[] projectID, DateTime minDate, DateTime maxDate)
	{
		try
		{
			if (projectID == null)
			{
				_context.Error.AddGeneralErrorTag(896362548u, ULSCat.msoulscat_PS_ProjectStatus, "Project ID list is null.", PSErrorID.ProjectIDInvalid, null);
			}
			else
			{
				DeleteStatusingInformationForProject(_context, projectID, deleteSaved: false, deleteTransactions: true, minDate, maxDate);
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153463u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public StatusApprovalDataSet ReadStatusApprovalsSubmitted(bool includeTasks)
	{
		try
		{
			Guid resId = _context.ResId;
			return ReadAllStatusApprovalsCore(resId, Guid.Empty, (TaskManagement.StatusApprovalType)(-1), includeTasks, 65535);
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153464u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public string ReadStatusApprovalHistoryForGridJson(JsGridSerializerArguments gridSerializerArgs, string filter, string fromDate, string toDate)
	{
		for (int i = 0; i < gridSerializerArgs.SortColumnNames.Length; i++)
		{
			if (gridSerializerArgs.SortColumnNames[i].Equals("ASSN_TRANS_SUBMIT_DATE", StringComparison.OrdinalIgnoreCase))
			{
				gridSerializerArgs.SortColumnNames[i] = "ASSN_TRANS_UPDATE_DATE";
			}
		}
		TimeSpan timeSpan = TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks);
		DateTime? fromDate2 = JsonUtility.DeserializeDateTime(fromDate);
		DateTime? toDate2 = JsonUtility.DeserializeDateTime(toDate);
		if (!fromDate2.HasValue || !toDate2.HasValue)
		{
			toDate2 = DateTime.UtcNow;
			fromDate2 = toDate2.Value.AddMonths(-2);
		}
		else
		{
			fromDate2 = fromDate2.Value.Date - timeSpan;
			toDate2 = toDate2.Value.Date - timeSpan;
		}
		StatusApprovalsHistoryQueryInfo statusApprovalsHistoryQueryInfo = new StatusApprovalsHistoryQueryInfo(_context, this, fromDate2, toDate2, timeSpan);
		gridSerializerArgs.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		gridSerializerArgs.PagingInfo = null;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(statusApprovalsHistoryQueryInfo, null, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = statusApprovalsHistoryQueryInfo.GridColumns;
		serializer.AdditionalParams["FromDateSerialized"] = JsonUtility.SerializeDateTime(fromDate2.Value + timeSpan);
		serializer.AdditionalParams["ToDateSerialized"] = JsonUtility.SerializeDateTime(toDate2.Value + timeSpan);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Configuration.UtcOffsetTicks = timeSpan.Ticks;
		serializer.AdditionalParams["FromDate"] = textConverter.Date.ToString(fromDate2.Value + timeSpan, DateFormatType.ShortDate);
		serializer.AdditionalParams["ToDate"] = textConverter.Date.ToString(toDate2.Value + timeSpan, DateFormatType.ShortDate);
		if (TimeSheet.CanResourceAcceptTimesheets(_context, _context.ResId))
		{
			serializer.AdditionalParams["CanAcceptTimesheet"] = true;
		}
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public string ReadStatusApprovalsForProjectForGridJson(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate)
	{
		return ReadStatusApprovalsForProjectForGridJson2(gridSerializerArgs, fromDate, toDate, 5, 2, 0);
	}

	public string ReadStatusApprovalsForProjectForGridJson2(JsGridSerializerArguments gridSerializerArgs, string fromDate, string toDate, int durationFormat, int workFormat, int filter)
	{
		TimeSpan utcOffset = TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks);
		DateTime? dateTime = JsonUtility.DeserializeDateTime(fromDate);
		DateTime? dateTime2 = JsonUtility.DeserializeDateTime(toDate);
		if (!dateTime.HasValue || !dateTime2.HasValue)
		{
			DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
			dateTime = todaysDate.AddMonths(-2);
			dateTime2 = todaysDate.AddMonths(1);
		}
		StatusApprovalsQueryInfo statusApprovalsQueryInfo = new StatusApprovalsQueryInfo(_context, this, dateTime.Value, dateTime2.Value, gridSerializerArgs.ShowTimeWithDates, durationFormat, workFormat, filter, utcOffset);
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(null, viewPropertyGroup, new Admin(_context), "ApprovalCenterJSGridControl");
		gridSerializerArgs.GroupSchemeUid = Microsoft.Office.Project.Server.Library.Admin.GenericGroupSchemeUid;
		gridSerializerArgs.GanttSchemeUid = new Guid("0000778e-e4d6-41ca-a604-2650686a8df2");
		gridSerializerArgs.SerializeStyles = true;
		gridSerializerArgs.PagingInfo = null;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(statusApprovalsQueryInfo, viewPropertyGroup, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = statusApprovalsQueryInfo.GridColumns;
		if (statusApprovalsQueryInfo.TimephasedColumns.Count > 0)
		{
			serializer.EnablePivotedGridPane((IEnumerable<PivotedGridColumn>)statusApprovalsQueryInfo.TimephasedColumns);
		}
		serializer.AdditionalParams["NcChanges"] = statusApprovalsQueryInfo.NcChanges;
		serializer.AdditionalParams["HasErrors"] = statusApprovalsQueryInfo.HasErrors;
		if (statusApprovalsQueryInfo.TodayColPos > 0)
		{
			serializer.AdditionalParams["TodayColPos"] = statusApprovalsQueryInfo.TodayColPos;
		}
		serializer.AdditionalParams["PropertyManager"] = propertyManager;
		serializer.AdditionalParams["CannotApproveItems"] = statusApprovalsQueryInfo.CannotApproveItems;
		serializer.AdditionalParams["ApprovalItemTypes"] = statusApprovalsQueryInfo.ApprovalItemTypes;
		if (TimeSheet.CanResourceAcceptTimesheets(_context, _context.ResId))
		{
			serializer.AdditionalParams["CanAcceptTimesheet"] = true;
		}
		DataSet resourceTimesheetMgr = new TimeSheet(_context).GetResourceTimesheetMgr(_context.ResId);
		if (resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] != DBNull.Value)
		{
			if ((Guid)resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"] == _context.ResId)
			{
				serializer.AdditionalParams["TsManagerUid"] = Guid.Empty;
				serializer.AdditionalParams["TsManagerName"] = string.Empty;
			}
			else
			{
				serializer.AdditionalParams["TsManagerUid"] = (Guid)resourceTimesheetMgr.Tables[0].Rows[0]["RES_TIMESHEET_MGR_UID"];
				serializer.AdditionalParams["TsManagerName"] = (string)resourceTimesheetMgr.Tables[0].Rows[0]["TimesheetManagerName"];
			}
		}
		serializer.AdditionalParams["FromDateSerialized"] = JsonUtility.SerializeDateTime(dateTime.Value);
		serializer.AdditionalParams["ToDateSerialized"] = JsonUtility.SerializeDateTime(dateTime2.Value);
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Configuration.UtcOffsetTicks = utcOffset.Ticks;
		serializer.AdditionalParams["FromDate"] = textConverter.Date.ToString(dateTime.Value, DateFormatType.ShortDate);
		serializer.AdditionalParams["ToDate"] = textConverter.Date.ToString(dateTime2.Value, DateFormatType.ShortDate);
		serializer.AdditionalParams["AllowManageRules"] = _context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.ManageRules];
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public bool CheckSubmittedStatusApprovals(Guid projectUid, out int submittedCount, out int processingCount)
	{
		try
		{
			submittedCount = 0;
			processingCount = 0;
			if (_context.Security.AccessCheckGlobal(PSSecurityGlobalPermission.ViewApprovals) && _context.Security.AccessCheckProject(PSSecurityCategoryPermission.OpenProject, projectUid))
			{
				_context.Dal.Operational.Statusing.CheckSubmittedStatusApprovals(projectUid, _context.ResId, out submittedCount, out processingCount);
			}
			else
			{
				_context.Error.AddGeneralErrorTag(655508u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
			}
			return true;
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153507u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public StatusApprovalTransactionDetailsDataSet ReadTransactionDetails(Guid updateID)
	{
		try
		{
			StatusApprovalTransactionDetailsDataSet statusApprovalTransactionDetailsDataSet = new StatusApprovalTransactionDetailsDataSet();
			StatusApprovalTransactionDetailsDataSet.StatusApprovalTransactionDetailsDataTable statusApprovalTransactionDetails = statusApprovalTransactionDetailsDataSet.StatusApprovalTransactionDetails;
			ULS.ShipAssertTag(926365034u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalTransactionDetails != null);
			StatusTransactionDataSet statusTransactionDataSet = StatusApprovalMessageHandler.ReadTransaction(_context, updateID);
			Guid guid = Guid.Empty;
			if (statusTransactionDataSet != null && statusTransactionDataSet.StatusTransactions.Count > 0)
			{
				guid = statusTransactionDataSet.StatusTransactions[0].PROJ_UID;
			}
			if (guid != Guid.Empty)
			{
				if (_context.Security.AccessCheckProject(PSSecurityCategoryPermission.OpenProject, guid))
				{
					FillStatusApprovalDetails(statusTransactionDataSet, statusApprovalTransactionDetails);
				}
				else
				{
					_context.Error.AddGeneralErrorTag(655510u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
				}
			}
			return statusApprovalTransactionDetailsDataSet;
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153509u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public StatusApprovalTransactionDetailsDataSet ReadStatusApprovalDetails(Guid assignmentID)
	{
		try
		{
			StatusApprovalTransactionDetailsDataSet statusApprovalTransactionDetailsDataSet = new StatusApprovalTransactionDetailsDataSet();
			StatusApprovalTransactionDetailsDataSet.StatusApprovalTransactionDetailsDataTable statusApprovalTransactionDetails = statusApprovalTransactionDetailsDataSet.StatusApprovalTransactionDetails;
			ULS.ShipAssertTag(926365036u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalTransactionDetails != null);
			StatusTransactionDataSet statusTransactionDataSet = StatusApprovalMessageHandler.ReadTransactions(_context, new Guid[1] { assignmentID }, StatusTransactionState.Submitted);
			if (statusTransactionDataSet == null || statusTransactionDataSet.StatusTransactions == null || 0 >= statusTransactionDataSet.StatusTransactions.Count)
			{
				_context.Error.AddGeneralErrorTag(913780844u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.AssignmentNotFound.ToString(), PSErrorID.AssignmentNotFound);
				return statusApprovalTransactionDetailsDataSet;
			}
			Guid guid = Guid.Empty;
			if (statusTransactionDataSet != null && statusTransactionDataSet.StatusTransactions.Count > 0)
			{
				guid = statusTransactionDataSet.StatusTransactions[0].PROJ_UID;
			}
			if (guid != Guid.Empty)
			{
				if (_context.Security.AccessCheckProject(PSSecurityCategoryPermission.OpenProject, guid))
				{
					FillStatusApprovalDetails(statusTransactionDataSet, statusApprovalTransactionDetails);
				}
				else
				{
					_context.Error.AddGeneralErrorTag(655511u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
				}
			}
			return statusApprovalTransactionDetailsDataSet;
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153510u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public bool RequestProgressInformation(Guid[] assignmentID, string message)
	{
		try
		{
			Guid resId = _context.ResId;
			StatusProgressRequestDataSet statusProgressRequestDataSet = _context.Dal.Operational.Statusing.ReadStatusProgressRequest(resId, PSDBUtility.GuidArrayToCommaDelimitedString((assignmentID == null) ? new Guid[0] : assignmentID));
			if (statusProgressRequestDataSet != null && statusProgressRequestDataSet.Assignments.Count > 0)
			{
				if (statusProgressRequestDataSet.Manager.Count != 1)
				{
					_context.Error.AddGeneralErrorTag(880424816u, ULSCat.msoulscat_PS_ProjectStatus, "Cound not read manager information.", PSErrorID.StatusingInternalError);
					return false;
				}
				Notifications notifications = new Notifications(_context);
				string rES_NAME = statusProgressRequestDataSet.Manager[0].RES_NAME;
				ManagerRequestsTaskUpdateNotificationData managerRequestsTaskUpdateNotificationData = null;
				Guid guid = Guid.Empty;
				string text = null;
				for (int i = 0; i < statusProgressRequestDataSet.Assignments.Count; i++)
				{
					StatusProgressRequestDataSet.AssignmentsRow assignmentsRow = statusProgressRequestDataSet.Assignments[i];
					if (guid != assignmentsRow.RES_UID)
					{
						if (managerRequestsTaskUpdateNotificationData != null)
						{
							notifications.SendNotification(managerRequestsTaskUpdateNotificationData, applySubscriptionMatching: true);
						}
						guid = assignmentsRow.RES_UID;
						text = assignmentsRow.RES_NAME;
						managerRequestsTaskUpdateNotificationData = new ManagerRequestsTaskUpdateNotificationData(_context, null, resId, rES_NAME, guid, text, message);
					}
					managerRequestsTaskUpdateNotificationData.AddTask(assignmentsRow.PROJ_UID, assignmentsRow.PROJ_NAME, assignmentsRow.TASK_UID, assignmentsRow.TASK_NAME, assignmentsRow.ASSN_START_DATE, assignmentsRow.ASSN_FINISH_DATE, (double)assignmentsRow.ASSN_WORK / 60000.0, (double)assignmentsRow.ASSN_REM_WORK / 60000.0);
				}
				if (managerRequestsTaskUpdateNotificationData != null)
				{
					notifications.SendNotification(managerRequestsTaskUpdateNotificationData, applySubscriptionMatching: true);
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153511u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	private void FillStatusApprovalDetails(StatusTransactionDataSet updates, DataTable changedFields)
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		if (updates == null || updates.Tables.Count <= 0 || updates.Tables[0].Rows.Count <= 0)
		{
			return;
		}
		ULS.ShipAssertTag(926365039u, ULSCat.msoulscat_PS_ProjectStatus, updates.StatusTransactions.Count == 1);
		StatusUpdateType statusUpdateType = (StatusUpdateType)System.Convert.ToInt32(updates.StatusTransactions[0].ASSN_TRANS_TYPE_ENUM);
		if (statusUpdateType == StatusUpdateType.Delegate || statusUpdateType == StatusUpdateType.TeamDelegate)
		{
			DataRow dataRow = changedFields.NewRow();
			dataRow[0] = changedFields.Rows.Count;
			dataRow[1] = updates.StatusTransactions[0].ASSN_UID;
			dataRow[2] = DalDataAccess.TryGetColumnForPID(251658243u);
			dataRow[3] = updates.StatusTransactions[0].DELEGATEE_RES_UID;
			changedFields.Rows.Add(dataRow);
		}
		else
		{
			if (!StatusApprovalMessageHandler.UsesChangeLog(statusUpdateType))
			{
				return;
			}
			byte[] array = (updates.StatusTransactions[0].IsASSN_CHANGE_DATANull() ? null : updates.StatusTransactions[0].ASSN_CHANGE_DATA);
			byte[] array2 = (updates.StatusTransactions[0].IsTASK_CHANGE_DATANull() ? null : updates.StatusTransactions[0].TASK_CHANGE_DATA);
			if (array != null || array2 != null)
			{
				ChangeLog changeLog = ((array == null) ? null : ChangeLog.FromBytes(new ByteArray(array)));
				ChangeLog changeLog2 = ((array2 == null) ? null : ChangeLog.FromBytes(new ByteArray(array2)));
				Dictionary<string, string> dbNameToFriendlyName = ReadFieldNameFromSqlName(_context.LCID, changeLog, changeLog2);
				if (changeLog != null)
				{
					AddChangedFields(changedFields, changeLog, dbNameToFriendlyName);
				}
				if (changeLog2 != null)
				{
					AddChangedFields(changedFields, changeLog2, dbNameToFriendlyName);
				}
			}
		}
	}

	private Dictionary<string, string> ReadFieldNameFromSqlName(int lcid, params ChangeLog[] changeLogs)
	{
		if (changeLogs == null)
		{
			return null;
		}
		string text = "";
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < changeLogs.Length; i++)
		{
			if (changeLogs[i] == null)
			{
				continue;
			}
			for (int j = 0; j < changeLogs[i].Count; j++)
			{
				Change change = changeLogs[i][j];
				if (change.Value is CustomFieldChangeData)
				{
					CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
					text = customFieldChangeData.CFName;
					if (text != null)
					{
						dictionary[customFieldChangeData.Pid.ToString(string.Empty, CultureInfo.InvariantCulture)] = text;
					}
				}
				else
				{
					text = DalDataAccess.TryGetColumnForPID(change.Pid);
					if (text != null)
					{
						dictionary[text] = text;
					}
				}
			}
		}
		if (dictionary.Count == 0)
		{
			return null;
		}
		DataSet dataSet = _context.Dal.Operational.View.ReadFieldNameFromSqlName(dictionary.Values.ToSet(), lcid);
		ULS.ShipAssertTag(926365040u, ULSCat.msoulscat_PS_ProjectStatus, dataSet != null && dataSet.Tables.Count == 1);
		DataTable dataTable = dataSet.Tables[0];
		dictionary = new Dictionary<string, string>(dataTable.Rows.Count);
		for (int k = 0; k < dataTable.Rows.Count; k++)
		{
			if (dataTable.Rows[k][0] != null)
			{
				dictionary[dataTable.Rows[k][0].ToString()] = dataTable.Rows[k][1].ToString();
			}
		}
		return dictionary;
	}

	private static void RenameColumnsForGrid(StatusApprovalDataSet dataSet)
	{
		dataSet.Tables[0].Columns["RES_NAME_MANAGER"].ColumnName = "TLeadName";
		dataSet.Tables[0].Columns["WASSN_REMOVED_BY_RES"].ColumnName = "WASSN_DELETED_IN_PROJ";
		dataSet.Tables[0].Columns["WASSN_IS_NEW_ASSN"].ColumnName = "TNewTaskIndic";
		dataSet.StatusApprovals.RES_NAME_DELEGATEEColumn.ColumnName = "TDelegeeName";
		dataSet.Tables[0].Columns["ASSN_PCT_WORK_COMPLETE"].ColumnName = "WASSN_PCT_COMP";
	}

	private static void AddColumnsForGrid(StatusApprovalDataSet.StatusApprovalsDataTable table, bool addSelected)
	{
		DataColumn dataColumn = new DataColumn("SELECTED", typeof(bool));
		dataColumn.DefaultValue = false;
		dataColumn.AllowDBNull = false;
		table.Columns.Add(dataColumn);
		DataColumn dataColumn2 = new DataColumn("TASK_NAMEShowHL", typeof(bool));
		dataColumn2.DefaultValue = false;
		dataColumn2.AllowDBNull = false;
		table.Columns.Add(dataColumn2);
		DataColumn dataColumn3 = new DataColumn("TManagerName", typeof(string));
		dataColumn3.DefaultValue = "";
		dataColumn3.AllowDBNull = false;
		table.Columns.Add(dataColumn3);
		DataColumn dataColumn4 = new DataColumn("TDelegIndicator", typeof(int));
		dataColumn4.DefaultValue = -1;
		dataColumn4.AllowDBNull = false;
		table.Columns.Add(dataColumn4);
		DataColumn dataColumn5 = new DataColumn("TDelegatorName", typeof(string));
		dataColumn5.AllowDBNull = true;
		table.Columns.Add(dataColumn5);
		DataColumn dataColumn6 = new DataColumn("WDELEG_DATE", typeof(DateTime));
		dataColumn6.AllowDBNull = true;
		table.Columns.Add(dataColumn6);
		DataColumn dataColumn7 = new DataColumn("ASSN_WORKUnits", typeof(int));
		dataColumn7.AllowDBNull = true;
		table.Columns.Add(dataColumn7);
		DataColumn dataColumn8 = new DataColumn("ASSN_ACT_WORKUnits", typeof(int));
		dataColumn8.AllowDBNull = true;
		table.Columns.Add(dataColumn8);
		DataColumn dataColumn9 = new DataColumn("ASSN_REM_WORKUnits", typeof(int));
		dataColumn9.AllowDBNull = true;
		table.Columns.Add(dataColumn9);
		DataColumn dataColumn10 = new DataColumn("MSPJWCActualWorkUnits", typeof(int));
		dataColumn10.AllowDBNull = true;
		table.Columns.Add(dataColumn10);
		DataColumn dataColumn11 = new DataColumn("WASSN_UPDATE_STATUS", typeof(int));
		dataColumn11.AllowDBNull = true;
		table.Columns.Add(dataColumn11);
		for (int i = 0; i < table.Count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = table[i];
			StatusUpdateType statusUpdateType = (StatusUpdateType)System.Convert.ToInt32(statusApprovalsRow.ASSN_TRANS_TYPE_ENUM);
			if (statusUpdateType == StatusUpdateType.Delegate || statusUpdateType == StatusUpdateType.TeamDelegate)
			{
				statusApprovalsRow[dataColumn4] = 1;
				statusApprovalsRow[dataColumn6] = (statusApprovalsRow.IsASSN_TRANS_SUBMIT_DATENull() ? DateTime.MinValue : statusApprovalsRow.ASSN_TRANS_SUBMIT_DATE);
				statusApprovalsRow[dataColumn5] = (statusApprovalsRow.IsRES_NAME_SUBMITTERNull() ? string.Empty : statusApprovalsRow.RES_NAME_SUBMITTER);
				statusApprovalsRow[dataColumn3] = (statusApprovalsRow.IsRES_NAME_MANAGERNull() ? string.Empty : statusApprovalsRow.RES_NAME_MANAGER);
			}
			if (StatusUpdateType.DeleteAssignment == statusUpdateType)
			{
				statusApprovalsRow[dataColumn3] = (statusApprovalsRow.IsRES_NAME_SUBMITTERNull() ? string.Empty : statusApprovalsRow.RES_NAME_SUBMITTER);
			}
			short resType = (short)((!table.Columns.Contains("RES_TYPE") || statusApprovalsRow.IsRES_TYPENull()) ? 2 : statusApprovalsRow.RES_TYPE);
			if (WinProjPropertyValue.IsMaterialResource(resType))
			{
				statusApprovalsRow[dataColumn7] = 13;
				statusApprovalsRow[dataColumn8] = 13;
				statusApprovalsRow[dataColumn9] = 13;
				statusApprovalsRow[dataColumn10] = 13;
			}
			else if (WinProjPropertyValue.IsCostResource(resType))
			{
				statusApprovalsRow[dataColumn7] = 14;
				statusApprovalsRow[dataColumn8] = 14;
				statusApprovalsRow[dataColumn9] = 14;
				statusApprovalsRow[dataColumn10] = 14;
			}
			statusApprovalsRow[dataColumn2] = !statusApprovalsRow.TASK_IS_SUMMARY;
			statusApprovalsRow[dataColumn11] = (HasSchedulingChanges(statusApprovalsRow) ? 1 : 0);
		}
		dataColumn7.ReadOnly = true;
		dataColumn8.ReadOnly = true;
		dataColumn9.ReadOnly = true;
		dataColumn10.ReadOnly = true;
		dataColumn3.ReadOnly = true;
		dataColumn4.ReadOnly = true;
		dataColumn6.ReadOnly = true;
		dataColumn5.ReadOnly = true;
		dataColumn11.ReadOnly = true;
	}

	private static bool HasSchedulingChanges(StatusApprovalDataSet.StatusApprovalsRow row)
	{
		if (row == null || !row.IS_ASSN)
		{
			return false;
		}
		if (!row.IsASSN_CHANGE_DATANull() && HasSchedulingChanges(row.ASSN_CHANGE_DATA))
		{
			return true;
		}
		if (!row.IsTASK_CHANGE_DATANull() && HasSchedulingChanges(row.TASK_CHANGE_DATA))
		{
			return true;
		}
		return false;
	}

	private static bool HasSchedulingChanges(byte[] changeBytes)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		if (changeBytes != null && changeBytes.Length > 0)
		{
			ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(changeBytes));
			if (changeLog != null)
			{
				for (int i = 0; i < changeLog.Count; i++)
				{
					if (!(changeLog[i].Value is CustomFieldChangeData))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void FillSvrDocEditMap(Dictionary<Guid, ISvrDocEdit> docEditMap, StatusApprovalDataSet dataSet)
	{
		DalDataAccess dalDataAccess = new StatusApprovalGridDataAccess(_context, dataSet);
		dalDataAccess.UseSubmittedStore = true;
		ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
		for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
			if (statusApprovalsRow.IS_ASSN)
			{
				ULS.ShipAssertTag(926365041u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalsRow.TASK_UID != statusApprovalsRow.ASSN_UID);
				if (!docEditMap.ContainsKey(statusApprovalsRow.PROJ_UID))
				{
					ULS.SendTraceTag(20744389u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Load data for project {0} ", statusApprovalsRow.PROJ_UID);
					docEditMap[statusApprovalsRow.PROJ_UID] = svrEdit.InitSvrEditForDoc(statusApprovalsRow.PROJ_UID);
				}
			}
		}
	}

	public static DataTable GetTimephasedDataForGrid(StatusApprovalDataSet dataSet, Dictionary<Guid, ISvrDocEdit> docEditMap, DateTime start, DateTime finish)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetTimephasedDataForGrid");
		try
		{
			ULS.ShipAssertTag(926365042u, ULSCat.msoulscat_PS_ProjectStatus, dataSet != null);
			DataTable dataTable = CreateTimephasedDataTable();
			if (ValidateTimephasedStartEnd(start, finish))
			{
				dataTable.BeginLoadData();
				for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
				{
					StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
					if (statusApprovalsRow.IS_ASSN)
					{
						ISvrDocEdit svrDocEdit = docEditMap[statusApprovalsRow.PROJ_UID];
						ULS.ShipAssertTag(926365043u, ULSCat.msoulscat_PS_ProjectStatus, svrDocEdit != null);
						AddTimephasedData(svrDocEdit, dataTable, statusApprovalsRow, start, finish);
					}
				}
				dataTable.EndLoadData();
			}
			return dataTable;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static bool ValidateTimephasedStartEnd(DateTime start, DateTime finish)
	{
		return start <= finish;
	}

	private static void AddTimephasedData(ISvrDocEdit svrDocEdit, DataTable table, StatusApprovalDataSet.StatusApprovalsRow row, DateTime start, DateTime finish)
	{
		if (!row.IsASSN_START_DATENull() && start < row.ASSN_START_DATE)
		{
			start = row.ASSN_START_DATE;
		}
		if (!row.IsASSN_FINISH_DATENull() && finish > row.ASSN_FINISH_DATE)
		{
			finish = row.ASSN_FINISH_DATE;
		}
		start = start.Date;
		finish = finish.Date;
		TimeSpan span = TimeSpan.FromDays(1.0);
		Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> changedPeriods = GetChangedPeriods(row, span);
		double num = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658250u));
		if (row.ASSN_TRANS_TYPE_ENUM == 2 || row.ASSN_TRANS_TYPE_ENUM == 4)
		{
			num = 0.0;
		}
		if (num > 0.0)
		{
			double num2 = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658251u));
			if (num2 > 0.0)
			{
				AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658251u, uint.MaxValue, GridTimephasedDataType.ActualOvertimeWork, GridTimephasedDataType.ActualOvertimeWork, num2, 0.0, changedPeriods);
			}
		}
		double num3 = System.Convert.ToDouble(svrDocEdit.GetData(3, row.ASSN_UID, 251658248u));
		if (num > 0.0 && num3 > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658250u, 251658248u, GridTimephasedDataType.ActualWork, GridTimephasedDataType.Work, num, num3, changedPeriods);
		}
		else if (num > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658250u, uint.MaxValue, GridTimephasedDataType.ActualWork, GridTimephasedDataType.Work, num, 0.0, changedPeriods);
		}
		else if (num3 > 0.0)
		{
			AddTimephasedData(svrDocEdit, table, row, start, finish, span, 251658248u, uint.MaxValue, GridTimephasedDataType.Work, GridTimephasedDataType.Work, num3, 0.0, changedPeriods);
		}
	}

	private static Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> GetChangedPeriods(StatusApprovalDataSet.StatusApprovalsRow approvalRow, TimeSpan span)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> dictionary = new Dictionary<Tuple<DateTime, GridTimephasedDataType>, object>();
		if (approvalRow.IS_ASSN)
		{
			StatusUpdateType type = (StatusUpdateType)System.Convert.ToInt32(approvalRow.ASSN_TRANS_TYPE_ENUM);
			if (StatusApprovalMessageHandler.UsesChangeLog(type))
			{
				byte[] array = (approvalRow.IsASSN_CHANGE_DATANull() ? null : approvalRow.ASSN_CHANGE_DATA);
				if (array != null)
				{
					ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array));
					if (changeLog != null)
					{
						AddChangedPeriods(dictionary, span, changeLog);
					}
				}
				byte[] array2 = (approvalRow.IsTASK_CHANGE_DATANull() ? null : approvalRow.TASK_CHANGE_DATA);
				if (array2 != null)
				{
					ChangeLog changeLog2 = ChangeLog.FromBytes(new ByteArray(array2));
					if (changeLog2 != null)
					{
						AddChangedPeriods(dictionary, span, changeLog2);
					}
				}
			}
		}
		return dictionary;
	}

	private static void AddChangedPeriods(Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> changedPeriods, TimeSpan span, ChangeLog changes)
	{
		for (int i = 0; i < changes.Count; i++)
		{
			Change change = changes[i];
			GridTimephasedDataType gridTimephasedDataType = GridTimephasedDataType.ActualWork;
			if (change.Pid == 251658250)
			{
				gridTimephasedDataType = GridTimephasedDataType.ActualWork;
			}
			else if (change.Pid == 251658251)
			{
				gridTimephasedDataType = GridTimephasedDataType.ActualOvertimeWork;
			}
			else
			{
				if (change.Pid != 251658246 && change.Pid != 251658248)
				{
					continue;
				}
				gridTimephasedDataType = GridTimephasedDataType.Work;
			}
			if (!(change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData))
			{
				continue;
			}
			Microsoft.Office.Project.SvrDataEdit.PeriodData periodData = (Microsoft.Office.Project.SvrDataEdit.PeriodData)change.Value;
			for (DateTime dateTime = new DateTime(periodData.Start.Year, periodData.Start.Month, periodData.Start.Day); dateTime < periodData.End; dateTime += span)
			{
				changedPeriods[new Tuple<DateTime, GridTimephasedDataType>(dateTime, gridTimephasedDataType)] = null;
				if (gridTimephasedDataType != GridTimephasedDataType.Work)
				{
					changedPeriods[new Tuple<DateTime, GridTimephasedDataType>(dateTime, GridTimephasedDataType.Work)] = null;
				}
			}
		}
	}

	private static void AddTimephasedData(ISvrDocEdit svrDocEdit, DataTable table, StatusApprovalDataSet.StatusApprovalsRow approvalRow, DateTime start, DateTime finish, TimeSpan span, uint property1ID, uint property2ID, GridTimephasedDataType type1, GridTimephasedDataType type2, double value1Total, double value2Total, Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> changedPeriods)
	{
		DateTime dateTime = start;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = value1Total + value2Total;
		AssnCntr assnCntr = ((SvrDoc)svrDocEdit).GetAssnCntr();
		assnCntr.UseWorkTimeBetweenCache = true;
		while (dateTime <= finish && num < num4)
		{
			DateTime dateTime2 = dateTime + span;
			double num5 = 0.0;
			if (property1ID != uint.MaxValue && num2 < value1Total)
			{
				num5 = System.Convert.ToDouble(assnCntr.GetPeriodData(approvalRow.ASSN_UID, property1ID, dateTime, dateTime2), CultureInfo.InvariantCulture);
				AddTimephasedDataRow(table, approvalRow.RES_UID, approvalRow.ASSN_UID, dateTime, num5, type1, changedPeriods);
				num2 += num5;
			}
			if (property2ID != uint.MaxValue && num3 < value2Total)
			{
				double num6 = System.Convert.ToDouble(assnCntr.GetPeriodData(approvalRow.ASSN_UID, property2ID, dateTime, dateTime2), CultureInfo.InvariantCulture);
				num3 += num6;
				num5 += num6;
				AddTimephasedDataRow(table, approvalRow.RES_UID, approvalRow.ASSN_UID, dateTime, num5, type2, changedPeriods);
			}
			else if (type1 != type2)
			{
				AddTimephasedDataRow(table, approvalRow.RES_UID, approvalRow.ASSN_UID, dateTime, num5, type2, changedPeriods);
			}
			num += num5;
			dateTime = dateTime2;
		}
	}

	private static void AddTimephasedDataRow(DataTable table, Guid resourceID, Guid assignmentID, DateTime date, double value, GridTimephasedDataType type, Dictionary<Tuple<DateTime, GridTimephasedDataType>, object> changedPeriods)
	{
		Tuple<DateTime, GridTimephasedDataType> key = new Tuple<DateTime, GridTimephasedDataType>(date, type);
		if (value != 0.0 || changedPeriods.ContainsKey(key))
		{
			table.LoadDataRow(new object[9]
			{
				resourceID,
				assignmentID,
				date,
				date,
				type,
				value,
				changedPeriods.ContainsKey(key) ? 1 : 0,
				0,
				0
			}, fAcceptChanges: false);
		}
	}

	internal static DataTable CreateTimephasedDataTable()
	{
		DataTable dataTable = new DataTable("MSP_WEB_WORK");
		dataTable.Columns.AddRange(new DataColumn[10]
		{
			new DataColumn("WRES_ID", typeof(Guid)),
			new DataColumn("ASSN_UID", typeof(Guid)),
			new DataColumn("WWORK_START", typeof(DateTime)),
			new DataColumn("WWORK_FINISH", typeof(DateTime)),
			new DataColumn("WWORK_TYPE", typeof(int)),
			new DataColumn("WWORK_VALUE", typeof(int)),
			new DataColumn("WWORK_UPDATE_STATUS", typeof(int)),
			new DataColumn("RESERVED_DATA1", typeof(int)),
			new DataColumn("WWORK_READONLY", typeof(int)),
			new DataColumn("WWORK_APPROVAL_STATUS", typeof(int))
		});
		return dataTable;
	}

	private DataTable GetChangedFieldsForGrid(StatusApprovalDataSet dataSet)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		DataTable dataTable = CreateChangedFieldsTable();
		if (dataSet != null && dataSet.StatusApprovals.Count > 0)
		{
			for (int i = 0; i < dataSet.StatusApprovals.Count; i++)
			{
				StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
				if (!statusApprovalsRow.IS_ASSN)
				{
					continue;
				}
				StatusUpdateType type = (StatusUpdateType)System.Convert.ToInt32(statusApprovalsRow.ASSN_TRANS_TYPE_ENUM);
				if (StatusApprovalMessageHandler.UsesChangeLog(type))
				{
					byte[] array = (statusApprovalsRow.IsASSN_CHANGE_DATANull() ? null : statusApprovalsRow.ASSN_CHANGE_DATA);
					if (array != null)
					{
						ChangeLog changes = ChangeLog.FromBytes(new ByteArray(array));
						AddChangedFields(dataTable, changes, null);
					}
					byte[] array2 = (statusApprovalsRow.IsTASK_CHANGE_DATANull() ? null : statusApprovalsRow.TASK_CHANGE_DATA);
					if (array2 != null)
					{
						ChangeLog changes2 = ChangeLog.FromBytes(new ByteArray(array2));
						AddChangedFields(dataTable, changes2, null);
					}
				}
			}
		}
		return dataTable;
	}

	private void AddChangedFields(DataTable changedFields, ChangeLog changes, Dictionary<string, string> dbNameToFriendlyName)
	{
		ULS.ShipAssertTag(926365044u, ULSCat.msoulscat_PS_ProjectStatus, changes != null);
		for (int i = 0; i < changes.Count; i++)
		{
			Change change = changes[i];
			DataRow dataRow = NewChangedFieldsRow(changedFields, changes);
			string text = null;
			if (change.Value is CustomFieldChangeData)
			{
				CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
				text = ChangedFieldName(customFieldChangeData.Pid.ToString(string.Empty, CultureInfo.InvariantCulture), dbNameToFriendlyName);
				dataRow[3] = CustomFieldValueString(customFieldChangeData.Value, customFieldChangeData.Pid, null);
			}
			else
			{
				text = ChangedFieldName(DalDataAccess.TryGetColumnForPID(change.Pid), dbNameToFriendlyName);
				if (change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData)
				{
					Microsoft.Office.Project.SvrDataEdit.PeriodData periodData = (Microsoft.Office.Project.SvrDataEdit.PeriodData)change.Value;
					dataRow[3] = periodData.Value.ToString();
					dataRow[4] = periodData.Start;
					dataRow[5] = periodData.End;
				}
				else
				{
					dataRow[3] = ((change.Value != null) ? change.Value.ToString() : string.Empty);
				}
			}
			if (text != null)
			{
				dataRow[2] = text;
				changedFields.Rows.Add(dataRow);
			}
		}
	}

	private static string ChangedFieldName(string name, Dictionary<string, string> dbNameToFriendlyName)
	{
		if (name == null || dbNameToFriendlyName == null || !dbNameToFriendlyName.ContainsKey(name))
		{
			return name;
		}
		return dbNameToFriendlyName[name];
	}

	private static DataRow NewChangedFieldsRow(DataTable changedFields, ChangeLog changes)
	{
		DataRow dataRow = changedFields.NewRow();
		dataRow[0] = changedFields.Rows.Count;
		dataRow[1] = changes.Guid;
		return dataRow;
	}

	private static DataTable CreateChangedFieldsTable()
	{
		DataTable dataTable = new DataTable("MSP_CHANGE_DATA");
		dataTable.Columns.AddRange(new DataColumn[6]
		{
			new DataColumn("ID", typeof(int)),
			new DataColumn("ASSN_UID", typeof(Guid)),
			new DataColumn("COLUMN_NAME", typeof(string)),
			new DataColumn("CHANGE_VALUE", typeof(string)),
			new DataColumn("CHANGE_START", typeof(DateTime)),
			new DataColumn("CHANGE_END", typeof(DateTime))
		});
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[0] };
		return dataTable;
	}

	private void FillCustomFieldSchemaForGrid(StatusApprovalDataSet dataSet, Dictionary<Guid, ISvrDocEdit> docEditMap, DataTable customFields, Dictionary<Tuple<Guid, Guid>, string> entLtTextVals)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>(0);
		Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>(0);
		for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
			if (!statusApprovalsRow.IS_ASSN)
			{
				continue;
			}
			byte[] array = (dataSet.StatusApprovals[i].IsASSN_CHANGE_DATANull() ? null : dataSet.StatusApprovals[i].ASSN_CHANGE_DATA);
			if (array == null)
			{
				continue;
			}
			ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array));
			for (int j = 0; j < changeLog.Count; j++)
			{
				if (!(changeLog[j].Value is CustomFieldChangeData))
				{
					continue;
				}
				CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)changeLog[j].Value;
				dictionary[customFieldChangeData.Pid] = null;
				if (customFieldChangeData.Value != null && customFieldChangeData.Value is LookupTableValueData[])
				{
					dictionary2[customFieldChangeData.Pid] = null;
					LookupTableValueData[] array2 = (LookupTableValueData[])customFieldChangeData.Value;
					if (0 < array2.Length && CustomField.LocalType.Text == customFieldChangeData.CFType && !CustomFields.IsLocalCustomField(customFieldChangeData.Pid))
					{
						for (int k = 0; k < array2.Length; k++)
						{
							Tuple<Guid, Guid> key = new Tuple<Guid, Guid>(customFieldChangeData.Pid, array2[k].LTGuid);
							entLtTextVals[key] = (string)array2[k].LTValue;
						}
					}
				}
				if (CustomField.LocalType.Text == customFieldChangeData.CFType && !CustomFields.IsLocalCustomField(customFieldChangeData.Pid) && customFieldChangeData.Value != null && customFieldChangeData.Value is LookupTableValueData)
				{
					LookupTableValueData lookupTableValueData = (LookupTableValueData)customFieldChangeData.Value;
					Tuple<Guid, Guid> key2 = new Tuple<Guid, Guid>(customFieldChangeData.Pid, lookupTableValueData.LTGuid);
					entLtTextVals[key2] = (string)lookupTableValueData.LTValue;
				}
			}
		}
		if (dictionary.Count > 0)
		{
			CustomFields cf = new CustomFields(_context);
			Guid[] array3 = new Guid[dictionary.Count];
			dictionary.Keys.CopyTo(array3, 0);
			FillCustomFieldSchema(cf, customFields, array3, dictionary2, usePrimaryIds: false);
		}
		if (0 < entLtTextVals.Count)
		{
			GetLocalizedEnterpriseCustomFieldValues(entLtTextVals);
		}
	}

	private Dictionary<Guid, byte> FillCustomFieldSchema(CustomFields cf, DataTable customFields, Guid[] mdPropUidSecondary, Dictionary<Guid, object> multiValLTCustomFields, bool usePrimaryIds)
	{
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		foreach (Guid guid in mdPropUidSecondary)
		{
			if (usePrimaryIds && CustomFields.IsTaskLocalCustomField(guid))
			{
				list.Add(guid);
			}
			else if (!usePrimaryIds && CustomFields.IsAssignmentLocalCustomField(guid))
			{
				list.Add(guid);
			}
			else
			{
				list2.Add(guid);
			}
		}
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		Dictionary<Guid, byte> dictionary = new Dictionary<Guid, byte>();
		if (0 < list2.Count)
		{
			customFieldDataSet = ((!usePrimaryIds) ? cf.ReadCustomFieldsByMdPropUidsSecondary(list2.ToArray()) : cf.ReadCustomFieldsByMdPropUids(list2.ToArray(), autoCheckOut: false));
			for (int j = 0; j < customFieldDataSet.CustomFields.Count; j++)
			{
				CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields[j];
				Guid guid2 = (usePrimaryIds ? customFieldsRow.MD_PROP_UID : customFieldsRow.MD_PROP_UID_SECONDARY);
				byte b = customFieldsRow.MD_PROP_TYPE_ENUM;
				if (!customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull() && !customFieldsRow.IsMD_PROP_MAX_VALUESNull() && 1 < customFieldsRow.MD_PROP_MAX_VALUES)
				{
					b = 21;
				}
				dictionary[guid2] = b;
				AddCustomFieldSchemaRow(customFields, Guid.Empty, guid2, customFieldsRow.MD_PROP_NAME, b);
			}
		}
		if (0 < list.Count)
		{
			StringBuilder stringBuilder = new StringBuilder(37 * list.Count);
			for (int k = 0; k < list.Count; k++)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(list[k].ToString(string.Empty, CultureInfo.InvariantCulture));
			}
			DataSet dataSet = _context.Dal.Operational.View.ReadLocalCustomFieldsByMdPropUids(stringBuilder.ToString(), _context.LCID);
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				DataTable dataTable = dataSet.Tables[0];
				for (int l = 0; l < dataTable.Rows.Count; l++)
				{
					Guid guid3 = (Guid)dataTable.Rows[l][0];
					byte b2 = System.Convert.ToByte(dataTable.Rows[l][3]);
					if (multiValLTCustomFields.ContainsKey(guid3))
					{
						b2 = 21;
					}
					dictionary[guid3] = b2;
					AddCustomFieldSchemaRow(customFields, Guid.Empty, guid3, dataTable.Rows[l][2].ToString(), b2);
				}
			}
		}
		return dictionary;
	}

	private void GetLocalizedEnterpriseCustomFieldValues(Dictionary<Tuple<Guid, Guid>, string> entLtTextVals)
	{
		if (entLtTextVals == null || 0 >= entLtTextVals.Count)
		{
			return;
		}
		Guid[] array = new Guid[entLtTextVals.Count];
		Guid[] array2 = new Guid[entLtTextVals.Count];
		int num = 0;
		foreach (Tuple<Guid, Guid> key2 in entLtTextVals.Keys)
		{
			ref Guid reference = ref array[num];
			reference = key2.Item1;
			ref Guid reference2 = ref array2[num];
			reference2 = key2.Item2;
			num++;
		}
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadLocalizedValuesForAssignmentCustomFields(_context.LCID, PSDBUtility.GuidArrayToCommaDelimitedString(array), PSDBUtility.GuidArrayToCommaDelimitedString(array2));
		if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count && dataSet.Tables[0] != null && dataSet.Tables[0].Rows != null && 0 < dataSet.Tables[0].Rows.Count)
		{
			DataTable dataTable = dataSet.Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				DataRow dataRow = dataTable.Rows[i];
				Tuple<Guid, Guid> key = new Tuple<Guid, Guid>((Guid)dataRow[0], (Guid)dataRow[1]);
				entLtTextVals[key] = (string)dataRow[2];
			}
		}
	}

	private static DataTable CreateCustomFieldSchemaTable()
	{
		DataTable dataTable = new DataTable("MSP_WEB_WORKGROUP_SCHEMA");
		dataTable.Columns.AddRange(new DataColumn[4]
		{
			new DataColumn("PROJ_UID", typeof(Guid)),
			new DataColumn("MD_PROP_UID", typeof(Guid)),
			new DataColumn("MD_PROP_NAME", typeof(string)),
			new DataColumn("FIELD_TYPE_ENUM", typeof(byte))
		});
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns[1] };
		return dataTable;
	}

	private static void AddCustomFieldSchemaRow(DataTable table, Guid projectID, Guid fieldID, string fieldName, byte fieldType)
	{
		DataRow dataRow = table.NewRow();
		dataRow[0] = projectID;
		dataRow[1] = fieldID;
		dataRow[2] = fieldName;
		dataRow[3] = fieldType;
		table.Rows.Add(dataRow);
	}

	private void FillCustomFieldsForGrid(StatusApprovalDataSet dataSet, Dictionary<Guid, ISvrDocEdit> docEditMap, DataTable customFields)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
			if (!statusApprovalsRow.IS_ASSN)
			{
				continue;
			}
			byte[] array = (dataSet.StatusApprovals[i].IsASSN_CHANGE_DATANull() ? null : dataSet.StatusApprovals[i].ASSN_CHANGE_DATA);
			if (array == null)
			{
				continue;
			}
			ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array));
			for (int j = 0; j < changeLog.Count; j++)
			{
				if (changeLog[j].Value is CustomFieldChangeData)
				{
					CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)changeLog[j].Value;
					AddOrUpdateUpdateCustomFieldRow(customFields, statusApprovalsRow.PROJ_UID, statusApprovalsRow.ASSN_UID, customFieldChangeData.Pid, customFieldChangeData.CFType, customFieldChangeData.Value);
				}
			}
		}
	}

	private static DataTable CreateCustomFieldTable(bool task)
	{
		DataTable dataTable = new DataTable("MSP_WEB_WORKGROUP_FIELDS");
		dataTable.Columns.AddRange(new DataColumn[16]
		{
			new DataColumn("CUSTOM_FIELD_UID", typeof(Guid)),
			new DataColumn("PROJ_UID", typeof(Guid)),
			new DataColumn(task ? "TASK_UID" : "ASSN_UID", typeof(Guid)),
			new DataColumn("MD_PROP_NAME", typeof(string)),
			new DataColumn("MD_PROP_UID", typeof(Guid)),
			new DataColumn("MD_PROP_ID", typeof(int)),
			new DataColumn("FIELD_TYPE_ENUM", typeof(byte)),
			new DataColumn("FLAG_VALUE", typeof(bool)),
			new DataColumn("DUR_VALUE", typeof(int)),
			new DataColumn("NUM_VALUE", typeof(double)),
			new DataColumn("DUR_FMT", typeof(int)),
			new DataColumn("DATE_VALUE", typeof(DateTime)),
			new DataColumn("CODE_VALUE", typeof(Guid)),
			new DataColumn("TEXT_VALUE", typeof(string)),
			new DataColumn("INDICATOR_VALUE", typeof(int)),
			new DataColumn("WWORKGRP_UPDATE_STATUS", typeof(int))
		});
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["CUSTOM_FIELD_UID"] };
		return dataTable;
	}

	private void AddOrUpdateUpdateCustomFieldRow(DataTable table, Guid projectID, Guid assignmentID, Guid fieldID, CustomField.LocalType customFieldType, object value)
	{
		DataRow[] array = (from dr in table.Rows.OfType<DataRow>()
			where dr.Field<Guid>("PROJ_UID") == projectID && dr.Field<Guid>("ASSN_UID") == assignmentID && dr.Field<Guid>("MD_PROP_UID") == fieldID
			select dr).ToArray();
		if (array.Any())
		{
			array.Apply(delegate(DataRow dr)
			{
				dr.Delete();
			});
			table.AcceptChanges();
		}
		AddCustomFieldRow(table, projectID, assignmentID, fieldID, customFieldType, value, -1);
	}

	private bool SetCustomFieldValueForRow(DataRow row, Guid fieldID, CustomField.LocalType customFieldType, object value)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		bool result = true;
		if (value == null)
		{
			return true;
		}
		if (value is LookupTableValueData lookupTableValueData)
		{
			row["CODE_VALUE"] = lookupTableValueData.LTGuid;
			return true;
		}
		switch (customFieldType)
		{
		case CustomField.LocalType.Duration:
			row["DUR_VALUE"] = ((typeof(RelTime) == value.GetType()) ? ((RelTime)value).Units : System.Convert.ToInt32(value, CultureInfo.InvariantCulture));
			row["DUR_FMT"] = 7;
			break;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			row["DATE_VALUE"] = System.Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case CustomField.LocalType.Flag:
			row["FLAG_VALUE"] = System.Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case CustomField.LocalType.Number:
			row["NUM_VALUE"] = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
			break;
		case CustomField.LocalType.Cost:
			row["NUM_VALUE"] = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
			break;
		case CustomField.LocalType.Text:
			row["TEXT_VALUE"] = value.ToString();
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	private void AddCustomFieldRow(DataTable table, Guid projectID, Guid assignmentID, Guid fieldID, CustomField.LocalType customFieldType, object value, int indicatorValue)
	{
		if (value is IEnumerable<LookupTableValueData>)
		{
			LookupTableValueData[] array = ((IEnumerable<LookupTableValueData>)value).ToArray();
			if (!array.Any())
			{
				table.Rows.Add(GenerateCustomFieldRow(table, projectID, assignmentID, fieldID, customFieldType, indicatorValue));
				return;
			}
			LookupTableValueData[] array2 = array;
			foreach (LookupTableValueData lookupTableValueData in array2)
			{
				DataRow dataRow = GenerateCustomFieldRow(table, projectID, assignmentID, fieldID, customFieldType, indicatorValue);
				dataRow["CODE_VALUE"] = lookupTableValueData.LTGuid;
				table.Rows.Add(dataRow);
			}
		}
		else
		{
			DataRow row = GenerateCustomFieldRow(table, projectID, assignmentID, fieldID, customFieldType, indicatorValue);
			if (SetCustomFieldValueForRow(row, fieldID, customFieldType, value))
			{
				table.Rows.Add(row);
			}
		}
	}

	private static DataRow GenerateCustomFieldRow(DataTable table, Guid projectId, Guid assignmentId, Guid fieldId, CustomField.LocalType customFieldType, int indicatorValue)
	{
		DataRow dataRow = table.NewRow();
		dataRow["CUSTOM_FIELD_UID"] = PSUtility.NewSequentialUid();
		dataRow["PROJ_UID"] = projectId;
		if (table.Columns.Contains("ASSN_UID"))
		{
			dataRow["ASSN_UID"] = assignmentId;
		}
		else if (table.Columns.Contains("TASK_UID"))
		{
			dataRow["TASK_UID"] = assignmentId;
		}
		dataRow["MD_PROP_UID"] = fieldId;
		dataRow["FIELD_TYPE_ENUM"] = customFieldType;
		if (CustomField.LocalType.StartDate == customFieldType || CustomField.LocalType.FinishDate == customFieldType)
		{
			dataRow["FIELD_TYPE_ENUM"] = CustomField.LocalType.Date;
		}
		dataRow["WWORKGRP_UPDATE_STATUS"] = 1;
		if (indicatorValue != -1)
		{
			dataRow["INDICATOR_VALUE"] = indicatorValue;
		}
		return dataRow;
	}

	private string CustomFieldValueString(object cfValue, Guid fieldID, Dictionary<KeyValuePair<Guid, Guid>, string> entLtTextVals)
	{
		if (cfValue == null)
		{
			return "";
		}
		if (cfValue is LookupTableValueData { LTValue: var cfValue2 } lookupTableValueData)
		{
			if (entLtTextVals != null)
			{
				KeyValuePair<Guid, Guid> key = new KeyValuePair<Guid, Guid>(fieldID, lookupTableValueData.LTGuid);
				if (entLtTextVals.ContainsKey(key))
				{
					cfValue2 = entLtTextVals[key];
				}
			}
			return CustomFieldValueString(cfValue2, fieldID, entLtTextVals);
		}
		if (cfValue is LookupTableValueData[])
		{
			LookupTableValueData[] array = cfValue as LookupTableValueData[];
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(CultureInfo.CurrentCulture.TextInfo.ListSeparator);
				}
				stringBuilder.Append(CustomFieldValueString(array[i], fieldID, entLtTextVals));
			}
			return stringBuilder.ToString();
		}
		return cfValue.ToString();
	}

	public void UpdateApprovalCenterItems(string approvals, bool accept, Guid nextApprover, string comment)
	{
		IDictionary<Guid, int> source = SerializerHelpers.DeserializeDictionary<Guid, int>(approvals);
		List<Guid> list = (from dr in source
			where dr.Value == 0
			select dr.Key).ToList();
		List<Guid> list2 = (from dr in source
			where dr.Value == 1
			select dr.Key).ToList();
		HashSet<Guid> hashSet = (from dr in source
			where dr.Value == 3 || dr.Value == 2
			select dr.Key).ToSet();
		string text = ConvertGuidToDisplayName(_context.ResId);
		TimeSheet timeSheet = new TimeSheet(_context);
		string comment2 = string.Format(Thread.CurrentThread.CurrentUICulture, PSResourceManager.PSI.GetString("TIMESHEET_TRANSACTION_FORMAT"), new object[3]
		{
			text,
			new TextConverter(_context).Date.ToString(PlatformContextUtility.GetTodaysDate(_context), DateFormatType.ShortDate),
			HttpUtility.HtmlDecode(comment)
		});
		Guid[] array = new Guid[0];
		if (list.Count > 0)
		{
			UpdateStatusApprovalsFromLists(_context.ResId, array, accept ? list.ToArray() : array, accept ? array : list.ToArray(), comment2);
			QueueApplyStatusApprovals(Guid.Empty, comment2);
		}
		if (list2.Count > 0)
		{
			timeSheet.ReviewTimesheets(list2, nextApprover, comment2, accept ? TimesheetEnum.Action.Approve : TimesheetEnum.Action.Reject);
		}
		if (hashSet.Count > 0)
		{
			timeSheet.ReviewTimesheetLines(hashSet, comment2, accept);
		}
	}

	private string ConvertGuidToDisplayName(Guid resourceUid)
	{
		DataSet dataSet = _context.Dal.Resource.GuidsToNames(new HashSet<Guid> { resourceUid });
		DataTable dataTable = dataSet.Tables[0];
		return dataTable.Rows[0]["RES_NAME"].ToString();
	}

	public void UpdateStatusApprovalsFromLists(Guid userID, Guid[] noActionList, Guid[] acceptList, Guid[] rejectList, string comment, bool bypassSecurity = false)
	{
		ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
		if (_context.Error.HasErrors)
		{
			return;
		}
		StatusApprovalDataSet statusApprovalDataSet = ReadAllStatusApprovalsCore(userID, Guid.Empty, (TaskManagement.StatusApprovalType)(-1), includeTasks: false, 65535, bypassSecurity);
		bool readOnly = statusApprovalDataSet.StatusApprovals.Columns["ASSN_TRANS_COMMENT"].ReadOnly;
		statusApprovalDataSet.StatusApprovals.Columns["ASSN_TRANS_COMMENT"].ReadOnly = false;
		SetTransActionAndCommentForRows(statusApprovalDataSet, noActionList, TaskManagement.StatusApprovalType.None, null);
		SetTransActionAndCommentForRows(statusApprovalDataSet, acceptList, TaskManagement.StatusApprovalType.Accepted, comment);
		SetTransActionAndCommentForRows(statusApprovalDataSet, rejectList, TaskManagement.StatusApprovalType.Rejected, comment);
		statusApprovalDataSet.StatusApprovals.Columns["ASSN_TRANS_COMMENT"].ReadOnly = readOnly;
		if (rejectList.Length > 0 && TimeSheet.IsTiedModeEnabled(readOnlySettings))
		{
			DataSet dataSet = _context.Dal.Operational.Statusing.ReadDelegatedAssignmentsForRejection(PSDBUtility.GuidArrayToCommaDelimitedString(rejectList));
			if (dataSet != null && dataSet.Tables[0] != null)
			{
				rejectList = (from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
					select dr.Field<Guid>("ASSN_UID")).Concat(rejectList).Distinct().ToArray();
			}
		}
		UpdateStatusApprovals(statusApprovalDataSet, userID);
		if (!TimeSheet.IsTiedModeEnabled(readOnlySettings))
		{
			return;
		}
		DataSet timesheetLinesForApprovalsByAssnUIDs = _context.Dal.Operational.Timesheet.GetTimesheetLinesForApprovalsByAssnUIDs(acceptList.ToSet(), rejectList.ToSet());
		if (_context.Error.HasErrors)
		{
			return;
		}
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		foreach (DataRow row in timesheetLinesForApprovalsByAssnUIDs.Tables[0].Rows)
		{
			list.Add((Guid)row["TS_LINE_UID"]);
		}
		foreach (DataRow row2 in timesheetLinesForApprovalsByAssnUIDs.Tables[1].Rows)
		{
			list2.Add((Guid)row2["TS_LINE_UID"]);
		}
		TimeSheet timeSheet = new TimeSheet(_context);
		timeSheet.ApproveProjectTimesheetLines(list.ToArray(), list2.ToArray(), comment);
		ULS.SendTraceTag(19801029u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "UpdateStatusApprovalsFromLists Method : Accepted lines:{0}, rejected lines: {1} ", PSDBUtility.GuidArrayToCommaDelimitedString(list.ToArray()), PSDBUtility.GuidArrayToCommaDelimitedString(list2.ToArray()));
	}

	private static void SetTransActionAndCommentForRows(StatusApprovalDataSet ds, Guid[] list, TaskManagement.StatusApprovalType type, string comment)
	{
		for (int i = 0; i < list.Length; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = ds.StatusApprovals.FindByASSN_UID(list[i]);
			if (statusApprovalsRow != null)
			{
				statusApprovalsRow.ASSN_TRANS_ACTION_ENUM = (short)type;
				if (!string.IsNullOrEmpty(comment))
				{
					statusApprovalsRow.ASSN_TRANS_COMMENT = comment;
				}
			}
		}
	}

	private bool AllowUpdateStatusApprovals(StatusApprovalDataSet dataSet, Guid userID)
	{
		if (dataSet != null && dataSet.StatusApprovals != null && dataSet.StatusApprovals.Rows != null && 0 < dataSet.StatusApprovals.Count)
		{
			Guid[] array = new Guid[dataSet.StatusApprovals.Count];
			for (int i = 0; i < dataSet.StatusApprovals.Count; i++)
			{
				StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = (StatusApprovalDataSet.StatusApprovalsRow)dataSet.StatusApprovals.Rows[i];
				ref Guid reference = ref array[i];
				reference = statusApprovalsRow.ASSN_UID;
			}
			DataSet dataSet2 = _context.Dal.Operational.Statusing.ValidateStatusManagerForSavedAssignments(userID, PSDBUtility.GuidArrayToCommaDelimitedString(array));
			if (dataSet2 != null && dataSet2.Tables != null && 0 < dataSet2.Tables.Count && dataSet2.Tables[0] != null && dataSet2.Tables[0].Rows != null && 0 < dataSet2.Tables[0].Rows.Count)
			{
				DataTable dataTable = dataSet2.Tables[0];
				for (int j = 0; j < dataTable.Rows.Count; j++)
				{
					DataRow dataRow = dataTable.Rows[j];
					Guid aSSN_UID = (Guid)dataRow[0];
					StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow2 = dataSet.StatusApprovals.FindByASSN_UID(aSSN_UID);
					if (statusApprovalsRow2 != null)
					{
						_context.Error.AddRowErrorTag(946431087u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalsRow2, PSErrorID.GeneralSecurityAccessDenied);
					}
				}
				return false;
			}
		}
		return true;
	}

	public void UpdateStatusApprovals(StatusApprovalDataSet dataSet)
	{
		UpdateStatusApprovals(dataSet, _context.ResId);
	}

	private void UpdateStatusApprovals(StatusApprovalDataSet dataSet, Guid userID)
	{
		try
		{
			if (dataSet == null)
			{
				return;
			}
			if (!AllowUpdateStatusApprovals(dataSet, userID))
			{
				_context.Error.AddGeneralErrorTag(880424819u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
			}
			else
			{
				if (!ValidateForUpdate(dataSet) || FireApprovalsUpdating(dataSet))
				{
					return;
				}
				StatusApprovalDataSet statusApprovalDataSet = (StatusApprovalDataSet)dataSet.Clone();
				statusApprovalDataSet.Merge(dataSet);
				int num = 0;
				int num2 = 0;
				List<int> list = new List<int>();
				for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
				{
					StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
					if (DataRowState.Unchanged == statusApprovalsRow.RowState)
					{
						continue;
					}
					PSErrorInfo[] rowErrors = _context.Error.GetRowErrors(statusApprovalsRow);
					if ((rowErrors != null && rowErrors.Length != 0) || !(statusApprovalsRow.TASK_UID != statusApprovalsRow.ASSN_UID))
					{
						continue;
					}
					ProjectUsageLogging.ProjectUsageLogTag(6322188u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Assignment, "Statusing", statusApprovalsRow.ASSN_UID, "ProjGuid", statusApprovalsRow.PROJ_UID, "TaskGuid", statusApprovalsRow.TASK_UID, "ApproveOrReject", statusApprovalsRow.ASSN_TRANS_ACTION_ENUM, "TransactionType", statusApprovalsRow.ASSN_TRANS_TYPE_ENUM);
					if (_context.Dal.Operational.Statusing.UpdateStatusApprovalForManagerWithRetry(userID, statusApprovalsRow.ASSN_UID, statusApprovalsRow.ASSN_TRANS_UID, statusApprovalsRow.ASSN_TRANS_ACTION_ENUM) == 0)
					{
						_context.Error.AddRowErrorTag(880424820u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalsRow, PSErrorID.StatusingApprovalUpdateFailed);
						ProjectUsageLogging.ProjectUsageFailureLogTag(6322189u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Assignment, "Statusing", string.Format(CultureInfo.InvariantCulture, "Statusing approval update failed for {0}", new object[1] { statusApprovalsRow.ASSN_UID }));
						list.Add(i);
						continue;
					}
					switch (statusApprovalsRow.ASSN_TRANS_ACTION_ENUM)
					{
					case 1:
						num++;
						break;
					case 2:
						num2++;
						break;
					}
					ProjectUsageLogging.ProjectUsageSuccessLogTag(6322190u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Approve, ProjectUsageLogging.Entity.Assignment, "Statusing");
				}
				if (num > 0)
				{
					AuditLogger.LogAudit(_context, (SharePointAuditOperation)241, (ProjectEntity)22);
				}
				if (num2 > 0)
				{
					AuditLogger.LogAudit(_context, (SharePointAuditOperation)242, (ProjectEntity)22);
				}
				for (int num3 = list.Count - 1; num3 >= 0; num3--)
				{
					statusApprovalDataSet.StatusApprovals.RemoveStatusApprovalsRow(statusApprovalDataSet.StatusApprovals[list[num3]]);
				}
				statusApprovalDataSet.AcceptChanges();
				FireApprovalsUpdated(statusApprovalDataSet);
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153514u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, string comment)
	{
		try
		{
			if (Guid.Empty.Equals(jobID))
			{
				jobID = PSUtility.NewSequentialUid();
			}
			return QueueApplyStatusApprovals(jobID, _context.ResId, Guid.Empty, comment, checkInCheckOut: true, StatusTransactionState.Submitted);
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153515u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public void QueueApplyStatusApprovalsForProject(Guid jobID, Guid projectID, string comment)
	{
		try
		{
			if (!_context.Security.AccessCheckProjectAnyOf(new Guid[2]
			{
				PSSecurityCategoryPermission.SaveProject,
				PSSecurityCategoryPermission.AcceptTaskUpdateRequests
			}, projectID))
			{
				_context.Error.AddGeneralErrorTag(913061741u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.GeneralSecurityAccessDenied.ToString(), PSErrorID.GeneralSecurityAccessDenied);
			}
			else
			{
				QueueApplyStatusApprovals(jobID, _context.ResId, projectID, comment, checkInCheckOut: false, StatusTransactionState.InProcess);
			}
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153516u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	public StatusTransactionDataSet QueueApplyAutoStatusApprovals(Guid jobID, Guid userID, string comment)
	{
		return QueueApplyStatusApprovals(jobID, userID, Guid.Empty, comment, checkInCheckOut: true, StatusTransactionState.Submitted, bypassSecurityChecks: true);
	}

	public StatusTransactionDataSet QueueApplyAutoStatusApprovalsAndAutoPublish(Guid jobID, Guid userID, string comment, HashSet<Guid> projectsForPublish)
	{
		return QueueApplyStatusApprovals(jobID, userID, Guid.Empty, comment, checkInCheckOut: true, StatusTransactionState.Submitted, bypassSecurityChecks: true, projectsForPublish);
	}

	private StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, Guid userID, Guid projectID, string comment, bool checkInCheckOut, StatusTransactionState transactionState, bool bypassSecurityChecks = false, HashSet<Guid> projectsForPublish = null)
	{
		StatusTransactionDataSet statusTransactionDataSet = null;
		statusTransactionDataSet = ((!Guid.Empty.Equals(projectID)) ? StatusApprovalMessageHandler.ReadTransactionsForProject(_context, projectID, transactionState) : StatusApprovalMessageHandler.ReadTransactionsForManager(_context, userID, projectID, transactionState));
		if (statusTransactionDataSet == null)
		{
			_context.Error.AddGeneralErrorTag(959472751u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
		}
		else
		{
			if (Guid.Empty.Equals(projectID) || 0 < statusTransactionDataSet.StatusTransactions.Count)
			{
				StatusTransactionDataSet.StatusTransactionsRow[] rows = SortTransactionsByProjectID(statusTransactionDataSet);
				List<StatusApprovalMessage> list = new List<StatusApprovalMessage>(1);
				if (!ValidateUpdatesForApply(rows, ignoreInvalid: true, list))
				{
					return statusTransactionDataSet;
				}
				if (list.Count > 0)
				{
					FillMessages(rows, list);
					if (projectID != Guid.Empty)
					{
						bool autoPublish = ((projectsForPublish != null && projectsForPublish.Contains(projectID)) ? true : false);
						EnqueueMessage(list[0], jobID, comment, checkInCheckOut, userID, autoPublish);
					}
					else
					{
						for (int i = 0; i < list.Count; i++)
						{
							PermissionBitmask projectPermissions = _context.Security.GetProjectPermissions(list[i].ProjectID);
							if (bypassSecurityChecks || projectPermissions[PSSecurityCategoryPermission.SaveProject] || projectPermissions[PSSecurityCategoryPermission.AcceptTaskUpdateRequests])
							{
								if (i > 0)
								{
									jobID = PSUtility.NewSequentialUid();
								}
								StatusApprovalMessage statusApprovalMessage = list[i];
								bool autoPublish2 = ((projectsForPublish != null && projectsForPublish.Contains(statusApprovalMessage.ProjectID)) ? true : false);
								EnqueueMessage(statusApprovalMessage, jobID, comment, checkInCheckOut, userID, autoPublish2);
							}
							else
							{
								_context.Error.AddGeneralErrorTag(1681221729u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
							}
						}
					}
				}
				return statusTransactionDataSet;
			}
			_context.Error.AddGeneralErrorTag(959472752u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.StatusingApplyUpdatesFailed.ToString(), PSErrorID.StatusingApplyUpdatesFailed);
		}
		return null;
	}

	private static StatusTransactionDataSet.StatusTransactionsRow[] SortTransactionsByProjectID(StatusTransactionDataSet transactions)
	{
		ULS.ShipAssertTag(926365050u, ULSCat.msoulscat_PS_ProjectStatus, transactions != null);
		StatusTransactionDataSet.StatusTransactionsDataTable statusTransactions = transactions.StatusTransactions;
		StatusTransactionDataSet.StatusTransactionsRow[] array = new StatusTransactionDataSet.StatusTransactionsRow[statusTransactions.Rows.Count];
		statusTransactions.Rows.CopyTo(array, 0);
		Guid[] array2 = new Guid[statusTransactions.Rows.Count];
		for (int i = 0; i < array.Length; i++)
		{
			ref Guid reference = ref array2[i];
			reference = array[i].PROJ_UID;
		}
		Array.Sort(array2, array, 0, array.Length);
		return array;
	}

	private void EnqueueMessage(StatusApprovalMessage message, Guid jobID, string comment, bool checkInCheckOut, Guid userID, bool autoPublish)
	{
		message.JobID = jobID;
		bool flag = !checkInCheckOut;
		if (!flag)
		{
			flag = MarkStatusApprovalsAsInProcess(message, comment, userID);
		}
		if (flag)
		{
			Enqueue(message, checkInCheckOut, userID, autoPublish);
		}
		else
		{
			_context.Error.AddGeneralErrorTag(880424822u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInternalError);
		}
	}

	public StatusApprovalDataSet ReadStatusApprovalsInProcess(Guid userID)
	{
		try
		{
			if (!new Resource(_context).ValidateResUID(userID, "userID"))
			{
				return null;
			}
			return ReadStatusApprovalsHistoryCore(Guid.Empty, userID, StatusTransactionState.InProcess, StatusTransactionState.InProcess, forGrid: false, null, null);
		}
		catch (Exception ex)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153518u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			}
			throw;
		}
	}

	private StatusApprovalDataSet ReadStatusApprovalsHistoryCore(Guid projectID, Guid userID, StatusTransactionState state1, StatusTransactionState state2, bool forGrid, DateTime? startDate, DateTime? endDate)
	{
		ULS.ShipAssertTag(926365285u, ULSCat.msoulscat_PS_ProjectStatus, state1 == StatusTransactionState.InProcess || state1 == StatusTransactionState.ApplySuccessful || state1 == StatusTransactionState.ApplyFailed, "Invalid primary transaction state.");
		ULS.ShipAssertTag(926365286u, ULSCat.msoulscat_PS_ProjectStatus, state2 == StatusTransactionState.InProcess || state2 == StatusTransactionState.ApplySuccessful || state2 == StatusTransactionState.ApplyFailed, "Invalid secondary transaction state.");
		StatusApprovalDataSet statusApprovalDataSet = null;
		DAL dal = _context.Dal;
		statusApprovalDataSet = (KillSwitch.ApprovalHistoryManagerOnlyKillSwitch_IsActivated ? dal.Operational.Statusing.ReadStatusApprovalHistoryTypedWithRetry(projectID, userID, (int)state1, (int)state2, manager_only: false, startDate, endDate, _context.LCID) : dal.Operational.Statusing.ReadStatusApprovalHistoryTypedWithRetry(projectID, userID, (int)state1, (int)state2, manager_only: true, startDate, endDate, _context.LCID));
		FixHistoryDataSet(statusApprovalDataSet, forGrid);
		ValidateForRead(statusApprovalDataSet);
		return statusApprovalDataSet;
	}

	private static void FixHistoryDataSet(StatusApprovalDataSet history, bool forGrid)
	{
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected O, but got Unknown
		if (history == null || history.Tables.Count == 0)
		{
			return;
		}
		StatusApprovalDataSet.StatusApprovalsDataTable statusApprovals = history.StatusApprovals;
		if (forGrid)
		{
			statusApprovals.Columns.Add("TSpRowColor");
			AddColumnsForGrid(statusApprovals, addSelected: false);
			RenameColumnsForGrid(history);
		}
		bool[] array = new bool[statusApprovals.Columns.Count];
		for (int i = 0; i < statusApprovals.Columns.Count; i++)
		{
			array[i] = statusApprovals.Columns[i].ReadOnly;
			statusApprovals.Columns[i].ReadOnly = false;
		}
		for (int j = 0; j < statusApprovals.Rows.Count; j++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = history.StatusApprovals[j];
			if (statusApprovalsRow.IsPROJ_NAMENull())
			{
				statusApprovalsRow.PROJ_NAME = PSResourceManager.PSI.GetString("STATUSING_DELETED_PROJECT_NAME");
				if (forGrid)
				{
					statusApprovalsRow["WASSN_DELETED_IN_PROJ"] = 1;
				}
			}
			if (statusApprovalsRow.IsTASK_NAMENull())
			{
				statusApprovalsRow.TASK_NAME = PSResourceManager.PSI.GetString("STATUSING_DELETED_TASK_NAME");
			}
			if (statusApprovalsRow.ASSN_ERROR_STATUS > 0)
			{
				statusApprovalsRow["TSpRowColor"] = 1;
			}
			byte[] array2 = (statusApprovalsRow.IsTASK_CHANGE_DATANull() ? null : statusApprovalsRow.TASK_CHANGE_DATA);
			if (array2 != null)
			{
				ChangeLog changes = ChangeLog.FromBytes(new ByteArray(array2));
				FixHistoryDataSet(statusApprovalsRow, changes);
			}
			byte[] array3 = (statusApprovalsRow.IsASSN_CHANGE_DATANull() ? null : statusApprovalsRow.ASSN_CHANGE_DATA);
			if (array3 != null)
			{
				ChangeLog changes2 = ChangeLog.FromBytes(new ByteArray(array3));
				FixHistoryDataSet(statusApprovalsRow, changes2);
			}
		}
		for (int k = 0; k < statusApprovals.Columns.Count; k++)
		{
			statusApprovals.Columns[k].ReadOnly = array[k];
		}
	}

	private static void FixHistoryDataSet(StatusApprovalDataSet.StatusApprovalsRow row, ChangeLog changes)
	{
		ULS.ShipAssertTag(926365287u, ULSCat.msoulscat_PS_ProjectStatus, changes != null);
		for (int i = 0; i < changes.Count; i++)
		{
			Change change = changes[i];
			if (!(change.Value is CustomFieldData) && !(change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData))
			{
				switch (change.Pid)
				{
				case 251658243u:
					row.RES_UID = (Guid)change.Value;
					break;
				case 251658246u:
					row.ASSN_WORK = System.Convert.ToDouble(change.Value, CultureInfo.InvariantCulture);
					break;
				case 251658248u:
					row.ASSN_REM_WORK = System.Convert.ToDouble(change.Value, CultureInfo.InvariantCulture);
					break;
				case 251658250u:
					row.ASSN_ACT_WORK = System.Convert.ToDouble(change.Value, CultureInfo.InvariantCulture);
					break;
				case 251658252u:
					row.ASSN_START_DATE = System.Convert.ToDateTime(change.Value, CultureInfo.InvariantCulture);
					break;
				case 251658253u:
					row.ASSN_FINISH_DATE = System.Convert.ToDateTime(change.Value, CultureInfo.InvariantCulture);
					break;
				case 251658273u:
					row.TASK_NAME = change.Value.ToString();
					break;
				case 251658274u:
					row.ASSN_PCT_WORK_COMPLETE = System.Convert.ToInt32(change.Value, CultureInfo.InvariantCulture);
					break;
				}
			}
		}
	}

	public void DeleteStatusApprovalHistories(Guid[] historyUids)
	{
		try
		{
			if (!FireHistoryDeleting(historyUids))
			{
				DAL dal = _context.Dal;
				if (historyUids == null || 0 >= historyUids.Length)
				{
					dal.Operational.Statusing.DeleteStatusApprovalHistoryForManager(_context.ResId);
				}
				else
				{
					dal.Operational.Statusing.DeleteStatusApprovalHistories(historyUids, _context.ResId);
				}
				FireHistoryDeleted(historyUids);
			}
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(947153521u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "{0}", ex);
			throw;
		}
	}

	private bool FireHistoryDeleting(Guid[] historyUids)
	{
		Guid managerID = ((historyUids == null || 0 >= historyUids.Length) ? _context.ResId : Guid.Empty);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusDeleteHistoryPreEventArgs e = new StatusDeleteHistoryPreEventArgs(historyUids, managerID);
		return serverEventManager.Statusing.FireHistoryDeleting(_context, e)?.Cancel ?? false;
	}

	private void FireHistoryDeleted(Guid[] historyUids)
	{
		Guid managerID = ((historyUids == null || 0 >= historyUids.Length) ? _context.ResId : Guid.Empty);
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusDeleteHistoryPostEventArgs e = new StatusDeleteHistoryPostEventArgs(historyUids, managerID);
		serverEventManager.Statusing.FireHistoryDeleted(_context, e);
	}

	private bool FireApprovalsUpdating(StatusApprovalDataSet approvals)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusUpdateApprovalsPreEventArgs e = new StatusUpdateApprovalsPreEventArgs(approvals);
		return serverEventManager.Statusing.FireApprovalsUpdating(_context, e)?.Cancel ?? false;
	}

	private void FireApprovalsUpdated(StatusApprovalDataSet approvals)
	{
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusUpdateApprovalsPostEventArgs e = new StatusUpdateApprovalsPostEventArgs(approvals);
		serverEventManager.Statusing.FireApprovalsUpdated(_context, e);
	}

	public static void DeleteStatusingInformationForProject(IPlatformContext context, Guid[] projectID, bool deleteSaved, bool deleteTransactions, DateTime minDate, DateTime maxDate)
	{
		if (minDate < SqlDateTime.MinValue.Value)
		{
			minDate = SqlDateTime.MinValue.Value;
		}
		if (maxDate < SqlDateTime.MinValue.Value)
		{
			maxDate = SqlDateTime.MinValue.Value;
		}
		if (minDate > SqlDateTime.MaxValue.Value)
		{
			minDate = SqlDateTime.MaxValue.Value;
		}
		if (maxDate > SqlDateTime.MaxValue.Value)
		{
			maxDate = SqlDateTime.MaxValue.Value;
		}
		context.Dal.Operational.Statusing.DeleteStatusingInformationForProject(PSDBUtility.GuidArrayToCommaDelimitedString(projectID), deleteSaved, deleteTransactions, minDate, maxDate);
	}

	private void DeleteInvalidDelegatedAssignments(Guid projectGuid)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadInvalidUnprocessedDelegationsForProject(projectGuid);
		if (dataSet == null || dataSet.Tables == null || 0 >= dataSet.Tables.Count || dataSet.Tables[0] == null || dataSet.Tables[0].Rows == null || 0 >= dataSet.Tables[0].Rows.Count)
		{
			return;
		}
		DataTable dataTable = dataSet.Tables[0];
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[i];
			if (dataRow.IsNull("ASSN_CHANGE_DATA"))
			{
				continue;
			}
			ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray((byte[])dataRow["ASSN_CHANGE_DATA"]));
			if (changeLog == null || changeLog.DelegationID == null || 0 >= changeLog.DelegationID.Length)
			{
				continue;
			}
			StatusTransactionState statusTransactionState = (StatusTransactionState)(byte)dataRow["ASSN_TRANS_STATE_ENUM"];
			if (StatusTransactionState.Submitted == statusTransactionState || StatusTransactionState.InProcess == statusTransactionState)
			{
				_context.Dal.Operational.Statusing.DeleteSubmittedAssignment(projectGuid, (Guid)dataRow["ASSN_UID"]);
			}
			for (int j = 0; j < changeLog.DelegationID.Length; j++)
			{
				if (StatusTransactionState.Submitted == statusTransactionState || StatusTransactionState.InProcess == statusTransactionState)
				{
					_context.Dal.Operational.Statusing.DeleteSubmittedAssignment(projectGuid, changeLog.DelegationID[j]);
				}
				_context.Dal.Operational.Statusing.DeleteSavedAssignment(projectGuid, changeLog.DelegationID[j]);
			}
		}
	}

	internal bool RebuildStatusingInformation(Guid projectID, bool fullPublish)
	{
		DAL dal = _context.Dal;
		DeleteInvalidDelegatedAssignments(projectID);
		dal.Operational.Statusing.PreprocessUpdateConflicts(projectID, fullPublish);
		bool flag = true;
		Guid[] array = ReadAssignmentConflictsFromSaved(projectID, fullPublish);
		string text = PSDBUtility.GuidArrayToCommaDelimitedString(array);
		_context.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Found {0} number of assignments marked as having conflicts. List of assignments: {1}", array.Length, text);
		if (array.Length > 0)
		{
			dal.Operational.Statusing.CreateSavedTasksForProject(projectID);
			try
			{
				flag = StatusApprovalMessageHandler.RebuildStatusingInformation(_context, projectID, fullPublish, array, StatusTransactionState.Submitted);
				if (flag)
				{
					flag = StatusApprovalMessageHandler.RebuildStatusingInformation(_context, projectID, fullPublish, array, StatusTransactionState.Saved);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
				{
					_context.Error.SendTraceTag(947153522u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Rebuilding statusing information for project: {0}, succeeded: {1}", projectID, flag.ToString());
				}
				if (flag)
				{
					dal.Working.Project.ClearManagerUpdatedFlags(projectID);
				}
			}
			finally
			{
				if (fullPublish)
				{
					_context.Dal.Operational.Statusing.UpdateSavedAssignmentsAsReadyToSubmit(projectID);
				}
				Guid guid = new Guid("A542F589-1284-4369-A4DB-2101CA4B031C");
				if (!SPKillSwitch.IsActivated(guid, "7/16/2018", "ProjectServer_FixClearUpdateConflictsFromSavedUpgradeKillSwitch") && FixClearUpdateConflictsFromSavedDatabaseUpgrade.IsInstalled(_context.Dal))
				{
					dal.Operational.Statusing.ClearUpdateConflictsFromAssignmentsSaved(array.ToSafeSet());
				}
				else
				{
					dal.Operational.Statusing.ClearUpdateConflictsFromSaved_Obsolete("", PSDBUtility.GuidArrayToCommaDelimitedString(array));
				}
			}
		}
		return flag;
	}

	private Guid[] ReadAssignmentConflictsFromSaved(Guid projectID, bool fullPublish)
	{
		DataSet dataSet = ReadUpdateConflictsFromSaved(projectID, fullPublish);
		if (dataSet != null && dataSet.Tables.Count > 0)
		{
			DataTable dataTable = dataSet.Tables[0];
			Guid[] array = new Guid[dataSet.Tables[0].Rows.Count];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				ref Guid reference = ref array[i];
				reference = (Guid)dataTable.Rows[i][1];
			}
			return array;
		}
		return new Guid[0];
	}

	private DataSet ReadUpdateConflictsFromSaved(Guid projectID, bool fullPublish)
	{
		ULS.ShipAssertTag(926365289u, ULSCat.msoulscat_PS_ProjectStatus, projectID != Guid.Empty);
		DataSet dataSet = null;
		DAL dal = _context.Dal;
		return dal.Operational.Statusing.ReadUpdateConflictsFromSaved(projectID, fullPublish);
	}

	private Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	private void Enqueue(StatusApprovalMessage message, bool checkInCheckOut, Guid userID, bool autoPublish)
	{
		try
		{
			Guid sessionID = PSUtility.NewSequentialUid();
			string sessionDescription = null;
			if (!checkInCheckOut)
			{
				_context.Dal.Working.Project.GetSessionInfo(message.ProjectID, ref sessionID, ref sessionDescription);
			}
			QueueSystem queueSystem = new QueueSystem(_context);
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.StatusApproval, QueueConstants.QueueMsgPriority.StandardPriority, message.ProjectID, message.JobID);
			if (checkInCheckOut)
			{
				queueSender.Send(new StatusApprovalCheckOutProjectMessage(message.ProjectID, sessionID, userID));
			}
			queueSender.Send(new StatusApprovalAcquireProjectWriteLockMessage(message.ProjectID, sessionID, userID, ignoreCheckOutSession: false));
			queueSender.Send(message);
			queueSender.Send(new StatusApprovalReleaseProjectWriteLockMessage(message.ProjectID, sessionID, userID, ignoreCheckOutSession: false));
			if (checkInCheckOut)
			{
				queueSender.Send(new StatusApprovalCheckInProjectMessage(message.ProjectID, sessionID, userID));
			}
			if (autoPublish)
			{
				queueSender.Send(new StatusApprovalAutoPublishProjectMessage(message.ProjectID));
			}
			queueSender.EndMessageGroup();
		}
		catch (CorrelationBlockedException)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153523u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Unable to enqueue status approval message for project {0} due to blocked queue correlation", message.ProjectID);
			}
		}
	}

	private static void FillMessages(StatusTransactionDataSet.StatusTransactionsRow[] rows, List<StatusApprovalMessage> messageList)
	{
		int project = 0;
		int acceptCount = 0;
		int rejectCount = 0;
		StatusApprovalMessage message = messageList[0];
		for (int i = 0; i < rows.Length; i++)
		{
			message = FillMessage(messageList, message, rows[i].PROJ_UID, rows[i].ASSN_UID, (TaskManagement.StatusApprovalType)rows[i].ASSN_TRANS_ACTION_ENUM, ref project, ref acceptCount, ref rejectCount);
		}
	}

	private static void FillMessages(StatusApprovalDataSet.StatusApprovalsDataTable updateTable, DataView updateView, List<StatusApprovalMessage> messageList)
	{
		int project = 0;
		int acceptCount = 0;
		int rejectCount = 0;
		StatusApprovalMessage message = messageList[0];
		for (int i = 0; i < updateView.Count; i++)
		{
			if (System.Convert.ToInt32(updateView[i][updateTable.ASSN_TEAM_STATUS_PENDINGColumn.Ordinal]) == 0)
			{
				Guid projectID = (Guid)updateView[i][updateTable.PROJ_UIDColumn.Ordinal];
				Guid assignmentID = (Guid)updateView[i][updateTable.ASSN_UIDColumn.Ordinal];
				TaskManagement.StatusApprovalType status = (TaskManagement.StatusApprovalType)System.Convert.ToInt32(updateView[i][updateTable.ASSN_TRANS_ACTION_ENUMColumn.Ordinal]);
				message = FillMessage(messageList, message, projectID, assignmentID, status, ref project, ref acceptCount, ref rejectCount);
			}
		}
	}

	private static StatusApprovalMessage FillMessage(List<StatusApprovalMessage> messageList, StatusApprovalMessage message, Guid projectID, Guid assignmentID, TaskManagement.StatusApprovalType status, ref int project, ref int acceptCount, ref int rejectCount)
	{
		if (projectID != message.ProjectID && (acceptCount > 0 || rejectCount > 0))
		{
			ULS.ShipAssertTag(926365291u, ULSCat.msoulscat_PS_ProjectStatus, acceptCount == message.Accepted.Length);
			ULS.ShipAssertTag(926365292u, ULSCat.msoulscat_PS_ProjectStatus, rejectCount == message.Rejected.Length);
			project++;
			if (project >= messageList.Count)
			{
				return message;
			}
			message = messageList[project];
			acceptCount = 0;
			rejectCount = 0;
		}
		switch (status)
		{
		case TaskManagement.StatusApprovalType.Accepted:
			ULS.ShipAssertTag(926365293u, ULSCat.msoulscat_PS_ProjectStatus, projectID == message.ProjectID);
			message.Accepted[acceptCount++] = assignmentID;
			break;
		case TaskManagement.StatusApprovalType.Rejected:
			ULS.ShipAssertTag(926365294u, ULSCat.msoulscat_PS_ProjectStatus, projectID == message.ProjectID);
			message.Rejected[rejectCount++] = assignmentID;
			break;
		}
		return message;
	}

	private bool MarkStatusApprovalsAsInProcess(StatusApprovalMessage message, string comment, Guid userID)
	{
		DAL dal = _context.Dal;
		Guid[] array = new Guid[message.Accepted.Length + message.Rejected.Length];
		message.Accepted.CopyTo(array, 0);
		message.Rejected.CopyTo(array, message.Accepted.Length);
		if (comment != null && comment.Length > 1000)
		{
			comment = comment.Substring(0, 1000);
		}
		int num = dal.Operational.Statusing.StatusApprovalSetPendingWithRetry(PSDBUtility.GuidArrayToCommaDelimitedString(array), message.JobID, userID, comment);
		if (num < message.Accepted.Length + message.Rejected.Length)
		{
			return false;
		}
		return true;
	}

	private bool ValidateForRead(StatusApprovalDataSet dataSet)
	{
		bool result = true;
		if (dataSet != null && dataSet.StatusApprovals.Count > 0)
		{
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>();
			for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
			{
				StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
				if (statusApprovalsRow != null && !statusApprovalsRow.IsPROJ_UIDNull())
				{
					dictionary[statusApprovalsRow.PROJ_UID] = false;
				}
			}
			Guid[] array = new Guid[dictionary.Count];
			dictionary.Keys.CopyTo(array, 0);
			Guid[] array2 = GetSecurityWorkerObject().FilterUserObjectListPermission(PSSecurityCategoryPermission.OpenProject, PSSecurityObjectType.Project, array);
			for (int j = 0; j < array2.Length; j++)
			{
				dictionary[array2[j]] = true;
			}
			for (int k = 0; k < dataSet.StatusApprovals.Rows.Count; k++)
			{
				StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow2 = dataSet.StatusApprovals[k];
				if (statusApprovalsRow2 != null && !statusApprovalsRow2.IsPROJ_UIDNull() && !dictionary[statusApprovalsRow2.PROJ_UID])
				{
					dataSet.StatusApprovals.Rows[k].Delete();
				}
			}
			dataSet.AcceptChanges();
			if (dataSet.StatusApprovals.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(895903796u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralSecurityAccessDenied);
				result = false;
			}
		}
		return result;
	}

	private bool ValidateForUpdate(StatusApprovalDataSet dataSet)
	{
		bool result = true;
		for (int i = 0; i < dataSet.StatusApprovals.Rows.Count; i++)
		{
			StatusApprovalDataSet.StatusApprovalsRow statusApprovalsRow = dataSet.StatusApprovals[i];
			if (statusApprovalsRow == null)
			{
				_context.Error.AddGeneralErrorTag(946431088u, ULSCat.msoulscat_PS_ProjectStatus, "null row", PSErrorID.GeneralRowDoesNotExist);
				result = false;
			}
			else if (!IsValidStatusApprovalType(statusApprovalsRow.ASSN_TRANS_ACTION_ENUM))
			{
				_context.Error.AddRowErrorTag(946431089u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalsRow, PSErrorID.GeneralInvalidColumnValue, "ASSN_TRANS_ACTION_ENUM");
				result = false;
			}
		}
		return result;
	}

	private static bool IsValidStatusApprovalType(short statusApprovalType)
	{
		if (statusApprovalType != 0 && statusApprovalType != 1)
		{
			return statusApprovalType == 2;
		}
		return true;
	}

	private bool ValidateUpdatesForApply(StatusTransactionDataSet.StatusTransactionsRow[] rows, bool ignoreInvalid, List<StatusApprovalMessage> queueList)
	{
		Guid guid = Guid.Empty;
		int num = 0;
		int num2 = 0;
		if (rows.Length > 0)
		{
			for (int i = 0; i < rows.Length; i++)
			{
				if (guid != rows[i].PROJ_UID && (num > 0 || num2 > 0))
				{
					queueList.Add(new StatusApprovalMessage(guid, num, num2));
					num = (num2 = 0);
				}
				switch ((TaskManagement.StatusApprovalType)rows[i].ASSN_TRANS_ACTION_ENUM)
				{
				case TaskManagement.StatusApprovalType.Accepted:
					num++;
					break;
				case TaskManagement.StatusApprovalType.Rejected:
					num2++;
					break;
				default:
					if (!ignoreInvalid)
					{
						_context.Error.AddRowErrorTag(892758121u, ULSCat.msoulscat_PS_ProjectStatus, rows[i], PSErrorID.StatusingInvalidApprovalType);
					}
					break;
				}
				guid = rows[i].PROJ_UID;
			}
			if (num > 0 || num2 > 0)
			{
				queueList.Add(new StatusApprovalMessage(guid, num, num2));
				num2 = 0;
			}
		}
		return true;
	}

	private bool ValidateUpdatesForApply(StatusApprovalDataSet.StatusApprovalsDataTable updateTable, DataView updateView, bool ignoreInvalid, List<StatusApprovalMessage> queueList)
	{
		ULS.ShipAssertTag(926365295u, ULSCat.msoulscat_PS_ProjectStatus, updateTable != null, "Cannot pass a null DataView into ValidateUpdatesForApply.");
		ULS.ShipAssertTag(926365296u, ULSCat.msoulscat_PS_ProjectStatus, updateView != null, "Cannot pass a null DataView into ValidateUpdatesForApply.");
		Guid guid = Guid.Empty;
		int num = 0;
		int num2 = 0;
		if (updateView.Count > 0)
		{
			for (int i = 0; i < updateView.Count; i++)
			{
				Guid guid2 = (Guid)updateView[i][updateTable.PROJ_UIDColumn.Ordinal];
				if (guid != guid2 && (num > 0 || num2 > 0))
				{
					queueList.Add(new StatusApprovalMessage(guid, num, num2));
					num = (num2 = 0);
				}
				if (System.Convert.ToInt32(updateView[i][updateTable.ASSN_TEAM_STATUS_PENDINGColumn.Ordinal]) == 0)
				{
					switch ((TaskManagement.StatusApprovalType)System.Convert.ToInt32(updateView[i][updateTable.ASSN_TRANS_ACTION_ENUMColumn.Ordinal]))
					{
					case TaskManagement.StatusApprovalType.Accepted:
						num++;
						break;
					case TaskManagement.StatusApprovalType.Rejected:
						num2++;
						break;
					default:
						if (!ignoreInvalid)
						{
							DataRow dr = updateTable.FindByASSN_UID((Guid)updateView[i][updateTable.ASSN_UIDColumn.Ordinal]);
							_context.Error.AddRowErrorTag(880425014u, ULSCat.msoulscat_PS_ProjectStatus, dr, PSErrorID.StatusingInvalidApprovalType);
						}
						break;
					}
				}
				guid = guid2;
			}
			if (num > 0 || num2 > 0)
			{
				queueList.Add(new StatusApprovalMessage(guid, num, num2));
				num2 = 0;
			}
		}
		return true;
	}

	private StatusApprovalDataSet ReadAllStatusApprovalsCore(Guid userID, Guid projectID, TaskManagement.StatusApprovalType filter, bool includeTasks, int depth, bool bypassSecurity = false)
	{
		StatusApprovalDataSet statusApprovalDataSet = null;
		DAL dal = _context.Dal;
		statusApprovalDataSet = ((!includeTasks) ? dal.Operational.Statusing.ReadAllStatusApprovalsForManagerNoTasksTypedWithRetry(userID, projectID, System.Convert.ToInt16(filter)) : dal.Operational.Statusing.ReadAllStatusApprovalsForManagerTypedWithRetry(userID, projectID, System.Convert.ToInt16(filter), depth));
		if (!bypassSecurity)
		{
			ValidateForRead(statusApprovalDataSet);
		}
		return statusApprovalDataSet;
	}

	public string ReadStatusApprovalPreviewForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, string acceptedAssignmentUidsText, bool includeSummaryTasks)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		try
		{
			ViewManager viewManager = new ViewManager();
			PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.PROJECT, ref viewUid);
			if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				return null;
			}
			if (!TryExtractAssignmentAndProjectUidsFromAcceptedList(acceptedAssignmentUidsText, out var projectUid, out var assignmentUids))
			{
				return null;
			}
			HandlePredecessorsColumn(viewManager.Fields);
			Filter filter = viewManager.CreateFilterObject();
			StatusApprovalPreviewPropertyGroup statusApprovalPreviewPropertyGroup = new StatusApprovalPreviewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			propertyManager.Init(viewManager, statusApprovalPreviewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "StatusApprovalPreview");
			StatusApprovalsPreviewQueryInfo statusApprovalsPreviewQueryInfo = new StatusApprovalsPreviewQueryInfo(projectUid, assignmentUids, _context, this, filter, includeSummaryTasks, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks));
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.GanttSchemeUid = new Guid("0000778e-e4d6-41ca-a604-2650686a8df2");
			gridSerializerArgs.SerializeStyles = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(statusApprovalsPreviewQueryInfo, statusApprovalPreviewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridColumns = SerializerHelpers.GetGridColumns(statusApprovalsPreviewQueryInfo, statusApprovalPreviewPropertyGroup.Fields);
			if (serializer.GridFieldMap.ContainsKey("RES_NAMES"))
			{
				serializer.GridFieldMap["RES_NAMES"].MultiValue = true;
				serializer.GridFieldMap["RES_NAMES"].CustomComparer = new ValueComparer(new PJLocalStringComparer(_context).Compare);
				serializer.GridFieldMap["RES_NAMES"].SerializeDataValue = false;
			}
			InsertPreviousColumns((List<GridColumn>)serializer.GridColumns);
			LoadStatusApprovalPreviewProperties(statusApprovalPreviewPropertyGroup, filter);
			if (serializer.GridFieldMap.ContainsKey("PREDS"))
			{
				serializer.GridFieldMap["PREDS"].MultiValue = true;
				serializer.GridFieldMap["PREDS"].CustomComparer = new ValueComparer(TaskLink.CompareTaskLinks);
				if (serializer.GridColumnMap.ContainsKey("PREDS"))
				{
					serializer.GridColumnMap["PREDS"].IsAutoFilterable = false;
				}
			}
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			if (statusApprovalsPreviewQueryInfo.AcceptedTaskUids.Count > 0)
			{
				serializer.AdditionalParams["AcceptedTaskUids"] = statusApprovalsPreviewQueryInfo.AcceptedTaskUids.ToArray();
			}
			return Serializer.Shared.SerializeToJson((object)serializer);
		}
		catch (PcsManagerException)
		{
			return string.Empty;
		}
	}

	private bool TryExtractAssignmentAndProjectUidsFromAcceptedList(string acceptedAssignmentUidsText, out Guid projectUid, out List<Guid> assignmentUids)
	{
		string[] array = acceptedAssignmentUidsText.Split(',');
		bool result = true;
		projectUid = Guid.Empty;
		assignmentUids = new List<Guid>();
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				assignmentUids.Add(new Guid(array[i]));
			}
			catch (FormatException ex)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(959870003u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Format exception ({0}) occured while parsing status approval guid {1} for status approval preview", ex, array[i]);
				}
			}
		}
		StatusApprovalDataSet statusApprovalDataSet = ReadAllStatusApprovalsCore(_context.ResId, Guid.Empty, (TaskManagement.StatusApprovalType)(-1), includeTasks: false, 65535);
		if (assignmentUids.Any())
		{
			Guid firstAssnUid = assignmentUids[0];
			IEnumerable<StatusApprovalDataSet.StatusApprovalsRow> source = from dr in statusApprovalDataSet.StatusApprovals.Rows.OfType<StatusApprovalDataSet.StatusApprovalsRow>()
				where dr.ASSN_UID == firstAssnUid
				select dr;
			if (source.Any())
			{
				projectUid = source.First().PROJ_UID;
			}
			else
			{
				_context.Error.AddGeneralErrorTag(2208718u, ULSCat.msoulscat_PS_ProjectStatus, "No projectUid found for assignment " + assignmentUids[0], PSErrorID.StatusingInvalidPreviewData);
				result = false;
			}
		}
		return result;
	}

	private void InsertPreviousColumns(List<GridColumn> gridColumns)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.LCID);
		for (int num = gridColumns.Count - 1; num >= 0; num--)
		{
			GridColumn val = gridColumns[num];
			if (HasPreviousColumn(val.FieldKey))
			{
				GridColumn val2 = new GridColumn();
				val2.FieldKey = PreviousName(val.FieldKey);
				((BaseGridColumn)val2).ColumnKey = PreviousName(val.FieldKey);
				((BaseGridColumn)val2).Name = FriendlyPreviousName(val.FieldKey, cultureInfo);
				((BaseGridColumn)val2).Width = ((BaseGridColumn)val).Width;
				GridColumn item = val2;
				gridColumns.Insert(num, item);
			}
		}
	}

	private static void HandlePredecessorsColumn(IEnumerable<PWAViewReportField> fields)
	{
		fields.Apply(delegate(PWAViewReportField field)
		{
			if (field.FieldUID == ViewFieldUid.TaskPredecessors)
			{
				field.SQLName = "PREDS";
				field.IsCustomField = 0;
				field.ConvType = 25;
			}
		});
	}

	private static void LoadStatusApprovalPreviewProperties(StatusApprovalPreviewPropertyGroup properties, Filter filter)
	{
		SerializerHelpers.FilterFieldSetIntersect(properties.Fields, filter.Fields);
		properties.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
	}

	private DataSet PreviewStatusApprovalsCore(Guid projUid, StatusApprovalDataSet updates, Guid viewID, bool includeSummaryTasks, IEnumerable<string> requiredFields)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("PreviewStatusApprovalsCore");
		try
		{
			View view = new View(_context);
			PWAViewReportsDataSet viewDetails = view.ReadView(viewID);
			ULS.ShipAssertTag(926365814u, ULSCat.msoulscat_PS_ProjectStatus, updates != null);
			StatusApprovalDataSet.StatusApprovalsDataTable statusApprovals = updates.StatusApprovals;
			List<Guid> taskCustomFieldID = GetTaskCustomFieldID(viewDetails);
			DataSet dataSet = CreatePreviewDataSet(viewDetails, requiredFields);
			List<StatusApprovalMessage> list = new List<StatusApprovalMessage>(1);
			DataView updateView = new DataView(statusApprovals, null, "PROJ_UID", DataViewRowState.CurrentRows);
			if (!ValidateUpdatesForApply(statusApprovals, updateView, ignoreInvalid: true, list))
			{
				return dataSet;
			}
			CustomFieldDefinitionCollection cfDefs = new CustomFieldUtility(_context, DataStoreEnum.WorkingStore).LoadCustomFieldDefinitionsForProjects(new Guid[1] { projUid }, taskCustomFieldID);
			EngineSessionState sessionState = EngineSessionState.Initialized;
			string text = string.Empty;
			Guid guid = PSUtility.NewSequentialUid();
			using (CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, (Guid?)null))
			{
				try
				{
					text = calcServiceProxy.OpenProjectRemappedProject(projUid, guid, ref sessionState, EngineSessionType.StatusApprovalsOrPreview);
					if (list.Count > 0)
					{
						FillMessages(statusApprovals, updateView, list);
						updateView = null;
						using StatusApprovalMessageHandler statusApprovalMessageHandler = NewPreviewHandler(taskCustomFieldID);
						foreach (StatusApprovalMessage item in list)
						{
							StatusApprovalApplyResult result = null;
							DataSet ds = ReadProjectData(guid, dataSet.Tables["TaskPrevious"], text, readLinks: false, calcServiceProxy);
							FillTaskDataTable(ds, projUid, dataSet.Tables["TaskPrevious"]);
							statusApprovalMessageHandler.ProcessWithExistingPCSSession(item, text, out result);
							if (result != null)
							{
								FillTaskPreview(projUid, guid, dataSet, text, includeSummaryTasks, calcServiceProxy);
								CopyPreviousValuesToTaskTable(dataSet);
								List<Guid> taskUids = (from dr in dataSet.Tables["MSP_TASKS"].Rows.OfType<DataRow>()
									select dr.Field<Guid>("TASK_UID")).ToList();
								FillCustomFieldData(projUid, text, dataSet.Tables[2], taskUids, taskCustomFieldID, cfDefs, calcServiceProxy);
								IEnumerable<TaskAssignmentInfo> enumerable = null;
								enumerable = calcServiceProxy.GetAssignmentInfo(text);
								AdjustTaskPreviewData(result.Modifications, result.Accepted, dataSet.Tables["MSP_TASKS"], enumerable);
							}
						}
					}
				}
				finally
				{
					if (!string.IsNullOrEmpty(text))
					{
						calcServiceProxy.CloseProject(text, guid, ref sessionState);
					}
					else
					{
						calcServiceProxy.ForceCloseProjectActiveSession(guid);
					}
				}
			}
			return dataSet;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void CopyPreviousValuesToTaskTable(DataSet preview)
	{
		DataTable dataTable = preview.Tables["MSP_TASKS"];
		DataTable dataTable2 = preview.Tables["TaskPrevious"];
		Dictionary<Guid, DataRow> dictionary = dataTable.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr.Field<Guid>("TASK_UID"));
		foreach (DataRow row in dataTable2.Rows)
		{
			Guid key = row.Field<Guid>("TASK_UID");
			if (!dictionary.TryGetValue(key, out var value))
			{
				continue;
			}
			foreach (DataColumn column in dataTable2.Columns)
			{
				if (!(column.ColumnName == "TASK_UID") && HasPreviousColumn(column.ColumnName))
				{
					value[PreviousName(column.ColumnName)] = row[column];
				}
			}
		}
	}

	private StatusApprovalMessageHandler NewPreviewHandler(List<Guid> taskCustomFieldID)
	{
		StatusApprovalMessageHandler statusApprovalMessageHandler = new StatusApprovalMessageHandler(_context);
		statusApprovalMessageHandler.CheckInCheckOut = false;
		statusApprovalMessageHandler.EventsEnabled = false;
		statusApprovalMessageHandler.NotificationsEnabled = false;
		statusApprovalMessageHandler.UpdateEnabled = false;
		return statusApprovalMessageHandler;
	}

	private DataSet CreatePreviewDataSet(PWAViewReportsDataSet viewDetails, IEnumerable<string> requiredFields)
	{
		DataSet dataSet = new DataSet();
		dataSet.Tables.Add(CreateTaskPreviewTable(viewDetails, requiredFields));
		dataSet.Tables.Add(CreateLinkPreviewTable());
		dataSet.Tables.Add(CreateCustomFieldTable(task: true));
		dataSet.Tables.Add(CreateTaskPreviousPreviewTable());
		return dataSet;
	}

	private static string PreviousName(string columnName)
	{
		return columnName switch
		{
			"TASK_START_DATE" => "TASK_SCHED_START_PREVIOUS", 
			"TASK_FINISH_DATE" => "TASK_SCHED_FINISH_PREVIOUS", 
			"TASK_PCT_COMP" => "TASK_PCT_COMP_PREVIOUS", 
			"TASK_DUR" => "TASK_DUR_PREVIOUS", 
			"TASK_COMPLETE_THROUGH" => "TASK_COMPLETE_THROUGH_PREVIOUS", 
			_ => throw new ArgumentException("No PreviousName for column.", "columnName"), 
		};
	}

	private static string FriendlyPreviousName(string columnName, CultureInfo cult)
	{
		return columnName switch
		{
			"TASK_START_DATE" => PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_PREVIOUS_START_COLUMN_CAPTION", cult), 
			"TASK_FINISH_DATE" => PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_PREVIOUS_FINISH_COLUMN_CAPTION", cult), 
			"TASK_PCT_COMP" => PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_PREVIOUS_PCT_COMP_COLUMN_CAPTION", cult), 
			"TASK_DUR" => PSResourceManager.PSI.GetString("STATUS_APPROVAL_PREVIEW_PREVIOUS_DUR_COLUMN_CAPTION", cult), 
			_ => throw new ArgumentException("Invalid column. No previous column registered", "columnName"), 
		};
	}

	private static bool HasPreviousColumn(string columnName)
	{
		switch (columnName)
		{
		case "TASK_START_DATE":
		case "TASK_FINISH_DATE":
		case "TASK_PCT_COMP":
		case "TASK_DUR":
		case "TASK_COMPLETE_THROUGH":
			return true;
		default:
			return false;
		}
	}

	private static bool IsDisallowedColumn(string columnName)
	{
		string text;
		if ((text = columnName) != null && text == "TASK_RTF_NOTES")
		{
			return true;
		}
		return false;
	}

	private DataTable CreateTaskPreviousPreviewTable()
	{
		DataTable dataTable = new DataTable("TaskPrevious");
		dataTable.Columns.AddRange(new DataColumn[6]
		{
			new DataColumn("TASK_UID", typeof(Guid)),
			new DataColumn("TASK_START_DATE", typeof(DateTime)),
			new DataColumn("TASK_FINISH_DATE", typeof(DateTime)),
			new DataColumn("TASK_PCT_COMP", typeof(int)),
			new DataColumn("TASK_DUR", typeof(int)),
			new DataColumn("TASK_COMPLETE_THROUGH", typeof(DateTime))
		});
		return dataTable;
	}

	private DataTable CreateTaskPreviewTable(PWAViewReportsDataSet viewDetails, IEnumerable<string> requiredFields)
	{
		DataTable taskTable = new DataTable("MSP_TASKS");
		taskTable.Columns.AddRange(new DataColumn[16]
		{
			new DataColumn("PROJ_UID", typeof(Guid)),
			new DataColumn("TASK_UID", typeof(Guid)),
			new DataColumn("TASK_PARENT_UID", typeof(Guid)),
			new DataColumn("TSpRowColor", typeof(int)),
			new DataColumn("TASK_NAMEShowHL", typeof(bool)),
			new DataColumn("TASK_START_DATE", typeof(DateTime)),
			new DataColumn("TASK_FINISH_DATE", typeof(DateTime)),
			new DataColumn("TASK_PCT_COMP", typeof(int)),
			new DataColumn("TASK_DUR", typeof(int)),
			new DataColumn("TASK_COMPLETE_THROUGH", typeof(DateTime)),
			new DataColumn("TASK_OUTLINE_LEVEL", typeof(int)),
			new DataColumn(PreviousName("TASK_START_DATE"), typeof(DateTime)),
			new DataColumn(PreviousName("TASK_FINISH_DATE"), typeof(DateTime)),
			new DataColumn(PreviousName("TASK_PCT_COMP"), typeof(int)),
			new DataColumn(PreviousName("TASK_DUR"), typeof(int)),
			new DataColumn(PreviousName("TASK_COMPLETE_THROUGH"), typeof(DateTime))
		});
		if (viewDetails != null)
		{
			for (int i = 0; i < viewDetails.ViewReportFields.Count; i++)
			{
				PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = viewDetails.ViewReportFields[i];
				if (!IsDisallowedColumn(viewReportFieldsRow.WFIELD_NAME_SQL) && viewReportFieldsRow.WFIELD_IS_CUSTOM_FIELD != 1)
				{
					Type type = TextConverter.GetSystemType((ConversionType)viewReportFieldsRow.WFIELD_TEXTCONV_TYPE);
					if (type == typeof(TimeSpan))
					{
						type = typeof(int);
					}
					if (type != null && !string.IsNullOrEmpty(viewReportFieldsRow.WFIELD_NAME_SQL) && !taskTable.Columns.Contains(viewReportFieldsRow.WFIELD_NAME_SQL))
					{
						taskTable.Columns.Add(new DataColumn(viewReportFieldsRow.WFIELD_NAME_SQL, type));
					}
				}
			}
		}
		foreach (string item in requiredFields.Where((string fn) => !taskTable.Columns.Contains(fn)))
		{
			ConversionType? conversionType = ConversionTypeManager.GetConversionType(_context, item, ViewConstants.ViewType.PROJECT);
			taskTable.Columns.Add(item, (!conversionType.HasValue) ? typeof(object) : TextConverter.GetSystemType(conversionType.Value));
		}
		ManualFieldUtil.ManualFields.Where((string manualFieldKey) => taskTable.Columns.Contains(manualFieldKey)).Apply(delegate(string manualFieldKey)
		{
			taskTable.Columns.Add(new DataColumn(ManualFieldUtil.ManKeyToTextKey(manualFieldKey), typeof(string)));
			taskTable.Columns[manualFieldKey].DataType = typeof(object);
		});
		taskTable.PrimaryKey = new DataColumn[1] { taskTable.Columns["TASK_UID"] };
		return taskTable;
	}

	private static DataTable CreateLinkPreviewTable()
	{
		DataTable dataTable = new DataTable("Dependency");
		dataTable.Columns.Add(new DataColumn("LINK_PRED_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("LINK_SUCC_UID", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("LINK_TYPE", typeof(int)));
		dataTable.Columns.Add(new DataColumn("LINK_LAG", typeof(int)));
		dataTable.Columns.Add(new DataColumn("LINK_LAG_FMT", typeof(int)));
		dataTable.Columns["LINK_LAG"].DefaultValue = 0;
		dataTable.Columns["LINK_LAG_FMT"].DefaultValue = 0;
		return dataTable;
	}

	private static List<Guid> GetTaskCustomFieldID(PWAViewReportsDataSet viewDetails)
	{
		List<Guid> list = new List<Guid>(0);
		for (int i = 0; i < viewDetails.ViewReportFields.Count; i++)
		{
			PWAViewReportsDataSet.ViewReportFieldsRow viewReportFieldsRow = viewDetails.ViewReportFields[i];
			if (viewReportFieldsRow.WFIELD_IS_CUSTOM_FIELD == 1 || viewReportFieldsRow.WFIELD_IS_CUSTOM_FIELD == 2)
			{
				list.Add(viewReportFieldsRow.WFIELD_UID);
			}
		}
		return list;
	}

	private void FillTaskPreview(Guid projUid, Guid projRemappedUid, DataSet preview, string sessionIdToken, bool includeSummaryTasks, CalcServiceProxy calcServiceProxy)
	{
		DataSet dataSet = ReadProjectData(projRemappedUid, preview.Tables["MSP_TASKS"], sessionIdToken, readLinks: true, calcServiceProxy);
		FillTaskDataTable(dataSet, projUid, preview.Tables["MSP_TASKS"]);
		Guid projectSummaryTask = GetProjectSummaryTask(preview.Tables["MSP_TASKS"]);
		Project.DrilldownQueryInfo.InsertProjectUidColumn(projUid, dataSet.Tables[Project.DependencyTable]);
		DataTable dataTable = preview.Tables["Dependency"];
		dataTable.Constraints.Clear();
		dataTable.Columns.Clear();
		PSDBUtility.CopyDataTable(dataSet.Tables[Project.DependencyTable], dataTable);
		if (!includeSummaryTasks)
		{
			RemoveSummaryTasks(preview, projectSummaryTask);
		}
	}

	private Guid GetProjectSummaryTask(DataTable dataTable)
	{
		foreach (DataRow row in dataTable.Rows)
		{
			Guid guid = row.Field<Guid>("TASK_UID");
			Guid guid2 = row.Field<Guid>("TASK_PARENT_UID");
			if (guid == guid2)
			{
				return guid;
			}
		}
		ULS.SendTraceTag(1456272u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Couldn't find the summary task for the project");
		return Guid.Empty;
	}

	private DataSet ReadProjectData(Guid projRemappedUid, DataTable taskTable, string sessionIdToken, bool readLinks, CalcServiceProxy calcServiceProxy)
	{
		string[] fieldNames = (from dc in taskTable.Columns.OfType<DataColumn>()
			select dc.ColumnName into columnName
			where !IgnoreColumnInRead(columnName)
			select columnName).ToArray();
		List<Guid> customFieldUids;
		return new Project(_context).ReadProjectData(sessionIdToken, projRemappedUid, fieldNames, ProjectTableType.Task, null, null, out customFieldUids, calcServiceProxy, readLinks);
	}

	private bool IgnoreColumnInRead(string columnName)
	{
		if (!PreviousFieldNames.Contains(columnName) && !StatusingGridConstants.IsGridHighlightColumn(columnName))
		{
			return columnName == "PROJ_UID";
		}
		return true;
	}

	private void FillTaskDataTable(DataSet ds, Guid projUid, DataTable taskTable)
	{
		Project.DrilldownQueryInfo.InsertProjectUidColumn(projUid, ds.Tables[Project.MainTable]);
		Project.DrilldownQueryInfo.PrepareForTableCopy(ds.Tables[Project.MainTable], taskTable);
		PSDBUtility.CopyDataTable(ds.Tables[Project.MainTable], taskTable);
		if (taskTable.Columns.Contains("PREDS"))
		{
			taskTable.Columns.Remove("PREDS");
		}
	}

	private void RemoveSummaryTasks(DataSet resultDataSet, Guid projectSummaryID)
	{
		DataTable dataTable = resultDataSet.Tables["MSP_TASKS"];
		dataTable.AcceptChanges();
		HashSet<Guid> summaryTaskGuids = new HashSet<Guid>();
		for (int num = dataTable.Rows.Count - 1; num >= 0; num--)
		{
			DataRow dataRow = dataTable.Rows[num];
			if (dataRow.Field<bool>("TASK_IS_SUMMARY") && dataRow.Field<Guid>("TASK_UID") != projectSummaryID)
			{
				summaryTaskGuids.Add(dataRow.Field<Guid>("TASK_UID"));
				dataRow.Delete();
			}
		}
		resultDataSet.Tables[Project.DependencyTable].AcceptChanges();
		(from row in resultDataSet.Tables[Project.DependencyTable].Rows.OfType<DataRow>()
			where DoesColumnContainValue(row, "LINK_SUCC_UID", summaryTaskGuids) || DoesColumnContainValue(row, "LINK_PRED_UID", summaryTaskGuids)
			select row).Apply(delegate(DataRow row)
		{
			row.Delete();
		});
		resultDataSet.Tables["MSP_TASKS"].AcceptChanges();
		resultDataSet.Tables[Project.DependencyTable].AcceptChanges();
		(from row in resultDataSet.Tables["MSP_TASKS"].Rows.OfType<DataRow>()
			where !row.IsNull("TASK_PARENT_UID")
			select row).Apply(delegate(DataRow row)
		{
			row["TASK_PARENT_UID"] = projectSummaryID;
		});
		resultDataSet.Tables["MSP_TASKS"].AcceptChanges();
	}

	private bool DoesColumnContainValue(DataRow row, string columnName, HashSet<Guid> guids)
	{
		Guid? guid = row.Field<Guid?>(columnName);
		if (guid.HasValue)
		{
			return guids.Contains(guid.Value);
		}
		return false;
	}

	private void FillCustomFieldData(Guid projUid, string sessionToken, DataTable cfTable, List<Guid> taskUids, List<Guid> taskCustomFieldIDList, CustomFieldDefinitionCollection cfDefs, CalcServiceProxy calcServiceProxy)
	{
		DataTable dataTable = new Project(_context).ReadProjectCustomFieldData(sessionToken, projUid, taskUids, taskCustomFieldIDList, cfDefs, EntityType.Task, calcServiceProxy);
		Project.DrilldownQueryInfo.PrepareForTableCopy(dataTable, cfTable);
		PSDBUtility.CopyDataTable(dataTable, cfTable);
	}

	private void AdjustTaskPreviewData(UpdateResult updResults, StatusApprovalApplyInfo[] accepted, DataTable dtTasks, IEnumerable<TaskAssignmentInfo> taskAssnInfo)
	{
		Dictionary<Guid, Guid> assnToTaskMapping = new Dictionary<Guid, Guid>();
		foreach (TaskAssignmentInfo taskAssnEntry in taskAssnInfo)
		{
			if (taskAssnEntry.assnUids != null)
			{
				taskAssnEntry.assnUids.Apply(delegate(Guid assnUid)
				{
					assnToTaskMapping.Add(assnUid, taskAssnEntry.taskUid);
				});
			}
		}
		Dictionary<Guid, DataRow> dictionary = dtTasks.Rows.OfType<DataRow>().ToDictionary((DataRow dr) => dr.Field<Guid>("TASK_UID"));
		dtTasks.Rows.OfType<DataRow>().Apply(delegate(DataRow dr)
		{
			dr["TSpRowColor"] = 0;
		});
		ULS.ShipAssertTag(926365816u, ULSCat.msoulscat_PS_ProjectStatus, accepted != null);
		if (updResults != null && updResults.changesData != null && updResults.changesData.changes != null)
		{
			foreach (BaseChange change in updResults.changesData.changes)
			{
				if (change.entityType == EntityType.Task && change is SingleDataChange singleDataChange && IsInPreviewFilter((int)singleDataChange.PID) && dictionary.ContainsKey(change.row))
				{
					dictionary[change.row]["TSpRowColor"] = 3;
				}
			}
		}
		for (int num = 0; num < accepted.Length; num++)
		{
			if (!dictionary.TryGetValue(accepted[num].TaskID, out var value) && assnToTaskMapping.TryGetValue(accepted[num].AssignmentID, out var value2) && dictionary.ContainsKey(value2))
			{
				value = dictionary[value2];
			}
			if (value == null)
			{
				continue;
			}
			bool flag = false;
			StatusUpdateType type = accepted[num].Type;
			if (StatusApprovalMessageHandler.UsesChangeLog(type) && type != StatusUpdateType.CreateAssignment && type != StatusUpdateType.CreateTask)
			{
				if (assnToTaskMapping.ContainsKey(accepted[num].AssignmentID))
				{
					ChangeLog assignmentChangeLog = accepted[num].AssignmentChangeLog;
					flag |= assignmentChangeLog != null && assignmentChangeLog.Count > 0;
				}
				if (dictionary.ContainsKey(accepted[num].TaskID))
				{
					ChangeLog taskChangeLog = accepted[num].TaskChangeLog;
					flag |= taskChangeLog != null && taskChangeLog.Count > 0;
				}
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				value["TSpRowColor"] = 2;
				value["TASK_NAMEShowHL"] = true;
			}
		}
	}

	private static bool IsInPreviewFilter(int fieldPid)
	{
		switch (fieldPid)
		{
		case 188743680:
		case 188743682:
		case 188743684:
		case 188743685:
		case 188743687:
		case 188743690:
		case 188743699:
		case 188743708:
		case 188743709:
		case 188743711:
		case 188743712:
		case 188743713:
		case 188743715:
		case 188743716:
		case 188743721:
		case 188743722:
		case 188744963:
		case 188744964:
		case 188744968:
			return true;
		default:
			return false;
		}
	}

	public Statusing(IPlatformContext context)
		: base(context)
	{
	}

	internal static StatusColumnValidationState ValidatePid(uint pid, bool strict)
	{
		return ValidatePid(pid, strict, rebuildingStatusing: false);
	}

	internal static StatusColumnValidationState ValidatePid(uint pid, bool strict, bool rebuildingStatusing)
	{
		switch (pid)
		{
		case 251658287u:
			return StatusColumnValidationState.SpecialCase;
		case 251658242u:
			return StatusColumnValidationState.Ignore;
		case 251658243u:
			return StatusColumnValidationState.Ignore;
		case 251658273u:
			if (!rebuildingStatusing)
			{
				return StatusColumnValidationState.Set;
			}
			return StatusColumnValidationState.SpecialCase;
		case 251658246u:
		case 251658247u:
		case 251658248u:
		case 251658249u:
		case 251658250u:
		case 251658251u:
		case 251658252u:
		case 251658253u:
		case 251658256u:
		case 251658257u:
		case 251658259u:
		case 251658263u:
		case 251658264u:
		case 251658265u:
		case 251658266u:
		case 251658267u:
		case 251658274u:
		case 251658281u:
		case 251658282u:
		case 251658295u:
			return StatusColumnValidationState.Set;
		case uint.MaxValue:
		case 184549380u:
		case 184549381u:
		case 184549382u:
		case 184549383u:
		case 184549384u:
		case 184549385u:
		case 184549386u:
		case 184549387u:
		case 184549390u:
		case 184549391u:
		case 184549394u:
		case 184549395u:
		case 184549396u:
		case 184549397u:
		case 184549398u:
		case 184549399u:
		case 184549400u:
		case 184549401u:
		case 184549403u:
		case 184549405u:
		case 184549406u:
		case 184549407u:
		case 184549410u:
		case 184549411u:
		case 184549412u:
		case 184549418u:
		case 184549420u:
		case 184549421u:
		case 184549441u:
		case 184549442u:
		case 184549443u:
		case 184549444u:
		case 184549445u:
		case 184549446u:
			return StatusColumnValidationState.Set;
		default:
			if (!strict)
			{
				return StatusColumnValidationState.Ignore;
			}
			return StatusColumnValidationState.Error;
		}
	}

	public bool CheckSetDataResult(int hr)
	{
		return CheckSetDataResult(_context, hr);
	}

	public static bool CheckSetDataResult(IPlatformContext context, int hr)
	{
		PSErrorID pSErrorID;
		switch (hr)
		{
		case 134217733:
		case 134217739:
		case 134217751:
		case 134217752:
		case 134217753:
			pSErrorID = PSErrorID.StatusingSetDataValueInvalid;
			break;
		case 0:
		case 134217734:
			pSErrorID = PSErrorID.NoError;
			break;
		case 134217741:
			pSErrorID = PSErrorID.StatusingPidNotEditable;
			break;
		default:
			pSErrorID = PSErrorID.StatusingSetDataFailed;
			break;
		}
		if (pSErrorID != PSErrorID.NoError)
		{
			context.Error.AddGeneralErrorTag(880425069u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to set value.", pSErrorID, null);
		}
		return pSErrorID == PSErrorID.NoError;
	}

	private static uint GetChangeType(string value)
	{
		return value.ToLowerInvariant() switch
		{
			"cost" => 1u, 
			"date" => 6u, 
			"startdate" => 6u, 
			"finishdate" => 6u, 
			"duration" => 3u, 
			"flag" => 4u, 
			"none" => 0u, 
			"number" => 17u, 
			"text" => 8u, 
			"outlinecode" => 5u, 
			_ => 0u, 
		};
	}

	private static CustomField.LocalType GetCustomFieldType(string value)
	{
		return value.ToLowerInvariant() switch
		{
			"cost" => CustomField.LocalType.Cost, 
			"date" => CustomField.LocalType.Date, 
			"finishdate" => CustomField.LocalType.FinishDate, 
			"startdate" => CustomField.LocalType.StartDate, 
			"duration" => CustomField.LocalType.Duration, 
			"flag" => CustomField.LocalType.Flag, 
			"number" => CustomField.LocalType.Number, 
			"text" => CustomField.LocalType.Text, 
			_ => (CustomField.LocalType)0, 
		};
	}

	private static string GetCustomFieldType(CustomField.LocalType cfType)
	{
		return cfType switch
		{
			CustomField.LocalType.Cost => "Cost", 
			CustomField.LocalType.Date => "Date", 
			CustomField.LocalType.FinishDate => "FinishDate", 
			CustomField.LocalType.StartDate => "StartDate", 
			CustomField.LocalType.Duration => "Duration", 
			CustomField.LocalType.Flag => "Flag", 
			CustomField.LocalType.Number => "Number", 
			CustomField.LocalType.Text => "Text", 
			_ => throw new InvalidEnumArgumentException("invalid custom field type: " + cfType), 
		};
	}

	private static object GetObjectForChange(uint type, string value)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		switch (type)
		{
		case 0u:
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			return null;
		case 1u:
		case 2u:
		case 11u:
			return string.IsNullOrEmpty(value) ? 0.0 : System.Convert.ToDouble(value, CultureInfo.InvariantCulture);
		case 17u:
			return string.IsNullOrEmpty(value) ? 0m : System.Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		case 3u:
			return (object)(string.IsNullOrEmpty(value) ? new RelTime(0) : new RelTime(System.Convert.ToInt32(value, CultureInfo.InvariantCulture)));
		case 6u:
			if (!string.IsNullOrEmpty(value))
			{
				return DateTime.Parse(value, CultureInfo.InvariantCulture);
			}
			return null;
		case 7u:
			return (!string.IsNullOrEmpty(value)) ? System.Convert.ToInt32(value, CultureInfo.InvariantCulture) : 0;
		case 10u:
			return (!string.IsNullOrEmpty(value)) ? System.Convert.ToInt16(value, CultureInfo.InvariantCulture) : 0;
		case 4u:
			return !string.IsNullOrEmpty(value) && System.Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		case 5u:
			return new Guid(value);
		case 8u:
			return value;
		default:
			throw new ArgumentException("Statusing PSI delta changelist processing code doesn't know how to handle type: " + type, "type");
		}
	}

	private static string BuildTPCol(string prefix, DateTime start, DateTime end)
	{
		TimeSpan timeSpan = start - ValidationConst.MinProjectDate;
		TimeSpan timeSpan2 = end - ValidationConst.MinProjectDate;
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}_{2}", new object[3]
		{
			prefix,
			timeSpan.Days.ToString(CultureInfo.InvariantCulture),
			timeSpan2.Days.ToString(CultureInfo.InvariantCulture)
		});
	}

	internal Guid CreateSavedTask(DalDataAccess dataaccess, ISvrDocEdit doc, ITaskData taskData, Guid resUid)
	{
		Guid guid = PSUtility.NewSequentialUid();
		Guid taskGuid = taskData.taskGuid;
		DataSet dataSet = _context.Dal.Operational.Statusing.CreateSavedTask(taskGuid, guid, resUid);
		if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[1].Rows[0];
			Guid guid2 = (Guid)dataRow["TASK_UID"];
			if (guid2 != guid)
			{
				return guid2;
			}
			DataRow dataRow2 = dataSet.Tables[0].Rows[0];
			Guid guid3 = (Guid)dataRow2["ASSN_UID"];
			bool loggingEnabled = doc.LoggingEnabled;
			doc.LoggingEnabled = false;
			CheckSetDataResult(_context, doc.SetData(3, guid3, 251658242u, guid));
			doc.LoggingEnabled = loggingEnabled;
			return guid;
		}
		throw new ArgumentException("Statusing - Cannot create new Saved Task for resource's task modifications.", "taskData");
	}

	private void SaveChanges(SvrDoc doc, DalDataAccess dataaccess)
	{
		ProjectUsageLogging.ProjectUsageLogTag(6322191u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing", Guid.Empty);
		if (doc == null)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322192u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing", "Save changes failed. Reason: invalid document.");
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)243, (ProjectEntity)22);
		ArrayList allEntitiesChanged = doc.GetAllEntitiesChanged(1);
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>(allEntitiesChanged?.Count ?? 0);
		foreach (IAssnData item in doc.GetAllEntitiesChanged(3))
		{
			IAssnData dataForAssignment = doc.GetDataForAssignment(item.assnGuid);
			ChangeLog changeLog = doc.GetChangeLog(3, item.assnGuid);
			ChangeLog changeLog2 = doc.GetChangeLog(1, item.taskGuid);
			if (changeLog.Count == 0 && changeLog2.Count == 0)
			{
				ULS.SendTraceTag(1650614837u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Empty Changelog Found for Assignment " + item.assnGuid);
			}
			bool flag = changeLog.Count > 100000;
			ProjectUsageLogging.ProjectUsageLogTag(6322193u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Assignment, "Statusing", item.assnGuid, "ProjGuid", doc.docGuid, "TaskGuid", item.taskGuid, "IsVeryLargeChangeLog", flag);
			if (dataaccess.UpdateSavedAssignment(dataForAssignment, doc.docGuid, changeLog, newAssignment: false, setSubmissionNeeded: true) == -1)
			{
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322194u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Assignment, "Statusing", "Empty Changelog Found for Assignment");
			}
			else
			{
				ProjectUsageLogging.ProjectUsageSuccessLogTag(6322195u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.Assignment, "Statusing");
			}
			dictionary[dataForAssignment.taskGuid] = false;
		}
		foreach (ITaskData item2 in allEntitiesChanged)
		{
			ULS.ShipAssertTag(926366050u, ULSCat.msoulscat_PS_ProjectStatus, item2 != null, "Task should not be null.");
			dictionary[item2.taskGuid] = true;
		}
		foreach (KeyValuePair<Guid, bool> item3 in dictionary)
		{
			ITaskData dataForTask = doc.GetDataForTask(item3.Key);
			ChangeLog changeLog3 = null;
			if (item3.Value)
			{
				changeLog3 = doc.GetChangeLog(1, item3.Key);
				changeLog3.Guid = dataForTask.publishedGuid;
				if (item3.Value)
				{
					changeLog3.Flags = 1;
				}
			}
			if (dataaccess.UpdateSavedTask(dataForTask, doc.docGuid, _context.ResId, changeLog3) == -1)
			{
				_context.Error.AddGeneralErrorTag(880425071u, ULSCat.msoulscat_PS_ProjectStatus, "Could not save task " + dataForTask.name + " to database.", PSErrorID.StatusingTaskSaveFailed, null);
			}
		}
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6322196u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Save, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing");
	}

	private void GetCustomFieldsForStatusingViews(out Guid[] entTaskCustomFields, out Guid[] localTaskCustomFields, out Guid[] entResCustomFields, out Guid[] localResCustomFields, out Guid[] entAssnCustomFields, out Guid[] localAssnCustomFields)
	{
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary3 = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary4 = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary5 = new Dictionary<Guid, object>();
		Dictionary<Guid, object> dictionary6 = new Dictionary<Guid, object>();
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadCustomFieldsForStausingViews();
		if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count && dataSet.Tables[0] != null && dataSet.Tables[0].Rows != null && 0 < dataSet.Tables[0].Rows.Count)
		{
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				Guid guid = (Guid)row["WFIELD_UID"];
				if (!row.IsNull("MD_PROP_UID"))
				{
					Guid key = (Guid)row["MD_PROP_UID"];
					bool flag = (bool)row["MD_PROP_ROLLDOWN_TO_ASSN"];
					Guid g = (Guid)row["MD_ENT_TYPE_UID"];
					if (row.IsNull("MD_PROP_UID_SECONDARY"))
					{
						continue;
					}
					dictionary3[(Guid)row["MD_PROP_UID_SECONDARY"]] = null;
					if (flag)
					{
						if (TaskEntityTypeGuid.Equals(g))
						{
							dictionary[key] = null;
						}
						else if (EnterpriseResourceEntityTypeGuid.Equals(g))
						{
							dictionary2[key] = null;
						}
					}
				}
				else if (CustomFields.IsTaskLocalCustomField(guid))
				{
					Guid assignmentCustomFieldGuidForTaskLocalField = CustomFields.GetAssignmentCustomFieldGuidForTaskLocalField(guid);
					if (!Guid.Empty.Equals(assignmentCustomFieldGuidForTaskLocalField))
					{
						dictionary4[guid] = null;
						dictionary6[assignmentCustomFieldGuidForTaskLocalField] = null;
					}
				}
				else if (CustomFields.IsResourceLocalCustomField(guid))
				{
					Guid assignmentCustomFieldGuidForResourceLocalField = CustomFields.GetAssignmentCustomFieldGuidForResourceLocalField(guid);
					if (!Guid.Empty.Equals(assignmentCustomFieldGuidForResourceLocalField))
					{
						dictionary5[guid] = null;
						dictionary6[assignmentCustomFieldGuidForResourceLocalField] = null;
					}
				}
				else if (CustomFields.IsAssignmentLocalCustomField(guid))
				{
					dictionary6[guid] = null;
				}
			}
		}
		entTaskCustomFields = new Guid[dictionary.Count];
		dictionary.Keys.CopyTo(entTaskCustomFields, 0);
		localTaskCustomFields = new Guid[dictionary4.Count];
		dictionary4.Keys.CopyTo(localTaskCustomFields, 0);
		entResCustomFields = new Guid[dictionary2.Count];
		dictionary2.Keys.CopyTo(entResCustomFields, 0);
		localResCustomFields = new Guid[dictionary5.Count];
		dictionary5.Keys.CopyTo(localResCustomFields, 0);
		entAssnCustomFields = new Guid[dictionary3.Count];
		dictionary3.Keys.CopyTo(entAssnCustomFields, 0);
		localAssnCustomFields = new Guid[dictionary6.Count];
		dictionary6.Keys.CopyTo(localAssnCustomFields, 0);
	}

	internal bool IsAssignmentCustomField(Guid cfPID, ref Dictionary<Guid, object> entAssnCustomFields)
	{
		if (CustomFields.IsAssignmentLocalCustomField(cfPID))
		{
			return true;
		}
		if (entAssnCustomFields == null)
		{
			entAssnCustomFields = new Dictionary<Guid, object>();
			DataSet dataSet = _context.Dal.Operational.Statusing.ReadEnterpriseAssignmentCustomFieldGuids();
			if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count && dataSet.Tables[0] != null && dataSet.Tables[0].Rows != null && 0 < dataSet.Tables[0].Rows.Count)
			{
				DataTable dataTable = dataSet.Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					entAssnCustomFields[(Guid)dataRow[0]] = null;
				}
			}
		}
		return entAssnCustomFields.ContainsKey(cfPID);
	}

	public void UpdateStatus(string changexml)
	{
		UpdateStatus(changexml, determineNodeConsistencyChanges: false, out var _);
	}

	private void UpdateStatus(string changexml, bool determineNodeConsistencyChanges, out ProjectUpdatesDataSet projectUpdatesData)
	{
		UpdateStatusHelper(changexml, changexml, UPDATE_TYPE.UPDATESTATUS, determineNodeConsistencyChanges, out projectUpdatesData, doSave: true);
	}

	private int UpdateStatusHelper(string changexml, string originalxml, UPDATE_TYPE updatetype, bool determineNodeConsistencyChanges, out ProjectUpdatesDataSet projectUpdatesData, bool doSave)
	{
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		return UpdateStatusHelper(changexml, originalxml, updatetype, determineNodeConsistencyChanges, out projectUpdatesData, dalDataAccess, new Dictionary<Guid, SvrDoc>(), doSave);
	}

	private int UpdateStatusHelper(string changexml, string originalxml, UPDATE_TYPE updatetype, bool determineNodeConsistencyChanges, out ProjectUpdatesDataSet projectUpdatesData, ISvrDataAccess dataAccess, Dictionary<Guid, SvrDoc> projSvrDocs, bool doSave)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0a66: Unknown result type (might be due to invalid IL or missing references)
		SPMonitoredScope val = new SPMonitoredScope("Statusing.UpdateStatusHelper");
		try
		{
			if (determineNodeConsistencyChanges)
			{
				projectUpdatesData = new ProjectUpdatesDataSet();
			}
			else
			{
				projectUpdatesData = null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			if (UpdateChangeListSchema == null)
			{
				Stream manifestResourceStream = GetType().Assembly.GetManifestResourceStream("ChangeList.xsd");
				UpdateChangeListSchema = XmlSchema.Read(XmlReader.Create(manifestResourceStream), null);
			}
			xmlDocument.Schemas.Add(UpdateChangeListSchema);
			xmlDocument.Schemas.Compile();
			int num = 3;
			while (num > 0 && !TryParsingXML(xmlDocument, changexml, num == 1))
			{
				num--;
			}
			if (num == 0)
			{
				return 0;
			}
			DalDataAccess dalDataAccess = dataAccess as DalDataAccess;
			ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dataAccess);
			ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
			PreEventArgs e = null;
			switch (updatetype)
			{
			case UPDATE_TYPE.UPDATESTATUS:
				e = serverEventManager.Statusing.FireStatusUpdating(_context, new StatusUpdatePreEventArgs(originalxml));
				if (e != null && e.Cancel)
				{
					_context.Error.SendTraceTag(859191155u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "StatusUpdating event handler has cancelled the event.");
					return 0;
				}
				break;
			case UPDATE_TYPE.SETASSIGNMENTWORKDATA:
				e = serverEventManager.Statusing.FireAssignmentWorkDataSetting(_context, new AssignmentWorkDataSetPreEventArgs(originalxml));
				if (e != null && e.Cancel)
				{
					_context.Error.SendTraceTag(1664514403u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "AssignmentWorkDataSetting event handler has cancelled the event.");
					return 0;
				}
				break;
			}
			if (_context.Error.HasErrors)
			{
				return 0;
			}
			Dictionary<Guid, object> entAssnCustomFields = null;
			Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
			List<Guid> list = new List<Guid>();
			foreach (XmlNode childNode in xmlDocument.FirstChild.ChildNodes)
			{
				Guid guid = new Guid(childNode.Attributes["ID"].Value);
				SvrDoc value = null;
				if (!projSvrDocs.TryGetValue(guid, out value))
				{
					value = (projSvrDocs[guid] = svrEdit.InitSvrEditForDoc(guid) as SvrDoc);
				}
				if (value == null)
				{
					_context.Error.AddGeneralErrorTag(929576812u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Project GUID", PSErrorID.ProjectIDInvalid, guid);
					continue;
				}
				if (value.isVisibilityMode)
				{
					_context.Error.AddGeneralErrorTag(2361167u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to update assignment for project in visibility mode", PSErrorID.ProjectIDInvalid, guid);
					continue;
				}
				NodeConsistencyChanges nodeConsistencyChanges = new NodeConsistencyChanges(value);
				value.LoggingEnabled = true;
				value.ApplyLogOnLoad = false;
				value.LoadChangeLogOnLoad = true;
				int num2 = 0;
				foreach (XmlNode childNode2 in childNode.ChildNodes)
				{
					if (childNode2.Name == "Assn")
					{
						num2 = 3;
					}
					else
					{
						if (!(childNode2.Name == "Task"))
						{
							_context.Error.AddGeneralErrorTag(880425073u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Entity", PSErrorID.StatusingInvalidEntity, null);
							continue;
						}
						num2 = 1;
					}
					Guid guid2 = new Guid(childNode2.Attributes["ID"].Value);
					ProjCntr projCntr = null;
					IAssnData assnData = null;
					ITaskData taskData = null;
					Guid guid3 = _context.ResId;
					if (childNode2.Attributes["ResID"] != null)
					{
						guid3 = new Guid(childNode2.Attributes["ResID"].Value);
						if (!guid3.Equals(_context.ResId) && !GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.StatusBrokerPermission))
						{
							_context.Error.AddGeneralErrorTag(830107757u, ULSCat.msoulscat_PS_ProjectStatus, "ChangeXml contains ResID attribute for another user, however caller does not have permission to submit status changes on that user's behalf.", PSErrorID.GeneralSecurityAccessDenied, null);
							return 0;
						}
					}
					if (!list.Contains(guid3))
					{
						list.Add(guid3);
					}
					if (num2 == 3)
					{
						assnData = value.GetDataForAssignment(guid2);
						if (assnData == null)
						{
							_context.Error.AddGeneralErrorTag(959789168u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Assignment GUID", PSErrorID.AssignmentUidInvalid, guid2);
							continue;
						}
						if (!dictionary.ContainsKey(guid3))
						{
							dictionary.Add(guid3, new List<Guid>());
						}
						dictionary[guid3].Add(assnData.assnGuid);
						taskData = value.GetDataForTask(assnData.taskGuid);
						projCntr = value.GetAssnCntr();
						if (assnData.ownerGuid != guid3)
						{
							_context.Error.AddGeneralErrorTag(896872811u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to update an assignment they do not own", PSErrorID.GeneralSecurityAccessDenied, null);
							continue;
						}
					}
					if (num2 == 1)
					{
						taskData = value.GetDataForTask(guid2);
						projCntr = value.GetTaskCntr();
						if (!GetSecurityWorkerObject().CheckTaskAccess(guid2))
						{
							_context.Error.AddGeneralErrorTag(896872812u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to update a saved task that is not assigned to them.", PSErrorID.GeneralSecurityAccessDenied, null);
							continue;
						}
					}
					if (taskData == null)
					{
						_context.Error.AddGeneralErrorTag(880425074u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to load Task Data", PSErrorID.StatusingGetDataForTaskFailed, null);
						continue;
					}
					if (projCntr == null)
					{
						_context.Error.AddGeneralErrorTag(880425075u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to load Project Contour", PSErrorID.StatusingGetTaskOrAssnCntrFailed, null);
						continue;
					}
					if (taskData.publishedGuid == taskData.taskGuid && dalDataAccess != null)
					{
						Guid guid4 = CreateSavedTask(dalDataAccess, value, taskData, guid3);
						taskData = value.GetDataForTask(guid4);
						if (num2 == 1)
						{
							guid2 = guid4;
						}
					}
					bool flag = false;
					bool flag2 = false;
					bool fAssignmentsChanging = false;
					foreach (XmlNode childNode3 in childNode2.ChildNodes)
					{
						if (determineNodeConsistencyChanges)
						{
							bool flag3 = false;
							if (childNode3.Attributes["ChangeNumber"] != null)
							{
								try
								{
									System.Convert.ToInt32(childNode3.Attributes["ChangeNumber"].Value, CultureInfo.InvariantCulture);
								}
								catch (FormatException)
								{
									flag3 = true;
								}
								catch (OverflowException)
								{
									flag3 = true;
								}
							}
							if (flag3)
							{
								_context.Error.AddGeneralErrorTag(947350832u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeNumber in change list.", PSErrorID.StatusingInvalidChangeNumber, null);
								continue;
							}
						}
						uint num3 = uint.MaxValue;
						if (childNode3.Attributes["PID"] != null)
						{
							num3 = System.Convert.ToUInt32(childNode3.Attributes["PID"].Value, CultureInfo.InvariantCulture);
						}
						ProjProperty projProperty = null;
						projProperty = projCntr.GetPropInfoPid(num3);
						if (projProperty == null && num3 != uint.MaxValue)
						{
							_context.Error.AddGeneralErrorTag(880425076u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid property ID in change list.", PSErrorID.StatusingInvalidPIDForProjCntr, null);
							continue;
						}
						if (num2 == 3)
						{
							if (doSave && num3 == 251658293)
							{
								fAssignmentsChanging = true;
								e = serverEventManager.Statusing.FireAssignmentDeleting(_context, new StatusDeleteTaskPreEventArgs(guid, guid2, !assnData.fIsDeleted));
								if (e != null && e.Cancel)
								{
									_context.Error.SendTraceTag(1664514404u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "AssignmentDeleting event handler has cancelled the event.");
									return 0;
								}
							}
							if (assnData.fIsDeleted)
							{
								if (num3 == 251658293 && dalDataAccess != null)
								{
									if (doSave && dataAccess.DeleteAssignment(guid, guid2) == -1)
									{
										_context.Error.AddGeneralErrorTag(880425077u, ULSCat.msoulscat_PS_ProjectStatus, "Could not delete assignment " + assnData.name + " from database.  MSP_DATAEDIT_DELETE_ASSIGNMENTSAVED failed.", PSErrorID.StatusingDeleteAssnFailed, null);
									}
									break;
								}
								continue;
							}
							if (doSave && num3 == 251658293)
							{
								serverEventManager.Statusing.FireAssignmentDeleted(_context, new StatusDeleteTaskPostEventArgs(guid, guid2, !assnData.fIsDeleted));
							}
							if (assnData.fLockedByMgr)
							{
								continue;
							}
						}
						if (childNode3.Name == "Change" && projProperty != null)
						{
							try
							{
								object obj = GetObjectForChange(projProperty.type, childNode3.InnerText);
								if (num3 == 251658274 && taskData.fMilestone && assnData.wrkTotal == 0.0)
								{
									if (double.TryParse(obj.ToString(), out var result) && result > 0.0)
									{
										obj = 100;
									}
								}
								else if (num3 == 184549440)
								{
									_context.Error.AddGeneralErrorTag(1701130545u, ULSCat.msoulscat_PS_ProjectStatus, "Task mode cannot be changed through this PSI", PSErrorID.StatusingCannotChangeTaskMode, null);
									return 0;
								}
								CheckSetDataResult(value.SetData(num2, guid2, num3, obj));
							}
							catch (FormatException)
							{
								_context.Error.AddGeneralErrorTag(926366051u, ULSCat.msoulscat_PS_ProjectStatus, "One or more Change Node values were in an incorrect format.", PSErrorID.StatusingSetDataValueInvalid, null);
								return 0;
							}
						}
						if (childNode3.Name == "SimpleCustomFieldChange")
						{
							if (3 != num2)
							{
								_context.Error.AddGeneralErrorTag(929576813u, ULSCat.msoulscat_PS_ProjectStatus, "Can set only assignment custom field values.", PSErrorID.StatusingSetDataValueInvalid, null);
								continue;
							}
							try
							{
								Guid guid5 = new Guid(childNode3.Attributes["CustomFieldGuid"].Value);
								if (!IsAssignmentCustomField(guid5, ref entAssnCustomFields))
								{
									_context.Error.SendTraceTag(947153775u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "User has attempted to update a non-assignment custom field: " + guid5);
									_context.Error.AddGeneralErrorTag(946431092u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to update a non-assignment custom field: " + guid5.ToString(string.Empty, CultureInfo.InvariantCulture), PSErrorID.StatusingSetDataValueInvalid, null);
									continue;
								}
								string value2 = childNode3.Attributes["CustomFieldName"].Value;
								uint changeType = GetChangeType(childNode3.Attributes["CustomFieldType"].Value);
								CustomField.LocalType customFieldType = GetCustomFieldType(childNode3.Attributes["CustomFieldType"].Value);
								object obj2 = GetObjectForChange(changeType, childNode3.InnerText);
								if (obj2 != null && CustomField.LocalType.Duration == customFieldType && typeof(RelTime) == obj2.GetType())
								{
									obj2 = ((RelTime)obj2).Units;
								}
								CheckSetDataResult(value.SetCustomFieldName(num2, guid5, value2));
								CheckSetDataResult(value.SetCustomFieldType(num2, guid5, customFieldType));
								CheckSetDataResult(value.SetCustomFieldData(num2, guid2, guid5, obj2, isMultiValued: false));
							}
							catch (FormatException)
							{
								_context.Error.AddGeneralErrorTag(930112632u, ULSCat.msoulscat_PS_ProjectStatus, "One or more Change Node values were in an incorrect format.", PSErrorID.StatusingSetDataValueInvalid, null);
								return 0;
							}
						}
						if (childNode3.Name == "LookupTableCustomFieldChange")
						{
							if (3 != num2)
							{
								_context.Error.AddGeneralErrorTag(930112633u, ULSCat.msoulscat_PS_ProjectStatus, "Can set only assignment custom field values.", PSErrorID.StatusingSetDataValueInvalid, null);
								continue;
							}
							try
							{
								Guid guid6 = new Guid(childNode3.Attributes["CustomFieldGuid"].Value);
								if (!IsAssignmentCustomField(guid6, ref entAssnCustomFields))
								{
									_context.Error.SendTraceTag(947153776u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "User has attempted to update a non-assignment custom field: " + guid6);
									_context.Error.AddGeneralErrorTag(946431095u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to update a non-assignment custom field: " + guid6.ToString(string.Empty, CultureInfo.InvariantCulture), PSErrorID.StatusingSetDataValueInvalid, null);
									continue;
								}
								object obj3 = null;
								string value3 = childNode3.Attributes["CustomFieldName"].Value;
								GetChangeType(childNode3.Attributes["CustomFieldType"].Value);
								CustomField.LocalType customFieldType2 = GetCustomFieldType(childNode3.Attributes["CustomFieldType"].Value);
								bool flag4 = childNode3.Attributes["IsMultiValued"].Value == "1";
								List<LookupTableValueData> list2 = new List<LookupTableValueData>();
								LookupTableValueData lookupTableValueData = default(LookupTableValueData);
								foreach (XmlNode childNode4 in childNode3.ChildNodes)
								{
									Guid ltGuid = new Guid(childNode4.Attributes["Guid"].Value);
									lookupTableValueData = new LookupTableValueData(ltGuid, childNode4.InnerText);
									list2.Add(lookupTableValueData);
								}
								if (childNode3.ChildNodes.Count > 0 && Guid.Empty.Equals(lookupTableValueData.LTGuid))
								{
									_context.Error.AddGeneralErrorTag(930112816u, ULSCat.msoulscat_PS_ProjectStatus, "One or more custom field value changes did not specify lookup table values.", PSErrorID.StatusingSetDataValueInvalid, null);
									return 0;
								}
								obj3 = ((!flag4) ? ((object)lookupTableValueData) : list2);
								CheckSetDataResult(value.SetCustomFieldName(num2, guid6, value3));
								CheckSetDataResult(value.SetCustomFieldType(num2, guid6, customFieldType2));
								CheckSetDataResult(value.SetCustomFieldData(num2, guid2, guid6, obj3, isMultiValued: false));
							}
							catch (FormatException)
							{
								_context.Error.AddGeneralErrorTag(930112817u, ULSCat.msoulscat_PS_ProjectStatus, "One or more Change Node values were in an incorrect format.", PSErrorID.StatusingSetDataValueInvalid, null);
								return 0;
							}
						}
						if (childNode3.Name == "PeriodChange")
						{
							DateTime dtStart = DateTime.Parse(childNode3.Attributes["Start"].Value, CultureInfo.InvariantCulture);
							DateTime dtEnd = DateTime.Parse(childNode3.Attributes["End"].Value, CultureInfo.InvariantCulture);
							if (!double.TryParse(childNode3.InnerText, out var result2) || result2 < 0.0)
							{
								result2 = 0.0;
							}
							projCntr.SetPeriodData(guid2, num3, dtStart, dtEnd, result2, fRollup: false, fDisableSlowTaskRecompution: true);
							bool fRecomputeWork = false;
							bool fRecomputeDur = false;
							value.DoesChangeAffectTask(num3, out fRecomputeWork, out fRecomputeDur);
							if (!flag)
							{
								flag = fRecomputeWork;
							}
							if (!flag2)
							{
								flag2 = fRecomputeDur;
							}
						}
					}
					value.RecomputeTask(taskData.taskGuid, flag, flag2, bSetDirty: false, fAssignmentsChanging);
				}
				if (determineNodeConsistencyChanges)
				{
					projectUpdatesData.Merge(nodeConsistencyChanges.GetNodeConsistencyChanges().UpdatesDataSet);
				}
			}
			if (doSave)
			{
				if (dalDataAccess != null)
				{
					foreach (SvrDoc value4 in projSvrDocs.Values)
					{
						SaveChanges(value4, dalDataAccess);
					}
				}
				switch (updatetype)
				{
				case UPDATE_TYPE.UPDATESTATUS:
					serverEventManager.Statusing.FireStatusUpdated(_context, new StatusUpdatePostEventArgs(originalxml));
					break;
				case UPDATE_TYPE.SETASSIGNMENTWORKDATA:
					serverEventManager.Statusing.FireAssignmentWorkDataSet(_context, new AssignmentWorkDataSetPostEventArgs(originalxml));
					break;
				}
			}
			return 1;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool TryParsingXML(XmlDocument changedoc, string changexml, bool logAsError)
	{
		try
		{
			using XmlReader reader = XmlReader.Create(new StringReader(changexml));
			changedoc.Load(reader);
			changedoc.Validate(null);
		}
		catch (XmlSchemaValidationException ex)
		{
			if (logAsError)
			{
				_context.Error.AddGeneralErrorTag(946431090u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, ex.Message, ex.LineNumber, ex.LinePosition);
			}
			return false;
		}
		catch (XmlException ex2)
		{
			if (logAsError)
			{
				_context.Error.AddGeneralErrorTag(929576811u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, ex2.Message, ex2.LineNumber, ex2.LinePosition);
			}
			return false;
		}
		return true;
	}

	private static void UpdateAssignmentProcessStatus(ProjectUpdatesDataSet pDS, bool doSave)
	{
		if (pDS.Assignment.Rows.Count == 0)
		{
			return;
		}
		pDS.Assignment.Columns.Add("AssignmentProcessStatus", typeof(string));
		pDS.Assignment.Columns.Add("AssignmentProcessStatusCode", typeof(byte));
		foreach (ProjectUpdatesDataSet.AssignmentRow item in pDS.Assignment)
		{
			if (!string.IsNullOrEmpty(item.UPDATE_COLUMN_NAMES))
			{
				if (doSave)
				{
					item["AssignmentProcessStatus"] = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_SUBMISSION_NEEDED");
					item["AssignmentProcessStatusCode"] = (byte)2;
					item.UPDATE_COLUMN_NAMES = "AssignmentProcessStatus,AssignmentProcessStatusCode";
				}
				else
				{
					item["AssignmentProcessStatus"] = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_SAVE_NEEDED");
					item["AssignmentProcessStatusCode"] = (byte)1;
					item.UPDATE_COLUMN_NAMES += ",AssignmentProcessStatus,AssignmentProcessStatusCode";
				}
			}
		}
	}

	private void FillTimephasedData(ProjectUpdatesDataSet projectUpdatesData, Dictionary<Guid, SvrDoc> projSvrDocs, DateTime startDate, DateTime endDate, DateFormatType dateFormat)
	{
		StatusingSettingsDataSet statusingSettingsDataSet = new Admin(_context).ReadStatusingSettings();
		StatusingTimephasedPeriod[] array = BuildStatusingPeriods(startDate, endDate, statusingSettingsDataSet, dateFormat);
		string text = ((statusingSettingsDataSet.StatusingSettings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM == 1) ? "WP_" : "DP_");
		string text2 = BuildTPCol("TPD_TOTAL_WORK_", startDate, endDate);
		string text3 = BuildTPCol("TPD_TOTAL_ACTUAL_", startDate, endDate);
		string text4 = BuildTPCol("TPD_TOTAL_OVERTIME_", startDate, endDate);
		projectUpdatesData.Assignment.Columns.Add(text2, typeof(double));
		projectUpdatesData.Assignment.Columns.Add(text3, typeof(double));
		projectUpdatesData.Assignment.Columns.Add(text4, typeof(double));
		Dictionary<DateTime, string> dictionary = new Dictionary<DateTime, string>(array.Length);
		StatusingTimephasedPeriod[] array2 = array;
		foreach (StatusingTimephasedPeriod statusingTimephasedPeriod in array2)
		{
			string text5 = text + statusingTimephasedPeriod.ColumnName;
			projectUpdatesData.Assignment.Columns.Add("TPD_WORK_" + text5, typeof(double));
			projectUpdatesData.Assignment.Columns.Add("TPD_ACT_WORK_" + text5, typeof(double));
			projectUpdatesData.Assignment.Columns.Add("TPD_ACT_OVT_WORK_" + text5, typeof(double));
			dictionary.Add(statusingTimephasedPeriod.StartDate, text5);
		}
		foreach (ProjectUpdatesDataSet.AssignmentRow item in projectUpdatesData.Assignment)
		{
			Guid pROJ_UID = item.PROJ_UID;
			Guid aSSN_UID = item.ASSN_UID;
			SvrDoc svrDoc = projSvrDocs[pROJ_UID];
			AssnCntr assnCntr = svrDoc.GetAssnCntr();
			AssnNode assnNode = assnCntr.FindAssnNode(aSSN_UID);
			StringBuilder stringBuilder = new StringBuilder();
			item[text2] = assnCntr.GetPeriodWork(assnNode, startDate, endDate);
			item[text3] = assnCntr.GetPeriodActualWork(assnNode, startDate, endDate);
			item[text4] = assnCntr.GetPeriodActualOvtWork(assnNode, startDate, endDate);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0},{1},{2}", new object[3] { text2, text3, text4 });
			StatusingTimephasedPeriod[] array3 = array;
			foreach (StatusingTimephasedPeriod statusingTimephasedPeriod2 in array3)
			{
				string text6 = "TPD_WORK_" + dictionary[statusingTimephasedPeriod2.StartDate];
				string text7 = "TPD_ACT_WORK_" + dictionary[statusingTimephasedPeriod2.StartDate];
				string text8 = "TPD_ACT_OVT_WORK_" + dictionary[statusingTimephasedPeriod2.StartDate];
				DateTime dateTime = statusingTimephasedPeriod2.FinishDate.AddDays(1.0);
				item[text6] = assnCntr.GetPeriodWork(assnNode, statusingTimephasedPeriod2.StartDate, dateTime);
				item[text7] = assnCntr.GetPeriodActualWork(assnNode, statusingTimephasedPeriod2.StartDate, dateTime);
				item[text8] = assnCntr.GetPeriodActualOvtWork(assnNode, statusingTimephasedPeriod2.StartDate, dateTime);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ",{0},{1},{2}", new object[3] { text6, text7, text8 });
			}
			item.UPDATE_COLUMN_NAMES += stringBuilder.ToString();
		}
	}

	private StatusingTimephasedPeriod[] BuildStatusingPeriods(DateTime timePhasedDataStart, DateTime timePhasedDataEnd, StatusingSettingsDataSet stSettingsDS, DateFormatType dateFormat)
	{
		DayOfWeek weekStart = (DayOfWeek)((stSettingsDS.StatusingSettings.Count > 0) ? stSettingsDS.StatusingSettings[0].WADMIN_WEEK_START_ON_ENUM : 0);
		StatusingReportingDisplay statusingReportingDisplay = (StatusingReportingDisplay)((stSettingsDS.StatusingSettings.Count > 0) ? stSettingsDS.StatusingSettings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM : 0);
		if (timePhasedDataStart > timePhasedDataEnd)
		{
			throw new ArgumentException("BuildStatusingPeriods: Start date cannot occur after end date.");
		}
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Date.DefaultFormat = dateFormat;
		OpenTimesheetMap openTimesheetMap = new OpenTimesheetMap(_context, timePhasedDataStart, timePhasedDataEnd, stSettingsDS);
		StatusingTimephasedPeriod[] array;
		switch (statusingReportingDisplay)
		{
		case StatusingReportingDisplay.Weekly:
		{
			DateTime dateTime2 = CommonFunc.AllignDateTimeToWeekStart(timePhasedDataStart, weekStart);
			int num = (timePhasedDataEnd.Date - dateTime2.Date).Days / 7 + 1;
			array = new StatusingTimephasedPeriod[num];
			for (int j = 0; j < num; j++)
			{
				DateTime date = dateTime2.AddDays(7 * j).Date;
				DateTime dateTime3 = date.AddDays(6.0);
				if (date < timePhasedDataStart)
				{
					date = timePhasedDataStart.Date;
				}
				if (dateTime3 > timePhasedDataEnd)
				{
					dateTime3 = timePhasedDataEnd.Date;
				}
				string localizedName = string.Format(Thread.CurrentThread.CurrentUICulture, PSResourceManager.PSI.GetString("TIMESHEET_WEEKLY_TITLE_FORMAT"), new object[2]
				{
					textConverter.Date.ToString(date, DateFormatType.WeekdayDayMonth),
					textConverter.Date.ToString(dateTime3, DateFormatType.WeekdayDayMonth)
				});
				array[j] = new StatusingTimephasedPeriod(string.Format(CultureInfo.InvariantCulture, "{0}#{1}", new object[2]
				{
					date.ToString("d", CultureInfo.InvariantCulture),
					dateTime3.ToString("d", CultureInfo.InvariantCulture)
				}), localizedName, date, dateTime3, openTimesheetMap.IsOpen(date, dateTime3));
			}
			break;
		}
		case StatusingReportingDisplay.Daily:
		{
			int num = timePhasedDataEnd.Subtract(timePhasedDataStart).Days + 1;
			array = new StatusingTimephasedPeriod[num];
			for (int i = 0; i < num; i++)
			{
				DateTime dateTime = timePhasedDataStart.AddDays(i);
				array[i] = new StatusingTimephasedPeriod(dateTime.ToString("d", CultureInfo.InvariantCulture), textConverter.Date.ToString(dateTime, DateFormatType.WeekdayDayMonth), dateTime, dateTime, openTimesheetMap.IsOpen(dateTime, dateTime.AddDays(1.0)));
			}
			break;
		}
		default:
			return null;
		}
		return array;
	}

	public void SubmitStatus(Guid[] updateGuids, string comment)
	{
		SubmitStatusWithResult(_context.ResId, updateGuids, comment);
	}

	public void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment)
	{
		SubmitStatusWithResult(resid, updateGuids, comment);
	}

	public string SubmitStatusJson(Guid[] updateGuids, string comment)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Statusing.SubmitStatusJson");
		try
		{
			Guid[] array = SubmitStatusWithResult(_context.ResId, updateGuids, comment);
			Dictionary<Guid, ProjectTableType> dictionary = new Dictionary<Guid, ProjectTableType>();
			Change val2 = new Change();
			string text = PSResourceManager.PSI.GetString("MYTASKS_PROCESS_STATUS_AWAITING_APPROVAL");
			Guid[] array2 = array;
			foreach (Guid guid in array2)
			{
				Prop val3 = new Prop(true, true, (object)text, text);
				PropUpdate item = new PropUpdate((object)guid, "AssignmentProcessStatus", val3);
				val2.Updates.Add((Update)(object)item);
				dictionary.Add(guid, ProjectTableType.Assignment);
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>(2);
			dictionary2["tableChangesMap"] = dictionary;
			dictionary2["changes"] = new Change[1] { val2 };
			return SerializerHelpers.SerializeWithoutCompressedGuids(dictionary2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Guid[] SubmitStatusWithResult(Guid resid, Guid[] updateGuids, string comment)
	{
		Dictionary<Guid, Guid> dictionary = SubmitStatusInternal(resid, updateGuids, comment);
		Guid[] managerUids = dictionary.Values.Select((Guid val) => val).Distinct().ToArray();
		EnqueueRulesForManagers(managerUids);
		return dictionary.Keys.ToArray();
	}

	internal Dictionary<Guid, Guid> SubmitStatusInternal(Guid resid, Guid[] updateGuids, string comment)
	{
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Expected O, but got Unknown
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Expected O, but got Unknown
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Expected O, but got Unknown
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Expected O, but got Unknown
		ProjectUsageLogging.ProjectUsageLogTag(6322197u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing", Guid.Empty);
		DataSet dataSet = null;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		dataSet = _context.Dal.Operational.Statusing.QueryTransactionDelta(resid);
		if (dataSet == null || dataSet.Tables[0].Rows.Count == 0)
		{
			return dictionary;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusSubmitPreEventArgs e = serverEventManager.Statusing.FireStatusSubmiting(_context, new StatusSubmitPreEventArgs(updateGuids, comment));
		if (e != null && e.Cancel)
		{
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322199u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing", "StatusSubmiting event handler has cancelled the event.");
			_context.Error.SendTraceTag(1664514405u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "StatusSubmiting event handler has cancelled the event.");
			return null;
		}
		if (updateGuids != null)
		{
			Array.Sort(updateGuids);
		}
		if (comment != null && comment.Length > 1000)
		{
			comment = comment.Substring(0, 1000);
		}
		Notifications notifications = new Notifications(_context);
		CompositeNotificationBuilder compositeNotificationBuilder = new CompositeNotificationBuilder();
		bool flag = _context.Security.GetGlobalPermissions()[PSSecurityGlobalPermission.StatusBrokerPermission];
		if (resid != _context.ResId && !flag)
		{
			_context.Error.AddGeneralErrorTag(896872813u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to submit an assignment they do not own.", PSErrorID.GeneralSecurityAccessDenied, null);
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322201u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.Assignment, "Statusing", "User is attempting to submit an assignment they do not own.");
			return null;
		}
		Dictionary<Guid, DataRow[]> assignmentRowsByUid = (from dr in dataSet.Tables[0].Rows.OfType<DataRow>()
			group dr by dr.Field<Guid>("ASSN_UID")).ToDictionary((IGrouping<Guid, DataRow> grouping) => grouping.Key, (IGrouping<Guid, DataRow> grouping) => grouping.ToArray());
		Guid[] source = ((updateGuids != null) ? updateGuids : assignmentRowsByUid.Keys.ToArray());
		IEnumerable<DataRow> enumerable = from g in source
			where assignmentRowsByUid.ContainsKey(g)
			select GetLatestSubmittedDeltaRow(assignmentRowsByUid[g]);
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)244, (ProjectEntity)22);
		foreach (DataRow item in enumerable)
		{
			Guid guid = (Guid)item["ASSN_UID"];
			Guid guid2 = (Guid)item["PROJ_UID"];
			Guid guid3 = (Guid)item["TASK_UID"];
			Guid guid4 = (Guid)item["ASSN_TRANS_SUBMITTER_RES_UID"];
			Guid guid5 = (Guid)item["WRES_UID_MANAGER"];
			StatusUpdateType statusUpdateType = (StatusUpdateType)(byte)item["ASSN_TRANS_TYPE_ENUM"];
			string projectName = item["PROJ_NAME"].ToString();
			string taskName = item["TASK_NAME"].ToString();
			string assignedResourceName = item["RES_NAME"].ToString();
			string projectManagerName = item["MGR_NAME"].ToString();
			DateTime assignmentStart = ((item["ASSN_START_DATE"] != DBNull.Value) ? ((DateTime)item["ASSN_START_DATE"]) : DateTime.MinValue);
			DateTime assignmentFinish = ((item["ASSN_FINISH_DATE"] != DBNull.Value) ? ((DateTime)item["ASSN_FINISH_DATE"]) : DateTime.MaxValue);
			double num = ((item["ASSN_WORK"] != DBNull.Value) ? System.Convert.ToDouble(item["ASSN_WORK"], CultureInfo.InvariantCulture) : 0.0);
			double num2 = ((item["ASSN_REM_WORK"] != DBNull.Value) ? System.Convert.ToDouble(item["ASSN_REM_WORK"], CultureInfo.InvariantCulture) : 0.0);
			ProjectUsageLogging.ProjectUsageLogTag(6322200u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.Assignment, "Statusing", guid, "ProjGuid", guid2, "TaskGuid", guid3, "UpdateType", statusUpdateType);
			if (updateGuids != null && Array.BinarySearch(updateGuids, guid) < 0)
			{
				continue;
			}
			dictionary.Add(guid, guid5);
			byte[] array = ((item["TASK_SAVE_DELTA"] == DBNull.Value) ? null : ((byte[])item["TASK_SAVE_DELTA"]));
			byte[] array2 = ((item["TASK_SUBMIT_DELTA"] == DBNull.Value) ? null : ((byte[])item["TASK_SUBMIT_DELTA"]));
			byte[] array3 = ((item["ASSN_SAVE_DELTA"] == DBNull.Value) ? null : ((byte[])item["ASSN_SAVE_DELTA"]));
			byte[] array4 = ((item["ASSN_SUBMIT_DELTA"] == DBNull.Value) ? null : ((byte[])item["ASSN_SUBMIT_DELTA"]));
			if (array == null && array3 == null && statusUpdateType == StatusUpdateType.Update)
			{
				continue;
			}
			bool flag2 = array2 != null && (array4 == null || array == null);
			byte[] array5 = null;
			byte[] array6 = null;
			if (array2 != null)
			{
				ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array));
				ChangeLog changeLog2 = ChangeLog.FromBytes(new ByteArray(array2));
				ChangeLog changeLog3 = new ChangeLog(changeLog2.EntityID, changeLog2.Guid);
				if (changeLog2 != null)
				{
					changeLog3.Add(changeLog2);
				}
				if (changeLog != null)
				{
					changeLog3.Add(changeLog);
				}
				if (flag2)
				{
					changeLog3.Flags = 1;
				}
				array5 = changeLog3.ToBytes().Data;
			}
			else
			{
				array5 = array;
			}
			if (array4 != null)
			{
				if (array3 != null)
				{
					ChangeLog changeLog4 = ChangeLog.FromBytes(new ByteArray(array4));
					ChangeLog changeLog5 = ChangeLog.FromBytes(new ByteArray(array3));
					ChangeLog changeLog6 = new ChangeLog(changeLog4.Count + changeLog5.Count, changeLog4.EntityID, changeLog4.Guid);
					changeLog6.Add(changeLog4);
					changeLog6.Add(changeLog5);
					array6 = changeLog6.ToBytes().Data;
				}
				else
				{
					array6 = array4;
				}
			}
			else
			{
				array6 = array3;
			}
			_context.Dal.Operational.Statusing.SubmitAssignmentNoResultWithRetry(guid, guid3, guid4, array5, array6, comment);
			ULS.SendTraceTag(7910431u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "SubmitAssignmentNoResultWithRetry {0}", guid);
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6322202u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.Assignment, "Statusing");
			NotificationComponent notificationComponent = null;
			switch (statusUpdateType)
			{
			case StatusUpdateType.CreateTask:
			case StatusUpdateType.CreateAssignment:
			{
				NotificationData notificationData = new ResourceSubmitsNewTaskNotificationData(_context, null, guid, guid2, projectName, guid3, taskName, guid4, assignedResourceName, guid5, projectManagerName, assignmentStart, assignmentFinish, num / 60000.0, num2 / 60000.0);
				notifications.SendNotification(notificationData, applySubscriptionMatching: true);
				break;
			}
			case StatusUpdateType.Update:
				notificationComponent = new ResourceUpdatesAssignmentNotificationComponentData(_context, null, guid, guid2, projectName, guid3, taskName, guid4, assignedResourceName, guid5, projectManagerName, assignmentStart, assignmentFinish, num / 60000.0, num2 / 60000.0, comment);
				compositeNotificationBuilder.AddNotificationComponent(_context, notificationComponent);
				break;
			}
		}
		notifications.SendNotifications(compositeNotificationBuilder, applySubscriptionMatching: true);
		serverEventManager.Statusing.FireStatusSubmitted(_context, new StatusSubmitPostEventArgs((updateGuids != null) ? updateGuids : dictionary.Keys.ToArray(), comment));
		ProjectUsageLogging.ProjectUsageSuccessLogTag(6322203u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Submit, ProjectUsageLogging.Entity.AssignmentCollection, "Statusing");
		return dictionary;
	}

	internal void EnqueueRulesForManagers(Guid[] managerUids)
	{
		Rules rules = new Rules(_context);
		foreach (Guid guid in managerUids)
		{
			_context.Error.SendTraceTag(7910432u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "QueueProcessAllAutoRules for manager: {0}", guid);
			rules.QueueProcessAllAutoRules(PSUtility.NewSequentialUid(), guid);
		}
	}

	private DataRow GetLatestSubmittedDeltaRow(DataRow[] potentialDeltaRows)
	{
		return potentialDeltaRows.OrderByDescending((DataRow dr) => GetAssignmentTransactionSubmitDate(dr)).First();
	}

	private DateTime GetAssignmentTransactionSubmitDate(DataRow row)
	{
		DateTime? dateTime = row.Field<DateTime?>("ASSN_TRANS_SUBMIT_DATE");
		if (!dateTime.HasValue)
		{
			return DateTime.MinValue;
		}
		return dateTime.Value;
	}

	private static bool GetGuidFromNode(XmlNode node, string sAttributeName, ref Guid guid)
	{
		guid = Guid.Empty;
		if (node == null)
		{
			return false;
		}
		if (node.Attributes[sAttributeName] == null)
		{
			return false;
		}
		try
		{
			guid = new Guid(node.Attributes[sAttributeName].Value);
		}
		catch (FormatException)
		{
			return false;
		}
		return true;
	}

	public int SetAssignmentWorkData(string changeXML)
	{
		XmlDocument xmlDocument = new XmlDocument();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Changes>");
		if (setAssignmentWorkDataSchema == null)
		{
			Stream manifestResourceStream = GetType().Assembly.GetManifestResourceStream("SetAssignmentWorkData.xsd");
			setAssignmentWorkDataSchema = XmlSchema.Read(XmlReader.Create(manifestResourceStream), null);
		}
		xmlDocument.Schemas.Add(setAssignmentWorkDataSchema);
		xmlDocument.Schemas.Compile();
		try
		{
			using XmlReader reader = XmlReader.Create(new StringReader(changeXML));
			xmlDocument.Load(reader);
			xmlDocument.Validate(null);
		}
		catch (XmlSchemaValidationException ex)
		{
			_context.Error.AddGeneralErrorTag(947153777u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, ex.Message, ex.LineNumber, ex.LinePosition);
			return 0;
		}
		catch (XmlException ex2)
		{
			_context.Error.AddGeneralErrorTag(930112818u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, ex2.Message, ex2.LineNumber, ex2.LinePosition);
			return 0;
		}
		if (xmlDocument.FirstChild == null)
		{
			_context.Error.AddGeneralErrorTag(930112819u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, null);
			return 0;
		}
		if (xmlDocument.FirstChild.Name != "Changes")
		{
			_context.Error.AddGeneralErrorTag(930112820u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, null);
			return 0;
		}
		foreach (XmlNode childNode in xmlDocument.FirstChild.ChildNodes)
		{
			if (childNode.Name != "Proj")
			{
				_context.Error.AddGeneralErrorTag(930112821u, ULSCat.msoulscat_PS_ProjectStatus, "Unknown entity (Proj expected)", PSErrorID.StatusingInvalidChangelist, null);
				continue;
			}
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (!GetGuidFromNode(childNode, "ID", ref guid))
			{
				_context.Error.AddGeneralErrorTag(930112822u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid ChangeList XML", PSErrorID.StatusingInvalidChangelist, null);
				continue;
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Proj ID=\"{0}\">", new object[1] { guid.ToString("B", CultureInfo.InvariantCulture) });
			foreach (XmlNode childNode2 in childNode.ChildNodes)
			{
				double num = 0.0;
				double num2 = 0.0;
				double num3 = 0.0;
				if (childNode2.Name != "Assn")
				{
					_context.Error.AddGeneralErrorTag(930112823u, ULSCat.msoulscat_PS_ProjectStatus, "Unknown entity (Assn expected)", PSErrorID.StatusingInvalidChangelist, null);
					continue;
				}
				if (!GetGuidFromNode(childNode2, "ID", ref guid2))
				{
					_context.Error.AddGeneralErrorTag(930112824u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Assn Guid", PSErrorID.StatusingInvalidChangelist, null);
					continue;
				}
				int num4 = 0;
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Assn ID=\"{0}\">", new object[1] { guid2.ToString("B", CultureInfo.InvariantCulture) });
				foreach (XmlNode childNode3 in childNode2.ChildNodes)
				{
					if (childNode3.Name == "PeriodChange")
					{
						Guid guid3 = Guid.Empty;
						string text = "";
						foreach (XmlNode childNode4 in childNode3.ChildNodes)
						{
							try
							{
								switch (childNode4.Name)
								{
								case "ActualWork":
									stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<PeriodChange PID=\"{0}\" Start=\"{1}\" End=\"{2}\"><![CDATA[{3}]]></PeriodChange>", 251658250u.ToString(CultureInfo.InvariantCulture), childNode4.Attributes["Start"].Value, childNode4.Attributes["End"].Value, childNode4.InnerText);
									break;
								case "OvertimeWork":
									stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<PeriodChange PID=\"{0}\" Start=\"{1}\" End=\"{2}\"><![CDATA[{3}]]></PeriodChange>", 251658247u.ToString(CultureInfo.InvariantCulture), childNode4.Attributes["Start"].Value, childNode4.Attributes["End"].Value, childNode4.InnerText);
									break;
								case "Comments":
									stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", new object[2]
									{
										251658287u.ToString(CultureInfo.InvariantCulture),
										childNode4.InnerText
									});
									break;
								case "RemainingWork":
									stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", new object[2]
									{
										251658248u.ToString(CultureInfo.InvariantCulture),
										childNode4.InnerText
									});
									break;
								case "StatusGuid":
									guid3 = new Guid(childNode4.InnerText);
									num4 |= 0x40;
									break;
								case "Status":
									text = childNode4.InnerText;
									num4 |= 0x80;
									break;
								default:
									_context.Error.AddGeneralErrorTag(930112825u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid attribute for assignment period change.", PSErrorID.StatusingInvalidNameAttribute, null);
									break;
								}
							}
							catch (FormatException ex3)
							{
								_context.Error.AddGeneralErrorTag(930112866u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment period change.", PSErrorID.StatusingInvalidData, ex3.Message);
							}
							catch (InvalidCastException ex4)
							{
								_context.Error.AddGeneralErrorTag(930112867u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment period change.", PSErrorID.StatusingInvalidData, ex4.Message);
							}
							catch (ArgumentException ex5)
							{
								_context.Error.AddGeneralErrorTag(930112868u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment period change.", PSErrorID.StatusingInvalidData, ex5.Message);
							}
							catch (NullReferenceException ex6)
							{
								_context.Error.AddGeneralErrorTag(930112869u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment period change.", PSErrorID.StatusingInvalidData, ex6.Message);
							}
						}
						if ((num4 & 0xC0) == 192)
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<LookupTableCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" IsMultiValued=\"{2}\" CustomFieldName=\"{3}\" > <LookupTableValue Guid=\"{4}\"><![CDATA[{5}]]></LookupTableValue></LookupTableCustomFieldChange>", "Text", CustomField.TASK_HEALTH_MD_PROP_UID_SECONDARY.ToString("B", CultureInfo.InvariantCulture), "false", "Status", guid3, text);
						}
					}
					else if (childNode3.Name == "Change")
					{
						try
						{
							Guid guid4 = Guid.Empty;
							string text2 = "";
							foreach (XmlNode childNode5 in childNode3.ChildNodes)
							{
								switch (childNode5.Name)
								{
								case "RemainingWork":
									num3 = System.Convert.ToDouble(childNode5.InnerText);
									num4 |= 2;
									break;
								case "TotalWork":
									num = System.Convert.ToDouble(childNode5.InnerText);
									num4 |= 4;
									break;
								case "ActualWork":
									num2 = System.Convert.ToDouble(childNode5.InnerText);
									num4 |= 1;
									break;
								case "OvertimeWork":
									num4 |= 8;
									break;
								case "StatusGuid":
									guid4 = new Guid(childNode5.InnerText);
									num4 |= 0x40;
									break;
								case "Status":
									text2 = childNode5.InnerText;
									num4 |= 0x80;
									break;
								case "Comments":
									stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", new object[2]
									{
										251658287u.ToString(CultureInfo.InvariantCulture),
										childNode5.InnerText
									});
									break;
								}
							}
							if ((num4 & 0xC0) == 192)
							{
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<LookupTableCustomFieldChange CustomFieldType=\"{0}\" CustomFieldGuid=\"{1}\" IsMultiValued=\"{2}\" CustomFieldName=\"{3}\" > <LookupTableValue Guid=\"{4}\"><![CDATA[{5}]]></LookupTableValue></LookupTableCustomFieldChange>", "Text", CustomField.TASK_HEALTH_MD_PROP_UID_SECONDARY.ToString("B", CultureInfo.InvariantCulture), "false", "Status", guid4, text2);
							}
							if ((num4 & 7) == 7)
							{
								if (num2 + num3 != num || num2 < 0.0 || num3 < 0.0 || num < 0.0)
								{
									_context.Error.AddGeneralErrorTag(947153779u, ULSCat.msoulscat_PS_ProjectStatus, "Work values are inconsistent", PSErrorID.StatusingInvalidUpdateData, null);
									continue;
								}
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", new object[2]
								{
									251658250u.ToString(CultureInfo.InvariantCulture),
									num2.ToString()
								});
								stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Change PID=\"{0}\"><![CDATA[{1}]]></Change>", new object[2]
								{
									251658248u.ToString(CultureInfo.InvariantCulture),
									num3.ToString()
								});
							}
							else
							{
								_context.Error.AddGeneralErrorTag(930112877u, ULSCat.msoulscat_PS_ProjectStatus, "Missing work values for assignment change.", PSErrorID.StatusingInvalidWorkData, null);
							}
						}
						catch (FormatException ex7)
						{
							_context.Error.AddGeneralErrorTag(930112871u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment change.", PSErrorID.StatusingInvalidData, ex7.Message);
						}
						catch (InvalidCastException ex8)
						{
							_context.Error.AddGeneralErrorTag(930112872u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment change.", PSErrorID.StatusingInvalidData, ex8.Message);
						}
						catch (ArgumentException ex9)
						{
							_context.Error.AddGeneralErrorTag(930112873u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment change.", PSErrorID.StatusingInvalidData, ex9.Message);
						}
						catch (NullReferenceException ex10)
						{
							_context.Error.AddGeneralErrorTag(930112874u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid XML data for assignment change.", PSErrorID.StatusingInvalidData, ex10.Message);
						}
					}
					else
					{
						_context.Error.AddGeneralErrorTag(930112875u, ULSCat.msoulscat_PS_ProjectStatus, "Unknown entity (Change or PeriodChange expected)", PSErrorID.StatusingInvalidChangelist, null);
					}
				}
				stringBuilder.Append("</Assn>");
			}
			stringBuilder.Append("</Proj>");
		}
		stringBuilder.Append("</Changes>");
		ProjectUpdatesDataSet projectUpdatesData;
		return UpdateStatusHelper(stringBuilder.ToString(), changeXML, UPDATE_TYPE.SETASSIGNMENTWORKDATA, determineNodeConsistencyChanges: false, out projectUpdatesData, doSave: true);
	}

	public void CreateNewAssignment(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		if (!Validate.CheckDate(dtStart))
		{
			_context.Error.AddGeneralErrorTag(880425268u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralDateNotValid, null);
		}
		else if (!Validate.CheckDate(dtFinish) && dtFinish != DateTime.MinValue)
		{
			_context.Error.AddGeneralErrorTag(880425269u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralDateNotValid, null);
		}
		else if (dtFinish < dtStart && dtFinish != DateTime.MinValue)
		{
			_context.Error.AddGeneralErrorTag(880425270u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
		}
		else
		{
			CreateNewAssignmentInternal(_context.ResId, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, 0.0, fMilestone: false, fAddToTimesheet, fSubmit, sComment);
		}
	}

	public void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		CreateNewAssignmentWithWork2(_context.ResId, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
	}

	public void CreateNewAssignmentWithWork2(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		if (dtFinish != DateTime.MinValue && dtStart != DateTime.MinValue && dtFinish < dtStart)
		{
			_context.Error.AddGeneralErrorTag(1647929187u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
		}
		else
		{
			CreateNewAssignmentInternal(resGuid, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
		}
	}

	private void CreateNewAssignmentInternal(Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double schedWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		bool flag = taskGuid == Guid.Empty;
		if (flag)
		{
			taskGuid = PSUtility.NewSequentialUid();
		}
		bool flag2 = false;
		ProjectUsageLogging.ProjectUsageLogTag(6322204u, ULSCat.msoulscat_PS_ProjectStatus, _context, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", assnGuid, "ProjGuid", projGuid, "TaskGuid", taskGuid, "IsNewTaskCreated", flag);
		if (!GetSecurityWorkerObject().CheckOnProjectTeam(resGuid, projGuid))
		{
			if (!IsTeamTasksEnhancementFeatureEnabled(_context) || flag)
			{
				_context.Error.AddGeneralErrorTag(896872814u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to request a new task for a project which they are not a team member of.", PSErrorID.GeneralSecurityAccessDenied, null);
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322205u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "User has attempted to request a new task for a project which they are not a team member of.");
				return;
			}
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.SelfAssignTeamTasks))
			{
				_context.Error.AddGeneralErrorTag(19957318u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to request a new task for a project which they are not a team member of and user does not have the Self-Assign Team Tasks permission.", PSErrorID.GeneralSecurityAccessDenied);
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(19957319u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "User has attempted to request a new task for a project which they are not a team member of and userdon't have self assign team task permission.");
				return;
			}
			DataSet dataSet = _context.Dal.Operational.Statusing.ReadTeamMembers(_context.ResId, teamResources: true);
			Guid[] enumerable = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dataSet.Tables[0], "RES_UID");
			HashSet<Guid> hashSet = new HashSet<Guid>();
			hashSet.Add(taskGuid);
			DataSet resourcesAssignmentsForTasks = _context.Dal.Operational.Statusing.GetResourcesAssignmentsForTasks(hashSet, enumerable.ToSet());
			if (resourcesAssignmentsForTasks.Tables[0].Rows.Count == 0)
			{
				_context.Error.AddGeneralErrorTag(19957320u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to request a new task for a project which they are not a team member of task is not a team task either", PSErrorID.GeneralSecurityAccessDenied);
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(19957321u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "User has attempted to request a new task for a project which they are not a team member of task is not a team task either");
				return;
			}
		}
		else if (!GetSecurityWorkerObject().CheckUserProjectPermission(projGuid, PSSecurityCategoryPermission.CreateNewTaskOrAssignment))
		{
			_context.Error.AddGeneralErrorTag(1715040882u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to request a new task for a project which they don't have access to create new tasks on.", PSErrorID.GeneralSecurityAccessDenied, null);
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322206u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "User has attempted to request a new task for a project which they don't have access to create new tasks on.");
			return;
		}
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		DataSet projectData = dalDataAccess.store.Project.GetProjectData(projGuid, assnGuid, ProjectDataType.AssignmentSaved);
		if (projectData.Tables[0].Rows.Count > 0)
		{
			_context.Error.AddGeneralErrorTag(880425271u, ULSCat.msoulscat_PS_ProjectStatus, "Specified Assignment GUID already exists in database.", PSErrorID.GeneralObjectAlreadyExists, assnGuid);
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322207u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Specified Assignment GUID already exists in database.");
			return;
		}
		List<Guid> list = new List<Guid>();
		list.Add(assnGuid);
		if (dtFinish == DateTime.MinValue && schedWork == 0.0)
		{
			dtFinish = dtStart.Date;
		}
		ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
		ISvrDocEdit svrDocEdit = svrEdit.InitSvrEditForDoc(projGuid);
		if (svrDocEdit == null)
		{
			_context.Error.AddGeneralErrorTag(959789170u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Project GUID", PSErrorID.ProjectIDInvalid, projGuid);
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322208u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Invalid Project GUID");
			return;
		}
		SvrDoc svrDoc = svrDocEdit as SvrDoc;
		if (svrDoc != null && svrDoc.isVisibilityMode)
		{
			_context.Error.AddGeneralErrorTag(2361168u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to create assignment for project in visibility mode", PSErrorID.ProjectIDInvalid, projGuid);
			ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322209u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Unable to create assignment for project in visibility mode");
			return;
		}
		if (sumTaskGuid == StatusingConst.UseProjectSummaryGuid)
		{
			_context.Dal.Working.Project.GetProjectSummaryTask(projGuid, ref sumTaskGuid);
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusCreateTaskPreEventArgs e = serverEventManager.Statusing.FireTaskCreating(_context, new StatusCreateTaskPreEventArgs(sName, projGuid, sumTaskGuid, flag ? Guid.Empty : taskGuid, assnGuid, dtStart, dtFinish, sComment));
		if (e != null && e.Cancel)
		{
			_context.Error.SendTraceTag(1664514406u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "TaskCreating event handler has cancelled the event.");
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322210u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "TaskCreating event handler has cancelled the event.");
			return;
		}
		if (svrDoc != null)
		{
			svrDoc.fNewTasksAreManual = false;
		}
		if (!flag && !CheckStatusingTaskForProjectInSavedStore(projGuid, taskGuid))
		{
			return;
		}
		svrDoc.useProjectResources = !flag2;
		CreateNewAssignmentForProject(svrDoc, resGuid, sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, schedWork, fMilestone, fSubmit, flag, sComment);
		if (!_context.Error.HasErrors)
		{
			ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
			if (fAddToTimesheet && !TimeSheet.IsTiedModeEnabled(readOnlySettings))
			{
				AddAssignmentToCurrentTimesheet(resGuid, assnGuid, sComment);
			}
			serverEventManager.Statusing.FireTaskCreated(_context, new StatusCreateTaskPostEventArgs(sName, projGuid, sumTaskGuid, taskGuid, assnGuid, dtStart, dtFinish, sComment));
			ProjectUsageLogging.ProjectUsageSuccessLogTag(6322243u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing");
		}
	}

	private bool CheckStatusingTaskForProjectInSavedStore(Guid projGuid, Guid taskGuid)
	{
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		DataSet projectData = dalDataAccess.store.Project.GetProjectData(projGuid, taskGuid, ProjectDataType.Task);
		if (projectData.Tables[0].Rows.Count <= 0)
		{
			_context.Error.AddGeneralErrorTag(829960306u, ULSCat.msoulscat_PS_ProjectStatus, "Specified Task GUID does not exist in the database.", PSErrorID.TaskNotFound, taskGuid);
			ProjectUsageLogging.ProjectUsageFailureLogTag(6322240u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Specified Task GUID does not exist in the database.");
			return false;
		}
		return true;
	}

	private void AddAssignmentToCurrentTimesheet(Guid resGuid, Guid assnGuid, string sComment)
	{
		TimePeriodDataSet currentOpenPeriod = _context.Dal.Operational.Timesheet.GetCurrentOpenPeriod(PlatformContextUtility.GetCurrentDateTime(_context));
		if (currentOpenPeriod.TimePeriods.Rows.Count <= 0)
		{
			return;
		}
		Guid wPRD_UID = ((TimePeriodDataSet.TimePeriodsRow)currentOpenPeriod.TimePeriods.Rows[0]).WPRD_UID;
		TimeSheet timeSheet = new TimeSheet(_context);
		TimesheetDataSet timesheetDataSet = timeSheet.ReadTimesheetByPeriod(resGuid, wPRD_UID, TimesheetEnum.Navigation.Current);
		if (timesheetDataSet.Headers.Rows.Count > 0)
		{
			TimesheetDataSet.HeadersRow headersRow = timesheetDataSet.Headers.Rows[0] as TimesheetDataSet.HeadersRow;
			if (headersRow.TS_STATUS_ENUM == 0 || headersRow.TS_STATUS_ENUM == 4)
			{
				TimesheetDataSet.LinesRow linesRow = timesheetDataSet.Lines.NewLinesRow();
				linesRow.TS_UID = headersRow.TS_UID;
				linesRow.TS_LINE_UID = PSUtility.NewSequentialUid();
				linesRow.TS_LINE_CLASS_UID = TimesheetConst.const_StandardLineClassGuid;
				linesRow.TS_LINE_COMMENT = sComment;
				linesRow.TS_LINE_STATUS = 3;
				linesRow.ASSN_UID = assnGuid;
				linesRow.TS_LINE_VALIDATION_TYPE = 1;
				timesheetDataSet.Lines.AddLinesRow(linesRow);
				timeSheet.UpdateTimesheet(headersRow.TS_UID, timesheetDataSet.GetChanges() as TimesheetDataSet);
			}
		}
	}

	private void CreateNewAssignmentForProject(SvrDoc svrDoc, Guid resGuid, string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double remainingWork, bool isMilestone, bool bSubmit, bool isNewTask, string comment)
	{
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		if (svrDoc == null)
		{
			_context.Error.AddGeneralErrorTag(19957322u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid parameter.", PSErrorID.GeneralInvalidValue, null);
			return;
		}
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		IProjData projData = svrDoc.GetProjData();
		svrDoc.LoggingEnabled = true;
		svrDoc.ApplyLogOnLoad = false;
		svrDoc.LoadChangeLogOnLoad = true;
		short taskType = svrDoc.taskType;
		if (isNewTask)
		{
			if (projData.dtStart.Date > dtStart.Date)
			{
				_context.Error.AddGeneralErrorTag(929576814u, ULSCat.msoulscat_PS_ProjectStatus, "New assignment must start on or after the start date of the specified project.", PSErrorID.StatusingInvalidInterval, null);
				ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322211u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "New assignment must start on or after the start date of the specified project.");
				return;
			}
		}
		else
		{
			TaskNode taskNode = svrDoc.GetTaskCntr().FindTaskNode(taskGuid);
			if (taskNode != null)
			{
				if (!taskNode.fFreeform && projData.dtStart.Date > dtStart.Date)
				{
					_context.Error.AddGeneralErrorTag(1718381881u, ULSCat.msoulscat_PS_ProjectStatus, "Assignments of automatically scheduled tasks must start on or after project start date.", PSErrorID.StatusingInvalidInterval, null);
					ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322241u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Assignments of automatically scheduled tasks must start on or after project start date.");
					return;
				}
				AssnCntr assnCntr = svrDoc.GetAssnCntr();
				Guid[] allAssnForTask = dalDataAccess.GetAllAssnForTask(projGuid, taskNode.guid);
				Guid[] array = allAssnForTask;
				foreach (Guid guid in array)
				{
					AssnNode assnNode = assnCntr.FindAssnNode(guid);
					if (assnNode.rscGuid == resGuid)
					{
						if (assnNode.fIsDeleted && assnNode.approvalStatus == 2)
						{
							dalDataAccess.DeleteAssignment(projGuid, assnNode.guid);
							break;
						}
						_context.Error.AddGeneralErrorTag(1681078374u, ULSCat.msoulscat_PS_ProjectStatus, string.Format(CultureInfo.InvariantCulture, "Specified task already contains an assignment for resource {0}", new object[1] { resGuid.ToString(string.Empty, CultureInfo.InvariantCulture) }), PSErrorID.AssignmentAlreadyExists, taskGuid);
						ProjectUsageLogging.ProjectUsageExpectedErrorTag(6322242u, ULSCat.msoulscat_PS_ProjectStatus, ProjectUsageLogging.Action.Create, ProjectUsageLogging.Entity.Assignment, "Statusing", "Specified task already contains an assignment for resource");
						return;
					}
				}
			}
		}
		TimeSpan value = new TimeSpan(projData.defaultStartTime.Hour, projData.defaultStartTime.Minute, projData.defaultStartTime.Second);
		TimeSpan value2 = new TimeSpan(projData.defaultFinishTime.Hour, projData.defaultFinishTime.Minute, projData.defaultFinishTime.Second);
		dtStart = dtStart.Date.Add(value);
		if (dtFinish != DateTime.MinValue)
		{
			dtFinish = dtFinish.Date.Add(value2);
		}
		_context.Dal.Operational.Statusing.CreateNewAssignment(taskGuid, projGuid, resGuid, assnGuid, sName);
		if (isNewTask)
		{
			ITaskData taskData = svrDoc.CreateTask(taskGuid, sumTaskGuid);
			ITaskData dataForTask = svrDoc.GetDataForTask(taskGuid);
			taskData.publishedGuid = dataForTask.publishedGuid;
			taskData.fNewTask = dataForTask.fNewTask;
			svrDoc.SetDataForTask(taskGuid, taskData);
			CheckSetDataResult(svrDoc.SetData(1, taskGuid, 184549441u, dtStart));
			CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658252u, dtStart));
			CheckSetDataResult(svrDoc.SetData(1, taskGuid, 184549403u, sName));
			CheckSetDataResult(svrDoc.SetData(1, taskGuid, 184549420u, sumTaskGuid));
			IRscData dataForResource = svrDoc.GetDataForResource(_context.ResId);
			double num = 1.0;
			if (dataForResource != null && dataForResource.unitsAvailable != 10000.0)
			{
				num = dataForResource.unitsAvailable / 10000.0;
			}
			CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658275u, num));
			if (isMilestone)
			{
				taskData.fMilestone = true;
				CheckSetDataResult(svrDoc.SetData(1, taskGuid, 184549442u, dtStart));
				CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658248u, 0));
			}
			else
			{
				if (dtFinish != DateTime.MinValue)
				{
					if (taskType == 1)
					{
						CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658253u, dtFinish));
					}
					else if (remainingWork == 0.0)
					{
						AssnCntr assnCntr2 = svrDoc.GetAssnCntr();
						AssnNode assnNode2 = assnCntr2.GetAssnNode(assnGuid);
						RelTime duration = assnCntr2.WorkTimeBetween(assnNode2, dtStart, dtFinish);
						remainingWork = CommonFunc.ComputeWork(duration, assnNode2.units);
					}
				}
				if (remainingWork > 0.0)
				{
					CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658248u, remainingWork));
				}
			}
		}
		else
		{
			TaskNode taskNode2 = svrDoc.GetTaskCntr().FindTaskNode(taskGuid);
			taskGuid = CreateSavedTask(dalDataAccess, svrDoc, taskNode2.GetTaskData(), resGuid);
			svrDoc.CreateAssignmentForStatusing(assnGuid, taskGuid, resGuid, projGuid);
			dalDataAccess.AddOrRemoveAssignmentToTask(projGuid, assnGuid, taskGuid, addAssn: true);
			AssnNode assnNode3 = svrDoc.GetAssnCntr().GetAssnNode(assnGuid);
			if (assnNode3 != null)
			{
				assnNode3.ownerGuid = resGuid;
			}
			CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658252u, dtStart));
			if (dtFinish != DateTime.MinValue)
			{
				CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658253u, dtFinish));
			}
			if (remainingWork > 0.0)
			{
				bool flag = (bool)svrDoc.GetData(1, taskGuid, 184549440u);
				if (dtFinish == DateTime.MinValue && flag)
				{
					AssnCntr assnCntr3 = svrDoc.GetAssnCntr();
					assnNode3 = assnCntr3.GetAssnNode(assnGuid);
					RelTime durSpan = CommonFunc.ComputeDuration(remainingWork, assnNode3.units);
					DateTime dateEnd = assnCntr3.GetDateEnd(assnNode3, assnNode3.dtStart, durSpan);
					CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658253u, dateEnd));
				}
				CheckSetDataResult(svrDoc.SetData(3, assnGuid, 251658248u, remainingWork));
			}
		}
		IAssnData dataForAssignment = svrDoc.GetDataForAssignment(assnGuid);
		dataForAssignment.fNewAssn = true;
		dataForAssignment.fIsNew = true;
		dalDataAccess.UpdateSavedAssignment(dataForAssignment, projGuid, svrDoc.GetChangeLog(3, assnGuid), newAssignment: false);
		ITaskData dataForTask2 = svrDoc.GetDataForTask(taskGuid);
		if (dataForTask2.publishedGuid != Guid.Empty)
		{
			dalDataAccess.UpdateSavedTask(dataForTask2, projGuid, resGuid, svrDoc.GetChangeLog(1, taskGuid));
		}
		_context.Dal.Operational.Statusing.BuildTaskHierarchy(projGuid, taskGuid);
		if (bSubmit)
		{
			SubmitStatus(new Guid[1] { assnGuid }, comment);
		}
	}

	internal static bool IsTeamTasksEnhancementFeatureEnabled(IPlatformContext context)
	{
		return ServerSettings.GetReadOnlySettings(context).GetValue<bool>("WADMIN_TEAMTASK_MULTIASSIGN");
	}

	public StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0)
	{
		if (!GetSecurityWorkerObject().CheckTaskAccess(p0))
		{
			_context.Error.AddGeneralErrorTag(896872815u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read assignment dependencies of a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		return _context.Dal.Operational.Statusing.ReadAssignmentDependencies(p0);
	}

	public StatusingTaskContactDataSet ReadTaskContacts(Guid taskGuid, Guid assnGuid)
	{
		if (!GetSecurityWorkerObject().CheckTaskAccess(taskGuid))
		{
			_context.Error.AddGeneralErrorTag(896872816u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read assignments on a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		return _context.Dal.Operational.Statusing.ReadTaskContacts(taskGuid, assnGuid);
	}

	public SummaryTaskPathDataSet ReadSummaryTaskPath(Guid p0)
	{
		if (!GetSecurityWorkerObject().CheckTaskAccess(p0))
		{
			_context.Error.AddGeneralErrorTag(896872817u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read summary task data on a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		return _context.Dal.Operational.Task.GetSummaryTaskPath(p0);
	}

	public StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return ReadStatusInternal(_context.ResId, assnid, mindate, maxdate);
	}

	public ReadStatusIncrementalResult ReadStatusForResourceIncremental(ReadStatusIncrementalQuery incrementalQuery)
	{
		if (incrementalQuery == null)
		{
			incrementalQuery = new ReadStatusIncrementalQuery();
		}
		ReadStatusIncrementalResult readStatusIncrementalResult = new ReadStatusIncrementalResult();
		Guid userGuid = _context.ContextInfo.UserGuid;
		if (userGuid != _context.ResId)
		{
			ULS.SendTraceTag(2369415u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Although user {0} is currently acting on behalf of user {1} via delegation, we are making the call to ReadStatusForResourceIncremental for user {0}.", _context.ContextInfo.UserGuid, _context.ResId);
		}
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadStatusIncremental(incrementalQuery.ExistingAssignments, userGuid);
		foreach (DataRow item in dataSet.Tables[0].Rows.OfType<DataRow>())
		{
			Guid guid = item.Field<Guid>("ASSN_UID");
			if (item.Field<AssignmentState>("ASSN_STATE") == AssignmentState.Deleted)
			{
				readStatusIncrementalResult.AddedDeletedAssignment(guid);
				continue;
			}
			readStatusIncrementalResult.AddUpdateAssignment(new AssignmentUpdate
			{
				AssignmentUid = guid,
				Name = item.Field<string>("TASK_NAME"),
				PercentComplete = item.Field<short?>("ASSN_PCT_WORK_COMPLETE"),
				ProjectName = item.Field<string>("PROJ_NAME"),
				ProjectUid = item.Field<Guid>("PROJ_UID"),
				TaskUid = item.Field<Guid>("TASK_UID"),
				WssSiteUid = item.Field<Guid?>("WSTS_SERVER_UID"),
				WssSubWebName = item.Field<string>("WPROJ_STS_SUBWEB_NAME"),
				WssListItemUid = item.Field<Guid?>("WSS_LISTITEM_UID"),
				LastProjectRevision = item.Field<int>("MOD_REV_COUNTER"),
				LastStatusingRevision = item.Field<int>("MOD_STATUS_REV_COUNTER"),
				StartDate = item.Field<DateTime?>("ASSN_START_DATE"),
				FinishDate = item.Field<DateTime?>("ASSN_FINISH_DATE"),
				ActualWork = item.Field<decimal?>("ASSN_ACT_WORK"),
				TotalWork = item.Field<decimal?>("ASSN_WORK"),
				LastModified = item.Field<DateTime?>("MOD_DATE"),
				CreatedDate = item.Field<DateTime?>("CREATED_DATE")
			});
		}
		return readStatusIncrementalResult;
	}

	public DataSet ReadStatusForAssignments(Guid[] assignmentUids)
	{
		HashSet<Guid> assnUids = new HashSet<Guid>(assignmentUids);
		Guid userGuid = _context.ContextInfo.UserGuid;
		if (userGuid != _context.ResId)
		{
			ULS.SendTraceTag(2474958u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Although user {0} is currently acting on behalf of user {1} via delegation, we are making the call to ReadStatusForAssignments for user {0}.", _context.ContextInfo.UserGuid, _context.ResId);
		}
		return _context.Dal.Operational.Statusing.ReadStatusForAssignments(assnUids, userGuid);
	}

	public StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		return ReadStatusInternal(resid, assnid, mindate, maxdate);
	}

	public StatusingDataSet ReadStatusForResources(Guid[] resourceIds)
	{
		if (resourceIds.Count() == 0)
		{
			_context.Error.AddGeneralErrorTag(17659742u, ULSCat.msoulscat_PS_ProjectStatus, "No resources to read status for", PSErrorID.GeneralInvalidValue, null);
			return null;
		}
		SPUserEngagement.WriteLog("PJO_StatusAssignment_StatusBrokerSeeTeamStatus", (Dictionary<string, object>)null);
		return _context.Dal.Operational.Statusing.ReadStatusTyped(_context.ResId, resourceIds.ToSet(), Guid.Empty, 1, 1, PSDBUtility.SqlMinDateTime, PSDBUtility.SqlMaxDateTime, _context.LCID, getAllCustomFields: true, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
	}

	private StatusingDataSet ReadStatusInternal(Guid resId, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		if (maxdate < mindate)
		{
			_context.Error.AddGeneralErrorTag(929576815u, ULSCat.msoulscat_PS_ProjectStatus, "ReadStatus requires mindate that occurs on or before maxdate", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
			return null;
		}
		DateTime dateTime = new DateTime(1753, 1, 1);
		if (mindate < dateTime)
		{
			mindate = dateTime;
		}
		return _context.Dal.Operational.Statusing.ReadStatusTyped(resId, new Guid[1] { resId }.ToSet(), assnid, 0, 0, mindate, maxdate, _context.LCID, getAllCustomFields: true, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
	}

	public StatusingDataSet ReadTeamStatus()
	{
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTeamMembers(_context.ResId, teamResources: true);
		Guid[] array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dataSet.Tables[0], "RES_UID");
		if (array == null)
		{
			return new StatusingDataSet();
		}
		return _context.Dal.Operational.Statusing.ReadStatusTyped(_context.ResId, array.ToSet(), Guid.Empty, 1, 1, PSDBUtility.SqlMinDateTime, PSDBUtility.SqlMaxDateTime, _context.LCID, getAllCustomFields: true, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty);
	}

	public StatusingDataSet ReadStatusForStatusingViews(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		if (maxdate < mindate)
		{
			_context.Error.AddGeneralErrorTag(946696301u, ULSCat.msoulscat_PS_ProjectStatus, "ReadStatus requires mindate that occurs on or before maxdate", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
			return null;
		}
		Guid[] entTaskCustomFields = null;
		Guid[] localTaskCustomFields = null;
		Guid[] entResCustomFields = null;
		Guid[] localResCustomFields = null;
		Guid[] entAssnCustomFields = null;
		Guid[] localAssnCustomFields = null;
		GetCustomFieldsForStatusingViews(out entTaskCustomFields, out localTaskCustomFields, out entResCustomFields, out localResCustomFields, out entAssnCustomFields, out localAssnCustomFields);
		return _context.Dal.Operational.Statusing.ReadStatusTyped(_context.ResId, new Guid[1] { _context.ResId }.ToSet(), assnid, 0, 0, mindate, maxdate, _context.LCID, getAllCustomFields: false, PSDBUtility.GuidArrayToCommaDelimitedString(entTaskCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(entResCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(entAssnCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localTaskCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localResCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localAssnCustomFields), useProjectResources: true);
	}

	public StatusingPageLoadDataSet ReadTimePhasedDataForAssignments(ISet<Guid> vAssnUids)
	{
		if (!UseOptimizedReadTimePhasedDataForAssignments())
		{
			return _context.Dal.Operational.Statusing.ReadTimePhasedDataForAssignments(vAssnUids);
		}
		return _context.Dal.Operational.Statusing.ReadTimePhasedDataForAssignments_OptimizedWithNoLocks(vAssnUids);
	}

	private bool UseOptimizedReadTimePhasedDataForAssignments()
	{
		if (OptimizeStatusingAssignmentTimephasedSprocDatabaseUpgrade.IsInstalled(_context.Dal) && OptimizeStatusingAssignmentTimephasedSproc2DatabaseUpgrade.IsInstalled(_context.Dal))
		{
			return ReadStatusTimephasedDataForResourceOptimizedDatabaseUpgrade.IsInstalled(_context.Dal);
		}
		return false;
	}

	public StatusingDataSet ReadTeamStatusForStatusingViews(DateTime mindate, DateTime maxdate)
	{
		if (maxdate < mindate)
		{
			_context.Error.AddGeneralErrorTag(1651210803u, ULSCat.msoulscat_PS_ProjectStatus, "ReadTeamStatusForStatusingViews requires mindate that occurs on or before maxdate", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
			return null;
		}
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTeamMembers(_context.ResId, teamResources: true);
		Guid[] array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dataSet.Tables[0], "RES_UID");
		if (array == null)
		{
			return new StatusingDataSet();
		}
		Guid[] entTaskCustomFields = null;
		Guid[] localTaskCustomFields = null;
		Guid[] entResCustomFields = null;
		Guid[] localResCustomFields = null;
		Guid[] entAssnCustomFields = null;
		Guid[] localAssnCustomFields = null;
		GetCustomFieldsForStatusingViews(out entTaskCustomFields, out localTaskCustomFields, out entResCustomFields, out localResCustomFields, out entAssnCustomFields, out localAssnCustomFields);
		return _context.Dal.Operational.Statusing.ReadStatusTyped(_context.ResId, array.ToSet(), Guid.Empty, 1, 1, mindate, maxdate, _context.LCID, getAllCustomFields: false, PSDBUtility.GuidArrayToCommaDelimitedString(entTaskCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(entResCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(entAssnCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localTaskCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localResCustomFields), PSDBUtility.GuidArrayToCommaDelimitedString(localAssnCustomFields));
	}

	public StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Statusing.ReadStatusTimephasedData");
		try
		{
			if (!GetSecurityWorkerObject().CheckUserGlobalPermission(PSSecurityGlobalPermission.StatusBrokerPermission) && !GetSecurityWorkerObject().CheckAssignmentAccess(assnid))
			{
				_context.Error.AddGeneralErrorTag(909339506u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read status timephased data on an assignment they do not own.", PSErrorID.GeneralSecurityAccessDenied, null);
				return null;
			}
			if (end < start)
			{
				_context.Error.AddGeneralErrorTag(926366054u, ULSCat.msoulscat_PS_ProjectStatus, "Start date must occur before end date on ReadStatusTimephasedData call.", PSErrorID.StatusingInvalidInterval, null);
				return null;
			}
			return ReadStatusTimephasedDataForTimesheet(new Dictionary<Guid, IEnumerable<Guid>> { 
			{
				projid,
				new Guid[1] { assnid }
			} }, start, end, intervalInMinutes);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool IsValidTimephasedDataInterval(DateTime start, DateTime end, long intervalInMinutes)
	{
		if (intervalInMinutes <= 0 || intervalInMinutes > 34713360)
		{
			_context.Error.AddGeneralErrorTag(913269863u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidInterval, null);
			return false;
		}
		if (!Validate.CheckDate(start) || !Validate.CheckDate(end))
		{
			_context.Error.AddGeneralErrorTag(880425272u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralDateNotValid, null);
			return false;
		}
		return true;
	}

	public StatusingTimephasedActualsDataSet ReadStatusTimephasedDataForTimesheet(IDictionary<Guid, IEnumerable<Guid>> projAssignments, DateTime start, DateTime end, long intervalInMinutes)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Statusing.ReadStatusTimephasedDataForTimesheet");
		try
		{
			if (!IsValidTimephasedDataInterval(start, end, intervalInMinutes))
			{
				return null;
			}
			StatusingPageLoadDataSet timephasedds = ReadTimePhasedDataForAssignments(projAssignments.Values.SelectMany((IEnumerable<Guid> node) => node).ToSet());
			return ReadStatusTimephasedDataForTimesheetFromDataSet(projAssignments, start, end, intervalInMinutes, timephasedds);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal StatusingTimephasedActualsDataSet ReadStatusTimephasedDataForTimesheetFromDataSet(IDictionary<Guid, IEnumerable<Guid>> projAssignments, DateTime start, DateTime end, long intervalInMinutes, StatusingPageLoadDataSet timephasedds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ReadStatusTimephasedDataForTimesheetFromDataSet");
		try
		{
			if (!IsValidTimephasedDataInterval(start, end, intervalInMinutes))
			{
				return null;
			}
			TimePhasedDataAccess svrDataAccess = new TimePhasedDataAccess(timephasedds, new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore));
			StatusingTimephasedActualsDataSet ds = new StatusingTimephasedActualsDataSet();
			ISvrEdit dataedit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(svrDataAccess);
			projAssignments.Apply(delegate(KeyValuePair<Guid, IEnumerable<Guid>> projAssn)
			{
				if (!(dataedit.InitSvrEditForDoc(projAssn.Key) is SvrDoc svrDoc))
				{
					_context.Error.AddGeneralErrorTag(930112878u, ULSCat.msoulscat_PS_ProjectStatus, "Could not load specified project.", PSErrorID.ProjectIDInvalid, projAssn.Key);
					return;
				}
				AssnCntr assnCntr = svrDoc.GetAssnCntr();
				assnCntr.UseWorkTimeBetweenCache = true;
				foreach (Guid item in projAssn.Value)
				{
					AssnNode assnNode = assnCntr.FindAssnNode(item);
					DateTime dateTime = start;
					DateTime dateTime2 = end;
					if ((dateTime2 - dateTime).TotalMinutes / (double)intervalInMinutes > 5000.0)
					{
						_context.Error.AddGeneralErrorTag(913269864u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingTooManyResults, null);
						break;
					}
					DateTime dateTime3 = dateTime;
					while (dateTime3 < dateTime2)
					{
						DateTime dateTime4 = dateTime3.AddMinutes(intervalInMinutes);
						StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = ds.AssignmentTimephasedData.NewAssignmentTimephasedDataRow();
						assignmentTimephasedDataRow.AssignmentUID = item;
						assignmentTimephasedDataRow.TimeByDay = dateTime3;
						assignmentTimephasedDataRow.ProjectUID = projAssn.Key;
						assignmentTimephasedDataRow.ResourceUID = assnNode.rscGuid;
						assignmentTimephasedDataRow.TaskUID = assnNode.taskGuid;
						assignmentTimephasedDataRow.AssignmentWork = System.Convert.ToDecimal(assnCntr.GetPeriodWork(assnNode, dateTime3, dateTime4));
						assignmentTimephasedDataRow.AssignmentOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodOvtWork(assnNode, dateTime3, dateTime4));
						assignmentTimephasedDataRow.AssignmentActualWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualWork(assnNode, dateTime3, dateTime4));
						assignmentTimephasedDataRow.AssignmentActualOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualOvtWork(assnNode, dateTime3, dateTime4));
						ds.AssignmentTimephasedData.Rows.Add(assignmentTimephasedDataRow);
						dateTime3 = dateTime4;
					}
				}
			});
			return ds;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void DelegateAssignments(DelegationDataSet assignmentDataSet, DateTime startDate, string comment)
	{
		foreach (DelegationDataSet.DelegatableAssignmentsRow delegatableAssignment in assignmentDataSet.DelegatableAssignments)
		{
			delegatableAssignment.ASSN_START_DATE = startDate;
		}
		assignmentDataSet.AcceptChanges();
		DelegateAssignmentsInternal(assignmentDataSet, comment);
	}

	internal void DelegateAssignmentsInternal(DelegationDataSet assignmentDataSet, string comment)
	{
		PermissionBitmask globalPermissions = _context.Security.GetGlobalPermissions();
		bool flag = globalPermissions[PSSecurityGlobalPermission.ReassignTask];
		bool flag2 = globalPermissions[PSSecurityGlobalPermission.SelfAssignTeamTasks];
		if (!flag && !flag2)
		{
			_context.Error.AddGeneralErrorTag(959789171u, ULSCat.msoulscat_PS_ProjectStatus, "User does not have the ReassignTask permission or the Self-Assign Team Tasks permission.", PSErrorID.GeneralSecurityAccessDenied, null);
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTeamMembers(_context.ResId, teamResources: true);
		Guid[] array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dataSet.Tables[0], "RES_UID");
		bool flag3 = true;
		foreach (DelegationDataSet.DelegatableAssignmentsRow delegatableAssignment in assignmentDataSet.DelegatableAssignments)
		{
			if (delegatableAssignment.IsNewResNull())
			{
				continue;
			}
			if (array == null || !array.Contains(delegatableAssignment.RES_UID))
			{
				if (!flag)
				{
					_context.Error.AddGeneralErrorTag(959789172u, ULSCat.msoulscat_PS_ProjectStatus, "User does not have the ReassignTask permission", PSErrorID.GeneralSecurityAccessDenied, null);
					return;
				}
				flag3 = false;
				break;
			}
			if (delegatableAssignment.NewRes != _context.ResId)
			{
				_context.Error.AddGeneralErrorTag(1718695016u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to self assign a task to another resource.", PSErrorID.GeneralSecurityAccessDenied, null);
				return;
			}
		}
		if (flag3 && !flag2)
		{
			_context.Error.AddGeneralErrorTag(1715041140u, ULSCat.msoulscat_PS_ProjectStatus, "User does not have the Self-Assign Team Tasks permission.", PSErrorID.GeneralSecurityAccessDenied, null);
			return;
		}
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
		foreach (DelegationDataSet.DelegatableAssignmentsRow delegatableAssignment2 in assignmentDataSet.DelegatableAssignments)
		{
			if (!Validate.CheckDate(delegatableAssignment2.ASSN_START_DATE) || delegatableAssignment2.ASSN_START_DATE > delegatableAssignment2.ASSN_FINISH_DATE)
			{
				_context.Error.AddGeneralErrorTag(892758127u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidDelegationStart, null);
				return;
			}
		}
		DateTime[] array2 = (from dr in assignmentDataSet.DelegatableAssignments.OfType<DelegationDataSet.DelegatableAssignmentsRow>()
			select dr.ASSN_START_DATE).Distinct().ToArray();
		DateTime[] array3 = array2;
		foreach (DateTime startDate in array3)
		{
			DelegationDataSet tempDs = new DelegationDataSet();
			IEnumerable<DelegationDataSet.DelegatableAssignmentsRow> source = assignmentDataSet.DelegatableAssignments.OfType<DelegationDataSet.DelegatableAssignmentsRow>();
			Func<DelegationDataSet.DelegatableAssignmentsRow, bool> predicate = (DelegationDataSet.DelegatableAssignmentsRow dr) => dr.ASSN_START_DATE == startDate;
			source.Where(predicate).Apply(delegate(DelegationDataSet.DelegatableAssignmentsRow dr)
			{
				tempDs.DelegatableAssignments.AddDelegatableAssignmentsRow(dr.ASSN_UID, dr.RES_UID, dr.PROJ_UID, dr.TASK_NAME, dr.ASSN_START_DATE, dr.ASSN_FINISH_DATE, dr.RES_NAME, dr.PROJ_NAME, dr.NewRes);
			});
			tempDs.AcceptChanges();
			StatusDelegateTaskPreEventArgs e = serverEventManager.Statusing.FireAssignmentDelegating(_context, new StatusDelegateTaskPreEventArgs(tempDs, startDate, comment));
			if (e != null && e.Cancel)
			{
				_context.Error.SendTraceTag(1664514407u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "AssignmentDelegating event handler has cancelled the event.");
				return;
			}
		}
		Notifications notifications = new Notifications(_context);
		Dictionary<Guid, SvrDoc> dictionary = new Dictionary<Guid, SvrDoc>();
		List<Guid> list = new List<Guid>();
		bool flag4 = IsTeamTasksEnhancementFeatureEnabled(_context);
		foreach (DelegationDataSet.DelegatableAssignmentsRow delegatableAssignment3 in assignmentDataSet.DelegatableAssignments)
		{
			if (delegatableAssignment3.IsNewResNull())
			{
				continue;
			}
			Guid pROJ_UID = delegatableAssignment3.PROJ_UID;
			Guid aSSN_UID = delegatableAssignment3.ASSN_UID;
			Guid rES_UID = delegatableAssignment3.RES_UID;
			Guid newRes = delegatableAssignment3.NewRes;
			Guid submitter = _context.ResId;
			SvrDoc svrDoc = (dictionary.ContainsKey(pROJ_UID) ? dictionary[pROJ_UID] : (dictionary[pROJ_UID] = svrDataEdit.InitSvrEditForDoc(pROJ_UID, useProjectResources: false) as SvrDoc));
			if (svrDoc == null)
			{
				_context.Error.AddGeneralErrorTag(859191156u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid Project GUID", PSErrorID.ProjectIDInvalid, pROJ_UID);
				continue;
			}
			svrDoc.LoggingEnabled = true;
			svrDoc.ApplyLogOnLoad = false;
			svrDoc.LoadChangeLogOnLoad = true;
			IAssnData dataForAssignment = svrDoc.GetDataForAssignment(aSSN_UID);
			if (rES_UID != _context.ResId)
			{
				if (array == null)
				{
					DataSet dataSet2 = _context.Dal.Operational.Statusing.ReadTeamMembers(_context.ResId, teamResources: true);
					array = PSDBUtility.ExtractArrayOfSpecificKeysFromDataTable(dataSet2.Tables[0], "RES_UID");
				}
				if (array == null || !array.Contains(rES_UID))
				{
					if (dataForAssignment == null || dataForAssignment.ownerGuid != _context.ResId)
					{
						_context.Error.AddGeneralErrorTag(896872819u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to delegate an assignment they do not own and their team resource does not own.", PSErrorID.GeneralSecurityAccessDenied, null);
						return;
					}
				}
				else
				{
					submitter = rES_UID;
				}
			}
			if (flag4 && flag3)
			{
				ITaskData dataForTask = svrDoc.GetDataForTask(dataForAssignment.taskGuid);
				svrDoc.useProjectResources = false;
				CreateNewAssignmentForProject(svrDoc, _context.ResId, delegatableAssignment3.TASK_NAME, delegatableAssignment3.PROJ_UID, dataForTask.publishedGuid, PSUtility.NewSequentialUid(), dataForTask.publishedGuid, delegatableAssignment3.ASSN_START_DATE, delegatableAssignment3.ASSN_FINISH_DATE, 0.0, isMilestone: false, bSubmit: true, isNewTask: false, string.Empty);
				continue;
			}
			Guid guid = PSUtility.NewSequentialUid();
			if (newRes == Guid.Empty)
			{
				_context.Error.AddGeneralErrorTag(1456273u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid DelegateeeId", PSErrorID.StatusingInvalidData, newRes);
				return;
			}
			StatusUpdateType statusUpdateType = StatusUpdateType.Delegate;
			bool flag5 = false;
			Guid[] array4 = svrDoc.DelegateAssignment(aSSN_UID, delegatableAssignment3.ASSN_START_DATE, new Guid[1] { newRes }, new Guid[1] { guid }, null);
			if (array4.Length == 0 || array4[0] != guid)
			{
				_context.Error.AddGeneralErrorTag(19957323u, ULSCat.msoulscat_PS_ProjectStatus, "We can not reassign assignment :{0}.This can happen if the proposed resource to be assigned already has an assignment on the given task or the specified assignment is deleted or rejected.", PSErrorID.StatusingInvalidData, aSSN_UID);
				continue;
			}
			IAssnData dataForAssignment2 = svrDoc.GetDataForAssignment(guid);
			if (dataForAssignment2 == null)
			{
				_context.Error.AddGeneralErrorTag(19957324u, ULSCat.msoulscat_PS_ProjectStatus, "We can not get the data about assignment :{0}.", PSErrorID.StatusingInvalidData, guid);
				continue;
			}
			dataForAssignment2.fIsUpdated = false;
			bool newAssignment = !dalDataAccess.GetAllAssnForTask(pROJ_UID, dataForAssignment2.taskGuid).Contains(guid);
			dataForAssignment2.fResponsePending = true;
			dalDataAccess.UpdateSavedAssignment(dataForAssignment2, pROJ_UID, null, newAssignment);
			flag5 |= guid == aSSN_UID;
			dalDataAccess.AddOrRemoveAssignmentToTask(pROJ_UID, guid, dataForAssignment2.taskGuid, addAssn: true);
			byte[] assnChangeData = null;
			if (!flag5)
			{
				ChangeLog changeLog = svrDoc.GetChangeLog(3, aSSN_UID);
				dataForAssignment = svrDoc.GetDataForAssignment(aSSN_UID);
				dataForAssignment.fResponsePending = true;
				dalDataAccess.UpdateSavedAssignment(dataForAssignment, pROJ_UID, null);
				if (changeLog != null)
				{
					assnChangeData = changeLog.ToBytes().Data;
				}
			}
			SubmitStatus(new Guid[1] { aSSN_UID }, string.Empty);
			Guid task = dataForAssignment2?.taskGuid ?? Guid.Empty;
			_context.Dal.Operational.Statusing.CreateTransaction(PSUtility.NewSequentialUid(), System.Convert.ToByte(statusUpdateType), System.Convert.ToByte(StatusTransactionState.Submitted), 0, submitter, newRes, aSSN_UID, task, submit: true, delegatableAssignment3.ASSN_START_DATE, comment, assnChangeData, null);
			IRscData dataForResource = svrDoc.GetDataForResource(rES_UID);
			IRscData dataForResource2 = svrDoc.GetDataForResource(newRes);
			IRscData dataForResource3 = svrDoc.GetDataForResource(dataForAssignment2.mgrGuid);
			if (!list.Contains(dataForAssignment2.mgrGuid))
			{
				list.Add(dataForAssignment2.mgrGuid);
			}
			string text = null;
			if (dataForResource3 == null)
			{
				DataSet dataSet3 = _context.Dal.Operational.Resource.ReadSpecifiedUserSummaries(PSDBUtility.GuidArrayToCommaDelimitedString(new Guid[1] { dataForAssignment2.mgrGuid }));
				if (dataSet3 != null && dataSet3.Tables[0].Rows.Count != 0)
				{
					text = (string)dataSet3.Tables[0].Rows[0]["RES_NAME"];
				}
			}
			else
			{
				text = dataForResource3.name;
			}
			if (!string.IsNullOrEmpty(text))
			{
				TaskDelegationRequestNotificationData taskDelegationRequestNotificationData = new TaskDelegationRequestNotificationData(_context, null, svrDoc.docGuid, svrDoc.ProjName, dataForResource.rscGuid, dataForResource.name, dataForAssignment2.mgrGuid, text, dataForAssignment2.name, dataForAssignment2.assnGuid, dataForAssignment2.dtStart, dataForAssignment2.dtFinish, dataForAssignment2.wrkActual / 60000.0, dataForAssignment2.wrkRemaining / 60000.0);
				taskDelegationRequestNotificationData.AddDelegatee(dataForResource2.rscGuid, dataForResource2.name);
				notifications.SendNotification(taskDelegationRequestNotificationData, applySubscriptionMatching: false);
			}
		}
		Rules rules = new Rules(_context);
		foreach (Guid item in list)
		{
			rules.QueueProcessAllAutoRules(PSUtility.NewSequentialUid(), item);
		}
		if (array2 == null)
		{
			return;
		}
		array3 = array2;
		foreach (DateTime startDate2 in array3)
		{
			DelegationDataSet tempDs2 = new DelegationDataSet();
			IEnumerable<DelegationDataSet.DelegatableAssignmentsRow> source2 = assignmentDataSet.DelegatableAssignments.OfType<DelegationDataSet.DelegatableAssignmentsRow>();
			Func<DelegationDataSet.DelegatableAssignmentsRow, bool> predicate2 = (DelegationDataSet.DelegatableAssignmentsRow dr) => dr.ASSN_START_DATE == startDate2;
			source2.Where(predicate2).Apply(delegate(DelegationDataSet.DelegatableAssignmentsRow dr)
			{
				tempDs2.DelegatableAssignments.AddDelegatableAssignmentsRow(dr.ASSN_UID, dr.RES_UID, dr.PROJ_UID, dr.TASK_NAME, dr.ASSN_START_DATE, dr.ASSN_FINISH_DATE, dr.RES_NAME, dr.PROJ_NAME, dr.NewRes);
			});
			tempDs2.AcceptChanges();
			serverEventManager.Statusing.FireAssignmentDelegated(_context, new StatusDelegateTaskPostEventArgs(tempDs2, startDate2, comment));
		}
	}

	public void ImportTimesheet(Guid periodUID)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Statusing.ImportTimesheet");
		try
		{
			_context.Error.SendTraceTag(1668495669u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Start Statusing.ImportTimesheet. Period: {0} User {1}", periodUID, _context.ResId);
			DataSet dataSet = _context.Dal.Operational.Statusing.ImportTimesheetActuals(_context.ResId, periodUID);
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			List<Guid> list = new List<Guid>();
			if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
			{
				DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
				dalDataAccess.UseSavedStore = true;
				ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
				AssnCntr assnCntr = null;
				IAssnData assnData = null;
				SvrDoc svrDoc = null;
				bool flag = false;
				foreach (DataRow row in dataSet.Tables[0].Rows)
				{
					if ((Guid)row["PROJ_UID"] != guid || (Guid)row["ASSN_UID"] != guid2)
					{
						if (flag && assnData != null)
						{
							svrDoc.RecomputeTask(assnData.taskGuid, fRecomputeWork: true, fRecomputeDur: true, bSetDirty: false, fAssignmentsChanging: false);
						}
						flag = false;
					}
					if ((Guid)row["PROJ_UID"] != guid)
					{
						if (svrDoc != null && svrDoc.HasChanges())
						{
							_context.Error.SendTraceTag(378531u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Saving import timesheet changes for project " + guid);
							SaveChanges(svrDoc, dalDataAccess);
						}
						guid = (Guid)row["PROJ_UID"];
						svrDoc = svrEdit.InitSvrEditForDoc(guid) as SvrDoc;
						if (svrDoc == null)
						{
							continue;
						}
						svrDoc.LoggingEnabled = true;
						assnCntr = svrDoc.GetAssnCntr();
					}
					if ((Guid)row["ASSN_UID"] != guid2)
					{
						Guid guid3 = (Guid)row["ASSN_UID"];
						IAssnData dataForAssignment = svrDoc.GetDataForAssignment(guid3);
						if (dataForAssignment == null)
						{
							continue;
						}
						guid2 = guid3;
						assnData = dataForAssignment;
						flag = false;
						ITaskData dataForTask = svrDoc.GetDataForTask(assnData.taskGuid);
						if (dataForTask.publishedGuid == dataForTask.taskGuid)
						{
							Guid guidTask = CreateSavedTask(dalDataAccess, svrDoc, dataForTask, _context.ResId);
							dataForTask = svrDoc.GetDataForTask(guidTask);
							assnData = svrDoc.GetDataForAssignment(guid2);
						}
						ChangeLog changeLog = svrDoc.GetChangeLog(3, guid2);
						if (changeLog != null)
						{
							_context.Error.SendTraceTag(378560u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, string.Concat("Loading assignment ", guid2, " with a changelist containing ", changeLog.Count, " udpates"));
						}
					}
					flag = SetAssnPeriodDataFromTimesheet(assnCntr, assnData, svrDoc, flag, row);
					if (flag)
					{
						list.Add(guid2);
					}
				}
				if (svrDoc.HasChanges())
				{
					_context.Error.SendTraceTag(378561u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Verbose, "Saving import timesheet changes for project " + guid);
					SaveChanges(svrDoc, dalDataAccess);
				}
			}
			else
			{
				ULS.SendTraceTag(1684960313u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "No timesheet existed with the specified period ID.  Please make sure the ID is valid and has timesheet lines to import.");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static bool SetAssnPeriodDataFromTimesheet(AssnCntr assnCntr, IAssnData assnData, SvrDoc doc, bool fUpdatedAssignment, DataRow row)
	{
		Guid assnGuid = assnData.assnGuid;
		DateTime date = ((DateTime)row["TS_ACT_START_DATE"]).Date;
		DateTime dtEnd = ((DateTime)row["TS_ACT_FINISH_DATE"]).Date.AddDays(1.0);
		decimal num = (decimal)row["TS_ACT_VALUE"] + (decimal)row["TS_ACT_NON_BILLABLE_VALUE"];
		decimal num2 = (decimal)row["TS_ACT_OVT_VALUE"] + (decimal)row["TS_ACT_NON_BILLABLE_OVT_VALUE"];
		decimal num3 = System.Convert.ToDecimal(assnCntr.GetPeriodData(assnGuid, 251658250u, date, dtEnd));
		decimal num4 = System.Convert.ToDecimal(assnCntr.GetPeriodData(assnGuid, 251658251u, date, dtEnd));
		if (num + num2 != num3 || num2 != num4)
		{
			ITaskData dataForTask = doc.GetDataForTask(assnData.taskGuid);
			if (dataForTask.fFreeform && num + num2 != num3)
			{
				assnCntr.SetPeriodData(assnData.assnGuid, 251658250u, date, dtEnd, System.Convert.ToDouble(num + num2), fRollup: false, fDisableSlowTaskRecompution: true);
				fUpdatedAssignment = true;
			}
			else
			{
				assnCntr.SetPeriodData(assnGuid, 251658251u, date, dtEnd, System.Convert.ToDouble(0), fRollup: false, fDisableSlowTaskRecompution: true);
				assnCntr.SetPeriodData(assnGuid, 251658250u, date, dtEnd, System.Convert.ToDouble(num), fRollup: false, fDisableSlowTaskRecompution: true);
				assnCntr.SetPeriodData(assnGuid, 251658251u, date, dtEnd, System.Convert.ToDouble(num2), fRollup: false, fDisableSlowTaskRecompution: true);
				fUpdatedAssignment = true;
			}
		}
		return fUpdatedAssignment;
	}

	public void QueueLockDownTasks(Guid jobUid, Guid projguid, ProjectDataSet delta)
	{
		if (!GetSecurityWorkerObject().CheckUserProjectPermission(projguid, PSSecurityCategoryPermission.OpenProject) || !GetSecurityWorkerObject().CheckUserProjectPermission(projguid, PSSecurityCategoryPermission.SaveProject) || delta == null || delta.Task.Count <= 0)
		{
			return;
		}
		Project project = new Project(_context);
		Guid sessionUid = PSUtility.NewSequentialUid();
		string sessionDescription = "Locking down tasks.";
		delta.Task.PrimaryKey = new DataColumn[2]
		{
			delta.Task.TASK_UIDColumn,
			delta.Task.PROJ_UIDColumn
		};
		project.CheckOutProject(projguid, sessionUid, sessionDescription);
		if (_context.Error.HasErrors)
		{
			return;
		}
		ProjectDataSet projectDataSet = project.ReadProject(projguid, DataStoreEnum.WorkingStore);
		if (projectDataSet == null || projectDataSet.Task.Rows.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < delta.Task.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = projectDataSet.Task.FindByTASK_UIDPROJ_UID(delta.Task[i].TASK_UID, delta.Task[i].PROJ_UID);
			bool tASK_LOCKDOWN_BY_MANAGER = delta.Task[i].TASK_LOCKDOWN_BY_MANAGER;
			if (taskRow != null && taskRow.TASK_LOCKDOWN_BY_MANAGER != tASK_LOCKDOWN_BY_MANAGER)
			{
				taskRow.TASK_LOCKDOWN_BY_MANAGER = tASK_LOCKDOWN_BY_MANAGER;
			}
		}
		try
		{
			if (projectDataSet.HasChanges())
			{
				project.UpdateProjectInternal(jobUid, sessionUid, (ProjectDataSet)projectDataSet.GetChanges(), Project.UpdateValidation.SkipValidate, Project.UpdateEngine.ServerSideProject);
			}
		}
		catch (Exception ex)
		{
			_context.Error.AddGeneralErrorTag(959805493u, ULSCat.msoulscat_PS_ProjectStatus, "Unable to update project after task lockdown.", PSErrorID.ProjectOperationException, ex);
		}
		finally
		{
			project.QueueCheckInProject(PSUtility.NewSequentialUid(), projguid, force: false, sessionUid, sessionDescription);
		}
	}

	public StatusingAssignmentsDataSet ReadAssignments(Guid[] assnUIDs)
	{
		if (assnUIDs == null)
		{
			_context.Error.AddGeneralErrorTag(913269865u, ULSCat.msoulscat_PS_ProjectStatus, "ReadAssignments requires an array of assignment GUIDs to read.", PSErrorID.GeneralParameterCannotBeNull, null);
			return null;
		}
		foreach (Guid assnGuid in assnUIDs)
		{
			if (!GetSecurityWorkerObject().CheckAssignmentAccess(assnGuid))
			{
				_context.Error.AddGeneralErrorTag(929576818u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read assignment they do not own or manage.", PSErrorID.GeneralSecurityAccessDenied, null);
				return null;
			}
		}
		return _context.Dal.Operational.Statusing.ReadAssignments(PSDBUtility.GuidArrayToCommaDelimitedString(assnUIDs));
	}

	public byte[] ReadPublishedNoteForTask(Guid taskid)
	{
		if (!GetSecurityWorkerObject().CheckTaskAccess(taskid))
		{
			_context.Error.AddGeneralErrorTag(896872820u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read a published note on a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTaskPublishedNote(taskid);
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (dataRow[1] is byte[])
			{
				return (byte[])dataRow[1];
			}
			return null;
		}
		return null;
	}

	public AssnHistoryDataSet ReadAssignmentHistory(Guid itemid, AssnHistoryItemType itemtype)
	{
		switch (itemtype)
		{
		case AssnHistoryItemType.Assignment:
			if (!GetSecurityWorkerObject().CheckAssignmentAccess(itemid))
			{
				_context.Error.AddGeneralErrorTag(896872821u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read assignment history on an assignment they do not own or manage.", PSErrorID.GeneralSecurityAccessDenied, null);
				return null;
			}
			break;
		case AssnHistoryItemType.SingleTransaction:
			if (!GetSecurityWorkerObject().CheckTransactionAccess(itemid))
			{
				_context.Error.AddGeneralErrorTag(896872822u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read the assignment history of a transaction they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
				return null;
			}
			break;
		case AssnHistoryItemType.Task:
			if (!GetSecurityWorkerObject().CheckTaskAccess(itemid))
			{
				_context.Error.AddGeneralErrorTag(896872823u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read the assignment history of a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
				return null;
			}
			break;
		}
		return _context.Dal.Operational.Statusing.ReadAssignmentTransactionHistory(itemid, (int)itemtype, _context.ResId);
	}

	public AssnHistoryDataSet ReadAssignmentHistoryForResource(Guid itemid, AssnHistoryItemType itemtype, Guid resourceId)
	{
		if (itemid == Guid.Empty || resourceId == Guid.Empty)
		{
			_context.AddGeneralErrorTag(8740884u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid item id", PSErrorID.GeneralInvalidValue, null);
			return null;
		}
		return _context.Dal.Operational.Statusing.ReadAssignmentTransactionHistory(itemid, (int)itemtype, resourceId);
	}

	public ScheduleDataSet ReadMySchedule(DateTime start, DateTime finish)
	{
		if (finish < start)
		{
			_context.Error.AddGeneralErrorTag(929576819u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralStartDateGTorEQFinishDate, null);
			return null;
		}
		return _context.Dal.Operational.Statusing.ReadSchedule(_context.ResId, start, finish);
	}

	public DelegationDataSet ReadAssignmentsForDelegation(DelegationFilterType filter, Guid filterParameter)
	{
		PermissionBitmask globalPermissions = _context.Security.GetGlobalPermissions();
		if ((filter != DelegationFilterType.TeamResource && globalPermissions[PSSecurityGlobalPermission.ReassignTask]) || (filter == DelegationFilterType.TeamResource && globalPermissions[PSSecurityGlobalPermission.SelfAssignTeamTasks]))
		{
			return _context.Dal.Operational.Statusing.ReadAssignmentsForDelegation(_context.ResId, System.Convert.ToByte(filter), filterParameter);
		}
		_context.Error.AddGeneralErrorTag(959789173u, ULSCat.msoulscat_PS_ProjectStatus, "User does not have the ReassignTask permission, or the Self-Assign Team Tasks permission (for a team task)", PSErrorID.GeneralSecurityAccessDenied, null);
		return null;
	}

	public ImportTimesheetDataSet ReadImportTimesheetData(Guid periodUID)
	{
		return _context.Dal.Operational.Statusing.ReadImportTimesheetData(_context.ResId, periodUID);
	}

	public StatusingTaskLinksDataSet ReadWssLinksForTask(Guid projectUid, Guid taskUid)
	{
		Admin admin = new Admin(_context);
		new ObjectLinkProvider(_context);
		ProjectWSSInfoDataSet projectWSSInfoDataSet = admin.ReadWssData(projectUid);
		if (!admin.TryGetServerRootUrlFromProjectInfo(projectUid, projectWSSInfoDataSet, out var wssServerRootUrl, out var webName))
		{
			return null;
		}
		string siteUrl = new Uri(wssServerRootUrl + "/" + webName).ToString();
		StatusingTaskLinksDataSet statusingTaskLinksDataSet = new StatusingTaskLinksDataSet();
		if (projectWSSInfoDataSet != null || projectWSSInfoDataSet.ProjWssInfo.Rows.Count > 0)
		{
			ProjectWSSInfoDataSet.ProjWssInfoRow projWssInfoRow = (ProjectWSSInfoDataSet.ProjWssInfoRow)projectWSSInfoDataSet.ProjWssInfo.Rows[0];
			statusingTaskLinksDataSet.WSSInfo.AddWSSInfoRow(projWssInfoRow.WSS_SERVER_UID, projWssInfoRow.PROJECT_WORKSPACE_URL, projWssInfoRow.PROJECT_ISSUES_URL, projWssInfoRow.PROJECT_RISKS_URL, projWssInfoRow.PROJECT_DOCUMENTS_URL);
		}
		TextConverter textConverter = new TextConverter(_context);
		DataSet dataSet = _context.Dal.Reporting.ReportingProject.ReadTaskIssuesAndRisks(projectUid, taskUid);
		DataTable dataTable = dataSet.Tables[0];
		foreach (DataRow row in dataTable.Rows)
		{
			int? num = row["RelationshipTypeID"] as int?;
			if (num.HasValue)
			{
				WebObjectDatabaseRelationshipType value = (WebObjectDatabaseRelationshipType)num.Value;
				if (value == WebObjectDatabaseRelationshipType.IssueToTaskGeneral)
				{
					statusingTaskLinksDataSet.Issues.AddIssuesRow((Guid)row["ItemUniqueId"], (int)row["ItemId"], (row["Title"] == null) ? string.Empty : row["Title"].ToString(), (row["DueDate"] != DBNull.Value) ? textConverter.Date.ToString((DateTime)row["DueDate"], DateFormatType.ShortDate) : string.Empty, row["Status"].ToString(), siteUrl);
				}
				if (value == WebObjectDatabaseRelationshipType.RiskToTaskGeneral)
				{
					statusingTaskLinksDataSet.Risks.AddRisksRow((Guid)row["ItemUniqueId"], (int)row["ItemId"], (row["Title"] == null) ? string.Empty : row["Title"].ToString(), (row["DueDate"] != DBNull.Value) ? textConverter.Date.ToString((DateTime)row["DueDate"], DateFormatType.ShortDate) : string.Empty, row["Status"].ToString(), siteUrl);
				}
			}
		}
		statusingTaskLinksDataSet.AcceptChanges();
		return statusingTaskLinksDataSet;
	}

	public int GetNewTaskCount()
	{
		DataSet newTaskCount = _context.Dal.Operational.Statusing.GetNewTaskCount(_context.ResId);
		if (newTaskCount != null)
		{
			return (int)newTaskCount.Tables[0].Rows[0][0];
		}
		return 0;
	}

	public DataSet ReadTaskDataForAddTask(Guid projguid, Guid taskguid)
	{
		if (!GetSecurityWorkerObject().CheckOnProjectTeam(projguid))
		{
			_context.Error.AddGeneralErrorTag(926366055u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read task information on a project they are not a team member of.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		return _context.Dal.Operational.Project.GetProjectData(projguid, taskguid, ProjectDataType.Task);
	}

	public LookupTableDataSet ReadLookupTableForProjectCustomField(Guid projGuid, Guid cfGuid)
	{
		LookupTableDataSet lookupTableDataSet = _context.Dal.Operational.Statusing.ReadLookupTableForProjectCustomFieldTyped(_context.ResId, projGuid, cfGuid);
		if (lookupTableDataSet == null || lookupTableDataSet.LookupTables == null || 0 >= lookupTableDataSet.LookupTables.Count)
		{
			_context.Error.AddGeneralErrorTag(929576820u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to access an enterprise lookup table they do not have access to", PSErrorID.GeneralSecurityAccessDenied, null);
		}
		return lookupTableDataSet;
	}

	public LookupTableDataSet ReadLookupTableForEnterpriseCustomField(Guid projGuid, Guid cfGuid, int lcid)
	{
		LookupTableDataSet lookupTableDataSet = _context.Dal.Operational.Statusing.ReadLookupTableForEnterpriseCustomFieldTyped(_context.ResId, projGuid, cfGuid, lcid);
		if (lookupTableDataSet == null || lookupTableDataSet.LookupTables == null || 0 >= lookupTableDataSet.LookupTables.Count)
		{
			_context.Error.AddGeneralErrorTag(929576821u, ULSCat.msoulscat_PS_ProjectStatus, "User is attempting to access an enterprise lookup table they do not have access to", PSErrorID.GeneralSecurityAccessDenied, null);
		}
		return lookupTableDataSet;
	}

	private void CreateTimephasedDataColumnFiller(GridSerializer serializer, DateTime startDate, DateTime endDate, StatusingSettingsDataSet stSettingsDS, ValueLocalizer workValuesLocalizer, string gridChangesJson, PJTextConvGenerator tcGen, IDictionary<Guid, Guid> assn2proj, DateFormatType dateFormat)
	{
		StatusingTimephasedPeriod[] tpdPeriods = BuildStatusingPeriods(startDate, endDate, stSettingsDS, dateFormat);
		int numPeriods = tpdPeriods.Length;
		string[] fieldNames = new string[numPeriods * 3];
		StatusingReportingDisplay statusingReportingDisplay = (StatusingReportingDisplay)((stSettingsDS.StatusingSettings.Count > 0) ? stSettingsDS.StatusingSettings[0].WADMIN_TS_DEF_ENTRY_MODE_ENUM : 0);
		string periodTypePrefix = ((statusingReportingDisplay == StatusingReportingDisplay.Weekly) ? "WP_" : "DP_");
		Dictionary<DateTime, string> dateToColumnName = new Dictionary<DateTime, string>(numPeriods);
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>(numPeriods);
		string tpTotalPlanned = BuildTPCol("TPD_TOTAL_WORK_", startDate, endDate);
		string tpTotalActual = BuildTPCol("TPD_TOTAL_ACTUAL_", startDate, endDate);
		string tpTotalOvertime = BuildTPCol("TPD_TOTAL_OVERTIME_", startDate, endDate);
		for (int i = 0; i < numPeriods; i++)
		{
			fieldNames[3 * i] = "TPD_WORK_" + periodTypePrefix + tpdPeriods[i].ColumnName;
			fieldNames[3 * i + 1] = "TPD_ACT_WORK_" + periodTypePrefix + tpdPeriods[i].ColumnName;
			fieldNames[3 * i + 2] = "TPD_ACT_OVT_WORK_" + periodTypePrefix + tpdPeriods[i].ColumnName;
			dateToColumnName.Add(tpdPeriods[i].StartDate, tpdPeriods[i].ColumnName);
			dictionary.Add(tpdPeriods[i].ColumnName, PlatformContextUtility.LocalTimeToUTC(tpdPeriods[i].StartDate, _context));
		}
		serializer.AdditionalParams["TimephasedDates"] = dictionary;
		serializer.PostSliceFieldAppender = delegate(IEnumerable<object> Keys)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Expected O, but got Unknown
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Expected O, but got Unknown
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Expected O, but got Unknown
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Expected O, but got Unknown
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Expected O, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Expected O, but got Unknown
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Expected O, but got Unknown
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Expected O, but got Unknown
			SliceUpdate val = new SliceUpdate();
			List<GridField> list = new List<GridField>();
			bool flag = false;
			StatusingTimephasedPeriod[] array = tpdPeriods;
			foreach (StatusingTimephasedPeriod statusingTimephasedPeriod in array)
			{
				if (!statusingTimephasedPeriod.IsOpen)
				{
					flag = true;
				}
				GridField val2 = new GridField();
				val2.EditMode = (EditMode)(statusingTimephasedPeriod.IsOpen ? 1 : 0);
				val2.FieldKey = "TPD_WORK_" + periodTypePrefix + statusingTimephasedPeriod.ColumnName;
				val2.Localizer = workValuesLocalizer;
				val2.SerializeLocalizedValue = true;
				val2.PropertyTypeId = "Work";
				list.Add(val2);
				GridField val3 = new GridField();
				val3.EditMode = (EditMode)(statusingTimephasedPeriod.IsOpen ? 1 : 0);
				val3.FieldKey = "TPD_ACT_WORK_" + periodTypePrefix + statusingTimephasedPeriod.ColumnName;
				val3.Localizer = workValuesLocalizer;
				val3.SerializeLocalizedValue = true;
				val3.PropertyTypeId = "Work";
				list.Add(val3);
				GridField val4 = new GridField();
				val4.EditMode = (EditMode)(statusingTimephasedPeriod.IsOpen ? 1 : 0);
				val4.FieldKey = "TPD_ACT_OVT_WORK_" + periodTypePrefix + statusingTimephasedPeriod.ColumnName;
				val4.Localizer = workValuesLocalizer;
				val4.SerializeLocalizedValue = true;
				val4.PropertyTypeId = "Work";
				list.Add(val4);
			}
			GridField[] array2 = (GridField[])(object)new GridField[3];
			GridField val5 = new GridField();
			val5.EditMode = (EditMode)0;
			val5.FieldKey = tpTotalPlanned;
			val5.Localizer = workValuesLocalizer;
			val5.SerializeLocalizedValue = true;
			val5.PropertyTypeId = "Work";
			array2[0] = val5;
			GridField val6 = new GridField();
			val6.EditMode = (EditMode)(!flag);
			val6.FieldKey = tpTotalActual;
			val6.Localizer = workValuesLocalizer;
			val6.SerializeLocalizedValue = true;
			val6.PropertyTypeId = "Work";
			array2[1] = val6;
			GridField val7 = new GridField();
			val7.EditMode = (EditMode)0;
			val7.FieldKey = tpTotalOvertime;
			val7.Localizer = workValuesLocalizer;
			val7.SerializeLocalizedValue = true;
			val7.PropertyTypeId = "Work";
			array2[2] = val7;
			val.GridFields = array2.Concat(list);
			PivotedGridColumn val8 = new PivotedGridColumn();
			((BaseGridColumn)val8).Name = PSResourceManager.PSI.GetString("MYTASKS_TIMEPHASED_TOTAL_LABEL");
			((BaseGridColumn)val8).ColumnKey = "TimephasedTotal";
			((BaseGridColumn)val8).Width = 100;
			((BaseGridColumn)val8).FieldKeys = new string[3] { tpTotalPlanned, tpTotalActual, tpTotalOvertime };
			PivotedGridColumn val9 = val8;
			PivotedGridColumn[] array3 = (PivotedGridColumn[])(object)new PivotedGridColumn[numPeriods];
			for (int k = 0; k < numPeriods; k++)
			{
				int num = k;
				PivotedGridColumn val10 = new PivotedGridColumn();
				((BaseGridColumn)val10).Name = tpdPeriods[k].LocalizedName;
				((BaseGridColumn)val10).ColumnKey = "TimephasedData" + k;
				((BaseGridColumn)val10).Width = 0;
				((BaseGridColumn)val10).FieldKeys = new string[3]
				{
					fieldNames[3 * k],
					fieldNames[3 * k + 1],
					fieldNames[3 * k + 2]
				};
				array3[num] = val10;
			}
			val.PivotedColumns = ((IEnumerable<PivotedGridColumn>)(object)new PivotedGridColumn[1] { val9 }).Concat(array3);
			val.NewValues = new Dictionary<object, IDictionary<string, object>>();
			NormalizedGridChangeList normalizedGridChangeList = null;
			if (!string.IsNullOrEmpty(gridChangesJson))
			{
				normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.MYWORK, tcGen);
				normalizedGridChangeList.PopulateFromJson(gridChangesJson);
			}
			Guid[] vAssnUids = Keys.OfType<Guid>().ToArray();
			StatusingTimephasedActualsDataSet statusingTimephasedActualsDataSet = ReadStatusTimephasedDataForResource(normalizedGridChangeList, vAssnUids, assn2proj, tpdPeriods, startDate, endDate);
			foreach (StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow assignmentTimephasedDatum in statusingTimephasedActualsDataSet.AssignmentTimephasedData)
			{
				if (!val.NewValues.ContainsKey(assignmentTimephasedDatum.AssignmentUID))
				{
					val.NewValues.Add(assignmentTimephasedDatum.AssignmentUID, new Dictionary<string, object>());
					val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalPlanned] = 0m;
					val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalActual] = 0m;
					val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalOvertime] = 0m;
				}
				string text = dateToColumnName[assignmentTimephasedDatum.TimeByDay];
				val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalPlanned] = (decimal)val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalPlanned] + assignmentTimephasedDatum.AssignmentWork;
				val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalActual] = (decimal)val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalActual] + assignmentTimephasedDatum.AssignmentActualWork;
				val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalOvertime] = (decimal)val.NewValues[assignmentTimephasedDatum.AssignmentUID][tpTotalOvertime] + assignmentTimephasedDatum.AssignmentActualOvertimeWork;
				val.NewValues[assignmentTimephasedDatum.AssignmentUID]["TPD_WORK_" + periodTypePrefix + text] = assignmentTimephasedDatum.AssignmentWork;
				val.NewValues[assignmentTimephasedDatum.AssignmentUID]["TPD_ACT_WORK_" + periodTypePrefix + text] = assignmentTimephasedDatum.AssignmentActualWork;
				val.NewValues[assignmentTimephasedDatum.AssignmentUID]["TPD_ACT_OVT_WORK_" + periodTypePrefix + text] = assignmentTimephasedDatum.AssignmentActualOvertimeWork;
			}
			return val;
		};
	}

	private static ValueLocalizer CreateMaterialResourceWorkLocalizer(Dictionary<Guid, string> materialResourceUnits, Func<DataRow, TextConverter> textConvGenerator)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		return (ValueLocalizer)delegate(DataRow row, object toConvert)
		{
			TextConverter textConverter = textConvGenerator(row);
			string value;
			return (toConvert == null || row.IsNull("RES_UID") || !materialResourceUnits.TryGetValue((Guid)row["RES_UID"], out value)) ? textConverter.ToString(ConversionType.Work, toConvert) : string.Format(CultureInfo.InvariantCulture, textConverter.UnitsFormat, new object[2]
			{
				textConverter.Work.ToString(toConvert, WorkFormatType.Material),
				value
			});
		};
	}

	private string GetPredefinedFilter(PredefinedFilterTypes filterType, string rowXml)
	{
		return filterType switch
		{
			PredefinedFilterTypes.Overdue => sOverdueFilter, 
			PredefinedFilterTypes.Completed => "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>ASSN_PCT_WORK_COMPLETE</Field><Operator>GreaterThanOrEqual</Operator><Operand>100</Operand></FieldComparison></Filter>", 
			PredefinedFilterTypes.Incomplete => "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>ASSN_PCT_WORK_COMPLETE</Field><Operator>LessThan</Operator><Operand>100</Operand></FieldComparison></Filter>", 
			PredefinedFilterTypes.NewlyAssigned => "<Filter xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" xmlns:user=\"urn:my-scripts\"><FieldComparison><Field>WASSN_IS_NEW_ASSN</Field><Operator>Equals</Operator><Operand>true</Operand></FieldComparison></Filter>", 
			PredefinedFilterTypes.Custom => rowXml, 
			_ => "", 
		};
	}

	private void GetDefaultStatusingDateRange(out DateTime start, out DateTime end, StatusingSettingsDataSet stSettingsDS, string currentTime)
	{
		DateTime? dateTime = JsonUtility.DeserializeDateTime(currentTime);
		DateTime date = (dateTime.HasValue ? dateTime.Value : PlatformContextUtility.GetTodaysDate(_context));
		TimePeriodDataSet currentOpenPeriod = _context.Dal.Operational.Timesheet.GetCurrentOpenPeriod(date);
		if (currentOpenPeriod.TimePeriods.Rows.Count > 0)
		{
			start = ((TimePeriodDataSet.TimePeriodsRow)currentOpenPeriod.TimePeriods.Rows[0]).WPRD_START_DATE.Date;
			end = ((TimePeriodDataSet.TimePeriodsRow)currentOpenPeriod.TimePeriods.Rows[0]).WPRD_FINISH_DATE.Date;
		}
		else
		{
			DayOfWeek dayOfWeek = (DayOfWeek)((stSettingsDS.StatusingSettings.Count > 0) ? stSettingsDS.StatusingSettings[0].WADMIN_WEEK_START_ON_ENUM : 0);
			start = date.AddDays(dayOfWeek - date.DayOfWeek).Date;
			end = start.AddDays(7.0).AddTicks(-1L).Date;
		}
	}

	public string GetMyWorkForGridJson(JsGridSerializerArguments gridSerializerArgs, string gridChangesJson, string projectAssignmentsMap, Guid viewUid, string timephasedStart, string timephasedEnd, string currentTime, int durationType, int workType, int dateFormat, bool clearPersistedProperties, int? rowFilterType)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Expected O, but got Unknown
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Expected O, but got Unknown
		//IL_065f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected O, but got Unknown
		string text = $"GetMyWorkForGridJson: SiteId={_context.SiteId} ResId={_context.ResId} ViewId={viewUid}";
		SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			StatusingSettingsDataSet statusingSettingsDataSet = new Admin(_context).ReadStatusingSettings();
			DateTime start;
			DateTime end;
			if (JsonUtility.DeserializeDateTime(timephasedStart).HasValue && JsonUtility.DeserializeDateTime(timephasedEnd).HasValue)
			{
				start = JsonUtility.DeserializeDateTime(timephasedStart).Value.Date;
				end = JsonUtility.DeserializeDateTime(timephasedEnd).Value.Date;
				if (start > end)
				{
					_context.Error.AddGeneralErrorTag(1718056244u, ULSCat.msoulscat_PS_ProjectStatus, "GetMyWorkForGridJsonFromViewUid: Start date cannot occur after finish date.", PSErrorID.GeneralStartDateGTorEQFinishDate);
					return string.Empty;
				}
			}
			else
			{
				GetDefaultStatusingDateRange(out start, out end, statusingSettingsDataSet, currentTime);
			}
			ViewManager viewManager = new ViewManager();
			viewManager.ViewType = ViewConstants.ViewType.MYWORK;
			PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.MYWORK, ref viewUid);
			if (viewUid == new Guid("{3524BB38-C387-4d21-BCDC-CDBC33305AD8}"))
			{
				_context.Error.AddGeneralErrorTag(1090710u, ULSCat.msoulscat_PS_ProjectStatus, "Failed to Read View since there are no views present or the user does not have permission to a View", PSErrorID.AdminViewNotAccessibleToUser);
				return null;
			}
			if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
			{
				_context.Error.AddGeneralErrorTag(20022354u, ULSCat.msoulscat_PS_ProjectStatus, "Failed to Initialize View", PSErrorID.GeneralInvalidObject);
				return null;
			}
			Filter filter = viewManager.CreateFilterObject();
			filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_UID_OWNER", _context.ResId));
			MyWorkViewPropertyGroup myWorkViewPropertyGroup = new MyWorkViewPropertyGroup();
			PropertyManager propertyManager = new PropertyManager();
			propertyManager.Init(viewManager, myWorkViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties);
			gridSerializerArgs.RowFilterXml = GetPredefinedFilter(rowFilterType.HasValue ? ((PredefinedFilterTypes)rowFilterType.Value) : myWorkViewPropertyGroup.PredefinedFilter, (gridSerializerArgs.RowFilterXml == null) ? myWorkViewPropertyGroup.FilterBy : gridSerializerArgs.RowFilterXml);
			byte b = (byte)myWorkViewPropertyGroup.DefaultLayout;
			int numberOfFeaturePeriods = ((statusingSettingsDataSet.StatusingSettings.Count > 0) ? statusingSettingsDataSet.StatusingSettings[0].WADMIN_STAT_LOOK_AHEAD_PERIODS : 0);
			MyWorkQueryInfo info = new MyWorkQueryInfo(_context, this, filter, b, durationType, workType, dateFormat, numberOfFeaturePeriods, TimeSpan.FromTicks(gridSerializerArgs.utcOffsetTicks));
			if (gridSerializerArgs.GroupColumnNames == null)
			{
				if (myWorkViewPropertyGroup.GroupBy == null)
				{
					myWorkViewPropertyGroup.GroupBy0 = "TemporalGroup";
					myWorkViewPropertyGroup.GroupBy1 = "PROJ_NAME";
				}
				gridSerializerArgs.GroupColumnNames = myWorkViewPropertyGroup.GroupBy;
			}
			if (gridSerializerArgs.SortColumnNames == null && !string.IsNullOrEmpty(myWorkViewPropertyGroup.SortBy))
			{
				gridSerializerArgs.SortColumnNames = new string[1] { myWorkViewPropertyGroup.SortBy };
				gridSerializerArgs.SortColumnOrders = new bool[1] { myWorkViewPropertyGroup.SortByOrder > 0 };
			}
			if (gridSerializerArgs.SortColumnNames == null || gridSerializerArgs.SortColumnNames.Length == 0 || string.Equals(gridSerializerArgs.SortColumnNames[0], "AttachmentIndicator", StringComparison.Ordinal))
			{
				gridSerializerArgs.SortColumnNames = new string[2] { "AttachmentIndicator", "ASSN_START_DATE" };
				if (gridSerializerArgs.SortColumnOrders == null || gridSerializerArgs.SortColumnOrders.Length == 0)
				{
					bool[] sortColumnOrders = new bool[2];
					gridSerializerArgs.SortColumnOrders = sortColumnOrders;
				}
				else if (gridSerializerArgs.SortColumnOrders.Length <= 1)
				{
					gridSerializerArgs.SortColumnOrders = new bool[2]
					{
						gridSerializerArgs.SortColumnOrders[0],
						gridSerializerArgs.SortColumnOrders[0]
					};
				}
			}
			gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
			gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
			gridSerializerArgs.SerializeStyles = true;
			gridSerializerArgs.SerializeLookupTableInfo = true;
			ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(info, myWorkViewPropertyGroup, gridSerializerArgs);
			projectGridSerializerPopulator.PopulateSerializer();
			GridSerializer serializer = projectGridSerializerPopulator.Serializer;
			serializer.GridFields.Where((GridField f) => f.PropertyTypeId == ConversionType.Date.ToString() || f.PropertyTypeId == ConversionType.StartDate.ToString() || f.PropertyTypeId == ConversionType.FinishDate.ToString()).Apply(delegate(GridField f)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				f.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => info.GetTextConvForRecord(row).ToString(ConversionType.Date, toConvert));
				f.SerializeLocalizedValue = true;
			});
			SerializerHelpers.UpdateFields(serializer.GridFieldMap, myWorkViewPropertyGroup.Fields);
			ValueLocalizer workValuesLocalizer = CreateMaterialResourceWorkLocalizer(info.MaterialResourceUnits, (DataRow dr) => info.GetTextConvForRecord(dr));
			serializer.GridFields.Where((GridField f) => f.PropertyTypeId == ConversionType.Work.ToString()).Apply(delegate(GridField f)
			{
				f.Localizer = workValuesLocalizer;
				f.SerializeLocalizedValue = true;
			});
			if (b == 2)
			{
				serializer.EnablePivotedGridPane((IEnumerable<PivotedGridColumn>)(object)new PivotedGridColumn[0]);
				IDictionary<Guid, Guid> assn2proj = SerializerHelpers.DeserializeDictionary<Guid, Guid>(projectAssignmentsMap);
				PJTextConvGenerator tcGen = CreateTextConvGenerator(assn2proj, durationType, workType, dateFormat, info.CostCustomFieldCurrency);
				CreateTimephasedDataColumnFiller(serializer, start, end, statusingSettingsDataSet, workValuesLocalizer, gridChangesJson, tcGen, assn2proj, (DateFormatType)dateFormat);
			}
			GridColumn val2 = new GridColumn();
			val2.FieldKey = "AttachmentIndicator";
			((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("MYTASKS_ATTACHMENTS_TOOLTIP", _context.LanguageCulture);
			((BaseGridColumn)val2).ImgSrc = PsSharePointUtils.GetWssImagePath(_context.Site, "info16by16.gif");
			val2.IsAutoFilterable = false;
			((BaseGridColumn)val2).Width = 30;
			GridColumn val3 = new GridColumn();
			val3.FieldKey = "TemporalGroup";
			((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("MYTASKS_TEMPORALGROUP_LABEL", _context.LanguageCulture);
			val3.IsVisible = false;
			((BaseGridColumn)val3).Width = 200;
			serializer.GridColumns = ((IEnumerable<GridColumn>)(object)new GridColumn[2] { val2, val3 }).Concat(SerializerHelpers.GetGridColumns(info, myWorkViewPropertyGroup.Fields));
			if (serializer.GridColumnMap.ContainsKey("TASK_NAME"))
			{
				((BaseGridColumn)serializer.GridColumnMap["TASK_NAME"]).Width = 250;
			}
			if (!serializer.GridColumnMap.ContainsKey("PROJ_NAME"))
			{
				GridColumn val4 = new GridColumn();
				val4.FieldKey = "PROJ_NAME";
				((BaseGridColumn)val4).Name = PSResourceManager.PSI.GetString("PSI_LOC_PROJECT_PROJ_NAME", _context.LanguageCulture);
				val4.IsVisible = false;
				((BaseGridColumn)val4).Width = 200;
				serializer.GridColumns = serializer.GridColumns.Concat((IEnumerable<GridColumn>)(object)new GridColumn[1] { val4 });
			}
			serializer.IncludeNonGridFields = true;
			SerializerHelpers.FilterFieldSetIntersect(myWorkViewPropertyGroup.Fields, filter.Fields);
			myWorkViewPropertyGroup.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
			serializer.AdditionalParams["PropertyManager"] = propertyManager;
			Project project = new Project(_context);
			if (CheckIsResourceMemberOfProjectsNoLockDatabaseUpgrade.IsInstalled(_context.Dal))
			{
				serializer.AdditionalParams["AnyProjectsAssigned"] = _context.Dal.Operational.Project.CheckIsResourceMemberOfProjectsNoLock(_context.EncodedClaims, _context.ResId);
			}
			else
			{
				DataSet dataSet = project.ReadProjectsForAddTask();
				serializer.AdditionalParams["AnyProjectsAssigned"] = dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0;
			}
			serializer.AdditionalParams["ReadOnlyCustomFields"] = info.ReadOnlyCustomFields;
			if (!string.Equals(gridSerializerArgs.RowFilterXml, myWorkViewPropertyGroup.FilterBy, StringComparison.Ordinal))
			{
				serializer.AdditionalParams["RowFilterXML"] = gridSerializerArgs.RowFilterXml;
			}
			serializer.AdditionalParams["TimephasedStart"] = JsonUtility.SerializeDateTime(start);
			serializer.AdditionalParams["TimephasedEnd"] = JsonUtility.SerializeDateTime(end);
			serializer.AdditionalParams["CurrentTime"] = currentTime;
			serializer.AdditionalParams["CurrentGroupColumns"] = gridSerializerArgs.GroupColumnNames;
			return Serializer.Shared.SerializeToJson((object)serializer);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Guid GetProjectForAssignment(Guid assgnUid)
	{
		StatusingPageLoadDataSet dataset = ReadTimePhasedDataForAssignments(new HashSet<Guid> { assgnUid });
		TimePhasedDataAccess timePhasedDataAccess = new TimePhasedDataAccess(dataset, new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore));
		Guid[] projectUidsForAssignments = timePhasedDataAccess.GetProjectUidsForAssignments(new Guid[1] { assgnUid });
		if (projectUidsForAssignments.Count() <= 0)
		{
			return Guid.Empty;
		}
		return projectUidsForAssignments[0];
	}

	public string ReadTeamTasksForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid)
	{
		Security securityWorkerObject = GetSecurityWorkerObject();
		if (!securityWorkerObject.CheckUserGlobalPermission(PSSecurityGlobalPermission.SelfAssignTeamTasks))
		{
			_context.Error.AddGeneralErrorTag(1715041138u, ULSCat.msoulscat_PS_ProjectStatus, "User does not have the Self-Assign Team Tasks permission.", PSErrorID.GeneralSecurityAccessDenied);
			return string.Empty;
		}
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.RESTEAM;
		PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.RESTEAM, ref viewUid);
		if (viewUid == new Guid("{3524BB38-C387-4d21-BCDC-CDBC33305AD8}"))
		{
			_context.Error.AddGeneralErrorTag(1090711u, ULSCat.msoulscat_PS_ProjectStatus, "Failed to Read View since there are no views present or the user does not have permission to a View", PSErrorID.AdminViewNotAccessibleToUser);
			return null;
		}
		if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(20022355u, ULSCat.msoulscat_PS_ProjectStatus, "Failed to Initialize View", PSErrorID.GeneralInvalidObject);
			return null;
		}
		Filter filter = viewManager.CreateFilterObject();
		filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.And, new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_IS_TEAM", true));
		TeamTasksViewPropertyGroup teamTasksViewPropertyGroup = new TeamTasksViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(viewManager, teamTasksViewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		TextConverter textConverter = new TextConverter(_context);
		textConverter.Date.DefaultFormat = ((!gridSerializerArgs.ShowTimeWithDates) ? DateFormatType.ShortDate : DateFormatType.ShortDateTime);
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		TeamTasksQueryInfo tableInfo = new TeamTasksQueryInfo(_context, this, textConverter, filter);
		if ((gridSerializerArgs.GroupColumnNames == null || gridSerializerArgs.GroupColumnNames.Length == 0) && teamTasksViewPropertyGroup.GroupBy == null && viewManager.Fields.Where((PWAViewReportField vf) => vf.SQLName == "PROJ_NAME").Any())
		{
			gridSerializerArgs.GroupColumnNames = new string[1] { "PROJ_NAME" };
			teamTasksViewPropertyGroup.GroupBy0 = "PROJ_NAME";
		}
		gridSerializerArgs.GroupSchemeUid = viewManager.GroupSchemeUID;
		gridSerializerArgs.GanttSchemeUid = viewManager.GanttSchemeUID;
		gridSerializerArgs.SerializeStyles = true;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(tableInfo, teamTasksViewPropertyGroup, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = SerializerHelpers.GetGridColumns(tableInfo, teamTasksViewPropertyGroup.Fields);
		serializer.IncludeNonGridFields = true;
		SerializerHelpers.FilterFieldSetIntersect(teamTasksViewPropertyGroup.Fields, filter.Fields);
		teamTasksViewPropertyGroup.FilterXml = string.Format(CultureInfo.InvariantCulture, "<![CDATA[{0}]]>", new object[1] { filter.GetXml() });
		serializer.AdditionalParams["PropertyManager"] = propertyManager;
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	public void UpdateTeamTasks(string updateXml)
	{
		IDictionary<Guid, DelegateUpdate> dictionary = SerializerHelpers.DeserializeDictionary<Guid, DelegateUpdate>(updateXml);
		DelegationDataSet delegationDataSet = new DelegationDataSet();
		foreach (KeyValuePair<Guid, DelegateUpdate> item in dictionary)
		{
			delegationDataSet.DelegatableAssignments.AddDelegatableAssignmentsRow(item.Key, item.Value.ResUid, item.Value.ProjUid, HttpUtility.HtmlDecode(item.Value.TaskName), item.Value.StartDate, item.Value.FinishDate, HttpUtility.HtmlDecode(item.Value.ResName), item.Value.ProjName, _context.ResId);
		}
		delegationDataSet.AcceptChanges();
		DelegateAssignmentsInternal(delegationDataSet, string.Empty);
	}

	private PJTextConvGenerator CreateTextConvGenerator(IDictionary<Guid, Guid> assn2proj, int durationType, int workType, int dateFormat, string serverCurrency)
	{
		Dictionary<Guid, TextConverter> convs = new Dictionary<Guid, TextConverter>();
		TextConverter textConv = new TextConverter(_context);
		textConv.SetCurrency(serverCurrency);
		textConv.Cost.MultiplierEnabled = false;
		if (workType >= 0 && workType <= 7)
		{
			textConv.Work.DefaultFormat = (WorkFormatType)workType;
		}
		if (durationType == 1 || durationType == 3 || durationType == 5 || durationType == 7 || durationType == 9 || durationType == 11 || durationType == 15)
		{
			textConv.Duration.DefaultFormat = (DurationFormatType)durationType;
		}
		if (dateFormat >= 1 && dateFormat <= 8)
		{
			textConv.Date.DefaultFormat = (DateFormatType)dateFormat;
		}
		return delegate(Guid? recordKey)
		{
			Guid guid;
			if (!assn2proj.ContainsKey(recordKey.Value))
			{
				guid = GetProjectForAssignment(recordKey.Value);
				if (guid.Equals(Guid.Empty))
				{
					return textConv;
				}
				assn2proj.Add(recordKey.Value, guid);
			}
			else
			{
				guid = assn2proj[recordKey.Value];
			}
			if (convs.ContainsKey(guid))
			{
				return convs[guid];
			}
			TextConverter textConverter = new TextConverter(_context);
			DataSet projectData = _context.Dal.Operational.Project.GetProjectData(guid, Guid.Empty, ProjectDataType.Project);
			DataRow dataRow = ((projectData.Tables[0] == null) ? null : projectData.Tables[0].Rows[0]);
			string text = ((dataRow == null) ? string.Empty : dataRow.Field<string>("PROJ_OPT_CURRENCY_CODE"));
			if (string.IsNullOrEmpty(text))
			{
				text = serverCurrency;
			}
			textConverter.SetCurrency(text);
			textConverter.Cost.MultiplierEnabled = false;
			textConverter.Work.DefaultFormat = textConv.Work.DefaultFormat;
			textConverter.Duration.DefaultFormat = textConv.Duration.DefaultFormat;
			textConverter.Date.DefaultFormat = textConv.Date.DefaultFormat;
			if (dataRow != null)
			{
				int? value;
				int? num = (value = dataRow.GetValue<int?>("PROJ_OPT_MINUTES_PER_DAY"));
				if (num.HasValue)
				{
					textConverter.MinutesPerDay = value.Value;
				}
				int? num2 = (value = dataRow.GetValue<int?>("PROJ_OPT_MINUTES_PER_WEEK"));
				if (num2.HasValue)
				{
					textConverter.MinutesPerWeek = value.Value;
				}
				int? num3 = (value = dataRow.GetValue<int?>("PROJ_OPT_DAYS_PER_MONTH"));
				if (num3.HasValue)
				{
					textConverter.DaysPerMonth = value.Value;
				}
			}
			convs.Add(guid, textConverter);
			return textConverter;
		};
	}

	public string SendGridUpdatesForNodeConsistency(string unvalidatedChangesJson, string validatedChangesJson, string projectAssignmentsMap, bool compressGuids, string timephasedStart, string timephasedEnd, int durationType, int workType, int dateFormat, bool doSave)
	{
		if (string.IsNullOrEmpty(unvalidatedChangesJson) && string.IsNullOrEmpty(validatedChangesJson))
		{
			return null;
		}
		IDictionary<Guid, Guid> dictionary = SerializerHelpers.DeserializeDictionary<Guid, Guid>(projectAssignmentsMap);
		string serverCurrency = new Admin(_context).GetServerCurrency();
		PJTextConvGenerator tcGen = CreateTextConvGenerator(dictionary, durationType, workType, dateFormat, serverCurrency);
		NormalizedGridChangeList normalizedChanges = JsGridChangeUtil.GetNormalizedChanges(_context, validatedChangesJson, ViewConstants.ViewType.MYWORK, tcGen, null);
		NormalizedGridChangeList normalizedChanges2 = JsGridChangeUtil.GetNormalizedChanges(_context, unvalidatedChangesJson, ViewConstants.ViewType.MYWORK, tcGen, null);
		if (normalizedChanges == null || normalizedChanges2 == null)
		{
			_context.Error.AddGeneralErrorTag(1155975u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid changes input", PSErrorID.ProjectParametersInvalid);
			return null;
		}
		int lastChangeNumber;
		string changeXml = GetChangeXml(normalizedChanges, dictionary, null, out lastChangeNumber);
		if (_context.Error.HasErrors)
		{
			ULS.SendTraceTag(1155976u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid validated changes: {0}", PIIUtility.FormatForPIIScrub(normalizedChanges));
			return null;
		}
		int lastChangeNumber2;
		string changeXml2 = GetChangeXml(normalizedChanges2, dictionary, null, out lastChangeNumber2);
		if (_context.Error.HasErrors)
		{
			ULS.SendTraceTag(1155977u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid unvalidated changes: {0}", PIIUtility.FormatForPIIScrub(normalizedChanges2));
			return null;
		}
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		dalDataAccess.UseSavedStore = true;
		Dictionary<Guid, SvrDoc> dictionary2 = new Dictionary<Guid, SvrDoc>();
		ProjectUpdatesDataSet projectUpdatesData = new ProjectUpdatesDataSet();
		if (!string.IsNullOrEmpty(changeXml))
		{
			UpdateStatusHelper(changeXml, changeXml, UPDATE_TYPE.UPDATESTATUS, determineNodeConsistencyChanges: true, out projectUpdatesData, dalDataAccess, dictionary2, doSave);
			if (!doSave)
			{
				foreach (SvrDoc value in dictionary2.Values)
				{
					value.ClearAllDocProperties();
				}
			}
			else
			{
				ReadOnlyServerSettings readOnlySettings = ServerSettings.GetReadOnlySettings(_context);
				if (TimeSheet.IsTiedModeEnabled(readOnlySettings))
				{
					ULS.SendTraceTag(20740254u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "SEM but save on tasks page. Site: {0} Resource: {1} Change: {2}", _context.SiteId, _context.ResId, PIIUtility.FormatForPIIScrub(changeXml));
				}
			}
		}
		if (!string.IsNullOrEmpty(changeXml2))
		{
			UpdateStatusHelper(changeXml2, changeXml2, UPDATE_TYPE.UPDATESTATUS, determineNodeConsistencyChanges: true, out projectUpdatesData, dalDataAccess, dictionary2, doSave: false);
		}
		NodeConsistencyChangesUtil.ConvertCosts(projectUpdatesData, toInternal: false, convertIntrinsicFields: true, convertCustomFields: true);
		UpdateAssignmentProcessStatus(projectUpdatesData, doSave);
		DateTime date = JsonUtility.DeserializeDateTime(timephasedStart).Value.Date;
		DateTime endDate = JsonUtility.DeserializeDateTime(timephasedEnd).Value.Date.AddDays(1.0).AddTicks(-1L);
		FillTimephasedData(projectUpdatesData, dictionary2, date, endDate, (DateFormatType)dateFormat);
		if (_context.Error.HasErrors)
		{
			return string.Empty;
		}
		AddTasksAsRecID(projectUpdatesData, dictionary);
		return ExtractAndSerializeChangesForGrid(doSave ? normalizedChanges : normalizedChanges2, projectUpdatesData, doSave ? lastChangeNumber : lastChangeNumber2, tcGen, compressGuids, dictionary2);
	}

	public bool ShouldSerializeColumn(string col)
	{
		if (!col.StartsWith("TPD_", StringComparison.Ordinal))
		{
			return col.StartsWith("AssignmentProcessStatus", StringComparison.Ordinal);
		}
		return true;
	}

	private string ExtractAndSerializeChangesForGrid(NormalizedGridChangeList gridChanges, ProjectUpdatesDataSet projectUpdatesData, int lastChangeNumber, PJTextConvGenerator tcGen, bool compressGuids, Dictionary<Guid, SvrDoc> projSvrDocs)
	{
		SortedDictionary<int, Project.WebNCResult> sortedDictionary = new SortedDictionary<int, Project.WebNCResult>();
		sortedDictionary[lastChangeNumber] = new Project.WebNCResult
		{
			UpdatesResults = new NodeConsistencyChangesInfo(projectUpdatesData)
		};
		CopyTaskChangesToAssignment(projectUpdatesData);
		Dictionary<Guid, Tuple<Guid, Guid>> assnToRes = projectUpdatesData.Assignment.AsEnumerable().ToDictionary((DataRow t) => (Guid)t["ASSN_UID"], (DataRow t) => new Tuple<Guid, Guid>((Guid)t["RES_UID"], (Guid)t["PROJ_UID"]));
		IDictionary<Guid, ProjectTableType> tableChanges;
		IList<Change> list = JsGridChangeGenerator.ProjectUpdatesDataSettoJsGridChanges(sortedDictionary, out tableChanges, ignoreUnassignedAssignments: true);
		IEnumerable<Prop> enumerable = UpdateMaterialResourceUnits(projSvrDocs, assnToRes, list);
		JsGridChangeUtil.FilterChanges(_context, gridChanges, list, ShouldSerializeColumn, ViewConstants.ViewType.MYWORK, null);
		NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.MYWORK, tcGen);
		normalizedGridChangeList.Populate(list);
		enumerable.Apply(delegate(Prop upd)
		{
			upd.DataValue = ((IWork)upd.DataValue).Value;
		});
		Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
		dictionary["tableChangesMap"] = tableChanges;
		dictionary["changes"] = normalizedGridChangeList;
		if (!compressGuids)
		{
			return SerializerHelpers.SerializeWithoutCompressedGuids(dictionary);
		}
		return SerializerHelpers.SerializeWithCompressedGuids(dictionary);
	}

	private IEnumerable<Prop> UpdateMaterialResourceUnits(Dictionary<Guid, SvrDoc> projSvrDocs, Dictionary<Guid, Tuple<Guid, Guid>> assnToRes, IList<Change> changesList)
	{
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		IList<Prop> list = new List<Prop>();
		foreach (Change changes in changesList)
		{
			foreach (Update update in changes.Updates)
			{
				PropUpdate val = (PropUpdate)(object)((update is PropUpdate) ? update : null);
				if (update == null || ConversionTypeManager.GetConversionType(_context, val.FieldKey, ViewConstants.ViewType.MYWORK) != ConversionType.Work)
				{
					continue;
				}
				Guid key = new Guid(((Update)val).RecordKey.ToString());
				Guid item = assnToRes[key].Item1;
				Guid item2 = assnToRes[key].Item2;
				if (!dictionary.TryGetValue(item, out var value))
				{
					value = projSvrDocs[item2].GetDataForResource(item).type;
					dictionary.Add(item, value);
				}
				if (value == 1)
				{
					WorkConverter.Work work = new WorkConverter.Work();
					if (double.TryParse(val.NewProp.DataValue.ToString(), out var result))
					{
						work.Value = result;
						work.Format = WorkFormatType.Material;
						val.NewProp.DataValue = work;
						list.Add(val.NewProp);
					}
				}
			}
		}
		return list;
	}

	private void AddTasksAsRecID(ProjectUpdatesDataSet pDS, IDictionary<Guid, Guid> RecordId2Proj)
	{
		foreach (ProjectUpdatesDataSet.AssignmentRow item in pDS.Assignment)
		{
			if (!RecordId2Proj.ContainsKey(item.TASK_UID))
			{
				RecordId2Proj.Add(item.TASK_UID, item.PROJ_UID);
			}
		}
	}

	private void CopyTaskChangesToAssignment(ProjectUpdatesDataSet pDS)
	{
		foreach (ProjectUpdatesDataSet.TaskRow item in pDS.Task)
		{
			if (!item.IsTASK_SCHED_DURNull() && item.IsTASK_DUR_VALUENull())
			{
				item.TASK_DUR = item.TASK_SCHED_DUR;
				item.UPDATE_COLUMN_NAMES += ",TASK_DUR";
			}
		}
		Dictionary<Guid, DataRow> dictionary = PSDBUtility.BuildDictionaryTableIndex(pDS.Task, pDS.Task.Columns["TASK_UID"]);
		foreach (ProjectUpdatesDataSet.AssignmentRow item2 in pDS.Assignment)
		{
			if (!dictionary.TryGetValue(item2.TASK_UID, out var value))
			{
				continue;
			}
			ProjectUpdatesDataSet.TaskRow taskRow2 = value as ProjectUpdatesDataSet.TaskRow;
			string[] array = taskRow2.UPDATE_COLUMN_NAMES.Split(", ".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!pDS.Assignment.Columns.Contains(text))
				{
					pDS.Assignment.Columns.Add(text, pDS.Task.Columns[text].DataType);
				}
				item2.UPDATE_COLUMN_NAMES = item2.UPDATE_COLUMN_NAMES + "," + text;
				item2[text] = taskRow2[text];
			}
		}
		pDS.Task.Rows.Clear();
	}

	private static void ParseTPCol(string column, out DateTime tpStart, out DateTime tpEnd)
	{
		string[] array = column.Split('_');
		int num = array.Length;
		int num2 = System.Convert.ToInt32(array[num - 2], CultureInfo.InvariantCulture);
		int num3 = System.Convert.ToInt32(array[num - 1], CultureInfo.InvariantCulture);
		tpStart = ValidationConst.MinProjectDate.AddDays(num2);
		tpEnd = ValidationConst.MinProjectDate.AddDays(num3 + 1).AddTicks(-1L);
	}

	private string GetChangeXml(NormalizedGridChangeList gridChanges, IDictionary<Guid, Guid> assn2proj, Guid[] assnFilter, out int lastChangeNumber)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Invalid comparison between Unknown and I4
		lastChangeNumber = 0;
		Dictionary<Guid, Dictionary<Guid, bool>> dictionary = new Dictionary<Guid, Dictionary<Guid, bool>>();
		HashSet<Guid> hashSet = assnFilter?.ToSet();
		XElement xElement = new XElement("Changes");
		Dictionary<Guid, XElement> dictionary2 = new Dictionary<Guid, XElement>();
		bool flag = false;
		foreach (Change gridChange in gridChanges)
		{
			if (gridChange.ChangeNumber > lastChangeNumber)
			{
				lastChangeNumber = gridChange.ChangeNumber;
			}
			foreach (Update update in gridChange.Updates)
			{
				if ((int)update.Type != 2)
				{
					_context.Error.AddGeneralErrorTag(947350835u, ULSCat.msoulscat_PS_ProjectStatus, "Only assignment properties can be changed from this page.", PSErrorID.GeneralInvalidOperation);
					return string.Empty;
				}
				PropUpdate val = (PropUpdate)(object)((update is PropUpdate) ? update : null);
				if (hashSet != null && !hashSet.Contains(new Guid(((Update)val).RecordKey.ToString())))
				{
					continue;
				}
				flag = true;
				uint pid;
				int entity;
				bool pIDForColumn = DalDataAccess.GetPIDForColumn(val.FieldKey, out pid, out entity);
				if (pIDForColumn && entity != 3)
				{
					_context.Error.AddGeneralErrorTag(1633773363u, ULSCat.msoulscat_PS_ProjectStatus, "Only assignment properties can be changed from this page.", PSErrorID.StatusingInvalidPID);
					return string.Empty;
				}
				XElement xElement2 = new XElement("Assn", new XAttribute("ID", ((Update)val).RecordKey.ToString()), new XElement("Change", new XAttribute("PID", 251658286u), true), new XElement("Change", new XAttribute("PID", 251658289u), false));
				if (!assn2proj.ContainsKey((Guid)((Update)val).RecordKey))
				{
					_context.Error.AddGeneralErrorTag(1664641074u, ULSCat.msoulscat_PS_ProjectStatus, "Cannot find project ID", PSErrorID.StatusingInvalidData);
					return string.Empty;
				}
				Guid guid = assn2proj[(Guid)((Update)val).RecordKey];
				if (pIDForColumn && entity == 3)
				{
					XElement xElement3 = new XElement("Change", new XAttribute("PID", pid), new XAttribute("ChangeNumber", gridChange.ChangeNumber));
					int num = Array.BinarySearch(AssnConst.s_rg_assnprops, pid, new ProjPidComparer());
					object obj = val.NewProp.DataValue;
					if (num != -1 && AssnConst.s_rg_assnprops[num].type == 1)
					{
						obj = double.Parse(obj.ToString(), CultureInfo.InvariantCulture) * 100.0;
					}
					if (obj != null)
					{
						xElement3.SetValue(obj);
					}
					xElement2.Add(xElement3);
				}
				else if (!pIDForColumn && !string.IsNullOrEmpty(val.FieldKey) && val.FieldKey.StartsWith("TPD_", StringComparison.Ordinal))
				{
					XElement xElement4 = null;
					if (val.FieldKey.StartsWith("TPD_WORK_", StringComparison.Ordinal))
					{
						_context.Error.AddGeneralErrorTag(1651077428u, ULSCat.msoulscat_PS_ProjectStatus, "Planned work cannot be changed through this PSI", PSErrorID.StatusingInvalidPID);
						return string.Empty;
					}
					if (val.FieldKey.StartsWith("TPD_ACT_WORK_", StringComparison.Ordinal))
					{
						xElement4 = GetChangeXMLForTimephasedChange(val.FieldKey.Substring("TPD_ACT_WORK_".Length), 251658250u, gridChange.ChangeNumber);
						if (xElement4 == null)
						{
							_context.Error.AddGeneralErrorTag(1668493879u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid timephased data change", PSErrorID.StatusingInvalidPID);
							return string.Empty;
						}
					}
					else if (val.FieldKey.StartsWith("TPD_ACT_OVT_WORK_", StringComparison.Ordinal))
					{
						xElement4 = GetChangeXMLForTimephasedChange(val.FieldKey.Substring("TPD_ACT_OVT_WORK_".Length), 251658251u, gridChange.ChangeNumber);
						if (xElement4 == null)
						{
							_context.Error.AddGeneralErrorTag(1668493880u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid timephased data change", PSErrorID.StatusingInvalidPID);
							return string.Empty;
						}
					}
					else if (val.FieldKey.StartsWith("TPD_TOTAL_ACTUAL_", StringComparison.Ordinal))
					{
						ParseTPCol(val.FieldKey, out var tpStart, out var tpEnd);
						xElement4 = GetChangeXMLForTimephasedTotalChange(251658250u, tpStart, tpEnd, gridChange.ChangeNumber);
					}
					else
					{
						if (!val.FieldKey.StartsWith("TPD_TOTAL_OVERTIME_", StringComparison.Ordinal))
						{
							_context.Error.AddGeneralErrorTag(1651077431u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid timephased data change", PSErrorID.StatusingInvalidPID);
							return string.Empty;
						}
						ParseTPCol(val.FieldKey, out var tpStart2, out var tpEnd2);
						xElement4 = GetChangeXMLForTimephasedTotalChange(251658251u, tpStart2, tpEnd2, gridChange.ChangeNumber);
					}
					if (val.NewProp.DataValue != null)
					{
						xElement4.SetValue(val.NewProp.DataValue);
					}
					xElement2.Add(xElement4);
				}
				else
				{
					if (pIDForColumn)
					{
						_context.Error.AddGeneralErrorTag(947350838u, ULSCat.msoulscat_PS_ProjectStatus, "This property can't be changed through this PSI", PSErrorID.StatusingInvalidPID);
						return string.Empty;
					}
					XElement xElement5 = null;
					Guid guid2;
					try
					{
						guid2 = new Guid(val.FieldKey);
					}
					catch (FormatException)
					{
						_context.Error.AddGeneralErrorTag(1651077432u, ULSCat.msoulscat_PS_ProjectStatus, "Unknown property change", PSErrorID.StatusingInvalidPID);
						return string.Empty;
					}
					CustomFieldDataSet customFieldDataSet = _context.Dal.Operational.CustomField.ReadCustomFieldsByGuidList(new HashSet<Guid> { guid2 });
					CustomFieldDataSet.CustomFieldsRow customFieldsRow = ((customFieldDataSet != null && customFieldDataSet.CustomFields != null && customFieldDataSet.CustomFields.Count > 0) ? customFieldDataSet.CustomFields[0] : null);
					string value;
					CustomField.LocalType localType;
					if (customFieldsRow != null)
					{
						value = customFieldsRow.MD_PROP_NAME;
						localType = (CustomField.LocalType)customFieldsRow.MD_PROP_TYPE_ENUM;
						if (customFieldDataSet.CustomFields[0].IsMD_PROP_UID_SECONDARYNull())
						{
							_context.Error.AddGeneralErrorTag(964325424u, ULSCat.msoulscat_PS_ProjectStatus, "Cannot modify non-assignment custom fields", PSErrorID.CustomFieldInvalidEntity);
							return string.Empty;
						}
						guid2 = customFieldDataSet.CustomFields[0].MD_PROP_UID_SECONDARY;
					}
					else
					{
						int pid2 = CustomFields.ConvertMdPropUidToMdPropId(guid2);
						int assignmentCustomFieldIdForTaskLocalField = CustomFields.GetAssignmentCustomFieldIdForTaskLocalField(pid2);
						Property property = EntityCollection.Entities.TaskEntity.GetProperty(pid2);
						if (property == null || assignmentCustomFieldIdForTaskLocalField == -1)
						{
							_context.Error.AddGeneralErrorTag(964325425u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.CustomFieldInvalidUID.ToString(), PSErrorID.CustomFieldInvalidUID);
							return string.Empty;
						}
						if (!dictionary.ContainsKey(guid))
						{
							Dictionary<Guid, bool> value2 = _context.Dal.Operational.Project.GetDefinedCustomFields(guid).AsEnumerable().ToDictionary((DataRow t) => (Guid)t["MD_PROP_UID"], (DataRow t) => (int)t["IS_FORMULA"] != 0);
							dictionary.Add(guid, value2);
						}
						if (!dictionary[guid].TryGetValue(guid2, out var value3))
						{
							_context.Error.AddGeneralErrorTag(1634743090u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.CustomFieldLocalCustomFieldNotDefined.ToString(), PSErrorID.CustomFieldLocalCustomFieldNotDefined);
							return string.Empty;
						}
						if (value3)
						{
							_context.Error.AddGeneralErrorTag(1634743091u, ULSCat.msoulscat_PS_ProjectStatus, PSErrorID.CustomFieldCannotSetValueOnFormulaFields.ToString(), PSErrorID.CustomFieldCannotSetValueOnFormulaFields);
							return string.Empty;
						}
						guid2 = CustomFields.GetAssignmentCustomFieldGuidForTaskLocalField(guid2);
						value = property.DatabaseColumnName;
						localType = CustomFields.GetAssignmentLocalCustomFieldType(assignmentCustomFieldIdForTaskLocalField);
					}
					if (customFieldsRow != null && !customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
					{
						xElement5 = new XElement("LookupTableCustomFieldChange", new XAttribute("CustomFieldGuid", guid2));
						xElement5.SetAttributeValue("CustomFieldName", value);
						xElement5.SetAttributeValue("CustomFieldType", GetCustomFieldType(localType));
						bool flag2 = !customFieldsRow.IsMD_PROP_MAX_VALUESNull() && customFieldsRow.MD_PROP_MAX_VALUES > 1;
						xElement5.SetAttributeValue("IsMultiValued", flag2 ? "1" : "0");
						if (flag2)
						{
							string[] array = val.NewProp.LocalizedValue.Split(new string[1] { _context.LocaleCulture.TextInfo.ListSeparator }, StringSplitOptions.None);
							if (!(val.NewProp.DataValue is List<Guid> list))
							{
								_context.Error.AddGeneralErrorTag(1701130547u, ULSCat.msoulscat_PS_ProjectStatus, "The change list has an invalid object containing the lookup table values", PSErrorID.StatusingInternalError);
								return string.Empty;
							}
							for (int num2 = 0; num2 < list.Count; num2++)
							{
								XElement xElement6 = new XElement("LookupTableValue");
								xElement6.SetAttributeValue("Guid", list[num2]);
								xElement6.SetValue((num2 < array.Length) ? array[num2] : string.Empty);
								xElement6.SetAttributeValue("ChangeNumber", gridChange.ChangeNumber);
								xElement5.Add(xElement6);
							}
						}
						else
						{
							XElement xElement7 = new XElement("LookupTableValue");
							if (val.NewProp.DataValue != null)
							{
								xElement7.SetAttributeValue("Guid", val.NewProp.DataValue);
								xElement7.SetValue(val.NewProp.LocalizedValue);
								xElement7.SetAttributeValue("ChangeNumber", gridChange.ChangeNumber);
								xElement5.Add(xElement7);
							}
						}
						xElement2.Add(xElement5);
					}
					else
					{
						xElement5 = new XElement("SimpleCustomFieldChange", new XAttribute("CustomFieldGuid", guid2));
						xElement5.SetAttributeValue("CustomFieldName", value);
						xElement5.SetAttributeValue("CustomFieldType", GetCustomFieldType(localType));
						xElement5.SetAttributeValue("ChangeNumber", gridChange.ChangeNumber);
						object dataValue = val.NewProp.DataValue;
						dataValue = ((dataValue == null) ? string.Empty : ((localType == CustomField.LocalType.Cost) ? ((object)(System.Convert.ToDouble(dataValue) * 100.0)) : dataValue));
						xElement5.SetValue(dataValue);
						xElement2.Add(xElement5);
					}
				}
				XElement xElement8;
				if (dictionary2.ContainsKey(guid))
				{
					xElement8 = dictionary2[guid];
				}
				else
				{
					xElement8 = new XElement("Proj", new XAttribute("ID", guid.ToString(string.Empty, CultureInfo.InvariantCulture)));
					xElement8.SetAttributeValue("ID", guid.ToString(string.Empty, CultureInfo.InvariantCulture));
					xElement.Add(xElement8);
					dictionary2.Add(guid, xElement8);
				}
				xElement8.Add(xElement2);
			}
		}
		if (!flag)
		{
			return string.Empty;
		}
		return xElement.ToString();
	}

	private XElement GetChangeXMLForTimephasedChange(string columnName, uint columnPid, int changeNumber)
	{
		DateTime dateTimeFromColumnName;
		DateTime dateTime;
		if (columnName.StartsWith("DP_", StringComparison.Ordinal))
		{
			dateTimeFromColumnName = GetDateTimeFromColumnName(columnName.Substring("DP_".Length));
			if (dateTimeFromColumnName == DateTime.MinValue)
			{
				return null;
			}
			dateTime = dateTimeFromColumnName.AddDays(1.0);
		}
		else
		{
			if (!columnName.StartsWith("WP_", StringComparison.Ordinal))
			{
				return null;
			}
			string[] array = columnName.Substring("WP_".Length).Split('#');
			if (array.Length != 2)
			{
				return null;
			}
			dateTimeFromColumnName = GetDateTimeFromColumnName(array[0]);
			dateTime = GetDateTimeFromColumnName(array[1]);
			if (dateTimeFromColumnName == DateTime.MinValue || dateTime == DateTime.MinValue)
			{
				return null;
			}
			dateTime = dateTime.AddDays(1.0);
		}
		return new XElement("PeriodChange", new XAttribute("PID", columnPid), new XAttribute("ChangeNumber", changeNumber), new XAttribute("Start", dateTimeFromColumnName), new XAttribute("End", dateTime));
	}

	private XElement GetChangeXMLForTimephasedTotalChange(uint columnPid, DateTime stDate, DateTime fnDate, int changeNumber)
	{
		return new XElement("PeriodChange", new XAttribute("PID", columnPid), new XAttribute("ChangeNumber", changeNumber), new XAttribute("Start", stDate), new XAttribute("End", fnDate));
	}

	private DateTime GetDateTimeFromColumnName(string columnName)
	{
		try
		{
			return DateTime.Parse(columnName, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			_context.Error.AddGeneralErrorTag(1668493881u, ULSCat.msoulscat_PS_ProjectStatus, "Invalid date for timephased change", PSErrorID.StatusingInvalidPID);
			return DateTime.MinValue;
		}
	}

	public TaskDetailsData ReadTaskDataForTaskDetails(Guid taskUid, Guid assnUid)
	{
		if (!GetSecurityWorkerObject().CheckTaskAccess(taskUid) || !GetSecurityWorkerObject().CheckAssignmentAccess(assnUid))
		{
			_context.Error.AddGeneralErrorTag(1848710u, ULSCat.msoulscat_PS_ProjectStatus, "User has attempted to read assignments on a task they do not have access to.", PSErrorID.GeneralSecurityAccessDenied, null);
			return null;
		}
		TaskDetailsData taskDetailsData = new TaskDetailsData();
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("ReadTaskDataForTaskDetails");
		BatchResultForQuery<StatusingTaskContactDataSet> batchResultForQuery = _context.Dal.Operational.Statusing.ReadTaskContacts(sqlBatchRequest, taskUid, assnUid);
		BatchResultForQuery<StatusingAssignmentDependenciesDataSet> batchResultForQuery2 = _context.Dal.Operational.Statusing.ReadAssignmentDependencies(sqlBatchRequest, taskUid);
		BatchResultForQuery<AssnHistoryDataSet> batchResultForQuery3 = _context.Dal.Operational.Statusing.ReadAssignmentTransactionHistory(sqlBatchRequest, assnUid, 0, _context.ResId);
		sqlBatchRequest.ProcessRequests();
		taskDetailsData.AssignmentDepencies = batchResultForQuery2.DataSet;
		taskDetailsData.AssignmentTransactionHistory = batchResultForQuery3.DataSet;
		taskDetailsData.TaskContacts = batchResultForQuery.DataSet;
		return taskDetailsData;
	}

	public string ReadTaskDataForAwiopJSON(Guid assnUid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		return Serializer.Shared.SerializeToJson((object)dictionary);
	}

	private void PopulateProjectSiteUrlForAwiop(Guid assnUid, Guid projUid, Dictionary<string, object> awiopTaskData)
	{
		Admin admin = new Admin(_context);
		string value = string.Empty;
		if (admin.TryGetServerRootURL(projUid, out var wssServerRootUrl, out var webName))
		{
			value = SPUrlUtility.CombineUrl(wssServerRootUrl, webName);
		}
		awiopTaskData["ProjectSite"] = value;
	}

	private void PopulateTaskHierarchyForAwiop(SummaryTaskPathDataSet summaryTaskPathDataSet, Guid taskUid, Dictionary<string, object> awiopData)
	{
		awiopData["Hierarchy"] = (from summaryTaskRow in summaryTaskPathDataSet.SummaryTaskPath.OfType<SummaryTaskPathDataSet.SummaryTaskPathRow>()
			where summaryTaskRow.TASK_UID != taskUid
			select summaryTaskRow.TASK_NAME).Reverse().ToArray();
	}

	private void PopulateContactsForAwiop(StatusingTaskContactDataSet contactsDataSet, Dictionary<string, object> awiopData)
	{
		awiopData["Contacts"] = (from assignmentRow in contactsDataSet.Assignments.OfType<StatusingTaskContactDataSet.AssignmentsRow>()
			where !object.Equals(_context.ResId, new Guid(assignmentRow.RES_UID))
			select assignmentRow.RES_NAME).ToArray();
	}

	private void PopulatePredecessorsAndSuccessorsForAwiop(StatusingAssignmentDependenciesDataSet relatedTasks, Dictionary<string, object> awiopData)
	{
		awiopData["Predecessors"] = (from dependencyRow in relatedTasks.PreDependencies.OfType<StatusingAssignmentDependenciesDataSet.PreDependenciesRow>()
			where object.Equals(_context.ResId, dependencyRow.RES_UID)
			select dependencyRow.TASK_NAME).ToArray();
		awiopData["Successors"] = (from dependencyRow in relatedTasks.PostDependencies.OfType<StatusingAssignmentDependenciesDataSet.PostDependenciesRow>()
			where object.Equals(_context.ResId, dependencyRow.RES_UID)
			select dependencyRow.TASK_NAME).ToArray();
	}

	internal StatusingTimephasedActualsDataSet ReadStatusTimephasedDataForResource(NormalizedGridChangeList gridChanges, Guid[] vAssnUids, IDictionary<Guid, Guid> assn2proj, StatusingTimephasedPeriod[] tpdPeriods, DateTime tpStart, DateTime tpEnd)
	{
		StatusingTimephasedActualsDataSet statusingTimephasedActualsDataSet = new StatusingTimephasedActualsDataSet();
		StatusingPageLoadDataSet dataset = ReadTimePhasedDataForAssignments(vAssnUids.ToSet());
		TimePhasedDataAccess timePhasedDataAccess = new TimePhasedDataAccess(dataset, new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore));
		ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(timePhasedDataAccess);
		Dictionary<Guid, SvrDoc> dictionary = new Dictionary<Guid, SvrDoc>();
		if (gridChanges != null && gridChanges.Count > 0)
		{
			int lastChangeNumber;
			string changeXml = GetChangeXml(gridChanges, assn2proj, vAssnUids, out lastChangeNumber);
			ProjectUpdatesDataSet projectUpdatesData = null;
			if (!string.IsNullOrEmpty(changeXml))
			{
				UpdateStatusHelper(changeXml, changeXml, UPDATE_TYPE.UPDATESTATUS, determineNodeConsistencyChanges: false, out projectUpdatesData, timePhasedDataAccess, dictionary, doSave: false);
			}
		}
		Guid[] projectUidsForAssignments = timePhasedDataAccess.GetProjectUidsForAssignments(vAssnUids);
		if (projectUidsForAssignments == null)
		{
			_context.Error.AddGeneralErrorTag(1651077680u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.AssignmentNotFound, null);
			return null;
		}
		for (int i = 0; i < vAssnUids.Length; i++)
		{
			Guid guid = vAssnUids[i];
			Guid guid2 = projectUidsForAssignments[i];
			SvrDoc svrDoc = (dictionary.ContainsKey(guid2) ? dictionary[guid2] : (dictionary[guid2] = svrEdit.InitSvrEditForDoc(guid2) as SvrDoc));
			if (svrDoc == null)
			{
				_context.Error.AddGeneralErrorTag(1651077681u, ULSCat.msoulscat_PS_ProjectStatus, "Could not load specified project.", PSErrorID.ProjectIDInvalid, guid2);
				return null;
			}
			AssnCntr assnCntr = svrDoc.GetAssnCntr();
			AssnNode assnNode = assnCntr.FindAssnNode(guid);
			foreach (StatusingTimephasedPeriod statusingTimephasedPeriod in tpdPeriods)
			{
				if (!(statusingTimephasedPeriod.StartDate > assnNode.dtFinish.Date) && !(statusingTimephasedPeriod.FinishDate < assnNode.dtStart.Date))
				{
					StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = statusingTimephasedActualsDataSet.AssignmentTimephasedData.NewAssignmentTimephasedDataRow();
					DateTime dateTime = statusingTimephasedPeriod.FinishDate.AddDays(1.0);
					assignmentTimephasedDataRow.AssignmentUID = guid;
					assignmentTimephasedDataRow.ProjectUID = assnNode.projGuid;
					assignmentTimephasedDataRow.TaskUID = assnNode.taskGuid;
					assignmentTimephasedDataRow.TimeByDay = statusingTimephasedPeriod.StartDate;
					assignmentTimephasedDataRow.AssignmentWork = System.Convert.ToDecimal(assnCntr.GetPeriodWork(assnNode, statusingTimephasedPeriod.StartDate, dateTime));
					assignmentTimephasedDataRow.AssignmentOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodOvtWork(assnNode, statusingTimephasedPeriod.StartDate, dateTime));
					assignmentTimephasedDataRow.AssignmentActualWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualWork(assnNode, statusingTimephasedPeriod.StartDate, dateTime));
					assignmentTimephasedDataRow.AssignmentActualOvertimeWork = System.Convert.ToDecimal(assnCntr.GetPeriodActualOvtWork(assnNode, statusingTimephasedPeriod.StartDate, dateTime));
					statusingTimephasedActualsDataSet.AssignmentTimephasedData.AddAssignmentTimephasedDataRow(assignmentTimephasedDataRow);
				}
			}
		}
		return statusingTimephasedActualsDataSet;
	}

	public void GetAssignmentHistoryData(out DataTable changesDataTable, DataTable approvalsTransactions)
	{
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		changesDataTable = new DataTable("Changes");
		changesDataTable.Columns.AddRange(new DataColumn[6]
		{
			new DataColumn("TransactionUid", typeof(Guid)),
			new DataColumn("EntityUid", typeof(Guid)),
			new DataColumn("PropertyName", typeof(string)),
			new DataColumn("PeriodStart", typeof(DateTime)),
			new DataColumn("PeriodEnd", typeof(DateTime)),
			new DataColumn("Value", typeof(string))
		});
		if (approvalsTransactions == null || approvalsTransactions.Rows.Count <= 0)
		{
			return;
		}
		StatusingSQLMap map = new StatusingSQLMap();
		foreach (DataRow row in approvalsTransactions.Rows)
		{
			StatusUpdateType type = (StatusUpdateType)System.Convert.ToInt32(row["ASSN_TRANS_TYPE_ENUM"]);
			Guid guid = (Guid)row["TransactionUid"];
			ULS.SendTraceTag(36541012u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Export data. Start  processing changes for transaction: {0} ", guid);
			if (!StatusApprovalMessageHandler.UsesChangeLog(type))
			{
				continue;
			}
			byte[] array = ((row["ASSN_CHANGE_DATA"] == null) ? null : (row["ASSN_CHANGE_DATA"] as byte[]));
			byte[] array2 = ((row["TASK_CHANGE_DATA"] == null) ? null : (row["TASK_CHANGE_DATA"] as byte[]));
			if (array != null || array2 != null)
			{
				ChangeLog changeLog = ((array == null) ? null : ChangeLog.FromBytes(new ByteArray(array)));
				ChangeLog changeLog2 = ((array2 == null) ? null : ChangeLog.FromBytes(new ByteArray(array2)));
				if (changeLog != null)
				{
					AddChangedFields(changesDataTable, changeLog, guid, map);
				}
				if (changeLog2 != null)
				{
					AddChangedFields(changesDataTable, changeLog2, guid, map);
				}
			}
		}
	}

	private void AddChangedFields(DataTable changesDataTable, ChangeLog changes, Guid transUid, StatusingSQLMap map)
	{
		if (changes == null || changes.Count == 0)
		{
			return;
		}
		TextConverter textConverter = new TextConverter(_context);
		char listSeparator = new Project(_context).ReadServerListSeparator();
		textConverter.SetCurrency(new Admin(_context).GetServerCurrency());
		for (int i = 0; i < changes.Count; i++)
		{
			Change change = changes[i];
			DataRow dataRow = changesDataTable.NewRow();
			dataRow["TransactionUid"] = transUid;
			dataRow["EntityUid"] = changes.Guid;
			string name = null;
			if (change.Value is CustomFieldChangeData)
			{
				CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
				name = customFieldChangeData.CFName;
				ConversionType conversionType = CustomFieldConversionType(customFieldChangeData.CFType);
				if (conversionType == ConversionType.Invalid)
				{
					ULS.SendTraceTag(36541013u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Export data. Invalid conversion type for CFType: {0}", (int)customFieldChangeData.CFType);
					dataRow["Value"] = string.Empty;
				}
				else
				{
					dataRow["Value"] = ConvertValueToString(customFieldChangeData.Value, conversionType, textConverter, listSeparator);
				}
			}
			else
			{
				ConversionType type = ConversionType.Invalid;
				map.GetPidName(change.Pid, out name, out type);
				if (change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData)
				{
					Microsoft.Office.Project.SvrDataEdit.PeriodData periodData = (Microsoft.Office.Project.SvrDataEdit.PeriodData)change.Value;
					dataRow["Value"] = textConverter.ToString(ConversionType.Work, periodData.Value);
					dataRow["PeriodStart"] = periodData.Start;
					dataRow["PeriodEnd"] = periodData.End;
				}
				else if (type != ConversionType.Invalid)
				{
					dataRow["Value"] = ((change.Value != null) ? ConvertValueToString(change.Value, type, textConverter, listSeparator) : string.Empty);
				}
			}
			if (!string.IsNullOrEmpty(name))
			{
				dataRow["PropertyName"] = name;
				changesDataTable.Rows.Add(dataRow);
			}
			else
			{
				ULS.SendTraceTag(36541014u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Export data. Pid: {0} doesn't have a corresponding sql column", change.Pid);
			}
		}
	}

	private static ConversionType CustomFieldConversionType(CustomField.LocalType cfType)
	{
		ConversionType result = ConversionType.Invalid;
		switch (cfType)
		{
		case CustomField.LocalType.Duration:
			result = ConversionType.Duration;
			break;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			result = ConversionType.Date;
			break;
		case CustomField.LocalType.Flag:
			result = ConversionType.BOOL;
			break;
		case CustomField.LocalType.Cost:
			result = ConversionType.Cost;
			break;
		case CustomField.LocalType.Text:
			result = ConversionType.String;
			break;
		case CustomField.LocalType.Number:
			result = ConversionType.Number;
			break;
		}
		return result;
	}

	private string ConvertValueToString(object value, ConversionType propType, TextConverter textConv, char listSeparator)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (value != null && value is LookupTableValueData)
		{
			return ConvertValueToString(((LookupTableValueData)value).LTValue, propType, textConv, listSeparator);
		}
		if (value != null && value is List<LookupTableValueData>)
		{
			List<LookupTableValueData> list = (List<LookupTableValueData>)value;
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(listSeparator);
				}
				stringBuilder.Append(ConvertValueToString(list[i].LTValue, propType, textConv, listSeparator));
			}
			return stringBuilder.ToString();
		}
		if (value != null && value is RelTime && ConversionType.Duration == propType)
		{
			value = ((RelTime)value).Units;
		}
		return textConv.ToString(propType, value);
	}

	public DataTable GetTimephasedData(DataTable assignmentsData, bool savedData)
	{
		DataTable timephaseDataTable = new DataTable("Timephased");
		timephaseDataTable.Columns.AddRange(new DataColumn[6]
		{
			new DataColumn("AssignmentUID", typeof(Guid)),
			new DataColumn("Date", typeof(DateTime)),
			new DataColumn("Work", typeof(decimal)),
			new DataColumn("OvertimeWork", typeof(decimal)),
			new DataColumn("ActualWork", typeof(decimal)),
			new DataColumn("ActualOvertimeWork", typeof(decimal))
		});
		if (assignmentsData == null || assignmentsData.Rows.Count == 0)
		{
			return timephaseDataTable;
		}
		HashSet<Guid> taskGuids = new HashSet<Guid>();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		HashSet<Guid> hashSet2 = new HashSet<Guid>();
		HashSet<Guid> hashSet3 = new HashSet<Guid>();
		Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
		foreach (DataRow row in assignmentsData.Rows)
		{
			Guid guid = (Guid)row["ProjectUid"];
			Guid item = (Guid)row["AssignmentUid"];
			hashSet.Add(guid);
			hashSet3.Add(item);
			hashSet2.Add((Guid)row["ResourceUid"]);
			if (dictionary.TryGetValue(guid, out var value))
			{
				if (!value.Contains(item))
				{
					value.Add(item);
				}
			}
			else
			{
				value = new List<Guid>();
				value.Add(item);
				dictionary.Add(guid, value);
			}
		}
		DalDataAccess dalDataAccess = new StatusApprovalGridDataAccess(_context, taskGuids, hashSet, hashSet2, hashSet3);
		if (savedData)
		{
			dalDataAccess.UseSavedStore = true;
		}
		else
		{
			dalDataAccess.UseSubmittedStore = true;
		}
		ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
		dictionary.Apply(delegate(KeyValuePair<Guid, List<Guid>> projAssn)
		{
			ProcessAssignmetsDataForProject(svrEdit, projAssn.Key, projAssn.Value, timephaseDataTable, (long)TimeSpan.FromDays(1.0).TotalMinutes);
		});
		return timephaseDataTable;
	}

	private void ProcessAssignmetsDataForProject(ISvrEdit svrEdit, Guid projUid, IEnumerable<Guid> assnUids, DataTable timephasedDT, long intervalInMinutes)
	{
		if (!(svrEdit.InitSvrEditForDoc(projUid) is SvrDoc svrDoc))
		{
			ULS.SendTraceTag(36705292u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Export data. Could not load Project data for project: {0} ", projUid);
			return;
		}
		AssnCntr assnCntr = svrDoc.GetAssnCntr();
		assnCntr.UseWorkTimeBetweenCache = true;
		foreach (Guid assnUid in assnUids)
		{
			AssnNode assnNode = assnCntr.FindAssnNode(assnUid);
			DateTime dtStart = assnNode.dtStart;
			DateTime dtFinish = assnNode.dtFinish;
			DateTime dateTime = dtStart;
			while (dateTime < dtFinish)
			{
				DateTime dateTime2 = dateTime.AddMinutes(intervalInMinutes);
				DataRow dataRow = timephasedDT.NewRow();
				dataRow["AssignmentUID"] = assnUid;
				dataRow["Date"] = dateTime;
				dataRow["Work"] = System.Convert.ToDecimal(assnCntr.GetPeriodWork(assnNode, dateTime, dateTime2) / 60000.0);
				dataRow["OvertimeWork"] = System.Convert.ToDecimal(assnCntr.GetPeriodOvtWork(assnNode, dateTime, dateTime2) / 60000.0);
				dataRow["ActualWork"] = System.Convert.ToDecimal(assnCntr.GetPeriodActualWork(assnNode, dateTime, dateTime2) / 60000.0);
				dataRow["ActualOvertimeWork"] = System.Convert.ToDecimal(assnCntr.GetPeriodActualOvtWork(assnNode, dateTime, dateTime2) / 60000.0);
				dateTime = dateTime2;
				timephasedDT.Rows.Add(dataRow);
			}
		}
	}
}
