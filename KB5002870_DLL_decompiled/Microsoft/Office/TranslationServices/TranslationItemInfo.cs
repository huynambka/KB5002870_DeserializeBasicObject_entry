using System;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Conversions;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "F1A935C2-8E02-42E8-9391-86BFE6D56F06", ValueObject = true)]
public class TranslationItemInfo : ConversionItemInfo
{
	[ClientCallable]
	public new string ErrorMessage => base.ErrorMessage;

	[ClientCallable]
	public Guid TranslationId => base.ConversionId;

	[ClientCallableProperty(SetProperty = false)]
	public new string InputFile
	{
		get
		{
			return base.InputFile;
		}
		internal set
		{
			base.InputFile = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public new string OutputFile
	{
		get
		{
			return base.OutputFile;
		}
		internal set
		{
			base.OutputFile = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public TranslationResult Result => (TranslationResult)base.ErrorCode;

	[ClientCallableProperty(SetProperty = false)]
	public new bool Canceled
	{
		get
		{
			return base.Canceled;
		}
		internal set
		{
			base.Canceled = value;
		}
	}

	[ClientCallable]
	public new bool NotStarted => base.NotStarted;

	[ClientCallable]
	public new bool InProgress => base.InProgress;

	[ClientCallable]
	public new bool Succeeded => base.Succeeded;

	[ClientCallable]
	public new bool Failed => base.Failed;

	public new DateTime? StartTime
	{
		get
		{
			return base.StartTime;
		}
		internal set
		{
			base.StartTime = value;
		}
	}

	public new DateTime? CompleteTime
	{
		get
		{
			return base.CompleteTime;
		}
		internal set
		{
			base.CompleteTime = value;
		}
	}

	public TranslationItemInfo()
	{
	}

	internal TranslationItemInfo(Ucid ucid)
		: base(ucid)
	{
	}
}
