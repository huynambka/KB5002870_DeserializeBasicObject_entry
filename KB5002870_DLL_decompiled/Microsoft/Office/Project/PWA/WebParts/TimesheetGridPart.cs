using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class TimesheetGridPart : PWAPart
{
	public class SelectPeriodItem : IJsonSerializable
	{
		public string StartDate { get; set; }

		public string FinishDate { get; set; }

		public Guid PeriodUid { get; set; }

		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	public class TimesheetPropertyGroup : JSGridViewPropertyGroup
	{
		[PWAProperty(PersistenceType.Never)]
		public Guid prdUid { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool showPlanned { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool showOvt { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool showNonBill { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool showTotals { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public bool commentOnSubmit { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int dateFormat { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int durationFormat { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int workFormat { get; set; }

		[PWAProperty(PersistenceType.IfChanged)]
		public int filterType { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string viewName { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid tsUid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid userGuid { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid prevPrd { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public Guid nextPrd { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int source { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public int display { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public bool tiedMode { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string userName { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string currentDate { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public IEnumerable<Guid> initialSeedGuids { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public IList<SelectPeriodItem> previousPeriods { get; private set; }

		[PWAProperty(PersistenceType.Never)]
		public IList<SelectPeriodItem> nextPeriods { get; private set; }

		[PWAProperty(PersistenceType.Never)]
		public string imageLayoutsUrl { get; private set; }

		[PWAProperty(PersistenceType.Never)]
		public string TimesheetTitle { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public string TimesheetComment { get; set; }

		[PWAProperty(PersistenceType.Never)]
		public TimesheetEnum.PreloadType preloadType { get; set; }

		public TimesheetPropertyGroup()
		{
			showPlanned = true;
			showOvt = false;
			showNonBill = false;
			showTotals = false;
			commentOnSubmit = true;
			dateFormat = 3;
			durationFormat = 7;
			workFormat = 2;
			filterType = 0;
			source = 0;
			display = 0;
			tsUid = Guid.Empty;
			userGuid = Guid.Empty;
			prdUid = Guid.Empty;
			prevPrd = Guid.Empty;
			nextPrd = Guid.Empty;
			previousPeriods = new List<SelectPeriodItem>();
			nextPeriods = new List<SelectPeriodItem>();
			imageLayoutsUrl = PJUtility.PWAImagePath(string.Empty);
			initialSeedGuids = (from i in Enumerable.Range(0, 20)
				select PSUtility.NewSequentialUid()).ToArray();
		}
	}

	private const int NumberOfGuidsToSeedWebPartWith = 20;

	public static readonly Guid TimesheetTableNamesKillSwitch = new Guid("57b68ffc-c306-42e3-9f2e-3654233e8972");

	protected TimesheetPropertyGroup timesheetProperties = new TimesheetPropertyGroup();

	protected override string SPRibbonScript => Grid.SPRibbonScript;

	protected PJViewJSGrid Grid { get; set; }

	protected TimesheetGridPart()
	{
		Grid = new PJViewJSGrid();
	}

	protected void SetTimesheetProperties(int workFormat, bool tiedMode)
	{
		SetTimesheetViewProperties();
		timesheetProperties.userGuid = PjContext.UserGuid;
		timesheetProperties.userName = PjContext.UserName;
		timesheetProperties.currentDate = new TextConverter(PjContext).Date.ToString(PJUtility.GetTodaysLocalDate(), DateFormatType.ShortDate);
		if (timesheetProperties.display == 0)
		{
			timesheetProperties.showNonBill = false;
			timesheetProperties.showOvt = false;
			timesheetProperties.showTotals = false;
		}
		timesheetProperties.workFormat = workFormat;
		if (!tiedMode)
		{
			timesheetProperties.filterType = 0;
		}
	}

	private void SetTimesheetViewProperties()
	{
		Guid viewGuid = Grid.ViewPropertyGroup.ViewUid;
		if (viewGuid.Equals(Guid.Empty))
		{
			viewGuid = Grid.DefaultViewId;
		}
		IEnumerable<DataRow> source = from dr in Grid.AvailableViews.Rows.OfType<DataRow>()
			where dr.GetValue<Guid>("WVIEW_UID") == viewGuid
			select dr;
		if (source.Any())
		{
			timesheetProperties.viewName = source.First().GetValue<string>("WVIEW_NAME");
			Grid.ViewPropertyGroup.ViewUid = viewGuid;
		}
	}

	protected static string GetViewOptionsString(TimesheetPropertyGroup properties)
	{
		TimeSheet.ViewOptions viewOptions = new TimeSheet.ViewOptions();
		viewOptions.dateFormat = properties.dateFormat;
		viewOptions.durationFormat = properties.durationFormat;
		viewOptions.filterType = properties.filterType;
		viewOptions.workFormat = properties.workFormat;
		viewOptions.isReviewPage = properties.source == 1;
		return viewOptions.ToJson();
	}
}
