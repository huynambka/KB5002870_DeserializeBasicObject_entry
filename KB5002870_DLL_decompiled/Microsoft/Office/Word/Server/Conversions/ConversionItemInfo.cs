using System;
using Microsoft.Office.ConversionServices;
using Microsoft.Office.ConversionServices.Conversions;

namespace Microsoft.Office.Word.Server.Conversions;

public class ConversionItemInfo : Microsoft.Office.ConversionServices.Conversions.ConversionItemInfo
{
	public new string ErrorMessage => base.ErrorMessage;

	public new Guid ConversionId => base.ConversionId;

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

	public new int ErrorCode
	{
		get
		{
			return base.ErrorCode;
		}
		set
		{
			base.ErrorCode = value;
		}
	}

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

	public new bool NotStarted => base.NotStarted;

	public new bool InProgress => base.InProgress;

	public new bool Succeeded => base.Succeeded;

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

	public ConversionItemInfo()
	{
	}

	internal ConversionItemInfo(Ucid ucid)
		: base(ucid)
	{
	}
}
