using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Services.Client;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.ServiceModel;
using System.Web;
using Cobalt;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;

namespace Microsoft.FileServices;

internal class FileServiceErrorHandler
{
	private static readonly Guid Return403WhenAppropriateKillSwitch = Guid.Parse("eae81e9e-1205-4d0f-8445-2efbe73a4ecd");

	private static readonly Guid Return403ForFailedCanaryChecksKillSwitch = Guid.Parse("B6932B9E-370E-49A8-B0DE-47977139EB44");

	public static Exception HandleException(MonitoringData apiMonitoringData, Exception e)
	{
		return HandleException(apiMonitoringData, e, (ISPReliabilityMonitorWrapper)null, (Dictionary<string, object>)null);
	}

	public static Exception HandleException(MonitoringData apiMonitoringData, Exception e, SPReliabilityMonitor monitor, Dictionary<string, object> monitorProperties = null)
	{
		return HandleException(apiMonitoringData, e, (ISPReliabilityMonitorWrapper)new SPReliabilityMonitorWrapper(monitor), monitorProperties);
	}

	public static Exception HandleException(MonitoringData apiMonitoringData, Exception e, ISPReliabilityMonitorWrapper monitor, Dictionary<string, object> monitorProperties = null)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_12bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Expected I4, but got Unknown
		Exception ex = null;
		bool flag = false;
		bool flag2 = false;
		if (monitor != null && apiMonitoringData != null)
		{
			flag = true;
		}
		if (apiMonitoringData != null && apiMonitoringData.APIName != null)
		{
			flag2 = true;
		}
		FileServiceException ex2 = e as FileServiceException;
		if (ex2 != null)
		{
			if (flag)
			{
				if (ex2.IsExpected)
				{
					monitor.ExpectedFailure((ex2.Tag != 0) ? ex2.Tag : ex2.GetTag(apiMonitoringData), e, monitorProperties);
				}
				else
				{
					monitor.UnexpectedFailure(e, monitorProperties);
				}
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, ex2.ErrorInformation.RESTfulErrorCode, e, ex2 is GeneralFileServiceException);
			}
			return null;
		}
		if (e is VroomClientServiceException)
		{
			return null;
		}
		VroomServiceException ex4 = (VroomServiceException)(object)((e is VroomServiceException) ? e : null);
		if (ex4 != null)
		{
			VroomClientServiceException ex5 = new VroomClientServiceException(apiMonitoringData, ex4);
			if (flag)
			{
				if ((int)((ServiceException)ex4).ErrorType == 0)
				{
					uint tag = 0u;
					if (apiMonitoringData != null)
					{
						tag = apiMonitoringData.GetTagForErrorCode(((ServiceException)ex4).PublicErrorCode);
					}
					monitor.ExpectedFailure(tag, ex5, monitorProperties);
				}
				else
				{
					monitor.UnexpectedFailure(e, monitorProperties);
				}
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, ((ServiceException)ex4).PublicErrorCode, (Exception)(object)ex4, ((ServiceException)ex4).PublicErrorCode == "generalException");
			}
			return ex5;
		}
		if (e is NotImplementedException || e is NotSupportedException)
		{
			ex2 = new NotSupportedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "notSupported", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is PathTooLongException || e is ArgumentOutOfRangeException || e is InvalidEnumArgumentException || e is ArgumentNullException || e.GetType() == typeof(ArgumentException) || e is SPFieldValueException)
		{
			ex2 = new BadArgumentFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is FileNotFoundException || e is DirectoryNotFoundException || e is ResourceNotFoundException)
		{
			ex2 = new ItemNotFoundFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "itemNotFound", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is IOException && e.Message.IndexOf("An exception has been thrown when reading the stream", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, "Client Disconnected.");
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is SPFileLockException || e is SPFileCheckOutException)
		{
			ex2 = new ResourceLockedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "The file is currently checked out or locked for editing by another user.");
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is SPQueryThrottledException || e is SPResourceBudgetExceededException)
		{
			ex2 = new ActivityLimitReachedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "activityLimitReached", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is SPBITSSessionInProgressException)
		{
			ex2 = new NameAlreadyExistsFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "An upload session already exists for this file");
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "notAllowed", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is InvalidCastException || e is NullReferenceException || e is SqlException || e is StackOverflowException || e is TypeInitializationException)
		{
			if (flag)
			{
				monitor.UnexpectedFailure(e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "generalException", e, isGeneralException: true);
			}
			ex = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
		}
		else if (e is ErrorException)
		{
			ErrorException ex6 = e as ErrorException;
			switch (ex6.Error.ErrorValue)
			{
			case ErrorValue.QuotaExceeded:
				ex2 = new QuotaLimitReachedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "quotaLimitReached", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.CannotAddDataNonContiguousData:
				ex2 = new InvalidRangeFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "invalidRange", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.StoreBusyRetryLater:
				ex2 = new ServiceNotAvailableFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
				if (flag)
				{
					monitor.UnexpectedFailure(e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "serviceNotAvailable", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.FileTooLarge:
				ex2 = new RequestEntityTooLargeFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.FileUnauthorizedAccess:
				ex2 = new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.GenericVirus:
				ex2 = new MalwareDetectedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "malwareDetected", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			case ErrorValue.FdaSchemaInvalid:
				ex2 = new ResourceLockedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
				}
				ex = ex2;
				break;
			default:
				ex2 = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
				if (flag)
				{
					monitor.UnexpectedFailure(e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "generalException", e, isGeneralException: true);
				}
				ex = ex2;
				break;
			}
		}
		else if (e is SPException)
		{
			SPException ex7 = (SPException)(object)((e is SPException) ? e : null);
			string text2;
			if (((Exception)(object)ex7).Data["SPResourceString"] is string text && (text2 = text) != null && text2 == "HiddenAttributeUpdateNotAllowed")
			{
				ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Hidden cannot be updated on this column definition");
				if (flag)
				{
					monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
				}
				if (flag2)
				{
					LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
				}
				ex = ex2;
			}
			if (!FeatureHelper.Instance.IsKilled(Return403ForFailedCanaryChecksKillSwitch, "06/04/2018", "Return403ForFailedCanaryChecksKillSwitch") && ((Exception)(object)ex7).InnerException != null && ((Exception)(object)ex7).InnerException is ClientServiceException { ErrorInformation: not null } ex8)
			{
				int errorCode = ex8.ErrorInformation.ErrorCode;
				if (errorCode == -2130575251)
				{
					ex2 = new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "The request digest is invalid.  Please get a new request digest and try again.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
					}
					ex = ex2;
				}
				else
				{
					SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(37535890u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "The SPException has an inner exception as ClientServiceException with ErrorCode: {0}", ex8.ErrorInformation.ErrorCode);
				}
			}
			if (ex == null)
			{
				switch (ex7.ErrorCode)
				{
				case -2147213282:
					ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Schema mismatch between source and target lists.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130575247:
				case -2130245274:
				case -2130245273:
					ex2 = new ResourceLockedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Access to this site has been blocked. Please contact the administrator to resolve this problem.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130575223:
					ex2 = new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Request was cancelled by event received. If attempting to delete a non-empty folder, it's possible that it's on hold");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: true);
					}
					ex = ex2;
					break;
				case -2147352567:
				case -2130209278:
				case -2130209277:
				case -2130209268:
				case -2130209267:
				case -2130209266:
				case -2130209265:
				case -2130209264:
				case -2130209263:
				case -2130209262:
				case -2130209261:
					if (flag)
					{
						monitor.UnexpectedFailure(e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "generalException", e, isGeneralException: true);
					}
					ex = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
					break;
				case -2130575135:
					ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2146232832:
				case -2130575338:
				case -2130575322:
				case -2130575320:
				case -2130575276:
				case -2130575246:
				case -2130575220:
				case -2130245371:
					ex2 = new ItemNotFoundFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "itemNotFound", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130575339:
				case -2130575305:
				case -2130247161:
				case -2130246326:
					ex2 = new ResourceModifiedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "resourceModified", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2147018894:
				case -2147018887:
					ex2 = new ResourceLockedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "The file is currently checked out or locked for editing by another user.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "accessDenied", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130245249:
					ex2 = new NameAlreadyExistsFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "The specified item name is incompatible with a similar name on an existing item.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "nameAlreadyExists", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2147024816:
				case -2130575342:
				case -2130575257:
				case -2130575142:
					ex2 = new NameAlreadyExistsFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "nameAlreadyExists", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130575312:
				case -2130575245:
				case -2130575155:
				case -2130247165:
				case -2130247163:
				case -2130247142:
					ex2 = new BadArgumentFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130209276:
				case -2130209275:
				case -2130209274:
				case -2130209273:
				case -2130209272:
				case -2130209271:
				case -2130209270:
				case -2130209269:
				case -2130209260:
					ex2 = new MalwareDetectedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "malwareDetected", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2130575132:
				{
					string message = "The feature has been disabled. Please contact your admin to get it enabled.";
					ex2 = new NotAllowedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, message);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "notAllowed", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				}
				case -2130575131:
					ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "invalidRequest", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2147023080:
				case -2130575282:
				case -2130245277:
				case -2130239147:
					ex2 = new QuotaLimitReachedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "quotaLimitReached", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				case -2147024742:
				case -2130239096:
					ex2 = new NotAllowedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, "Document has too many minor versions.");
					if (flag)
					{
						monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "notAllowed", e, isGeneralException: false);
					}
					ex = ex2;
					break;
				default:
					if (flag)
					{
						monitor.UnexpectedFailure(e, monitorProperties);
					}
					if (flag2)
					{
						LogFileServiceException(apiMonitoringData.APIName, "generalException", e, isGeneralException: true);
					}
					ex = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
					break;
				}
			}
		}
		else if (e is InvalidOperationException)
		{
			bool flag3 = false;
			if (e is WebException && e.Message.IndexOf("429", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				flag3 = true;
			}
			if ((e is DataServiceQueryException || e is DataServiceClientException) && e.Message.IndexOf("Too Many Requests", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				flag3 = true;
			}
			if (e.Data["SPResourceString"] is string text3)
			{
				switch (text3)
				{
				case "FileSizeOverLimit":
					ex2 = new NotAllowedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Cross-site operations cannot be performed on files larger than 50MiB");
					break;
				case "WebHookTooManySubscriptionsForResource":
					ex2 = new NotAllowedFileServiceException(apiMonitoringData, exposeMessageToClient: true, isExpected: true, e, "Maximum number of subscriptions has been reached");
					break;
				}
			}
			if (ex2 == null)
			{
				object obj = e.Data["GetSpecialFolderUrlFailure"];
				if (obj != null)
				{
					SaveToOneDriveFailure val = (SaveToOneDriveFailure)obj;
					switch ((int)val)
					{
					case 2:
					{
						MonitoringData specialFolderEntitySetGetByIdMonitoringData3 = MonitoringDataProvider.SpecialFolderEntitySetGetByIdMonitoringData;
						string message4 = "Only the owner can create this special folder";
						ex2 = new AccessDeniedFileServiceException(specialFolderEntitySetGetByIdMonitoringData3, exposeMessageToClient: true, isExpected: true, e, message4);
						break;
					}
					case 0:
					{
						MonitoringData specialFolderEntitySetGetByIdMonitoringData2 = MonitoringDataProvider.SpecialFolderEntitySetGetByIdMonitoringData;
						string message3 = "Folder creation is disabled in this drive";
						ex2 = new NotAllowedFileServiceException(specialFolderEntitySetGetByIdMonitoringData2, exposeMessageToClient: true, isExpected: true, e, message3);
						break;
					}
					case 1:
					{
						MonitoringData specialFolderEntitySetGetByIdMonitoringData = MonitoringDataProvider.SpecialFolderEntitySetGetByIdMonitoringData;
						string message2 = "Special folders are not supported on this drive";
						ex2 = new NotSupportedFileServiceException(specialFolderEntitySetGetByIdMonitoringData, exposeMessageToClient: true, isExpected: true, e, message2);
						break;
					}
					}
				}
			}
			if (ex2 == null)
			{
				ex2 = (flag3 ? new ActivityLimitReachedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e) : ((e.Message.IndexOf("401", StringComparison.OrdinalIgnoreCase) >= 0) ? new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, e.Message) : ((e.Message.IndexOf("403", StringComparison.OrdinalIgnoreCase) >= 0) ? new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, e.Message) : ((e.Message.IndexOf("404", StringComparison.OrdinalIgnoreCase) >= 0) ? new ItemNotFoundFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, e.Message) : ((e.Message.IndexOf("500", StringComparison.OrdinalIgnoreCase) >= 0) ? new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e, e.Message) : ((e.Message.IndexOf("501", StringComparison.OrdinalIgnoreCase) >= 0) ? new NotSupportedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e, e.Message) : ((e.Message.IndexOf("503", StringComparison.OrdinalIgnoreCase) < 0) ? ((FileServiceException)new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e)) : ((FileServiceException)new ServiceNotAvailableFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e, e.Message)))))))));
			}
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, flag3 ? "activityLimitReached" : "invalidRequest", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is UnauthorizedAccessException)
		{
			HttpContext current = HttpContext.Current;
			ex2 = ((current != null && current.User != null && current.User.Identity != null && current.User.Identity.IsAuthenticated && !FeatureHelper.Instance.IsKilled(Return403WhenAppropriateKillSwitch, "20171219", "Return403WhenAppropriateKillSwitch")) ? ((FileServiceException)new AccessDeniedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e)) : ((FileServiceException)new UnauthenticatedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e)));
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, "unauthenticated", e, isGeneralException: false);
			}
			ex = ex2;
		}
		else if (e is ClientServiceException)
		{
			ClientServiceException ex9 = e as ClientServiceException;
			if (ex9.ErrorInformation != null)
			{
				switch (ex9.ErrorInformation.HttpStatusCode)
				{
				case HttpStatusCode.BadRequest:
				case HttpStatusCode.NotAcceptable:
				case HttpStatusCode.UnsupportedMediaType:
					ex2 = new InvalidRequestFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					break;
				case HttpStatusCode.MethodNotAllowed:
					ex2 = new NotAllowedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					break;
				case HttpStatusCode.NotModified:
					return null;
				case HttpStatusCode.PreconditionFailed:
					ex2 = new PreconditionFailedFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: true, e);
					break;
				}
			}
			if (ex2 == null)
			{
				ex2 = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
			}
			if (flag)
			{
				monitor.ExpectedFailure(ex2.Tag, e, monitorProperties);
			}
			if (flag2)
			{
				LogFileServiceException(apiMonitoringData.APIName, ex2.ErrorInformation.RESTfulErrorCode, e, ex2 is GeneralFileServiceException);
			}
			ex = ex2;
		}
		else if (e is FaultException<SearchServiceApplicationFault>)
		{
			FaultException<SearchServiceApplicationFault> ex10 = (FaultException<SearchServiceApplicationFault>)e;
			SearchServiceApplicationFault detail = ex10.Detail;
			string text4 = "NoDetail";
			string text5 = "NoDetail";
			string text6 = "NoDetail";
			if (detail != null)
			{
				text4 = detail.ErrorCode.ToString();
				text5 = ((object)detail.FaultType).ToString();
				text6 = detail.Message;
			}
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(36544794u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Received a FaultException from Search ({0},{1},{2})", text4, text5, text6);
			ex2 = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
			if (flag)
			{
				monitor.UnexpectedFailure(e, monitorProperties);
			}
			ex = ex2;
		}
		else
		{
			ex2 = new GeneralFileServiceException(apiMonitoringData, exposeMessageToClient: false, isExpected: false, e);
			if (flag)
			{
				monitor.UnexpectedFailure(e, monitorProperties);
			}
			ex = ex2;
		}
		return ex;
	}

	private static void LogFileServiceException(string callerMethod, string fileServiceErrorCode, Exception originalException, bool isGeneralException)
	{
		if (isGeneralException)
		{
			SPTracer.Instance.SendTraceTag(7647710u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Files api ran into a generic exception. CallerMethod : '{0}' FileServiceErrorCode : '{1}' OriginalException : {2}", callerMethod, fileServiceErrorCode, originalException.ToString());
		}
		else
		{
			SPTracer.Instance.SendTraceTag(7647711u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Files api ran into an exception. CallerMethod : '{0}' FileServiceErrorCode : '{1}' OriginalException : {2}", callerMethod, fileServiceErrorCode, originalException.ToString());
		}
	}
}
