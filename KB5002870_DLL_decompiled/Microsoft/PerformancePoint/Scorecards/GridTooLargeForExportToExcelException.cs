using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridTooLargeForExportToExcelException : BpmException
{
	private int numberOfBytesSuccessfullyAssembled;

	public int NumberOfBytesSuccessfullyAssembled
	{
		get
		{
			return numberOfBytesSuccessfullyAssembled;
		}
		set
		{
			numberOfBytesSuccessfullyAssembled = value;
		}
	}

	public GridTooLargeForExportToExcelException()
	{
	}

	public GridTooLargeForExportToExcelException(string message)
		: base(message)
	{
	}

	public GridTooLargeForExportToExcelException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("numberOfBytesSuccessfullyAssembled", numberOfBytesSuccessfullyAssembled);
	}
}
