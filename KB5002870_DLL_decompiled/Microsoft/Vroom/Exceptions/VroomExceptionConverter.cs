using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Services.Client;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.ExceptionHandling;
using Cobalt;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Vroom.Application.Formatter;
using Microsoft.Vroom.Extensions;
using WinLive.SkyShared.Infrastructure.Utilities.Threading.Tasks;

namespace Microsoft.Vroom.Exceptions;

public class VroomExceptionConverter : IVroomExceptionConverter
{
	private static readonly VroomExceptionHandler Handler;

	private static readonly HttpConfiguration Configuration;

	public Func<ExceptionHandlerContext, bool> ExposeInternalDetails => (ExceptionHandlerContext context) => false;

	public IDictionary<Type, Func<Exception, VroomServiceException>> Converters
	{
		get
		{
			Dictionary<Type, Func<Exception, VroomServiceException>> dictionary = new Dictionary<Type, Func<Exception, VroomServiceException>>();
			dictionary.Add(typeof(ClientServiceException), MapClientServiceException);
			dictionary.Add(typeof(COMException), MapCOMException);
			dictionary.Add(typeof(DirectoryNotFoundException), MapDirectoryNotFoundException);
			dictionary.Add(typeof(ErrorException), MapCobaltException);
			dictionary.Add(typeof(FileNotFoundException), MapFileNotFoundException);
			dictionary.Add(typeof(HttpException), MapHttpException);
			dictionary.Add(typeof(HttpListenerException), MapHttpListenerException);
			dictionary.Add(typeof(InvalidOperationException), MapInvalidOperationException);
			dictionary.Add(typeof(PathTooLongException), MapPathTooLongException);
			dictionary.Add(typeof(SPBITSSessionInProgressException), MapSPBITSSessionInProgressException);
			dictionary.Add(typeof(SPException), MapSPException);
			dictionary.Add(typeof(SPFileCheckOutException), MapSPFileCheckOutException);
			dictionary.Add(typeof(SPFileLockException), MapSPFileLockException);
			dictionary.Add(typeof(SPOAuthException), MapSPOAuthException);
			dictionary.Add(typeof(SPQueryThrottledException), MapSPQueryThrottledException);
			dictionary.Add(typeof(SPResourceBudgetExceededException), MapSPResourceBudgetExceededException);
			dictionary.Add(typeof(TimeoutException), MapTimeoutException);
			dictionary.Add(typeof(UnauthorizedAccessException), MapUnauthorizedAccessException);
			return dictionary;
		}
	}

