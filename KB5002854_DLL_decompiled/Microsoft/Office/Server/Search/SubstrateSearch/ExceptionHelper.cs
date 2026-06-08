using System;
using System.Net;
using Cil;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class ExceptionHelper
{
	internal static SubstrateSearchException GetSubstrateSearchExceptionAndUpdateTelemetry(Exception exception, LogEvent telemetry)
	{
		telemetry.HttpExceptionType = exception.GetType().ToString();
		if (exception is WebException)
		{
			WebException ex = (WebException)exception;
			telemetry.HttpWebExceptionErrorDetail = $"{ex.Status}";
			if (ex.Response != null)
			{
				HttpUtilities.ExtractCommonHeadersAndUpdateTelemetry(ex.Response, telemetry);
				if (ex.Response is HttpWebResponse httpWebResponse)
				{
					telemetry.HttpWebExceptionErrorDetail = $"{ex.Status}_{httpWebResponse.StatusCode}";
					telemetry.HttpResponseCode = httpWebResponse.StatusCode.ToString();
				}
			}
			return new HttpWebRequestException(telemetry.HttpWebExceptionErrorDetail, ex);
		}
		telemetry.HttpWebExceptionErrorDetail = $"{exception.GetType()}";
		return new HttpWebRequestException(telemetry.HttpWebExceptionErrorDetail, exception);
	}

	internal static ErrorMetadata BuildErrorMetadata(Exception exception, LogEvent telemetry)
	{
		if (exception is MalformedMultiGeoSearchConfigurationException)
		{
			return new ErrorMetadata((QosErrorType)1, ErrorClassification.MalformedMultiGeoSearchConfigProperty.ToString());
		}
		if (exception is InvalidQueryConfiguration)
		{
			return new ErrorMetadata((QosErrorType)2, ErrorClassification.InvalidQueryConfiguration.ToString());
		}
		if (exception is TenantInstanceInfoLookupException)
		{
			return new ErrorMetadata((QosErrorType)2, ErrorClassification.TenantInstanceInfoError.ToString());
		}
		if (exception is ResponseMapperUnableToParseResponseException)
		{
			return new ErrorMetadata((QosErrorType)2, ErrorClassification.UnableToParseSpoResponse.ToString());
		}
		if (exception is HttpWebRequestException)
		{
			string text = ErrorClassification.HttpWebRequestError.ToString();
			return new ErrorMetadata((QosErrorType)2, text, $"{text}_{telemetry.HttpWebExceptionErrorDetail}");
		}
		if (exception is RemoteWorkflowException)
		{
			string errorCode = $"{ErrorClassification.RemoteWorkflowError}_{telemetry.QueryDetailedErrorCode}";
			return new ErrorMetadata((QosErrorType)2, errorCode);
		}
		if (exception is NullSpSearchContextException)
		{
			return new ErrorMetadata((QosErrorType)2, ErrorClassification.NullSpSearchContext.ToString());
		}
		if (exception is NullPersonalRelevanceContextException)
		{
			return new ErrorMetadata((QosErrorType)2, ErrorClassification.NullPersonalRelevanceContext.ToString());
		}
		return new ErrorMetadata((QosErrorType)2, ErrorClassification.UnknownError.ToString());
	}
}
