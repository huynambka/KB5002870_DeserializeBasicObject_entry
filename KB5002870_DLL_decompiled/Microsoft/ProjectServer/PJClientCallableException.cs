using System;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.ProjectServer;

[Serializable]
internal class PJClientCallableException : Exception
{
	public int PSErrorCode { get; set; }

	public string PSErrorName { get; set; }

	public ErrorInformation SharePointErrorInfo
	{
		get
		{
			if (PSErrorCode == 0)
			{
				return null;
			}
			HttpStatusCode value;
			switch (PSErrorCode)
			{
			case 20011:
			case 20016:
			case 35102:
			case 35105:
				value = HttpStatusCode.MethodNotAllowed;
				break;
			case 1000:
			case 1009:
			case 1028:
			case 10000:
			case 35200:
				value = HttpStatusCode.NotFound;
				break;
			case 20010:
			case 20022:
			case 20023:
				value = HttpStatusCode.Forbidden;
				break;
			case 6:
			case 35015:
			case 35104:
			case 35112:
			case 35118:
			case 35120:
			case 35124:
				value = HttpStatusCode.BadRequest;
				break;
			case 1030:
			case 10100:
			case 10102:
			case 10103:
			case 35119:
			case 35122:
				value = HttpStatusCode.Conflict;
				break;
			case 23007:
			case 23009:
			case 23011:
			case 26030:
			case 26034:
				value = HttpStatusCode.ServiceUnavailable;
				break;
			default:
				value = HttpStatusCode.InternalServerError;
				break;
			}
			ErrorInformation errorInformation = new ErrorInformation();
			errorInformation.ErrorCode = PSErrorCode;
			errorInformation.ErrorValue = PSErrorName;
			errorInformation.Message = Message;
			errorInformation.HttpStatusCode = value;
			return errorInformation;
		}
	}

	protected PJClientCallableException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		PSErrorName = info.GetString("PSErrorName");
		PSErrorCode = info.GetInt32("PSErrorCode");
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("PSErrorCode", PSErrorCode);
		info.AddValue("PSErrorName", PSErrorName);
		base.GetObjectData(info, context);
	}

	public PJClientCallableException()
	{
	}

	public PJClientCallableException(string message)
		: base(message)
	{
	}

	public PJClientCallableException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public PJClientCallableException(PSErrorInfo errInfo)
		: base(BuildErrorMessage(errInfo))
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests(string.Format(CultureInfo.InvariantCulture, "PJClientCallableException: {0}", new object[1] { errInfo.ErrId }));
		try
		{
			PSErrorCode = (int)errInfo.ErrId;
			PSErrorName = errInfo.ErrName;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string BuildErrorMessage(PSErrorInfo errInfo)
	{
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "PJClientCallableException: {0}", new object[1] { errInfo.ErrId }));
		if (!string.IsNullOrWhiteSpace(errInfo.ErrName))
		{
			stringBuilder.AppendLine();
			stringBuilder.Append(errInfo.ErrName);
		}
		if (errInfo.ErrorAttributes != null && errInfo.ErrorAttributes.Length > 0)
		{
			string[] array = errInfo.ErrorAttributeNames();
			for (int i = 0; i < errInfo.ErrorAttributes.Length; i++)
			{
				if (!string.IsNullOrWhiteSpace(errInfo.ErrorAttributes[i]))
				{
					stringBuilder.AppendLine();
					if (array != null && i < array.Length)
					{
						stringBuilder.AppendFormat("{0} = ", array[i]);
					}
					stringBuilder.Append(errInfo.ErrorAttributes[i]);
				}
			}
		}
		return stringBuilder.ToString();
	}

	public PJClientCallableException(PSErrorID errId)
		: this(errId, errId.ToString())
	{
	}

	public PJClientCallableException(PSErrorID errId, string message)
		: this(message)
	{
		SPMonitoredScope val = PSUtility.NewSPMonitoredScopeNoThrowForUnitTests(string.Format(CultureInfo.InvariantCulture, "PJClientCallableException: {0}", new object[1] { errId }));
		try
		{
			PSErrorCode = (int)errId;
			PSErrorName = errId.ToString();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