	static VroomExceptionConverter()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		ISelma val = Selma.Get<ISelma>();
		Handler = new VroomExceptionHandler(val, (IVroomExceptionConverter)(object)new VroomExceptionConverter());
		Configuration = new HttpConfiguration();
		((Collection<MediaTypeFormatter>)(object)Configuration.Formatters).Clear();
		((Collection<MediaTypeFormatter>)(object)Configuration.Formatters).Add((MediaTypeFormatter)new VroomErrorMediaTypeFormatter());
	}

	public static HttpResponseMessage GetErrorResponseFromException(Exception ex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		ISelmaScope val = Selma.Get<ISelmaScope>();
		try
		{
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage();
			HttpRequestMessageExtensions.SetConfiguration(httpRequestMessage, Configuration);
			ExceptionContext val2 = new ExceptionContext(ex, new ExceptionContextCatchBlock("VroomExceptionHandler", true, false), httpRequestMessage);
			HttpRequestContext val3 = new HttpRequestContext();
			val3.Configuration = Configuration;
			val2.RequestContext = val3;
			ExceptionHandlerContext val4 = new ExceptionHandlerContext(val2);
			((ExceptionHandler)Handler).Handle(val4);
			return TaskExtensions.RunToCompletion<HttpResponseMessage>(val4.Result.ExecuteAsync(default(CancellationToken)), -1, default(CancellationToken));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public VroomServiceException MapClientServiceException(Exception ex)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		if (!(ex is ClientServiceException ex2))
		{
			return null;
		}
		if (ex2.ErrorInformation != null)
		{
			switch (ex2.ErrorInformation.HttpStatusCode)
			{
			case HttpStatusCode.BadRequest:
				return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(25195205u));
			case HttpStatusCode.NotAcceptable:
				return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(25195206u));
			case HttpStatusCode.UnsupportedMediaType:
				return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168140u));
			case HttpStatusCode.MethodNotAllowed:
				return (VroomServiceException)(object)ExceptionExtensions.ID<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168141u));
			case HttpStatusCode.NotModified:
				return (VroomServiceException)(object)ExceptionExtensions.ID<NotModifiedVroomException>(new NotModifiedVroomException(), TaggingUtilities.ReserveTag(24168142u));
			case HttpStatusCode.PreconditionFailed:
				return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceModifiedVroomException>(new ResourceModifiedVroomException((ErrorType)0, ex, (string)null, (string)null), TaggingUtilities.ReserveTag(24168143u));
			}
		}
		return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(24168144u));
	}

	public VroomServiceException MapCobaltException(Exception ex)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		if (!(ex is ErrorException ex2))
		{
			return null;
		}
		switch (ex2.Error.ErrorValue)
		{
		case ErrorValue.SiteReadOnlyMode:
			return (VroomServiceException)(object)new SiteReadOnlyVroomException((ErrorType)0, ex2, 120L).ID<SiteReadOnlyVroomException>(TaggingUtilities.ReserveTag(36794578u));
		case ErrorValue.QuotaExceeded:
			return (VroomServiceException)(object)ExceptionExtensions.ID<QuotaLimitReachedVroomException>(new QuotaLimitReachedVroomException((ErrorType)0, (Exception)ex2, (string)null), TaggingUtilities.ReserveTag(24168145u));
		case ErrorValue.CannotAddDataNonContiguousData:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRangeVroomException>(new InvalidRangeVroomException((ErrorType)0, (Exception)ex2, (long?)null, (string)null), TaggingUtilities.ReserveTag(24168146u));
		case ErrorValue.StoreBusyRetryLater:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ThrottledRequestVroomException>(new ThrottledRequestVroomException((ErrorType)1, (Exception)ex2, (long?)120L, (string)null), TaggingUtilities.ReserveTag(24168147u));
		case ErrorValue.FileTooLarge:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MaxFileSizeExceededVroomException>(new MaxFileSizeExceededVroomException((ErrorType)0, (Exception)ex2, (string)null), TaggingUtilities.ReserveTag(24168148u));
		case ErrorValue.FileUnauthorizedAccess:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, (Exception)ex2, "You do not have authorization to access the file")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(24168149u));
		case ErrorValue.FileNotFound:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)ex2, (string)null), TaggingUtilities.ReserveTag(25195207u));
		case ErrorValue.UnhandledException:
		{
			uint tag = ex2.Error.Tag;
			if (tag == 33850697)
			{
				return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)ex2, (string)null), TaggingUtilities.ReserveTag(36794579u));
			}
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(36794580u));
		}
		default:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(24168150u));
		}
	}

	public VroomServiceException MapCOMException(Exception ex)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		if (!(ex is COMException ex2))
		{
			return null;
		}
		if (ex2.ErrorCode == -2130247151 || ex2.ErrorCode == SPWin32ErrorHelper.HresultFromWin32(2u))
		{
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168151u));
		}
		return (VroomServiceException)((uint)ex2.ErrorCode switch
		{
			2147943395u => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195208u)), 
			2147943629u => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195209u)), 
			2147942438u => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195210u)), 
			_ => MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(24168152u)), 
		});
	}

	public VroomServiceException MapDirectoryNotFoundException(Exception ex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168153u));
	}

	public VroomServiceException MapFileNotFoundException(Exception ex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168154u));
	}

	public VroomServiceException MapHttpException(Exception ex)
	{
		if (!(ex is HttpException ex2))
		{
			return null;
		}
		uint errorCode = (uint)ex2.ErrorCode;
		if (errorCode == 2147943629u)
		{
			return (VroomServiceException)(object)new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195211u));
		}
		return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195212u));
	}

	public VroomServiceException MapHttpListenerException(Exception ex)
	{
		if (!(ex is HttpListenerException { NativeErrorCode: var nativeErrorCode }))
		{
			return null;
		}
		return (VroomServiceException)(nativeErrorCode switch
		{
			1 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195213u)), 
			22 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195214u)), 
			64 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195215u)), 
			121 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195216u)), 
			995 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195217u)), 
			1229 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195218u)), 
			1236 => new ClientDisconnectedVroomException().ID<ClientDisconnectedVroomException>(TaggingUtilities.ReserveTag(25195219u)), 
			_ => MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195220u)), 
		});
	}

	public VroomServiceException MapInvalidOperationException(Exception ex)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected I4, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		if (!(ex is InvalidOperationException ex2))
		{
			return null;
		}
		if (ex2.Data["SPResourceString"] is string text)
		{
			switch (text)
			{
			case "FileSizeOverLimit":
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)ex2, "Cross-site operations cannot be performed on files larger than 50MiB")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(25174273u));
			case "WebHookTooManySubscriptionsForResource":
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)ex2, "Maximum number of subscriptions has been reached")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(25174274u));
			}
		}
		bool flag = false;
		if (ex2 is WebException && ex2.Message.IndexOf("429", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			flag = true;
		}
		if ((ex2 is DataServiceQueryException || ex2 is DataServiceClientException) && ex2.Message.IndexOf("Too Many Requests", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			flag = true;
		}
		object obj = ex2.Data["GetSpecialFolderUrlFailure"];
		if (obj != null)
		{
			SaveToOneDriveFailure val = (SaveToOneDriveFailure)obj;
			switch ((int)val)
			{
			case 2:
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, (Exception)ex2, "Only the owner can create this special folder")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(24168155u));
			case 0:
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)ex2, "Folder creation is disabled in this drive")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(24168156u));
			case 1:
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, (Exception)ex2, "Special folders are not supported on this drive")).ID<NotSupportedVroomException>(TaggingUtilities.ReserveTag(24168157u));
			}
		}
		if (flag)
		{
			return (VroomServiceException)(object)ExceptionExtensions.ID<ThrottledRequestVroomException>(new ThrottledRequestVroomException((ErrorType)0, (Exception)ex2, (long?)null, (string)null), TaggingUtilities.ReserveTag(24168158u));
		}
		return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)ex2, (string)null), TaggingUtilities.ReserveTag(24168159u));
	}

	public VroomServiceException MapPathTooLongException(Exception ex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<PathIsTooLongVroomException>(new PathIsTooLongVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168160u));
	}

	public VroomServiceException MapSPBITSSessionInProgressException(Exception ex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, ex, "An upload session already exists for this file")).ID<NameAlreadyExistsVroomException>(TaggingUtilities.ReserveTag(35131933u));
	}

	public VroomServiceException MapSPException(Exception ex)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_09bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Expected O, but got Unknown
		//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e8: Expected O, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Expected O, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected O, but got Unknown
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Expected O, but got Unknown
		//IL_059e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Expected O, but got Unknown
		//IL_072b: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Expected O, but got Unknown
		//IL_062e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Expected O, but got Unknown
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Expected O, but got Unknown
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Expected O, but got Unknown
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ff: Expected O, but got Unknown
		//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Expected O, but got Unknown
		//IL_0803: Unknown result type (might be due to invalid IL or missing references)
		//IL_0817: Expected O, but got Unknown
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_076f: Expected O, but got Unknown
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e2: Expected O, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected O, but got Unknown
		//IL_0a04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Expected O, but got Unknown
		//IL_0a41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4b: Expected O, but got Unknown
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected O, but got Unknown
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Expected O, but got Unknown
		//IL_0b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b69: Expected O, but got Unknown
		//IL_070e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Expected O, but got Unknown
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_065a: Expected O, but got Unknown
		//IL_07a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b7: Expected O, but got Unknown
		//IL_0987: Unknown result type (might be due to invalid IL or missing references)
		//IL_0991: Expected O, but got Unknown
		//IL_09a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Expected O, but got Unknown
		//IL_0a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a84: Expected O, but got Unknown
		//IL_0ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Expected O, but got Unknown
		//IL_0a9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa5: Expected O, but got Unknown
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Expected O, but got Unknown
		//IL_0a5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Expected O, but got Unknown
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected O, but got Unknown
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0757: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Expected O, but got Unknown
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Expected O, but got Unknown
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Expected O, but got Unknown
		//IL_0b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Expected O, but got Unknown
		//IL_065e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Expected O, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ee: Expected O, but got Unknown
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae8: Expected O, but got Unknown
		//IL_0773: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Expected O, but got Unknown
		//IL_08f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Expected O, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_091f: Expected O, but got Unknown
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0937: Expected O, but got Unknown
		//IL_0953: Unknown result type (might be due to invalid IL or missing references)
		//IL_0967: Expected O, but got Unknown
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Expected O, but got Unknown
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Expected O, but got Unknown
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		//IL_0833: Unknown result type (might be due to invalid IL or missing references)
		//IL_0847: Expected O, but got Unknown
		//IL_084b: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Expected O, but got Unknown
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Expected O, but got Unknown
		//IL_087b: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Expected O, but got Unknown
		//IL_0893: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Expected O, but got Unknown
		//IL_08ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Expected O, but got Unknown
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d7: Expected O, but got Unknown
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Expected O, but got Unknown
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Expected O, but got Unknown
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Expected O, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d6: Expected O, but got Unknown
		//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a00: Expected O, but got Unknown
		SPException ex2 = (SPException)(object)((ex is SPException) ? ex : null);
		if (ex2 == null)
		{
			return null;
		}
		string text2;
		if (((Exception)(object)ex2).Data["SPResourceString"] is string text && (text2 = text) != null && text2 == "HiddenAttributeUpdateNotAllowed")
		{
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, "Hidden cannot be updated on this column definition")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(25174275u));
		}
		switch (ex2.ErrorCode)
		{
		case -2147213282:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, "Schema mismatch between source and target lists.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(36766529u));
		case -2130575247:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, (Exception)(object)ex2, "Access to this site has been blocked. Please contact the administrator to resolve this problem.")).ID<ResourceLockedVroomException>(TaggingUtilities.ReserveTag(24168161u));
		case -2130245273:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, (Exception)(object)ex2, "Access to this site has been blocked. Please contact the administrator to resolve this problem.")).ID<ResourceLockedVroomException>(TaggingUtilities.ReserveTag(36766530u));
		case -2130245274:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, (Exception)(object)ex2, "Access to this site has been blocked. Please contact the administrator to resolve this problem.")).ID<ResourceLockedVroomException>(TaggingUtilities.ReserveTag(36766531u));
		case -2146232060:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ServiceNotAvailableVroomException>(new ServiceNotAvailableVroomException((ErrorType)1, (Exception)(object)ex2, (long?)null, (string)null), TaggingUtilities.ReserveTag(36794581u));
		case -2130575223:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, (Exception)(object)ex2, "Request was cancelled by event received. If attempting to delete a non-empty folder, it's possible that it's on hold")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(24168162u));
		case -2147352567:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195221u));
		case -2130209278:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195222u));
		case -2130209277:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195223u));
		case -2130209268:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195224u));
		case -2130209267:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195225u));
		case -2130209266:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195226u));
		case -2130209265:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195227u));
		case -2130209264:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195228u));
		case -2130209263:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195229u));
		case -2130209262:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(25195230u));
		case -2130209261:
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(24168163u));
		case -2130247151:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195231u));
		case -2130575322:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195232u));
		case -2130575338:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195233u));
		case -2130575276:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195234u));
		case -2130575320:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195235u));
		case -2130575246:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195264u));
		case -2130575220:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195265u));
		case -2130245371:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195266u));
		case -2146232832:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168192u));
		case -2130575339:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceModifiedVroomException>(new ResourceModifiedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null, (string)null), TaggingUtilities.ReserveTag(25195267u));
		case -2130575305:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceModifiedVroomException>(new ResourceModifiedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null, (string)null), TaggingUtilities.ReserveTag(25195268u));
		case -2130246326:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceModifiedVroomException>(new ResourceModifiedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null, (string)null), TaggingUtilities.ReserveTag(25195269u));
		case -2130247161:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceModifiedVroomException>(new ResourceModifiedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null, (string)null), TaggingUtilities.ReserveTag(24168193u));
		case -2147018894:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195270u));
		case -2147018887:
			return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168194u));
		case -2130245249:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (Exception)(object)ex2, "The specified item name is incompatible with a similar name on an existing item.")).ID<NameAlreadyExistsVroomException>(TaggingUtilities.ReserveTag(24966044u));
		case -2130575142:
			return (VroomServiceException)(object)ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195271u));
		case -2130575257:
			return (VroomServiceException)(object)ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195272u));
		case -2130575342:
			return (VroomServiceException)(object)ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195273u));
		case -2147024816:
			return (VroomServiceException)(object)ExceptionExtensions.ID<NameAlreadyExistsVroomException>(new NameAlreadyExistsVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168195u));
		case -2130575155:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195274u));
		case -2130247142:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195275u));
		case -2130247165:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195276u));
		case -2130247163:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195277u));
		case -2130575245:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168196u));
		case -2130575312:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195278u));
		case -2130209276:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195279u));
		case -2130209275:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195280u));
		case -2130209274:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195281u));
		case -2130209273:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195282u));
		case -2130209272:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195283u));
		case -2130209271:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195284u));
		case -2130209270:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195285u));
		case -2130209269:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195286u));
		case -2130209260:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195287u));
		case -2147217328:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195288u));
		case -2147217327:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195289u));
		case -2147217326:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195290u));
		case -2147217323:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195291u));
		case -2147217325:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195292u));
		case -2147217324:
			return (VroomServiceException)(object)ExceptionExtensions.ID<MalwareDetectedVroomException>(new MalwareDetectedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168197u));
		case -2130575132:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "The feature has been disabled. Please contact your admin to get it enabled.")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(24168198u));
		case -2130575131:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168199u));
		case -2130239147:
			return (VroomServiceException)(object)ExceptionExtensions.ID<QuotaLimitReachedVroomException>(new QuotaLimitReachedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195293u));
		case -2130245277:
			return (VroomServiceException)(object)ExceptionExtensions.ID<QuotaLimitReachedVroomException>(new QuotaLimitReachedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195294u));
		case -2130575282:
			return (VroomServiceException)(object)ExceptionExtensions.ID<QuotaLimitReachedVroomException>(new QuotaLimitReachedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25195295u));
		case -2147023080:
			return (VroomServiceException)(object)ExceptionExtensions.ID<QuotaLimitReachedVroomException>(new QuotaLimitReachedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(24168200u));
		case -2130239096:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "Document has too many minor versions.")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(25195296u));
		case -2147024742:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "Document has too many minor versions.")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(24168201u));
		case -2130575225:
			return (VroomServiceException)(object)ExceptionExtensions.ID<NotSupportedVroomException>(new NotSupportedVroomException((ErrorType)0, (Exception)(object)ex2, (string)null), TaggingUtilities.ReserveTag(25572825u));
		case -2130575126:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "Only 1 workitem is allowed per document library.")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(25572826u));
		case -2130575124:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "Versioning must be enabled for restore feature.")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(34996997u));
		case -2130575125:
			return (VroomServiceException)(object)ExceptionExtensions.ID<InvalidRangeVroomException>(new InvalidRangeVroomException((ErrorType)0, (Exception)(object)ex2, (long?)null, (string)null), TaggingUtilities.ReserveTag(25572827u));
		case -2147023636:
			return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NotAllowedVroomException>(new NotAllowedVroomException((ErrorType)0, (Exception)(object)ex2, "This operation has been disabled by policy")).ID<NotAllowedVroomException>(TaggingUtilities.ReserveTag(34996998u));
		case -2130575358:
			try
			{
				Uri uri = new Uri(ex.Message);
				return (VroomServiceException)(object)ExceptionExtensions.ID<PermanentRedirectVroomException>(new PermanentRedirectVroomException(uri), TaggingUtilities.ReserveTag(36508184u));
			}
			catch (UriFormatException)
			{
				return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(36508185u));
			}
		default:
			if (ex.Message.Contains("Exception from HRESULT: 0x80131904"))
			{
				return (VroomServiceException)(object)ExceptionExtensions.ID<ServiceNotAvailableVroomException>(new ServiceNotAvailableVroomException((ErrorType)1, ex, (long?)null, (string)null), TaggingUtilities.ReserveTag(36794582u));
			}
			return MapUnknownException(ex).ID<VroomServiceException>(TaggingUtilities.ReserveTag(24168202u));
		}
	}

	public VroomServiceException MapSPFileCheckOutException(Exception ex)
	{
		return (VroomServiceException)(object)new ResourceCheckedOutVroomException((ErrorType)0, ex).ID<ResourceCheckedOutVroomException>(TaggingUtilities.ReserveTag(24168203u));
	}

	public VroomServiceException MapSPFileLockException(Exception ex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ResourceLockedVroomException>(new ResourceLockedVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168204u));
	}

	public VroomServiceException MapSPOAuthException(Exception ex)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected I4, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected O, but got Unknown
		SPOAuthException ex2 = (SPOAuthException)(object)((ex is SPOAuthException) ? ex : null);
		if (Enum.IsDefined(typeof(SPOAuthErrorCode), ((SPException)ex2).ErrorCode))
		{
			VroomServiceException ex3 = null;
			SPOAuthErrorCode val = (SPOAuthErrorCode)((SPException)ex2).ErrorCode;
			SPOAuthErrorCode val2 = val;
			if ((int)val2 != 0)
			{
				switch (val2 - 3000000)
				{
				default:
					switch (val2 - 3001000)
					{
					case 4:
						ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidRoleVroomException>(new InvalidRoleVroomException((ErrorType)0, ex, ex2.Description)).ID<InvalidRoleVroomException>(TaggingUtilities.ReserveTag(36282466u));
						goto end_IL_003f;
					case 3:
						ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidScopeVroomException>(new InvalidScopeVroomException((ErrorType)0, ex, ex2.Description)).ID<InvalidScopeVroomException>(TaggingUtilities.ReserveTag(36282467u));
						goto end_IL_003f;
					case 2:
						ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<MultipleUsersFoundVroomException>(new MultipleUsersFoundVroomException((ErrorType)0, ex, ex2.Description)).ID<MultipleUsersFoundVroomException>(TaggingUtilities.ReserveTag(36282500u));
						goto end_IL_003f;
					case 1:
						ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<NoUserFoundVroomException>(new NoUserFoundVroomException((ErrorType)0, ex, ex2.Description)).ID<NoUserFoundVroomException>(TaggingUtilities.ReserveTag(36282501u));
						goto end_IL_003f;
					case 5:
						goto end_IL_003f;
					}
					goto case 4;
				case 2:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<ExpiredTokenVroomException>(new ExpiredTokenVroomException((ErrorType)0, ex, ex2.Description)).ID<ExpiredTokenVroomException>(TaggingUtilities.ReserveTag(36282463u));
					break;
				case 7:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InternalAuthErrorVroomException>(new InternalAuthErrorVroomException((ErrorType)0, ex, ex2.Description)).ID<InternalAuthErrorVroomException>(TaggingUtilities.ReserveTag(36282464u));
					break;
				case 3:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidAudienceUriVroomException>(new InvalidAudienceUriVroomException((ErrorType)0, ex, ex2.Description)).ID<InvalidAudienceUriVroomException>(TaggingUtilities.ReserveTag(36282465u));
					break;
				case 6:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidSignatureVroomException>(new InvalidSignatureVroomException((ErrorType)0, ex, ex2.Description)).ID<InvalidSignatureVroomException>(TaggingUtilities.ReserveTag(36282496u));
					break;
				case 1:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<InvalidTokenVroomException>(new InvalidTokenVroomException((ErrorType)0, ex, ex2.Description)).ID<InvalidTokenVroomException>(TaggingUtilities.ReserveTag(36282497u));
					break;
				case 11:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<IssuerNameAndNameIdMismatchVroomException>(new IssuerNameAndNameIdMismatchVroomException((ErrorType)0, ex, ex2.Description)).ID<IssuerNameAndNameIdMismatchVroomException>(TaggingUtilities.ReserveTag(36282498u));
					break;
				case 10:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<MissingTrustedForDelegationClaimVroomException>(new MissingTrustedForDelegationClaimVroomException((ErrorType)0, ex, ex2.Description)).ID<MissingTrustedForDelegationClaimVroomException>(TaggingUtilities.ReserveTag(36282499u));
					break;
				case 0:
					ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<SslIsRequiredVroomException>(new SslIsRequiredVroomException((ErrorType)0, ex, ex2.Description)).ID<SslIsRequiredVroomException>(TaggingUtilities.ReserveTag(36282503u));
					break;
				case 4:
				case 5:
				case 8:
				case 9:
					{
						if (ex2.HttpStatusCode == 403)
						{
							ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, ex, ex2.Description)).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(36282505u));
						}
						else if (ex2.HttpStatusCode == 401)
						{
							ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<UnauthenticatedVroomException>(new UnauthenticatedVroomException((ErrorType)0, ex, ex2.Description)).ID<UnauthenticatedVroomException>(TaggingUtilities.ReserveTag(36282506u));
						}
						break;
					}
					end_IL_003f:
					break;
				}
			}
			else
			{
				ex3 = (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<UnauthenticatedVroomException>(new UnauthenticatedVroomException((ErrorType)0, ex, ex2.Description)).ID<UnauthenticatedVroomException>(TaggingUtilities.ReserveTag(36282504u));
			}
			if (ex3 != null)
			{
				return ex3;
			}
		}
		return MapSPException((Exception)(object)ex2).ID<VroomServiceException>(TaggingUtilities.ReserveTag(36282507u));
	}

	public VroomServiceException MapSPQueryThrottledException(Exception ex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ThrottledRequestVroomException>(new ThrottledRequestVroomException((ErrorType)0, ex, (long?)null, (string)null), TaggingUtilities.ReserveTag(24168205u));
	}

	public VroomServiceException MapSPResourceBudgetExceededException(Exception ex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ActivityLimitReachedVroomException>(new ActivityLimitReachedVroomException((ErrorType)0, ex, (long?)null, (string)null), TaggingUtilities.ReserveTag(24168206u));
	}

	public VroomServiceException MapUnauthorizedAccessException(Exception ex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<UnauthenticatedVroomException>(new UnauthenticatedVroomException((ErrorType)0, ex, (string)null), TaggingUtilities.ReserveTag(24168207u));
	}

	public VroomServiceException MapTimeoutException(Exception ex)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		return (VroomServiceException)(object)ExceptionExtensions.ID<ServiceNotAvailableVroomException>(new ServiceNotAvailableVroomException((ErrorType)1, ex, (long?)null, (string)null), TaggingUtilities.ReserveTag(36794583u));
	}

	public VroomServiceException MapUnknownException(Exception ex)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		int errorCode = DeploymentLogger.GetErrorCode(ex, 0);
		int num = errorCode;
		if (num == -2146232060)
		{
			if (ex.Message.Contains("Please retry the connection later."))
			{
				return (VroomServiceException)(object)FluentExtensions.ExposeMessageToPublic<ServiceNotAvailableVroomException>(new ServiceNotAvailableVroomException((ErrorType)1, ex, (long?)null, ex.Message)).ID<ServiceNotAvailableVroomException>(TaggingUtilities.ReserveTag(36794584u));
			}
			return (VroomServiceException)(object)ExceptionExtensions.ID<GeneralVroomException>(new GeneralVroomException((ErrorType)1, ex, (string)null), TaggingUtilities.ReserveTag(36794585u));
		}
		return (VroomServiceException)new GeneralVroomException((ErrorType)1, ex, (string)null);
	}
}
