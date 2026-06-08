using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "DDC5194E-5C76-4720-80A9-EE3373A82DE6", CollectionChildItemType = typeof(TimeSheetLine), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines")]
public class TimeSheetLineCollection : PJClientCallable, IEnumerable<TimeSheetLine>, IEnumerable
{
	internal const string UrlSegment = "Lines";

	internal const string SampleUrl = "{apiroot}/ProjectServer/TimeSheetPeriods('{periodid}')/TimeSheet/Lines";

	private Lazy<Uri> _urlPath;

	private Lazy<Dictionary<Guid, TimeSheetLine>> _lines;

	internal TimeSheet TimeSheet { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal TimeSheetLineCollection()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { TimeSheet.UrlPath, "Lines" }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_lines = new Lazy<Dictionary<Guid, TimeSheetLine>>(() => TimeSheet.TimeSheetData.Lines.OfType<TimesheetDataSet.LinesRow>().ToDictionary((TimesheetDataSet.LinesRow r) => r.TS_LINE_UID, (TimesheetDataSet.LinesRow r) => CreateLine(r)));
	}

	private TimeSheetLine CreateLine(TimesheetDataSet.LinesRow row)
	{
		TimeSheetLine timeSheetLine = new TimeSheetLine();
		timeSheetLine.ClientId = row.TS_LINE_UID;
		timeSheetLine.LineCollection = this;
		timeSheetLine.LineRow = row;
		return timeSheetLine;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public TimeSheetLine GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public TimeSheetLine GetByGuid(Guid uid)
	{
		TimeSheetLine value = null;
		_lines.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<TimeSheetLine> GetEnumerator()
	{
		StringComparer comparer = StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true);
		return _lines.Value.Values.OrderBy((TimeSheetLine l) => l.ProjectName, comparer).ThenBy((TimeSheetLine l) => l.ValidationType).ThenBy((TimeSheetLine l) => l.TaskName, comparer)
			.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "An invalid object identifier was specified in the TimeSheetLineCreationInformation parameters.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10000)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public TimeSheetLine Add(TimeSheetLineCreationInformation parameters)
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		TimeSheetLine timeSheetLine = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		TimesheetDataSet.LinesRow linesRow = (flag ? null : TimeSheet.TimeSheetData.Lines.FindByTS_LINE_UID(parameters.Id));
		if (linesRow == null)
		{
			Guid tsUid = TimeSheet.TimeSheetRow.TS_UID;
			TimesheetDataSet tsData = TimeSheet.TimeSheetData;
			linesRow = tsData.Lines.NewLinesRow();
			linesRow.TS_UID = tsUid;
			linesRow.TS_LINE_UID = parameters.Id;
			linesRow.TS_LINE_CLASS_UID = TimeSheetLine.ConvertClassEnumToId(parameters.LineClass);
			linesRow.TS_LINE_STATUS = 0;
			UpdateValidatedColumns(parameters, linesRow);
			if (!string.IsNullOrEmpty(parameters.Comment))
			{
				linesRow.TS_LINE_COMMENT = parameters.Comment;
			}
			tsData.Lines.AddLinesRow(linesRow);
			timeSheetLine = CreateLine(linesRow);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(timeSheetLine);
			}
			if (RESTfulOperationContext.Current != null)
			{
				timeSheetLine.Update();
			}
			CallPSITag(1667295u, delegate(PSI psi)
			{
				psi.CSOMWebService.PrepareTimesheetLine(tsUid, ref tsData, new Guid[1] { parameters.Id });
			});
			if (_lines.IsValueCreated)
			{
				_lines.Value.Add(parameters.Id, timeSheetLine);
			}
		}
		return timeSheetLine;
	}

	private static void UpdateValidatedColumns(TimeSheetLineCreationInformation parameters, TimesheetDataSet.LinesRow lineRow)
	{
		if (parameters.ProjectId != default(Guid))
		{
			PublishedProject byGuid = ProjectCollection.Instance.GetByGuid(parameters.ProjectId);
			if (byGuid == null)
			{
				throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
			}
			lineRow.PROJ_UID = parameters.ProjectId;
			lineRow.TS_LINE_CACHED_PROJ_NAME = byGuid.Name;
			if (parameters.AssignmentId != default(Guid))
			{
				PublishedAssignment byGuid2 = byGuid.Assignments.GetByGuid(parameters.AssignmentId);
				if (byGuid2 == null)
				{
					throw new PJClientCallableException(PSErrorID.GeneralItemDoesNotExist);
				}
				lineRow.ASSN_UID = parameters.AssignmentId;
				lineRow.TASK_UID = byGuid2.Task.Id;
				lineRow.TS_LINE_CACHED_ASSIGN_NAME = byGuid2.Task.Name;
				lineRow.TS_LINE_VALIDATION_TYPE = 1;
			}
			else
			{
				lineRow.TS_LINE_VALIDATION_TYPE = 2;
			}
		}
		else
		{
			lineRow.TS_LINE_CACHED_ASSIGN_NAME = parameters.TaskName;
			lineRow.TS_LINE_VALIDATION_TYPE = 0;
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify time sheets.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(TimeSheetLine line)
	{
		TimeSheetPeriodCollection.CheckTimeSheetAppPermission(submit: true);
		bool flag = false;
		Guid clientId = line.ClientId;
		flag = _lines.Value.Remove(clientId);
		if (flag)
		{
			TimesheetDataSet.LinesRow linesRow = TimeSheet.TimeSheetData.Lines.FindByTS_LINE_UID(clientId);
			if (linesRow != null)
			{
				linesRow.Delete();
				flag = true;
			}
		}
		return flag;
	}
}
