using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.AnalysisServices.AdomdClient;

[Serializable]
public sealed class AdomdErrorResponseException : AdomdException
{
	private const string errorsSerializeName = "Errors";

	private string completeErrorMessage;

	private AdomdErrorCollection errors;

	public AdomdErrorCollection Errors
	{
		get
		{
			if (errors == null)
			{
				errors = new AdomdErrorCollection();
			}
			return errors;
		}
	}

	public int ErrorCode
	{
		get
		{
			if (Errors.Count > 0)
			{
				return Errors[Errors.Count - 1].ErrorCode;
			}
			return 0;
		}
	}

	public override string Source
	{
		get
		{
			if (Errors.Count > 0)
			{
				return Errors[Errors.Count - 1].Source;
			}
			return string.Empty;
		}
	}

	public override string Message
	{
		get
		{
			if (completeErrorMessage == null)
			{
				if (Errors.Count > 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int num = Errors.Count - 1; num >= 1; num--)
					{
						stringBuilder.Append(Errors[num].Message);
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(Errors[0].Message);
					completeErrorMessage = stringBuilder.ToString();
				}
				else
				{
					completeErrorMessage = XmlaSR.ServerDidNotProvideErrorInfo;
				}
			}
			return completeErrorMessage;
		}
	}

	public override string HelpLink
	{
		get
		{
			if (Errors.Count > 0)
			{
				return Errors[Errors.Count - 1].HelpLink;
			}
			return string.Empty;
		}
	}

	internal AdomdErrorResponseException(XmlaException innerException)
	{
		TranslateException(innerException);
	}

	internal AdomdErrorResponseException(XmlaError innerError)
	{
		TranslateException(innerError);
	}

	internal AdomdErrorResponseException()
	{
	}

	internal AdomdErrorResponseException(string message)
		: base(message)
	{
		Errors.Add(new AdomdError(0, "adomd.net", message, string.Empty));
	}

	internal AdomdErrorResponseException(string message, Exception innerException)
		: base(message, innerException)
	{
		Errors.Add(new AdomdError(0, "adomd.net", message, string.Empty));
	}

	private AdomdErrorResponseException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		errors = (AdomdErrorCollection)info.GetValue("Errors", typeof(AdomdErrorCollection));
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("Errors", errors, typeof(AdomdErrorCollection));
		base.GetObjectData(info, context);
	}

	private void TranslateException(XmlaException innerException)
	{
		foreach (XmlaResult item in (IEnumerable)innerException.Results)
		{
			foreach (XmlaMessage item2 in (IEnumerable)item.Messages)
			{
				if (item2 is XmlaError)
				{
					AdomdError error = new AdomdError((XmlaError)item2);
					if (errors == null)
					{
						errors = new AdomdErrorCollection();
					}
					errors.Add(error);
				}
			}
		}
	}

	private void TranslateException(XmlaError innerError)
	{
		AdomdError error = new AdomdError(innerError);
		if (errors == null)
		{
			errors = new AdomdErrorCollection();
		}
		errors.Add(error);
	}
}
