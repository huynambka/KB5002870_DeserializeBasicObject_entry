using System;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
public class PsReportCenterException : Exception
{
	public enum ErrorCodes
	{
		FailedToLoadMetadata,
		FailedToCreateFolder,
		FailedToCreateWeb,
		FailedToActivatePublishingFeature,
		FailedToSetLinkProperty,
		FailedToDeleteContent,
		FailedToDeployContent,
		FailedToRemoveDataConnections,
		FailedToRemoveTemplates,
		FailedToRemoveReports,
		FailedToFixupExcelFile,
		FailedToGetReportingDbInfo,
		FailedToGetOlapDbInfo,
		FailedToGetODataInfo,
		InvalidMetadata,
		InvalidLink,
		InvalidWeb,
		InvalidUrl,
		InvalidSharePointField,
		LocalizationFailed,
		PrototypeNotFound,
		BiTemplateNotFound,
		MetadataNotFound,
		WebNotFound
	}

	private ErrorCodes errorCode;

	public ErrorCodes ErrorCode => errorCode;

	public PsReportCenterException(ErrorCodes errCode)
	{
		errorCode = errCode;
	}

	public PsReportCenterException(ErrorCodes errCode, string strMessage)
		: base(strMessage)
	{
		errorCode = errCode;
	}

	public PsReportCenterException(ErrorCodes errCode, string strMessage, Exception inner)
		: base(strMessage, inner)
	{
		errorCode = errCode;
	}
}
