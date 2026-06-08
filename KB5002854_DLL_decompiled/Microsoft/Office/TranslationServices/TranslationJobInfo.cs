using System;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "39B8CBDB-B9F4-4A97-BCF9-B2F28359BF2A", ValueObject = true)]
public class TranslationJobInfo : ConversionJobInfo
{
	[ClientCallable]
	public new Guid JobId => base.JobId;

	[ClientCallable]
	public new DateTime SubmittedTime => base.SubmittedTime;

	[ClientCallable]
	public new bool Canceled => base.Canceled;

	[ClientCallable]
	public new DateTime CancelTime => base.CancelTime;

	[ClientCallable]
	public new bool PartiallySubmitted => base.PartiallySubmitted;

	[ClientCallable]
	public new string Name => base.Name;

	internal TranslationJobInfo(Ucid ucid, DateTime createTime, DateTime? cancelTime, bool submitted, string name)
		: base(ucid, createTime, cancelTime, submitted, name)
	{
	}
}
