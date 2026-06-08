using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.PWA.StatusingLib;
using Microsoft.Office.Project.PWA.StatusingLib.NodeConsistencyMapping;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaskDetails : UserControl
{
	protected abstract class ViewField
	{
		private Control _Input;

		private IValidator _Validator;

		private PWAViewReportField _Field;

		private TaskDetails _Control;

		public Control Input
		{
			get
			{
				return _Input;
			}
			set
			{
				_Input = value;
			}
		}

		public IValidator Validator
		{
			get
			{
				return _Validator;
			}
			set
			{
				_Validator = value;
			}
		}

		public PWAViewReportField Field => _Field;

		protected TaskDetails TaskDetailsControl => _Control;

		public abstract object Value { get; set; }

		public abstract void InitUI(HtmlTableCell inputCell);

		protected ViewField(TaskDetails control, PWAViewReportField field)
		{
			_Control = control;
			_Field = field;
		}

		protected void GetConvTypeForViewField(out ConversionType convtype, out WorkFormatType workformat, out DurationFormatType durationtype)
		{
			switch (Field.SQLName)
			{
			case "ASSN_ACT_WORK":
			case "ASSN_REM_WORK":
			case "ASSN_WORK":
				if (TaskDetailsControl.resDetails.type == 2)
				{
					convtype = ConversionType.Cost;
					workformat = WorkFormatType.Invalid;
				}
				else
				{
					convtype = ConversionType.Work;
					if (TaskDetailsControl.resDetails.type == 1)
					{
						workformat = WorkFormatType.Material;
					}
					else
					{
						workformat = WorkFormatType.Hours;
					}
				}
				durationtype = DurationFormatType.Invalid;
				return;
			}
			convtype = (ConversionType)Field.ConvType;
			workformat = WorkFormatType.Invalid;
			durationtype = DurationFormatType.Invalid;
			if (convtype == ConversionType.Work)
			{
				workformat = WorkFormatType.Hours;
			}
			if (convtype == ConversionType.Duration)
			{
				durationtype = DurationFormatType.Hours;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed class TextBoxViewField : ViewField
	{
		private uint PID;

		private int Entity;

		private PJContext pjContext;

		public override object Value
		{
			get
			{
				return ((TextConvBox)base.Input).DataSource;
			}
			set
			{
				((TextConvBox)base.Input).DataSource = value;
			}
		}

		private bool AssignmentHasActualsWork => base.TaskDetailsControl.assnDetails.wrkActual > 0.0;

		private bool ProjectTrackingModeIsTimePhased
		{
			get
			{
				StatusingAdminSettings statusingAdminSettings = new StatusingAdminSettings(pjContext);
				if (statusingAdminSettings.IsTrackingMethodLocked)
				{
					return 1 == statusingAdminSettings.DefaultTrackingMethod;
				}
				return 1 == base.TaskDetailsControl.trackingMode;
			}
		}

		public bool AreAssignmentStartFieldsReadOnly
		{
			get
			{
				if (!base.TaskDetailsControl.fReadOnly)
				{
					if (ProjectTrackingModeIsTimePhased)
					{
						return AssignmentHasActualsWork;
					}
					return false;
				}
				return true;
			}
		}

		public TextBoxViewField(TaskDetails controls, PWAViewReportField field, PJContext pjContext)
			: base(controls, field)
		{
			if (controls == null || controls.sqlmap == null)
			{
				throw new ArgumentNullException("controls");
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.pjContext = pjContext;
			if (!controls.sqlmap.GetPIDForColumn(field.SQLName, out PID, out Entity))
			{
				if (field.IsCustomField <= 0)
				{
					string text = (string.IsNullOrEmpty(field.Label) ? field.Name : field.Label);
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The specified field ({0}) is invalid.", new object[1] { text }), text);
				}
				Entity = 3;
				PID = uint.MaxValue;
			}
		}

		public override void InitUI(HtmlTableCell inputCell)
		{
			TextConvBox textConvBox = new TextConvBox();
			TextConvValidator textConvValidator = new TextConvValidator();
			inputCell.Controls.Add(textConvBox);
			GetConvTypeForViewField(out var convtype, out var workformat, out var durationtype);
			textConvBox.ID = ((base.Field.IsCustomField == 0) ? base.Field.SQLName : ("ViewCF_" + base.Field.FieldUID.ToString("D", CultureInfo.InvariantCulture).Replace("-", "_")));
			textConvBox.MaxLength = 255;
			textConvBox.DataField = base.Field.FieldUID.ToString("D", CultureInfo.InvariantCulture);
			textConvBox.DataType = convtype;
			textConvBox.DurationFormat = durationtype;
			textConvBox.WorkFormat = workformat;
			textConvBox.MinsPerDay = base.TaskDetailsControl.projData.minsPerDay;
			textConvBox.DateDefaultStartSecs = base.TaskDetailsControl.projData.defaultStartTime.TimeOfDay.TotalSeconds;
			textConvBox.DateDefaultFinishSecs = base.TaskDetailsControl.projData.defaultFinishTime.TimeOfDay.TotalSeconds;
			textConvBox.ReadOnly = base.Field.IsReadOnly || base.TaskDetailsControl.fReadOnly;
			if (base.Field.ConvType == 9 && base.TaskDetailsControl.projData.currencyCode != null)
			{
				textConvBox.TextConv.SetCurrency(base.TaskDetailsControl.projData.currencyCode);
			}
			object obj = null;
			if (base.Field.IsCustomField <= 0 && base.Field.SQLName.Length > 0)
			{
				PropertyDescriptor propertyDescriptor = base.TaskDetailsControl.sqlmap[base.Field.SQLName];
				if (propertyDescriptor != null)
				{
					if (propertyDescriptor.ComponentType == typeof(IAssnData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.assnDetails);
					}
					if (propertyDescriptor.ComponentType == typeof(ITaskData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.taskDetails);
					}
					if (propertyDescriptor.ComponentType == typeof(IRscData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.resDetails);
					}
				}
			}
			else if (base.Field.IsCustomField > 0)
			{
				obj = base.TaskDetailsControl.dataedit.GetCustomFieldValue(base.TaskDetailsControl.projData.projGuid, base.TaskDetailsControl.assnDetails.assnGuid, base.Field.FieldUID);
			}
			if (obj != null)
			{
				textConvBox.DataSource = obj;
			}
			textConvBox.TextChanged += ProcessChange;
			switch (base.Field.SQLName)
			{
			case "RES_NAME":
			case "ASSN_DELAY":
			case "ASSN_UNITS":
			case "TASK_ID":
			case "TASK_WINPROJ_UNIQUE_ID":
			case "TASK_OUTLINE_NUM":
				textConvBox.ReadOnly = true;
				break;
			case "ASSN_OVT_WORK":
			case "ASSN_ACT_OVT_WORK":
			case "ASSN_REM_OVT_WORK":
				if (base.TaskDetailsControl.taskDetails.fFreeform)
				{
					textConvBox.ReadOnly = true;
				}
				break;
			case "ASSN_ACT_COST":
			case "ASSN_OVT_COST":
			case "ASSN_REM_COST":
				if (!((SvrDoc)base.TaskDetailsControl.doc).IsEditableActualCosts())
				{
					textConvBox.ReadOnly = true;
				}
				break;
			case "ASSN_START_DATE":
			case "ASSN_ACT_START":
				textConvBox.ReadOnly = base.Field.IsReadOnly || AreAssignmentStartFieldsReadOnly;
				break;
			}
			textConvValidator.Display = ValidatorDisplay.None;
			textConvValidator.ControlToValidate = textConvBox.ID;
			textConvValidator.ErrMsgInvalidValue = PJUtility.GetLocalizedString("STATUSING_DETAILS_VIEW_FIELD_INVALID_ERR", base.Field.Name);
			if (!textConvBox.ReadOnly && (textConvBox.DataType == ConversionType.Date || textConvBox.DataType == ConversionType.FinishDate))
			{
				DatePickerLink child = new DatePickerLink(textConvBox.ClientID, "value", base.TaskDetailsControl.PjContext);
				inputCell.Controls.Add(child);
			}
			switch (base.Field.SQLName)
			{
			case "TASK_SCHED_START":
			case "ASSN_START_DATE":
			case "ASSN_FINISH_DATE":
			case "TASK_SCHED_FINISH":
				textConvValidator.MinDateValue = WinConst.s_min_date;
				textConvValidator.MaxDateValue = WinConst.s_max_date;
				textConvValidator.ErrMsgMinDate = PJUtility.GetLocalizedString("CORE_STATUSING_INVALIDSTARTDATE_ERRMSG");
				break;
			}
			if (textConvBox.ReadOnly)
			{
				textConvBox.ReadOnly = false;
				textConvBox.Attributes["readOnly"] = "readOnly";
			}
			base.Input = textConvBox;
			base.TaskDetailsControl.ViewFieldsErrors.Controls.Add(textConvValidator);
			base.Validator = textConvValidator;
		}

		private void ProcessChange(object sender, EventArgs e)
		{
			if (!(sender is TextConvBox { DataField: not null } textConvBox))
			{
				return;
			}
			if (base.Validator != null)
			{
				base.Validator.Validate();
				if (!base.Validator.IsValid)
				{
					return;
				}
			}
			int num = 0;
			if (base.TaskDetailsControl.sqlmap.GetPIDForColumn(base.Field.SQLName, out var pid, out var entity))
			{
				if (entity == 3)
				{
					num = base.TaskDetailsControl.doc.SetData(3, base.TaskDetailsControl.assnDetails.assnGuid, pid, textConvBox.DataSource);
				}
				if (entity == 1)
				{
					num = base.TaskDetailsControl.doc.SetData(1, base.TaskDetailsControl.assnDetails.taskGuid, pid, textConvBox.DataSource);
				}
			}
			else if (pid == uint.MaxValue && textConvBox != null)
			{
				Guid assignmentCustomFieldGuid = base.TaskDetailsControl.dataedit.GetAssignmentCustomFieldGuid(base.TaskDetailsControl.guidProj, base.Field.FieldUID);
				if (assignmentCustomFieldGuid != Guid.Empty)
				{
					CustomField.LocalType customFieldType = base.TaskDetailsControl.dataedit.GetCustomFieldType(base.TaskDetailsControl.guidProj, assignmentCustomFieldGuid);
					base.TaskDetailsControl.doc.SetCustomFieldType(3, assignmentCustomFieldGuid, customFieldType);
					base.TaskDetailsControl.doc.SetCustomFieldName(3, assignmentCustomFieldGuid, base.Field.Name);
					num = base.TaskDetailsControl.doc.SetCustomFieldData(3, base.TaskDetailsControl.assnDetails.assnGuid, assignmentCustomFieldGuid, textConvBox.DataSource);
				}
			}
			if (num > 0)
			{
				WebControl webControl = new WebControl(HtmlTextWriterTag.Span);
				webControl.CssClass = "ms-error";
				webControl.Controls.Add(new LiteralControl(PJUtility.GetLocalizedString("STATUSING_DETAILS_VIEW_FIELD_INVALID_ERR", base.Field.Name)));
				base.TaskDetailsControl.ViewFieldsErrors.Controls.Add(webControl);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	private sealed class CheckboxViewField : ViewField
	{
		private uint PID;

		private int Entity;

		public override object Value
		{
			get
			{
				return ((CheckBox)base.Input).Checked;
			}
			set
			{
				((CheckBox)base.Input).Checked = (bool)value;
			}
		}

		public CheckboxViewField(TaskDetails control, PWAViewReportField field)
			: base(control, field)
		{
			if (!base.TaskDetailsControl.sqlmap.GetPIDForColumn(field.SQLName, out PID, out Entity))
			{
				if (field.IsCustomField <= 0)
				{
					throw new ArgumentException("The specified field is invalid.", "field");
				}
				Entity = 3;
				PID = uint.MaxValue;
			}
		}

		public override void InitUI(HtmlTableCell inputCell)
		{
			CheckBox checkBox = new CheckBox();
			checkBox.ID = ((base.Field.IsCustomField == 0) ? base.Field.SQLName : ("ViewCF_" + base.Field.FieldUID.ToString("D", CultureInfo.InvariantCulture).Replace("-", "_")));
			object obj = null;
			if (base.Field.IsCustomField <= 0 && base.Field.SQLName.Length > 0)
			{
				PropertyDescriptor propertyDescriptor = base.TaskDetailsControl.sqlmap[base.Field.SQLName];
				if (propertyDescriptor != null)
				{
					if (propertyDescriptor.ComponentType == typeof(IAssnData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.assnDetails);
					}
					if (propertyDescriptor.ComponentType == typeof(ITaskData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.taskDetails);
					}
					if (propertyDescriptor.ComponentType == typeof(IRscData))
					{
						obj = propertyDescriptor.GetValue(base.TaskDetailsControl.resDetails);
					}
				}
			}
			else if (base.Field.IsCustomField > 0)
			{
				if (base.Field.IsReadOnly)
				{
					checkBox.Enabled = false;
				}
				obj = base.TaskDetailsControl.dataedit.GetCustomFieldValue(base.TaskDetailsControl.projData.projGuid, base.TaskDetailsControl.assnDetails.assnGuid, base.Field.FieldUID);
			}
			if (obj is bool)
			{
				checkBox.Checked = (bool)obj;
			}
			inputCell.Controls.Add(checkBox);
			checkBox.CheckedChanged += ProcessChange;
			base.Input = checkBox;
		}

		private void ProcessChange(object sender, EventArgs e)
		{
			CheckBox checkBox = sender as CheckBox;
			if (base.TaskDetailsControl.sqlmap.GetPIDForColumn(base.Field.SQLName, out var pid, out var entity))
			{
				if (entity == 3)
				{
					base.TaskDetailsControl.doc.SetData(3, base.TaskDetailsControl.assnDetails.assnGuid, pid, checkBox.Checked);
				}
				if (entity == 1)
				{
					base.TaskDetailsControl.doc.SetData(1, base.TaskDetailsControl.assnDetails.taskGuid, pid, checkBox.Checked);
				}
			}
			else if (pid == uint.MaxValue)
			{
				Guid assignmentCustomFieldGuid = base.TaskDetailsControl.dataedit.GetAssignmentCustomFieldGuid(base.TaskDetailsControl.guidProj, base.Field.FieldUID);
				if (assignmentCustomFieldGuid != Guid.Empty)
				{
					CustomField.LocalType customFieldType = base.TaskDetailsControl.dataedit.GetCustomFieldType(base.TaskDetailsControl.guidProj, assignmentCustomFieldGuid);
					base.TaskDetailsControl.doc.SetCustomFieldType(3, assignmentCustomFieldGuid, customFieldType);
					base.TaskDetailsControl.doc.SetCustomFieldName(3, assignmentCustomFieldGuid, base.Field.Name);
					base.TaskDetailsControl.doc.SetCustomFieldData(3, base.TaskDetailsControl.guidAssn, assignmentCustomFieldGuid, checkBox.Checked);
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected sealed class LookupTableViewField : ViewField
	{
		private bool bMultiVal;

		private PJContext pjContext;

		public override object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public LookupTableViewField(TaskDetails control, PWAViewReportField field, PJContext pjContext)
			: base(control, field)
		{
			if (control == null || control.dataedit == null || control.assnDetails == null)
			{
				throw new ArgumentNullException("control");
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (control.dataedit.IsLookupTableCustomField(control.assnDetails.projGuid, field.FieldUID))
			{
				bMultiVal = base.TaskDetailsControl.dataedit.IsMultiValueCustomField(control.assnDetails.projGuid, field.FieldUID);
			}
			this.pjContext = pjContext;
		}

		public override void InitUI(HtmlTableCell inputCell)
		{
			ListControl listControl = ((!bMultiVal) ? ((ListControl)new RadioButtonList()) : ((ListControl)new CheckBoxList()));
			LookupTableDataSet lookupTable = base.TaskDetailsControl.dataedit.GetLookupTable(base.TaskDetailsControl.projData.projGuid, base.Field.FieldUID);
			listControl.DataSource = StatusingMultiValueField.GetFormattedListFromDataSet(lookupTable, 0, null, pjContext);
			listControl.SelectedIndexChanged += ProcessChange;
			listControl.DataTextField = "Value";
			listControl.DataValueField = "Key";
			listControl.DataBound += ListControlDataBound;
			if (base.TaskDetailsControl.fReadOnly || base.Field.IsReadOnly)
			{
				listControl.Enabled = false;
			}
			WebControl webControl = new WebControl(HtmlTextWriterTag.Div);
			webControl.Style.Add("width", "100%");
			webControl.Style.Add("height", "150px");
			webControl.Style.Add("overflow", "auto");
			webControl.Style.Add("background", "white");
			webControl.Style.Add("border", "1px solid #D5E096");
			webControl.Controls.Add(listControl);
			inputCell.Controls.Add(webControl);
			base.Input = listControl;
		}

		private void ListControlDataBound(object sender, EventArgs e)
		{
			base.TaskDetailsControl.assnDetails = base.TaskDetailsControl.doc.GetDataForAssignment(base.TaskDetailsControl.assnDetails.assnGuid);
			object customFieldValue = base.TaskDetailsControl.dataedit.GetCustomFieldValue(base.TaskDetailsControl.projData.projGuid, base.TaskDetailsControl.assnDetails.assnGuid, base.Field.FieldUID);
			List<Guid> list = null;
			if (customFieldValue is LookupTableValueData[])
			{
				list = new List<Guid>(((LookupTableValueData[])customFieldValue).Length);
				LookupTableValueData[] array = (LookupTableValueData[])customFieldValue;
				foreach (LookupTableValueData lookupTableValueData in array)
				{
					list.Add(lookupTableValueData.LTGuid);
				}
			}
			foreach (ListItem item in ((ListControl)sender).Items)
			{
				item.Text = SPHttpUtility.HtmlEncode(item.Text);
				Guid guid = new Guid(item.Value);
				if (customFieldValue is LookupTableValueData && guid == ((LookupTableValueData)customFieldValue).LTGuid)
				{
					item.Selected = true;
					break;
				}
				if (customFieldValue is LookupTableValueData[] && list.Contains(guid))
				{
					item.Selected = true;
				}
			}
		}

		private void ProcessChange(object sender, EventArgs e)
		{
			ListControl listControl = sender as ListControl;
			Guid assignmentCustomFieldGuid = base.TaskDetailsControl.dataedit.GetAssignmentCustomFieldGuid(base.TaskDetailsControl.assnDetails.projGuid, base.Field.FieldUID);
			if (listControl is RadioButtonList)
			{
				Guid guid = new Guid(listControl.SelectedValue);
				if (assignmentCustomFieldGuid != Guid.Empty)
				{
					CustomField.LocalType customFieldType = base.TaskDetailsControl.dataedit.GetCustomFieldType(base.TaskDetailsControl.assnDetails.projGuid, assignmentCustomFieldGuid);
					base.TaskDetailsControl.doc.SetCustomFieldType(3, assignmentCustomFieldGuid, customFieldType);
					base.TaskDetailsControl.doc.SetCustomFieldName(3, assignmentCustomFieldGuid, base.Field.Name);
					object lookupTableFullValue = base.TaskDetailsControl.dataedit.GetLookupTableFullValue(base.TaskDetailsControl.assnDetails.projGuid, assignmentCustomFieldGuid, guid);
					base.TaskDetailsControl.doc.SetCustomFieldData(3, base.TaskDetailsControl.guidAssn, assignmentCustomFieldGuid, new LookupTableValueData(guid, lookupTableFullValue));
				}
			}
			if (!(listControl is CheckBoxList))
			{
				return;
			}
			List<LookupTableValueData> list = new List<LookupTableValueData>();
			foreach (ListItem item in listControl.Items)
			{
				if (item.Selected)
				{
					Guid guid2 = new Guid(item.Value);
					object lookupTableFullValue2 = base.TaskDetailsControl.dataedit.GetLookupTableFullValue(base.TaskDetailsControl.assnDetails.projGuid, assignmentCustomFieldGuid, guid2);
					list.Add(new LookupTableValueData(guid2, lookupTableFullValue2));
				}
			}
			if (assignmentCustomFieldGuid != Guid.Empty)
			{
				CustomField.LocalType customFieldType2 = base.TaskDetailsControl.dataedit.GetCustomFieldType(base.TaskDetailsControl.assnDetails.projGuid, assignmentCustomFieldGuid);
				base.TaskDetailsControl.doc.SetCustomFieldType(3, assignmentCustomFieldGuid, customFieldType2);
				base.TaskDetailsControl.doc.SetCustomFieldName(3, assignmentCustomFieldGuid, base.Field.Name);
				base.TaskDetailsControl.doc.SetCustomFieldData(3, base.TaskDetailsControl.guidAssn, assignmentCustomFieldGuid, list);
			}
		}
	}

	private enum TaskDetailsReturnValue
	{
		Cancel,
		Save,
		Submit
	}

	protected PWAButton BtnApplyBottom;

	protected PWAButton BtnSaveBottom;

	protected PWAButton BtnCancelBottom;

	protected PWAButton BtnSubmitBottom;

	protected ErrorInfo errorInfo;

	protected TextConvBox txtProgress;

	protected TextConvBox TotalWork;

	protected HtmlContainerControl AssnName;

	protected Notes TaskNotes;

	protected PlaceHolder HeaderStatusTxt;

	protected TextConvValidator txtProgressVal;

	protected TextConvValidator EndDateVal;

	protected TextConvValidator RemainingWorkVal;

	protected Repeater TasksBefore;

	protected Repeater TasksAfter;

	protected Repeater AssignedToThisTask;

	protected Repeater ProjectTeam;

	protected HtmlTable ViewFieldsTable;

	protected PlaceHolder ViewFieldsErrors;

	protected ResourceTag ProjectManager;

	protected ResourceTag ApprovalManager;

	protected AssnHistory TaskHistory;

	protected Repeater IssuesList;

	protected Repeater RisksList;

	protected HyperLink AttachmentsIssuesLink;

	protected HyperLink AttachmentsRisksLink;

	internal IAssnData assnDetails;

	internal ITaskData taskDetails;

	internal IRscData resDetails;

	internal IProjData projData;

	internal ISvrDocEdit doc;

	internal StatusingDataEdit dataedit;

	protected StatusingTaskContactDataSet dsContacts;

	protected StatusingAssignmentDependenciesDataSet dsRelatedTasks;

	protected StatusingTaskLinksDataSet dsAttachments;

	protected AssnHistoryDataSet dsAssignmentHistory;

	protected Guid guidAssn;

	protected Guid guidProj;

	protected bool fReadOnly;

	protected bool fSaveChanges;

	protected bool fSubmitChanges;

	protected int trackingMode;

	protected Dictionary<string, ViewField> ViewFields;

	protected SQLMapping sqlmap;

	public string AssnDetailsName => assnDetails.name;

	public PJContext PjContext
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get;
		set; }

	public string ProgressTitle
	{
		get
		{
			switch (trackingMode)
			{
			case 1:
				return PJUtility.GetLocalizedString("STATUSING_SHARED_PROGRESS_TITLE_TIMEPHASED");
			case 0:
			case 2:
				return PJUtility.GetLocalizedString("STATUSING_SHARED_PROGRESS_TITLE_PCTCOMPLETE");
			case 3:
				return PJUtility.GetLocalizedString("STATUSING_SHARED_PROGRESS_TITLE_COMPLETEDWORK");
			default:
				return string.Empty;
			}
		}
	}

	public string AssnDetailsSubmitNote => assnDetails.submitNote;

	protected override void OnInit(EventArgs e)
	{
		sqlmap = StatusingDataAccess.GetSQLMapping(PjContext);
		if (!Page.IsPostBack)
		{
			if (base.Request["Assn"] == null || base.Request["Proj"] == null)
			{
				LeavePage(TaskDetailsReturnValue.Cancel);
			}
			try
			{
				guidAssn = new Guid(base.Request["Assn"]);
				guidProj = new Guid(base.Request["Proj"]);
			}
			catch (FormatException)
			{
				LeavePage(TaskDetailsReturnValue.Cancel);
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		SetProperContextForTextBox(txtProgress);
		SetProperContextForTextBox(TotalWork);
		TaskNotes.PWASitePath = PjContext.SitePath;
		QueryData();
		InitTaskPlan();
		InitTaskProgress();
		InitAttachments();
		InitContacts();
		InitRelatedTasks();
		InitNotes();
		InitHistory();
		base.OnLoad(e);
	}

	private void SetProperContextForTextBox(TextConvBox textConvBox)
	{
		textConvBox.TextConv = new TextConverter(PjContext);
		textConvBox.TextConv.Date.DefaultFormat = DateFormatType.ShortDate;
		textConvBox.CurrencyCode = PjContext.ServerCurrency;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		DataBind();
		if (!Page.IsPostBack)
		{
			return;
		}
		Page.Validate();
		int num = 0;
		num += doc.GetAllPropertiesChanged(3, assnDetails.assnGuid).Length;
		num += doc.GetAllPropertiesChanged(1, assnDetails.taskGuid).Length;
		if (num > 0)
		{
			projData = doc.GetProjData();
			assnDetails = doc.GetDataForAssignment(assnDetails.assnGuid);
			taskDetails = doc.GetDataForTask(assnDetails.taskGuid);
			resDetails = doc.GetDataForResource(assnDetails.rscGuid);
			UpdateStaticFields();
			if (assnDetails.wrkTotal != System.Convert.ToDouble(TotalWork.DataSource, Thread.CurrentThread.CurrentCulture))
			{
				TotalWork.DataSource = assnDetails.wrkTotal;
			}
			if (assnDetails.submitNote != TaskNotes.SubmitNote)
			{
				TaskNotes.SubmitNote = assnDetails.submitNote;
			}
			UpdateViewFields();
		}
		if (!fSaveChanges || !Page.IsValid)
		{
			return;
		}
		PjContext.TryPSITag(918863u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			dataedit.UpdateAllLoadedAssignments();
			if (fSubmitChanges)
			{
				psi.StatusingWebService.SubmitStatus(new Guid[1] { assnDetails.assnGuid }, string.Empty);
			}
			LeavePage((!fSubmitChanges) ? TaskDetailsReturnValue.Save : TaskDetailsReturnValue.Submit);
		}, delegate(PSI psi, PSClientError err)
		{
			SetPageErrorHeader(PJUtility.GetLocalizedString("WEBPARTS_TASKPART_CANNOTSAVE_ERR"));
			AddPageError(err);
		}, () => false);
	}

	private void UpdateViewFields()
	{
		if (!Page.IsValid || ViewFields == null)
		{
			return;
		}
		foreach (ViewField value in ViewFields.Values)
		{
			object obj = null;
			if (value.Field.IsCustomField <= 0)
			{
				PropertyDescriptor propertyDescriptor = sqlmap[value.Field.SQLName];
				if (propertyDescriptor == null)
				{
					continue;
				}
				if (propertyDescriptor.ComponentType == typeof(IAssnData))
				{
					obj = propertyDescriptor.GetValue(assnDetails);
				}
				if (propertyDescriptor.ComponentType == typeof(ITaskData))
				{
					obj = propertyDescriptor.GetValue(taskDetails);
				}
			}
			else if (value.Field.IsCustomField > 0)
			{
				obj = dataedit.GetCustomFieldValue(projData.projGuid, assnDetails.assnGuid, value.Field.FieldUID);
			}
			if (obj != null && obj != value.Value)
			{
				value.Value = obj;
			}
		}
	}

	private void UpdateStaticFields()
	{
		switch (trackingMode)
		{
		case 1:
			txtProgress.Text = StatusingDataAccess.GetTimephasedSummary(PJUtility.GetLocalizedString("STATUSING_TIMEPHASEDGRID_SUMMARY_TEXT"), assnDetails, (RscConst.RscType)resDetails.type, projData.minsPerDay, PjContext);
			break;
		case 0:
		case 2:
			if (assnDetails.pctWrkComplete != System.Convert.ToDouble(txtProgress.DataSource, Thread.CurrentThread.CurrentCulture))
			{
				txtProgress.DataSource = assnDetails.pctWrkComplete;
			}
			break;
		case 3:
			if (resDetails.type == 2 && assnDetails.costActual != System.Convert.ToDouble(txtProgress.DataSource, Thread.CurrentThread.CurrentCulture))
			{
				txtProgress.DataSource = assnDetails.costActual;
			}
			else if (assnDetails.wrkActual != System.Convert.ToDouble(txtProgress.DataSource, Thread.CurrentThread.CurrentCulture))
			{
				txtProgress.DataSource = assnDetails.wrkActual;
			}
			break;
		}
	}

	private void LeavePage(TaskDetailsReturnValue value)
	{
		if (base.Request["IsDlg"] == null)
		{
			PJUtility.LeavePage(Page);
		}
		else if (base.Request["IsDlg"] != "1")
		{
			PJUtility.LeavePage(Page);
		}
		else
		{
			Page.ClientScript.RegisterStartupScript(typeof(TaskDetails), "TaskDetailsCloseDialog" + ClientID, $"<script>window.frameElement.commonModalDialogClose(0, {(int)value});</script>");
		}
	}

	private void AddPageError(PSClientError error)
	{
		errorInfo.AddError(error);
	}

	private void SetPageErrorHeader(string error)
	{
		errorInfo.Header = error;
	}

	protected void QueryData()
	{
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		if (!Page.IsPostBack)
		{
			StatusingDataSet statusingDataSet = StatusingDataEdit.ReadStatusFromServer(PjContext, guidAssn, PSDBUtility.SqlMinDateTime, DateTime.MaxValue);
			bool flag = true && statusingDataSet.Projects.Rows.Count > 0 && statusingDataSet.Tasks.Rows.Count > 0 && statusingDataSet.Assignments.Rows.Count > 0;
			try
			{
				StatusingDataAccess svrDataAccess = new StatusingDataAccess(statusingDataSet);
				dataedit = new StatusingDataEdit(svrDataAccess);
				dataedit.PjContext = PjContext;
				doc = dataedit.InitSvrEditForDoc(guidProj);
				projData = doc.GetProjData();
				assnDetails = doc.GetDataForAssignment(guidAssn);
				taskDetails = doc.GetDataForTask(assnDetails.taskGuid);
				resDetails = doc.GetDataForResource(assnDetails.rscGuid);
			}
			catch (StatusingException ex)
			{
				flag = false;
				string exceptionLoggingMessage = GeneralExceptionHandler.GetExceptionLoggingMessage(ex, "There was an error while loading statusing information in the task details webpart for the specified project/assignment - Project UID: {0} Assignment UID: {1}. This could be caused by an out-of-date link to the task details page, specifying invalid information, or it could indicate a potential problem with the project or assignment.", guidProj, guidAssn);
				ULS.SendTraceTag(1888909u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Monitorable, exceptionLoggingMessage);
			}
			if (!flag)
			{
				SetPageErrorHeader(PJUtility.GetLocalizedString("SHARED_ERROR_PAGE_LOAD"));
				AddPageError(new PSClientError(PJUtility.GetLocalizedString("STATUSING_DETAILS_INVALID_GUID")));
				return;
			}
			PopulateTaskDetailsData();
		}
		else
		{
			if (dataedit == null)
			{
				throw new SPException(PJUtility.GetLocalizedString("STATUSING_DETAILS_SESSION_TIMEOUT"));
			}
			doc = dataedit.InitSvrEditForDoc(guidProj);
			projData = doc.GetProjData();
			assnDetails = doc.GetDataForAssignment(guidAssn);
			taskDetails = doc.GetDataForTask(assnDetails.taskGuid);
			resDetails = doc.GetDataForResource(assnDetails.rscGuid);
		}
		StatusingAdminSettings statusingAdminSettings = new StatusingAdminSettings(PjContext);
		if (statusingAdminSettings.IsTrackingMethodLocked)
		{
			trackingMode = statusingAdminSettings.DefaultTrackingMethod;
		}
		else
		{
			trackingMode = assnDetails.trackingMode;
		}
		fReadOnly = assnDetails.fIsDeleted || assnDetails.fRemovedByRes || assnDetails.fLockedByMgr || !string.IsNullOrEmpty(base.Request["ReadOnly"]);
		if (fReadOnly)
		{
			if (assnDetails.fIsDeleted || assnDetails.fRemovedByRes)
			{
				AssnName.Style.Add("text-decoration", "line-through");
			}
			if (assnDetails.fLockedByMgr)
			{
				AssnName.Style.Add("color", "#a0a0a0");
				AssnName.Attributes.Add("title", PJUtility.GetLocalizedString("STATUSING_SHARED_PM_HAS_LOCKED_TASK_TOOLTIP"));
			}
		}
	}

	private void PopulateTaskDetailsData()
	{
		TaskDetailsData taskDetailsData = PjContext.PSI.PWAWebService.StatusingReadTaskDataForTaskDetails(assnDetails.taskGuid, guidAssn);
		dsAssignmentHistory = taskDetailsData.AssignmentTransactionHistory;
		dsContacts = taskDetailsData.TaskContacts;
		dsRelatedTasks = taskDetailsData.AssignmentDepencies;
		dsAttachments = PjContext.PSI.PWAWebService.StatusingReadWssLinksForTask(assnDetails.projGuid, taskDetails.publishedGuid);
	}

	protected void InitTaskProgress()
	{
		if (resDetails.type == 0)
		{
			TotalWork.DataSource = assnDetails.wrkTotal;
			TotalWork.WorkFormat = WorkFormatType.Days;
			TotalWork.MinsPerDay = projData.minsPerDay;
		}
		else if (resDetails.type == 2)
		{
			TotalWork.DataSource = assnDetails.costTotal;
			TotalWork.DataType = ConversionType.Cost;
		}
		else if (resDetails.type == 1)
		{
			TotalWork.DataSource = assnDetails.wrkTotal;
			TotalWork.WorkFormat = WorkFormatType.Material;
		}
		TotalWork.MaxLength = 10;
		switch (trackingMode)
		{
		case 1:
			txtProgress.ReadOnly = true;
			txtProgress.Text = StatusingDataAccess.GetTimephasedSummary(PJUtility.GetLocalizedString("STATUSING_TIMEPHASEDGRID_SUMMARY_TEXT"), assnDetails, (RscConst.RscType)resDetails.type, projData.minsPerDay, PjContext);
			txtProgressVal.Enabled = false;
			break;
		case 0:
		case 2:
			txtProgress.ReadOnly = fReadOnly;
			txtProgress.DataType = ConversionType.Percent;
			txtProgress.DataSource = assnDetails.pctWrkComplete;
			txtProgress.MaxLength = 4;
			txtProgressVal.MaxNumValue = 100L;
			txtProgressVal.ErrMsgAllowNull = PJUtility.GetLocalizedString("STATUSING_DETAILS_NO_PCT_COMPLETE_ERR");
			txtProgressVal.ErrMsgInvalidValue = PJUtility.GetLocalizedString("STATUSING_DETAILS_PCT_COMPLETE_INVALID_ERR");
			txtProgressVal.ErrMsgMaxNum = PJUtility.GetLocalizedString("STATUSING_DETAILS_PCT_COMPLETE_OVER_100_ERR");
			txtProgressVal.ErrMsgMinNum = PJUtility.GetLocalizedString("STATUSING_DETAILS_PCT_COMPLETE_UNDER_ZERO_ERR");
			break;
		case 3:
			txtProgress.ReadOnly = fReadOnly;
			if (resDetails.type == 0)
			{
				txtProgress.DataType = ConversionType.Work;
				txtProgress.WorkFormat = WorkFormatType.Days;
				txtProgress.DataSource = assnDetails.wrkActual;
				txtProgress.MinsPerDay = projData.minsPerDay;
			}
			else if (resDetails.type == 2)
			{
				txtProgress.DataType = ConversionType.Cost;
				txtProgress.DataSource = assnDetails.costActual;
			}
			else if (resDetails.type == 1)
			{
				txtProgress.DataType = ConversionType.Work;
				txtProgress.WorkFormat = WorkFormatType.Material;
				txtProgress.DataSource = assnDetails.wrkActual;
			}
			txtProgress.MaxLength = 10;
			txtProgressVal.ErrMsgAllowNull = PJUtility.GetLocalizedString("STATUSING_DETAILS_COMPLETED_WORK_EMPTY_ERR");
			txtProgressVal.ErrMsgInvalidValue = PJUtility.GetLocalizedString("STATUSING_DETAILS_COMPLETED_WORK_INVALID_ERR");
			txtProgressVal.ErrMsgMinNum = PJUtility.GetLocalizedString("STATUSING_DETAILS_COMPLETED_WORK_NEGATIVE_ERR");
			break;
		}
	}

	protected void InitAttachments()
	{
		if (dsAttachments != null)
		{
			if (dsAttachments.WSSInfo.Rows.Count > 0)
			{
				AttachmentsIssuesLink.NavigateUrl = dsAttachments.WSSInfo[0].PROJECT_ISSUES_URL;
				AttachmentsRisksLink.NavigateUrl = dsAttachments.WSSInfo[0].PROJECT_RISKS_URL;
			}
			IssuesList.DataSource = dsAttachments.Issues;
			RisksList.DataSource = dsAttachments.Risks;
		}
	}

	protected void InitContacts()
	{
		if (dsContacts != null)
		{
			if (dsContacts.ProjectManager.Rows.Count > 0)
			{
				ProjectManager.DataSource = dsContacts.ProjectManager.Rows[0];
			}
			else
			{
				ProjectManager.DataNameField = string.Empty;
				ProjectManager.DataEmailField = string.Empty;
			}
			if (dsContacts.ApprovalManager.Rows.Count > 0)
			{
				ApprovalManager.DataSource = dsContacts.ApprovalManager.Rows[0];
			}
			else
			{
				ApprovalManager.DataNameField = string.Empty;
				ApprovalManager.DataEmailField = string.Empty;
			}
			AssignedToThisTask.DataSource = dsContacts.Assignments;
			ProjectTeam.DataSource = dsContacts.ProjectTeam;
		}
	}

	protected void InitRelatedTasks()
	{
		if (dsRelatedTasks != null)
		{
			StatusingAssignmentDependenciesDataSet.PreDependenciesDataTable preDependencies = dsRelatedTasks.PreDependencies;
			StatusingAssignmentDependenciesDataSet.PostDependenciesDataTable postDependencies = dsRelatedTasks.PostDependencies;
			TasksBefore.DataSource = preDependencies;
			TasksAfter.DataSource = postDependencies;
			TasksBefore.DataBind();
			TasksAfter.DataBind();
		}
	}

	protected void InitNotes()
	{
		TaskNode taskNode = ((SvrDoc)doc).GetTaskCntr().FindTaskNode(assnDetails.taskGuid);
		TaskNotes.InputBox.Disabled = fReadOnly;
		if (taskNode.publishedNotes != null)
		{
			TaskNotes.RTFData = taskNode.publishedNotes.Data;
			TaskNotes.TaskGuid = taskNode.guid;
		}
		if (!Page.IsPostBack)
		{
			TaskNotes.SubmitNote = assnDetails.submitNote;
		}
	}

	protected void InitHistory()
	{
		TextConverter textConverter = new TextConverter(PjContext);
		textConverter.Date.DefaultFormat = DateFormatType.ShortDateTime;
		textConverter.Work.DefaultFormat = WorkFormatType.Hours;
		textConverter.Duration.DefaultFormat = DurationFormatType.Hours;
		textConverter.SetCurrency(PjContext.ServerCurrency);
		TaskHistory.PjContext = PjContext;
		TaskHistory.TextConverter = textConverter;
		TaskHistory.AssignmentHistoryDataSet = dsAssignmentHistory;
		TaskHistory.ItemGuid = assnDetails.assnGuid;
	}

	protected void InitTaskPlan()
	{
		PWAViewManager pWAViewManager = new PWAViewManager(PjContext);
		pWAViewManager.InitViewReportInfo(new Guid("{3524BB38-C387-4d21-BCDC-CDBC33305AD8}"), Thread.CurrentThread.CurrentUICulture.LCID);
		if (!pWAViewManager.Fields.Any())
		{
			return;
		}
		ViewFields = new Dictionary<string, ViewField>();
		foreach (PWAViewReportField field in pWAViewManager.Fields)
		{
			if (field.SQLName == "DetailProgress")
			{
				continue;
			}
			HtmlTableRow htmlTableRow = new HtmlTableRow();
			HtmlTableCell htmlTableCell = new HtmlTableCell();
			htmlTableCell.Width = "50%";
			HtmlTableCell htmlTableCell2 = new HtmlTableCell();
			string s = PJUtility.GetLocalizedString("STATUSING_DETAILS_VIEWFIELD_LBL", string.IsNullOrEmpty(field.Label) ? field.Name : field.Label);
			htmlTableRow.Cells.Add(htmlTableCell);
			htmlTableRow.Cells.Add(htmlTableCell2);
			ViewFieldsTable.Rows.Add(htmlTableRow);
			ViewField viewField;
			if (field.IsCustomField <= 0 || !dataedit.IsLookupTableCustomField(assnDetails.projGuid, field.FieldUID))
			{
				viewField = ((field.ConvType != 17) ? ((ViewField)new TextBoxViewField(this, field, PjContext)) : ((ViewField)new CheckboxViewField(this, field)));
			}
			else
			{
				viewField = new LookupTableViewField(this, field, PjContext);
				if (field.IsCustomField == 2)
				{
					string localCustomFieldName = dataedit.Security.GetLocalCustomFieldName(projData.projGuid, field.FieldUID);
					if (localCustomFieldName != null && localCustomFieldName.Length > 0)
					{
						s = localCustomFieldName;
					}
				}
			}
			viewField.InitUI(htmlTableCell2);
			ViewFields.Add(field.FieldUID.ToString("D", CultureInfo.InvariantCulture), viewField);
			string clientID = viewField.Input.ClientID;
			htmlTableCell.InnerHtml = "<label for=\"" + clientID + "\">" + HttpUtility.HtmlEncode(s) + "</label>";
		}
	}

	protected override object SaveViewState()
	{
		return new object[8]
		{
			base.SaveViewState(),
			guidAssn,
			guidProj,
			dsContacts,
			dsRelatedTasks,
			dsAttachments,
			dsAssignmentHistory,
			dataedit
		};
	}

	protected override void LoadViewState(object savedState)
	{
		object[] array = (object[])savedState;
		base.LoadViewState(array[0]);
		guidAssn = (Guid)array[1];
		guidProj = (Guid)array[2];
		dsContacts = (StatusingTaskContactDataSet)array[3];
		dsRelatedTasks = (StatusingAssignmentDependenciesDataSet)array[4];
		dsAttachments = (StatusingTaskLinksDataSet)array[5];
		dsAssignmentHistory = (AssnHistoryDataSet)array[6];
		dataedit = (StatusingDataEdit)array[7];
		dataedit.PjContext = PjContext;
	}

	protected void ProcessChange(object sender, EventArgs e)
	{
		if (sender == txtProgress)
		{
			txtProgressVal.Validate();
			if (txtProgressVal.IsValid)
			{
				if (trackingMode == 2 || trackingMode == 0)
				{
					doc.SetData(3, assnDetails.assnGuid, 251658274u, txtProgress.DataSource);
				}
				else if (trackingMode == 3)
				{
					doc.SetData(3, assnDetails.assnGuid, (resDetails.type == 2) ? 251658263u : 251658250u, txtProgress.DataSource);
				}
			}
		}
		if (sender == TaskNotes.InputBox)
		{
			doc.SetData(3, assnDetails.assnGuid, 251658287u, TaskNotes.SubmitNote);
		}
	}

	protected void ActionBtn_Click(object sender, CommandEventArgs e)
	{
		if (!(e.CommandName == "Apply"))
		{
			if (e.CommandName == "Cancel")
			{
				LeavePage(TaskDetailsReturnValue.Cancel);
			}
			else if (e.CommandName == "Submit")
			{
				fSaveChanges = true;
				fSubmitChanges = true;
			}
			else
			{
				fSaveChanges = true;
			}
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		Page.ClientScript.RegisterStartupScript(typeof(Page), ClientID + "_apiInit", string.Format("<script> function TaskDetailsImpl()\r\n                  {{\r\n                     this.get_IsReadOnly = function ()\r\n                     {{\r\n                          return {0};\r\n                     }}\r\n                       \r\n                     this.Save = function ()\r\n                     {{\r\n                        {1};\r\n                     }}\r\n\r\n                     this.Close = function()\r\n                     {{\r\n                        {2};\r\n                     }}\r\n\r\n                     this.Recalculate = function()\r\n                     {{\r\n                        {3};\r\n                     }}\r\n\r\n                     this.Submit = function()\r\n                     {{\r\n                        {4};\r\n                     }}\r\n                  }}\r\n\r\n                  PJ.ExecuteWithJsApiLoaded(\r\n                    function()\r\n                    {{\r\n                        var _api = new PJ.TaskDetails(new TaskDetailsImpl());\r\n                        JsApi.ExtensibilityManager._NotifyApiInitComplete(_api);\r\n                    }});</script>", fReadOnly ? 1 : 0, Page.ClientScript.GetPostBackEventReference(BtnSaveBottom, "Save"), Page.ClientScript.GetPostBackEventReference(BtnCancelBottom, "Cancel"), Page.ClientScript.GetPostBackEventReference(BtnApplyBottom, "Apply"), Page.ClientScript.GetPostBackEventReference(BtnSubmitBottom, "Submit")));
	}
}
