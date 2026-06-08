using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Web.Common.RequestPipe;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.Server.PowerPoint.Conversion;

[Serializable]
public sealed class ConversionException : Exception
{
	private ConversionError m_error;

	private static readonly string s_typeName = typeof(ConversionException).FullName;

	public ConversionError Error => m_error;

	public ConversionException()
	{
	}

	public ConversionException(string message)
		: base(message)
	{
	}

	public ConversionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal ConversionException(string message, ConversionError error)
		: base(message)
	{
		m_error = error;
	}

	internal ConversionException(string message, ConversionError error, Exception innerException)
		: base(message, innerException)
	{
		m_error = error;
	}

	private ConversionException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		m_error = (ConversionError)info.GetValue("ConversionError", typeof(ConversionError));
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(s_typeName);
		if (!string.IsNullOrEmpty(Message))
		{
			stringBuilder.Append(": ");
			stringBuilder.Append(Message);
		}
		if (Error != ConversionError.None)
		{
			stringBuilder.Append(" --- ConversionError: ");
			stringBuilder.Append(Error.ToString());
		}
		if (base.InnerException != null)
		{
			stringBuilder.Append(" ---> ");
			stringBuilder.Append(base.InnerException.ToString());
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("   --- End of inner exception stack trace ---");
		}
		if (StackTrace != null)
		{
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append(StackTrace);
		}
		return stringBuilder.ToString();
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("ConversionError", m_error);
		base.GetObjectData(info, context);
	}

	internal static ConversionException NewConversionException(string message, ConversionResult result)
	{
		return new ConversionException(message, GetErrorFromResult(result));
	}

	internal static ConversionException NewConversionException(string message, ConversionResult result, Exception innerException)
	{
		return new ConversionException(message, GetErrorFromResult(result), innerException);
	}

	private static ConversionError GetErrorFromResult(ConversionResult result)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected I4, but got Unknown
		ConversionError result2 = ConversionError.None;
		if (ConversionResultHelper.GetResultType(result) == ResultType.FrameworkResult)
		{
			switch (result)
			{
			case ConversionResult.CantFindSourceDocument:
				result2 = ConversionError.DocumentDownloadFailed;
				break;
			case ConversionResult.DocumentFileExtensionDisabled:
				result2 = ConversionError.DocumentTypeDisabled;
				break;
			case ConversionResult.NoManagerAvailable:
				result2 = ConversionError.ServiceUnavailable;
				break;
			case ConversionResult.ServiceBusy:
				result2 = ConversionError.ServiceBusy;
				break;
			case ConversionResult.WorkerException:
			case ConversionResult.WorkerCrashed:
			case ConversionResult.WorkerHung:
			case ConversionResult.UnknownResponse:
			case ConversionResult.UnknownError:
				result2 = ConversionError.ServiceFailed;
				break;
			}
		}
		else
		{
			ServerResultCode serverResultCode = ConversionResultHelper.GetServerResultCode(result);
			switch (serverResultCode - 100)
			{
			case 2:
				result2 = ConversionError.DocumentOpenFailed;
				break;
			case 0:
			case 1:
			case 3:
			case 4:
			case 6:
				result2 = ConversionError.DocumentConvertFailed;
				break;
			}
		}
		return result2;
	}
}
