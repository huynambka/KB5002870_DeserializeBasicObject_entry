using System;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Conversions;

namespace Microsoft.Office.Word.Server.Conversions;

public class ConversionJobInfo : Microsoft.Office.ConversionServices.Conversions.ConversionJobInfo
{
	public new Guid JobId => base.JobId;

	public new DateTime SubmittedTime => base.SubmittedTime;

	public new bool Canceled => base.Canceled;

	public new DateTime CancelTime => base.CancelTime;

	public new bool PartiallySubmitted => base.PartiallySubmitted;

	public new string Name => base.Name;

	internal ConversionJobInfo(Ucid ucid, DateTime createTime, DateTime? cancelTime, bool submitted, string name)
		: base(ucid, createTime, cancelTime, submitted, name)
	{
	}
}
