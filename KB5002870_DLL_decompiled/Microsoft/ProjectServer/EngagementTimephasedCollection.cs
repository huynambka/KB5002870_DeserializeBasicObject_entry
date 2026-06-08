using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.ProjectServer;

public abstract class EngagementTimephasedCollection : PJClientCallable<EngagementUpdateTracker>, IEnumerable<EngagementTimephasedPeriod>, IEnumerable
{
	internal const string ContourTypeArgument = "contourType";

	internal const string UrlSegment = "GetTimephasedByUrl";

	internal const string StartArgument = "start";

	internal const string EndArgument = "end";

	internal const string TimeScaleArgument = "scale";

	internal const string SampleRelativeUrl = "GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')";

	private Lazy<SortedList<DateTime, EngagementTimephasedPeriod>> _periods;

	private Lazy<Uri> _urlPath;

	internal Engagement Engagement { get; set; }

	internal TimeScaleClass.TimeScale TimeScale { get; private set; }

	internal DateTime Start { get; private set; }

	internal DateTime End { get; private set; }

	internal EngagementContourType ContourType { get; private set; }

	internal Uri UrlPath => _urlPath.Value;

	protected abstract Func<EngagementTimephasedPeriod> PeriodDataFactory { get; }

	internal EngagementTimephasedCollection(DateTime start, DateTime end, TimeScaleClass.TimeScale timescale, EngagementContourType contourType)
	{
		EngagementTimephasedCollection engagementTimephasedCollection = this;
		end = EngagementUtilities.GetAdjustedFinishDate(start, end);
		if (start >= end)
		{
			throw new PJClientCallableException("The end date of the range must be after the start date.");
		}
		TimeScale = timescale;
		Start = start.Date;
		End = end;
		ContourType = contourType;
		_urlPath = new Lazy<Uri>(() => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}({2}='{3}',{4}='{5}',{6}='{7}',{8}='{9}')", engagementTimephasedCollection.Engagement.UrlPath, "GetTimephasedByUrl", "start", PJClientCallable<EngagementUpdateTracker>.DateToString(engagementTimephasedCollection.Start), "end", PJClientCallable<EngagementUpdateTracker>.DateToString(engagementTimephasedCollection.End), "scale", engagementTimephasedCollection.TimeScale, "contourType", contourType), UriKind.Relative));
		_periods = new Lazy<SortedList<DateTime, EngagementTimephasedPeriod>>(() => GetPeriodData());
	}

	internal virtual EngagementDataSet RetrieveTimephasedDataSet()
	{
		return CallPSITag(19142485u, (PSI psi) => DataSetProvider.ReadTimephasedDataForEngagements(new Guid[1] { Engagement.ClientId }, Start, End, TimeScale, new ResourceEngagements.Status[1] { (ResourceEngagements.Status)ContourType }, psi));
	}

	protected SortedList<DateTime, EngagementTimephasedPeriod> GetPeriodData()
	{
		ResourceEngagements.Status contourType = (ResourceEngagements.Status)ContourType;
		EngagementDataSet engagementDataSet = RetrieveTimephasedDataSet();
		EngagementDataSet.EngagementsRow engagementsRow = engagementDataSet.Engagements.FindByEGMT_UID(Engagement.Id);
		if (engagementsRow != null && Engagement.EngagementRow.GetRevCounterForContourType(contourType) < engagementsRow.GetRevCounterForContourType(contourType))
		{
			ULS.SendTraceTag(19142486u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.High, "CSOM: Discovered While reading timephased data that the {0} contour of engagement {1} has been updated on the server since we read the engagement.", ContourType, Engagement.Id);
		}
		SortedList<DateTime, EngagementTimephasedPeriod> sortedList = new SortedList<DateTime, EngagementTimephasedPeriod>();
		IEnumerable<EngagementDataSet.EngagementSegmentsRow> enumerable = from seg in engagementsRow.GetEngagementSegmentsRows()
			where seg.SEGMENT_TYPE == (byte)ContourType
			select seg;
		foreach (EngagementDataSet.EngagementSegmentsRow item in enumerable)
		{
			EngagementTimephasedPeriod engagementTimephasedPeriod = PeriodDataFactory();
			engagementTimephasedPeriod.Collection = this;
			engagementTimephasedPeriod.SegmentRow = item;
			sortedList.Add(item.SEGMENT_START_DATE, engagementTimephasedPeriod);
		}
		return sortedList;
	}

	public EngagementTimephasedPeriod GetById(string id)
	{
		if (PJClientCallable<EngagementUpdateTracker>.TryParseDate(id, out var result))
		{
			return GetByStart(result);
		}
		return null;
	}

	protected EngagementTimephasedPeriod GetByStart(DateTime date)
	{
		if (!_periods.Value.TryGetValue(date.Date, out var value))
		{
			if (Start <= date && date <= End)
			{
				ULS.SendTraceTag(19142487u, ULSCat.msoulscat_PS_Engagements, ULSTraceLevel.Unexpected, "CSOM attempted to retrieve timephased period by date {0} within collection range ({1} - {2}) but it was not found.", date, Start, End);
			}
			return null;
		}
		return value;
	}

	public new virtual void AddUpdate(TrackedUpdate update)
	{
		Engagement.AddUpdate(update);
	}

	public IEnumerator<EngagementTimephasedPeriod> GetEnumerator()
	{
		return _periods.Value.Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
