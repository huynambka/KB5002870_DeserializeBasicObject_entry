using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml;
using Cobalt.Base;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class FssHttpError
{
	[AutoRandomEnum]
	public enum CsiError
	{
		Unknown = 0,
		ClockReversed = 614,
		FileTooLarge = 2004,
		QuotaExceeded = 2005,
		KnownVirus = 2008,
		GenericVirus = 2009,
		MinorVersionLimit = 2011
	}

	[AutoRandomEnum]
	public enum HResultError
	{
		[ExcludeFromRandom]
		Nil = 0,
		Unknown = -2147467259,
		Fail = -2147467259,
		FileNotFound = -2147024894,
		FileOversize = -2147024872,
		MissingRequiredProps = -2130575255,
		FileEncrypted = -2147217322,
		DuplicateValueFound = -2130575169,
		InvalidLookupParent = -2130575159,
		CanceledByEventHandler = -2130575223,
		VirusCleaned = -2130209275,
		CanaryError = -2130575252,
		AccessDenied = -2147024891,
		QuotaExceeded = -2130575282,
		LockRequestFail = -2147018887,
		UnsupportedFileType = -2130575176,
		Unmapped = int.MinValue
	}

	[AutoRandomEnum]
	public enum Win32Error
	{
		[ExcludeFromRandom]
		Nil = 0,
		Unknown = int.MaxValue,
		Unmapped = int.MinValue,
		FileNotFound = 2,
		PathNotFound = 3,
		SharingViolation = 32
	}

	[AutoRandomEnum]
	public enum CoauthError
	{
		UnknownNil = 0,
		FileAlreadyCheckedOutOnServer = 1,
		FileAlreadyLockedOnServer = 2,
		LockRequestFail = 3,
		DocumentCheckoutRequired = 4,
		FileNotLockedOnServer = 5,
		InvalidArgument = 7,
		IncompatibleVersion = 8,
		InvalidUrl = 9,
		FileNotExistsOrCannotBeCreated = 10,
		FileUnauthorizedAccess = 11,
		InvalidSubRequest = 12,
		SubRequestFail = 13,
		BlockedFileType = 14,
		InvalidWebUrl = 15,
		WebServiceTurnedOff = 16,
		Unknown = 17,
		CoauthRefBlobConcurrencyViolation = 18,
		NumberOfCoauthorsReachedMax = 19,
		InvalidCoauthSession = 20,
		MultipleClientsInCoauthSession = 21,
		ExitCoauthSessionAsConvertToExclusiveFailed = 22,
		LockNotConvertedAsCoauthDisabled = 23,
		ConvertToSchemaFailedFileCheckedOutByCurrentUser = 24,
		DependentRequestNotExecuted = 25,
		DependentOnlyOnSuccessRequestFailed = 26,
		DependentOnlyOnFailRequestSucceeded = 27,
		DependentOnlyOnNotSupportedRequestGetSupported = 28,
		InvalidRequestDependencyType = 29,
		IRMDocLibarysOnlySupportWebDAV = 31,
		EditorMetadataQuotaReached = 32,
		EditorMetadataStringExceedsLengthLimit = 33,
		EditorClientIdNotFound = 34,
		SiteReadOnlyMode = 35,
		CanaryError = 36,
		VersionNotFound = 37
	}

	private readonly Type _errorType;

	private readonly int _errorValue;

	private readonly string _message;

	private static readonly List<Tuple<ErrorValue, CsiError>> ErrorValueToCsiErrorMappings = new List<Tuple<ErrorValue, CsiError>>
	{
		new Tuple<ErrorValue, CsiError>(ErrorValue.QuotaExceeded, CsiError.QuotaExceeded),
		new Tuple<ErrorValue, CsiError>(ErrorValue.KnownVirus, CsiError.KnownVirus),
		new Tuple<ErrorValue, CsiError>(ErrorValue.GenericVirus, CsiError.GenericVirus),
		new Tuple<ErrorValue, CsiError>(ErrorValue.MinorVersionLimit, CsiError.MinorVersionLimit),
		new Tuple<ErrorValue, CsiError>(ErrorValue.BadKnowledge, CsiError.ClockReversed)
	};

	private static readonly List<Tuple<ErrorValue, HResultError>> ErrorValueToHResultErrorMappings = new List<Tuple<ErrorValue, HResultError>>
	{
		new Tuple<ErrorValue, HResultError>(ErrorValue.Nil, HResultError.Nil),
		new Tuple<ErrorValue, HResultError>(ErrorValue.FileTooLarge, HResultError.FileOversize),
		new Tuple<ErrorValue, HResultError>(ErrorValue.FileNotFound, HResultError.FileNotFound),
		new Tuple<ErrorValue, HResultError>(ErrorValue.MissingRequiredProps, HResultError.MissingRequiredProps),
		new Tuple<ErrorValue, HResultError>(ErrorValue.FileEncrypted, HResultError.FileEncrypted),
		new Tuple<ErrorValue, HResultError>(ErrorValue.DuplicateValueFound, HResultError.DuplicateValueFound),
		new Tuple<ErrorValue, HResultError>(ErrorValue.InvalidLookupParent, HResultError.InvalidLookupParent),
		new Tuple<ErrorValue, HResultError>(ErrorValue.CanceledByEventHandler, HResultError.CanceledByEventHandler),
		new Tuple<ErrorValue, HResultError>(ErrorValue.VirusCleaned, HResultError.VirusCleaned),
		new Tuple<ErrorValue, HResultError>(ErrorValue.CanaryError, HResultError.CanaryError),
		new Tuple<ErrorValue, HResultError>(ErrorValue.FileUnauthorizedAccess, HResultError.AccessDenied),
		new Tuple<ErrorValue, HResultError>(ErrorValue.QuotaExceeded, HResultError.QuotaExceeded),
		new Tuple<ErrorValue, HResultError>(ErrorValue.FileAlreadyLockedOnServer, HResultError.LockRequestFail),
		new Tuple<ErrorValue, HResultError>(ErrorValue.UnsupportedFileType, HResultError.UnsupportedFileType)
	};

	private static readonly List<Tuple<ErrorValue, Win32Error>> ErrorValueToWin32ErrorMappings = new List<Tuple<ErrorValue, Win32Error>>();

	private static readonly List<Tuple<ErrorValue, CoauthError, bool>> ErrorValueToCoauthErrorMappings = new List<Tuple<ErrorValue, CoauthError, bool>>
	{
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.FileUnauthorizedAccess, CoauthError.FileUnauthorizedAccess, item3: false),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.FileAlreadyLockedOnServer, CoauthError.FileAlreadyLockedOnServer, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.FileAlreadyCheckedOutOnServer, CoauthError.FileAlreadyCheckedOutOnServer, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.LockRequestFail, CoauthError.LockRequestFail, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.DocumentCheckoutRequired, CoauthError.DocumentCheckoutRequired, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.FileNotLockedOnServer, CoauthError.FileNotLockedOnServer, item3: false),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.InvalidArgument, CoauthError.InvalidArgument, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.IncompatibleVersion, CoauthError.IncompatibleVersion, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.InvalidUrl, CoauthError.InvalidUrl, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.FileNotFound, CoauthError.FileNotExistsOrCannotBeCreated, item3: false),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_InvalidSubRequest, CoauthError.InvalidSubRequest, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.RequestFailedForUnknownReason, CoauthError.SubRequestFail, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.BlockedFileType, CoauthError.BlockedFileType, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.InvalidWebUrl, CoauthError.InvalidWebUrl, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_WebServiceTurnedOff, CoauthError.WebServiceTurnedOff, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.CoauthRefBlobConcurrencyViolation, CoauthError.CoauthRefBlobConcurrencyViolation, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.NumberOfCoauthorsReachedMax, CoauthError.NumberOfCoauthorsReachedMax, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.InvalidCoauthSession, CoauthError.InvalidCoauthSession, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.MultipleClientsInCoauthSession, CoauthError.MultipleClientsInCoauthSession, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.ExitCoauthSessionAsConvertToExclusiveFailed, CoauthError.ExitCoauthSessionAsConvertToExclusiveFailed, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.LockNotConvertedAsCoauthDisabled, CoauthError.LockNotConvertedAsCoauthDisabled, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.ConvertToSchemaFailedFileCheckedOutByCurrentUser, CoauthError.ConvertToSchemaFailedFileCheckedOutByCurrentUser, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.IrmDocLibarysOnlySupportWebDav, CoauthError.IRMDocLibarysOnlySupportWebDAV, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_DependentRequestNotExecuted, CoauthError.DependentRequestNotExecuted, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_DependentOnlyOnSuccessRequestFailed, CoauthError.DependentOnlyOnSuccessRequestFailed, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_DependentOnlyOnFailRequestSucceeded, CoauthError.DependentOnlyOnFailRequestSucceeded, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.DependentOnlyOnNotSupportedRequestGetSupported, CoauthError.DependentOnlyOnNotSupportedRequestGetSupported, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.Deprecated_InvalidRequestDependencyType, CoauthError.InvalidRequestDependencyType, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.EditorMetadataQuotaReached, CoauthError.EditorMetadataQuotaReached, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.EditorClientIdNotFound, CoauthError.EditorClientIdNotFound, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.EditorMetadataStringExceedsLengthLimit, CoauthError.EditorMetadataStringExceedsLengthLimit, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.SiteReadOnlyMode, CoauthError.SiteReadOnlyMode, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.CanaryError, CoauthError.CanaryError, item3: true),
		new Tuple<ErrorValue, CoauthError, bool>(ErrorValue.VersionNotFound, CoauthError.VersionNotFound, item3: true)
	};

	public string Message => _message;

	public ErrorValue AsErrorValue
	{
		get
		{
			if (_errorType != typeof(ErrorValue))
			{
				if (DebugFlag.IsActive(35020))
				{
					Log.WriteTag(25252366u, ComponentId.ProtocolSerialization, Log.Level.Info, "ErrorNotExpressableAsCobaltError: _errorType={0}, _errorValue={1}", _errorType.Name, _errorValue);
				}
				if (DebugFlag.IsActive(35021))
				{
					Log.WriteTag(25252367u, ComponentId.ProtocolSerialization, Log.Level.Info, "Stack: {0}", new StackTrace().ToString());
				}
				return ErrorValue.ErrorNotExpressableAsCobaltError;
			}
			return (ErrorValue)_errorValue;
		}
	}

	public bool IsErrorValue => _errorType == typeof(ErrorValue);

	public CsiError AsCsiError
	{
		get
		{
			if (_errorType != typeof(CsiError))
			{
				return CsiError.Unknown;
			}
			return (CsiError)_errorValue;
		}
	}

	public bool IsCsiError => _errorType == typeof(CsiError);

	public HResultError AsHResultError
	{
		get
		{
			if (_errorType != typeof(HResultError))
			{
				return HResultError.Unknown;
			}
			return (HResultError)_errorValue;
		}
	}

	public bool IsHResultError => _errorType == typeof(HResultError);

	public Win32Error AsWin32Error
	{
		get
		{
			if (_errorType != typeof(Win32Error))
			{
				return Win32Error.Unknown;
			}
			return (Win32Error)_errorValue;
		}
	}

	public bool IsWin32Error => _errorType == typeof(Win32Error);

	public CoauthError AsCoauthError
	{
		get
		{
			if (_errorType != typeof(CoauthError))
			{
				return CoauthError.Unknown;
			}
			return (CoauthError)_errorValue;
		}
	}

	public bool IsCoauthError => _errorType == typeof(CoauthError);

	public static List<ErrorValue> ErrorValuesOfTypeCoauthError
	{
		get
		{
			List<ErrorValue> list = new List<ErrorValue>();
			foreach (Tuple<ErrorValue, CoauthError, bool> errorValueToCoauthErrorMapping in ErrorValueToCoauthErrorMappings)
			{
				list.Add(errorValueToCoauthErrorMapping.Item1);
			}
			return list;
		}
	}

	public static List<ErrorValue> ErrorValuesOfTypeHResultError
	{
		get
		{
			List<ErrorValue> list = new List<ErrorValue>();
			foreach (Tuple<ErrorValue, HResultError> errorValueToHResultErrorMapping in ErrorValueToHResultErrorMappings)
			{
				list.Add(errorValueToHResultErrorMapping.Item1);
			}
			return list;
		}
	}

	public static List<ErrorValue> ErrorValuesOfTypeCsiError
	{
		get
		{
			List<ErrorValue> list = new List<ErrorValue>();
			foreach (Tuple<ErrorValue, CsiError> errorValueToCsiErrorMapping in ErrorValueToCsiErrorMappings)
			{
				list.Add(errorValueToCsiErrorMapping.Item1);
			}
			return list;
		}
	}

	public static List<ErrorValue> ErrorValuesOfTypeWin32Error
	{
		get
		{
			List<ErrorValue> list = new List<ErrorValue>();
			foreach (Tuple<ErrorValue, Win32Error> errorValueToWin32ErrorMapping in ErrorValueToWin32ErrorMappings)
			{
				list.Add(errorValueToWin32ErrorMapping.Item1);
			}
			return list;
		}
	}

	public Type ErrorType => _errorType;

	public FssHttpError ChainedError { get; set; }

	public string SupplementalMessage { get; set; }

	public int RawErrorValue => _errorValue;

	[AutoRandomConstructor]
	public FssHttpError(ErrorValue error)
		: this(error, null)
	{
	}

	public FssHttpError(ErrorValue error, string message)
	{
		_errorType = typeof(ErrorValue);
		_errorValue = (int)((error < ErrorValue.FirstInternal) ? error : ErrorValue.InternalErrorMappingError);
		_message = message;
	}

	public FssHttpError(CsiError error)
		: this(error.GetType(), (int)error, null)
	{
	}

	public FssHttpError(CsiError error, string message)
		: this(error.GetType(), (int)error, message)
	{
	}

	public FssHttpError(HResultError error)
		: this(error.GetType(), (int)error, null)
	{
	}

	public FssHttpError(HResultError error, string message)
		: this(error.GetType(), (int)error, message)
	{
	}

	public FssHttpError(Win32Error error)
		: this(error.GetType(), (int)error, null)
	{
	}

	public FssHttpError(Win32Error error, string message)
		: this(error.GetType(), (int)error, message)
	{
	}

	public FssHttpError(CoauthError error)
		: this(error.GetType(), (int)error, null)
	{
	}

	public FssHttpError(CoauthError error, string message)
		: this(error.GetType(), (int)error, message)
	{
	}

	private FssHttpError(Type errorType, int errorValue, string message)
	{
		_errorType = errorType;
		_errorValue = errorValue;
		_message = message;
	}

	public bool IsError(ErrorValue errorValue)
	{
		if (_errorType == typeof(ErrorValue))
		{
			return _errorValue == (int)errorValue;
		}
		return false;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		return IsEqual((FssHttpError)right);
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(Hashing.Hash(_errorValue), _errorType.GetHashCode());
	}

	public static bool operator ==(FssHttpError compare1, FssHttpError compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.IsEqual(compare2);
	}

	public static bool operator !=(FssHttpError compare1, FssHttpError compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.IsEqual(compare2);
	}

	public bool IsEqual(FssHttpError error)
	{
		if (_errorType == error._errorType)
		{
			return _errorValue == error._errorValue;
		}
		return false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_errorType == typeof(HResultError) || _errorType == typeof(Win32Error))
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}.ErrorValue={2}", new object[3]
			{
				_errorType.Name,
				_errorType,
				((uint)_errorValue).ToString("X")
			});
		}
		else
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}.{1}", new object[2]
			{
				_errorType.Name,
				Enum.ToObject(_errorType, _errorValue)
			});
		}
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " ({0})", new object[1] { ChainedError });
		}
		return stringBuilder.ToString();
	}

	public static FssHttpError MapToFssHttpError(Error error, bool forBinaryProtocol = false)
	{
		if (error == null)
		{
			return null;
		}
		FssHttpError fssHttpError = null;
		if (forBinaryProtocol)
		{
			Tuple<ErrorValue, CsiError> tuple = ErrorValueToCsiErrorMappings.FirstOrDefault((Tuple<ErrorValue, CsiError> tuple5) => tuple5.Item1 == error.ErrorValue);
			if (tuple != null)
			{
				fssHttpError = new FssHttpError(tuple.Item2, error.Message);
			}
			if (fssHttpError == null)
			{
				Tuple<ErrorValue, HResultError> tuple2 = ErrorValueToHResultErrorMappings.FirstOrDefault((Tuple<ErrorValue, HResultError> tuple5) => tuple5.Item1 == error.ErrorValue);
				if (tuple2 != null)
				{
					fssHttpError = new FssHttpError(tuple2.Item2, error.Message);
				}
			}
			if (fssHttpError == null)
			{
				Tuple<ErrorValue, Win32Error> tuple3 = ErrorValueToWin32ErrorMappings.FirstOrDefault((Tuple<ErrorValue, Win32Error> tuple5) => tuple5.Item1 == error.ErrorValue);
				if (tuple3 != null)
				{
					fssHttpError = new FssHttpError(tuple3.Item2, error.Message);
				}
			}
		}
		if (fssHttpError == null)
		{
			Tuple<ErrorValue, CoauthError, bool> tuple4 = ErrorValueToCoauthErrorMappings.FirstOrDefault((Tuple<ErrorValue, CoauthError, bool> tuple5) => tuple5.Item1 == error.ErrorValue);
			if (tuple4 != null && (!forBinaryProtocol || tuple4.Item3))
			{
				fssHttpError = new FssHttpError(tuple4.Item2, error.Message);
			}
		}
		if (fssHttpError == null)
		{
			fssHttpError = new FssHttpError(error.ErrorValue, error.Message);
		}
		if (error.ChainedError != null)
		{
			fssHttpError.ChainedError = TranslateChainedToFssHttpError(error.ChainedError, forBinaryProtocol);
		}
		return fssHttpError;
	}

	public static FssHttpError TranslateChainedToFssHttpError(ErrorBase errorBase, bool forBinaryProtocol)
	{
		if (errorBase is Cobalt.Win32Error)
		{
			return new FssHttpError(typeof(Win32Error), (int)((Cobalt.Win32Error)errorBase).ErrorValue, errorBase.Message);
		}
		if (errorBase is Cobalt.HResultError)
		{
			return new FssHttpError(typeof(HResultError), (int)((Cobalt.HResultError)errorBase).ErrorValue, errorBase.Message);
		}
		if (errorBase is Error)
		{
			return MapToFssHttpError((Error)errorBase, forBinaryProtocol);
		}
		return null;
	}

	public static Error MapFromFssHttpError(FssHttpError error, bool forBinaryProtocol = false, bool includeChained = true)
	{
		if (error == null)
		{
			return null;
		}
		Error error2 = null;
		if (error.ErrorType == typeof(CsiError))
		{
			CsiError csiError = error.AsCsiError;
			Tuple<ErrorValue, CsiError> tuple = ErrorValueToCsiErrorMappings.FirstOrDefault((Tuple<ErrorValue, CsiError> tuple5) => tuple5.Item2 == csiError);
			if (tuple != null)
			{
				error2 = new Error(tuple.Item1, error.Message);
			}
		}
		if (error.ErrorType == typeof(HResultError))
		{
			HResultError hresultError = error.AsHResultError;
			Tuple<ErrorValue, HResultError> tuple2 = ErrorValueToHResultErrorMappings.FirstOrDefault((Tuple<ErrorValue, HResultError> tuple5) => tuple5.Item2 == hresultError);
			if (tuple2 != null)
			{
				error2 = new Error(tuple2.Item1, error.Message);
			}
		}
		if (error.ErrorType == typeof(Win32Error))
		{
			Win32Error win32Error = error.AsWin32Error;
			Tuple<ErrorValue, Win32Error> tuple3 = ErrorValueToWin32ErrorMappings.FirstOrDefault((Tuple<ErrorValue, Win32Error> tuple5) => tuple5.Item2 == win32Error);
			if (tuple3 != null)
			{
				error2 = new Error(tuple3.Item1, error.Message);
			}
		}
		if (error.ErrorType == typeof(CoauthError))
		{
			CoauthError coauthError = error.AsCoauthError;
			Tuple<ErrorValue, CoauthError, bool> tuple4 = ErrorValueToCoauthErrorMappings.FirstOrDefault((Tuple<ErrorValue, CoauthError, bool> tuple5) => tuple5.Item2 == coauthError);
			if (tuple4 != null && (!forBinaryProtocol || tuple4.Item3))
			{
				error2 = new Error(tuple4.Item1, error.Message);
			}
		}
		if (error2 == null)
		{
			error2 = new Error(error.AsErrorValue, error.Message);
		}
		if (error.ChainedError != null && includeChained)
		{
			error2.ChainedError = TranslateChainedFromFssHttpError(error.ChainedError);
		}
		if (includeChained && error2.ChainedError == null && string.IsNullOrWhiteSpace(error2.Message))
		{
			error2.ChainedError = TranslateChainedFromFssHttpError(error);
		}
		return error2;
	}

	public static ErrorBase TranslateChainedFromFssHttpError(FssHttpError error)
	{
		if (error == null)
		{
			return null;
		}
		if (error.ErrorType == typeof(Win32Error))
		{
			return new Cobalt.Win32Error((uint)error.AsWin32Error, error.SupplementalMessage);
		}
		if (error.ErrorType == typeof(HResultError))
		{
			return new Cobalt.HResultError((uint)error.AsHResultError, error.SupplementalMessage);
		}
		return MapFromFssHttpError(error, forBinaryProtocol: true, includeChained: false);
	}

	public static void WriteToXml(Error error, Request requestForDependencyNotSatisfied, bool writeHResultValue, XmlWriter xmlWriter)
	{
		FssHttpError fssHttpError = MapToFssHttpError(error);
		string text = null;
		if (fssHttpError.ErrorType == typeof(CoauthError))
		{
			text = fssHttpError.AsCoauthError.ToString();
		}
		else if (fssHttpError.ErrorType == typeof(ErrorValue) && requestForDependencyNotSatisfied != null && fssHttpError.IsError(ErrorValue.RequestDependencyNotSatisfied))
		{
			text = GetFssHttpDependencyResultErrorCode(requestForDependencyNotSatisfied);
		}
		else if (fssHttpError.ErrorType == typeof(ErrorValue))
		{
			text = fssHttpError.AsErrorValue.ToString();
		}
		xmlWriter.WriteAttributeString("ErrorCode", text ?? CoauthError.Unknown.ToString());
		if (!string.IsNullOrEmpty(fssHttpError.Message))
		{
			xmlWriter.WriteAttributeString("ErrorMessage", fssHttpError.Message);
		}
		uint num = 2147500037u;
		if (writeHResultValue && fssHttpError.ErrorType == typeof(HResultError))
		{
			num = (uint)fssHttpError.AsHResultError;
		}
		xmlWriter.WriteAttributeString("HResult", num.ToString(CultureInfo.InvariantCulture));
	}

	public static string GetFssHttpDependencyResultErrorCode(Request request)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (RequestDependency dependency in request.Dependencies)
		{
			if (dependency.ResultTrigger != null && dependency.ResultTrigger.ErrorValue == ErrorValue.RequestNotSupported && dependency.TriggerOnErrorIsFound)
			{
				if (request.DependencyType == RequestDependencyType.And)
				{
					return "DependentOnlyOnNotSupportedRequestGetSupported";
				}
				flag = true;
			}
			else if (dependency.ResultTrigger == null && dependency.TriggerOnErrorIsFound)
			{
				if (request.DependencyType == RequestDependencyType.And)
				{
					return "DependentOnlyOnSuccessRequestFailed";
				}
				flag2 = true;
			}
			else if (dependency.ResultTrigger == null && !dependency.TriggerOnErrorIsFound)
			{
				return "DependentOnlyOnFailRequestSucceeded";
			}
			if (flag && flag2)
			{
				return "DependentOnlyOnSuccessRequestFailed";
			}
		}
		return "DependentRequestNotExecuted";
	}
}
