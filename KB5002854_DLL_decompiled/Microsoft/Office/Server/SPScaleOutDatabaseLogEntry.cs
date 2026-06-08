using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPScaleOutDatabaseLogEntry
{
	private const string DetailsStepProperty = "Step";

	private const string DetailsSubRangePoint = "SubRangePoint";

	private const string DetailsMajorActionStartTimeOnCurrent = "MajorActionStartTimeOnCurrent";

	private const string DetailsMajorActionStartTimeOnOther = "MajorActionStartTimeOnOther";

	private const string DetailsScaleOutDatabaseIdOnOther = "ScaleOutDatabaseIdOnOther";

	private const string DetailsNameValueFormat = "{0}: {1}";

	private const string DetailsValueNull = "NULL";

	private const string DetailsTimeFormat = "yyyy-MM-dd HH:mm:ss.fff";

	public SPScaleOutDatabaseMajorAction MajorScaleOutAction { get; private set; }

	public SPScaleOutDatabaseMinorAction MinorScaleOutAction { get; private set; }

	public Guid CorrelationId { get; private set; }

	public byte[] SubRangePoint { get; private set; }

	public byte[] RangeLimitPoint { get; private set; }

	public DateTime TimeStarted { get; private set; }

	public string Details { get; private set; }

	public DateTime TimeCompleted { get; private set; }

	internal SPScaleOutDatabaseLogEntry(SPScaleOutDatabaseMajorAction majorAction, SPScaleOutDatabaseMinorAction minorAction, Guid correlationId, byte[] subRangePoint, byte[] rangeLimitPoint, DateTime timeStarted, string details, DateTime timeCompleted)
	{
		MajorScaleOutAction = majorAction;
		MinorScaleOutAction = minorAction;
		CorrelationId = correlationId;
		SubRangePoint = subRangePoint;
		RangeLimitPoint = rangeLimitPoint;
		TimeStarted = timeStarted;
		Details = details;
		TimeCompleted = timeCompleted;
	}

	internal static string CreateLogDetails(int step, DateTime majorActionStartTimeOnCurrent, DateTime? majorActionStartTimeOnOther, Guid? scaleOutDatabaseIdOnOther)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { "Step", step });
		stringBuilder.AppendLine();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
		{
			"MajorActionStartTimeOnCurrent",
			majorActionStartTimeOnCurrent.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
		});
		if (majorActionStartTimeOnOther.HasValue)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
			{
				"MajorActionStartTimeOnOther",
				majorActionStartTimeOnOther.Value.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
			});
		}
		if (scaleOutDatabaseIdOnOther.HasValue)
		{
			stringBuilder.AppendLine();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}: {1}", new object[2] { "ScaleOutDatabaseIdOnOther", scaleOutDatabaseIdOnOther });
		}
		return stringBuilder.ToString();
	}
}
