using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Reflection;
using System.Resources;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using System.Security;
using System.Security.AccessControl;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.Error;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class Error : ErrorBase, ICobaltSerializable, IEquatable<Error>, ICloneable
{
	private static readonly Guid UnhandledExceptionKillSwitchId = new Guid("{6B13DB46-0FF3-4D45-BE93-900E74834E31}");

	private static readonly Guid StackKillSwitch = new Guid("{719DCA81-54CD-4DA0-BFD0-FCD5BD5F5A66}");

	private readonly ErrorValue _errorValue;

	private uint _tag;

	private static readonly Dictionary<Type, ErrorValue> ExceptionTypeToValue = new Dictionary<Type, ErrorValue>
	{
		{
			typeof(AccessViolationException),
			ErrorValue.ClrException_System_AccessViolationException
		},
		{
			typeof(AppDomainUnloadedException),
			ErrorValue.ClrException_System_AppDomainUnloadedException
		},
		{
			typeof(ArgumentException),
			ErrorValue.ClrException_System_ArgumentException
		},
		{
			typeof(ArgumentNullException),
			ErrorValue.ClrException_System_ArgumentNullException
		},
		{
			typeof(ArgumentOutOfRangeException),
			ErrorValue.ClrException_System_ArgumentOutOfRangeException
		},
		{
			typeof(ArithmeticException),
			ErrorValue.ClrException_System_ArithmeticException
		},
		{
			typeof(ArrayTypeMismatchException),
			ErrorValue.ClrException_System_ArrayTypeMismatchException
		},
		{
			typeof(BadImageFormatException),
			ErrorValue.ClrException_System_BadImageFormatException
		},
		{
			typeof(CannotUnloadAppDomainException),
			ErrorValue.ClrException_System_CannotUnloadAppDomainException
		},
		{
			typeof(KeyNotFoundException),
			ErrorValue.ClrException_System_Collections_Generic_KeyNotFoundException
		},
		{
			typeof(CheckoutException),
			ErrorValue.ClrException_System_ComponentModel_Design_CheckoutException
		},
		{
			typeof(InvalidAsynchronousStateException),
			ErrorValue.ClrException_System_ComponentModel_InvalidAsynchronousStateException
		},
		{
			typeof(InvalidEnumArgumentException),
			ErrorValue.ClrException_System_ComponentModel_InvalidEnumArgumentException
		},
		{
			typeof(LicenseException),
			ErrorValue.ClrException_System_ComponentModel_LicenseException
		},
		{
			typeof(WarningException),
			ErrorValue.ClrException_System_ComponentModel_WarningException
		},
		{
			typeof(Win32Exception),
			ErrorValue.ClrException_System_ComponentModel_Win32Exception
		},
		{
			typeof(ConfigurationException),
			ErrorValue.ClrException_System_Configuration_ConfigurationException
		},
		{
			typeof(ContextMarshalException),
			ErrorValue.ClrException_System_ContextMarshalException
		},
		{
			typeof(DataMisalignedException),
			ErrorValue.ClrException_System_DataMisalignedException
		},
		{
			typeof(DivideByZeroException),
			ErrorValue.ClrException_System_DivideByZeroException
		},
		{
			typeof(DllNotFoundException),
			ErrorValue.ClrException_System_DllNotFoundException
		},
		{
			typeof(DuplicateWaitObjectException),
			ErrorValue.ClrException_System_DuplicateWaitObjectException
		},
		{
			typeof(EntryPointNotFoundException),
			ErrorValue.ClrException_System_EntryPointNotFoundException
		},
		{
			typeof(FieldAccessException),
			ErrorValue.ClrException_System_FieldAccessException
		},
		{
			typeof(FormatException),
			ErrorValue.ClrException_System_FormatException
		},
		{
			typeof(CultureNotFoundException),
			ErrorValue.ClrException_System_Globalization_CultureNotFoundException
		},
		{
			typeof(IndexOutOfRangeException),
			ErrorValue.ClrException_System_IndexOutOfRangeException
		},
		{
			typeof(InsufficientExecutionStackException),
			ErrorValue.ClrException_System_InsufficientExecutionStackException
		},
		{
			typeof(InsufficientMemoryException),
			ErrorValue.ClrException_System_InsufficientMemoryException
		},
		{
			typeof(InvalidCastException),
			ErrorValue.ClrException_System_InvalidCastException
		},
		{
			typeof(InvalidOperationException),
			ErrorValue.ClrException_System_InvalidOperationException
		},
		{
			typeof(InvalidProgramException),
			ErrorValue.ClrException_System_InvalidProgramException
		},
		{
			typeof(DirectoryNotFoundException),
			ErrorValue.ClrException_System_IO_DirectoryNotFoundException
		},
		{
			typeof(DriveNotFoundException),
			ErrorValue.ClrException_System_IO_DriveNotFoundException
		},
		{
			typeof(EndOfStreamException),
			ErrorValue.ClrException_System_IO_EndOfStreamException
		},
		{
			typeof(FileLoadException),
			ErrorValue.ClrException_System_IO_FileLoadException
		},
		{
			typeof(FileNotFoundException),
			ErrorValue.ClrException_System_IO_FileNotFoundException
		},
		{
			typeof(InternalBufferOverflowException),
			ErrorValue.ClrException_System_IO_InternalBufferOverflowException
		},
		{
			typeof(InvalidDataException),
			ErrorValue.ClrException_System_IO_InvalidDataException
		},
		{
			typeof(IOException),
			ErrorValue.ClrException_System_IO_IOException
		},
		{
			typeof(PathTooLongException),
			ErrorValue.ClrException_System_IO_PathTooLongException
		},
		{
			typeof(PipeException),
			ErrorValue.ClrException_System_IO_PipeException
		},
		{
			typeof(MemberAccessException),
			ErrorValue.ClrException_System_MemberAccessException
		},
		{
			typeof(MethodAccessException),
			ErrorValue.ClrException_System_MethodAccessException
		},
		{
			typeof(MissingFieldException),
			ErrorValue.ClrException_System_MissingFieldException
		},
		{
			typeof(MissingMemberException),
			ErrorValue.ClrException_System_MissingMemberException
		},
		{
			typeof(MissingMethodException),
			ErrorValue.ClrException_System_MissingMethodException
		},
		{
			typeof(MulticastNotSupportedException),
			ErrorValue.ClrException_System_MulticastNotSupportedException
		},
		{
			typeof(CookieException),
			ErrorValue.ClrException_System_Net_CookieException
		},
		{
			typeof(HttpListenerException),
			ErrorValue.ClrException_System_Net_HttpListenerException
		},
		{
			typeof(NetworkInformationException),
			ErrorValue.ClrException_System_Net_NetworkInformation_NetworkInformationException
		},
		{
			typeof(PingException),
			ErrorValue.ClrException_System_Net_NetworkInformation_PingException
		},
		{
			typeof(ProtocolViolationException),
			ErrorValue.ClrException_System_Net_ProtocolViolationException
		},
		{
			typeof(SocketException),
			ErrorValue.ClrException_System_Net_Sockets_SocketException
		},
		{
			typeof(WebException),
			ErrorValue.ClrException_System_Net_WebException
		},
		{
			typeof(WebSocketException),
			ErrorValue.ClrException_System_Net_WebSockets_WebSocketException
		},
		{
			typeof(NotFiniteNumberException),
			ErrorValue.ClrException_System_NotFiniteNumberException
		},
		{
			typeof(NotImplementedException),
			ErrorValue.ClrException_System_NotImplementedException
		},
		{
			typeof(NotSupportedException),
			ErrorValue.ClrException_System_NotSupportedException
		},
		{
			typeof(NullReferenceException),
			ErrorValue.ClrException_System_NullReferenceException
		},
		{
			typeof(ObjectDisposedException),
			ErrorValue.ClrException_System_ObjectDisposedException
		},
		{
			typeof(OperationCanceledException),
			ErrorValue.ClrException_System_OperationCanceledException
		},
		{
			typeof(OutOfMemoryException),
			ErrorValue.ClrException_System_OutOfMemoryException
		},
		{
			typeof(OverflowException),
			ErrorValue.ClrException_System_OverflowException
		},
		{
			typeof(PlatformNotSupportedException),
			ErrorValue.ClrException_System_PlatformNotSupportedException
		},
		{
			typeof(RankException),
			ErrorValue.ClrException_System_RankException
		},
		{
			typeof(AmbiguousMatchException),
			ErrorValue.ClrException_System_Reflection_AmbiguousMatchException
		},
		{
			typeof(CustomAttributeFormatException),
			ErrorValue.ClrException_System_Reflection_CustomAttributeFormatException
		},
		{
			typeof(ReflectionTypeLoadException),
			ErrorValue.ClrException_System_Reflection_ReflectionTypeLoadException
		},
		{
			typeof(MissingManifestResourceException),
			ErrorValue.ClrException_System_Resources_MissingManifestResourceException
		},
		{
			typeof(MissingSatelliteAssemblyException),
			ErrorValue.ClrException_System_Resources_MissingSatelliteAssemblyException
		},
		{
			typeof(COMException),
			ErrorValue.ClrException_System_Runtime_InteropServices_COMException
		},
		{
			typeof(ExternalException),
			ErrorValue.ClrException_System_Runtime_InteropServices_ExternalException
		},
		{
			typeof(InvalidComObjectException),
			ErrorValue.ClrException_System_Runtime_InteropServices_InvalidComObjectException
		},
		{
			typeof(InvalidOleVariantTypeException),
			ErrorValue.ClrException_System_Runtime_InteropServices_InvalidOleVariantTypeException
		},
		{
			typeof(MarshalDirectiveException),
			ErrorValue.ClrException_System_Runtime_InteropServices_MarshalDirectiveException
		},
		{
			typeof(SafeArrayRankMismatchException),
			ErrorValue.ClrException_System_Runtime_InteropServices_SafeArrayRankMismatchException
		},
		{
			typeof(SafeArrayTypeMismatchException),
			ErrorValue.ClrException_System_Runtime_InteropServices_SafeArrayTypeMismatchException
		},
		{
			typeof(SEHException),
			ErrorValue.ClrException_System_Runtime_InteropServices_SEHException
		},
		{
			typeof(RemotingException),
			ErrorValue.ClrException_System_Runtime_Remoting_RemotingException
		},
		{
			typeof(RemotingTimeoutException),
			ErrorValue.ClrException_System_Runtime_Remoting_RemotingTimeoutException
		},
		{
			typeof(ServerException),
			ErrorValue.ClrException_System_Runtime_Remoting_ServerException
		},
		{
			typeof(SerializationException),
			ErrorValue.ClrException_System_Runtime_Serialization_SerializationException
		},
		{
			typeof(PrivilegeNotHeldException),
			ErrorValue.ClrException_System_Security_AccessControl_PrivilegeNotHeldException
		},
		{
			typeof(AuthenticationException),
			ErrorValue.ClrException_System_Security_Authentication_AuthenticationException
		},
		{
			typeof(InvalidCredentialException),
			ErrorValue.ClrException_System_Security_Authentication_InvalidCredentialException
		},
		{
			typeof(CryptographicException),
			ErrorValue.ClrException_System_Security_Cryptography_CryptographicException
		},
		{
			typeof(CryptographicUnexpectedOperationException),
			ErrorValue.ClrException_System_Security_Cryptography_CryptographicUnexpectedOperationException
		},
		{
			typeof(HostProtectionException),
			ErrorValue.ClrException_System_Security_HostProtectionException
		},
		{
			typeof(PolicyException),
			ErrorValue.ClrException_System_Security_Policy_PolicyException
		},
		{
			typeof(IdentityNotMappedException),
			ErrorValue.ClrException_System_Security_Principal_IdentityNotMappedException
		},
		{
			typeof(SecurityException),
			ErrorValue.ClrException_System_Security_SecurityException
		},
		{
			typeof(VerificationException),
			ErrorValue.ClrException_System_Security_VerificationException
		},
		{
			typeof(XmlSyntaxException),
			ErrorValue.ClrException_System_Security_XmlSyntaxException
		},
		{
			typeof(ActionNotSupportedException),
			ErrorValue.ClrException_System_ServiceModel_ActionNotSupportedException
		},
		{
			typeof(AddressAccessDeniedException),
			ErrorValue.ClrException_System_ServiceModel_AddressAccessDeniedException
		},
		{
			typeof(AddressAlreadyInUseException),
			ErrorValue.ClrException_System_ServiceModel_AddressAlreadyInUseException
		},
		{
			typeof(RedirectionException),
			ErrorValue.ClrException_System_ServiceModel_Channels_RedirectionException
		},
		{
			typeof(RetryException),
			ErrorValue.ClrException_System_ServiceModel_Channels_RetryException
		},
		{
			typeof(ChannelTerminatedException),
			ErrorValue.ClrException_System_ServiceModel_ChannelTerminatedException
		},
		{
			typeof(CommunicationException),
			ErrorValue.ClrException_System_ServiceModel_CommunicationException
		},
		{
			typeof(CommunicationObjectAbortedException),
			ErrorValue.ClrException_System_ServiceModel_CommunicationObjectAbortedException
		},
		{
			typeof(CommunicationObjectFaultedException),
			ErrorValue.ClrException_System_ServiceModel_CommunicationObjectFaultedException
		},
		{
			typeof(FilterInvalidBodyAccessException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_FilterInvalidBodyAccessException
		},
		{
			typeof(InvalidBodyAccessException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_InvalidBodyAccessException
		},
		{
			typeof(MessageFilterException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_MessageFilterException
		},
		{
			typeof(MultipleFilterMatchesException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_MultipleFilterMatchesException
		},
		{
			typeof(NavigatorInvalidBodyAccessException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_NavigatorInvalidBodyAccessException
		},
		{
			typeof(XPathNavigatorException),
			ErrorValue.ClrException_System_ServiceModel_Dispatcher_XPathNavigatorException
		},
		{
			typeof(EndpointNotFoundException),
			ErrorValue.ClrException_System_ServiceModel_EndpointNotFoundException
		},
		{
			typeof(FaultException),
			ErrorValue.ClrException_System_ServiceModel_FaultException
		},
		{
			typeof(InvalidMessageContractException),
			ErrorValue.ClrException_System_ServiceModel_InvalidMessageContractException
		},
		{
			typeof(MessageHeaderException),
			ErrorValue.ClrException_System_ServiceModel_MessageHeaderException
		},
		{
			typeof(MsmqException),
			ErrorValue.ClrException_System_ServiceModel_MsmqException
		},
		{
			typeof(MsmqPoisonMessageException),
			ErrorValue.ClrException_System_ServiceModel_MsmqPoisonMessageException
		},
		{
			typeof(PoisonMessageException),
			ErrorValue.ClrException_System_ServiceModel_PoisonMessageException
		},
		{
			typeof(ProtocolException),
			ErrorValue.ClrException_System_ServiceModel_ProtocolException
		},
		{
			typeof(QuotaExceededException),
			ErrorValue.ClrException_System_ServiceModel_QuotaExceededException
		},
		{
			typeof(ExpiredSecurityTokenException),
			ErrorValue.ClrException_System_ServiceModel_Security_ExpiredSecurityTokenException
		},
		{
			typeof(MessageSecurityException),
			ErrorValue.ClrException_System_ServiceModel_Security_MessageSecurityException
		},
		{
			typeof(SecurityAccessDeniedException),
			ErrorValue.ClrException_System_ServiceModel_Security_SecurityAccessDeniedException
		},
		{
			typeof(SecurityNegotiationException),
			ErrorValue.ClrException_System_ServiceModel_Security_SecurityNegotiationException
		},
		{
			typeof(ServerTooBusyException),
			ErrorValue.ClrException_System_ServiceModel_ServerTooBusyException
		},
		{
			typeof(ServiceActivationException),
			ErrorValue.ClrException_System_ServiceModel_ServiceActivationException
		},
		{
			typeof(StackOverflowException),
			ErrorValue.ClrException_System_StackOverflowException
		},
		{
			typeof(DecoderFallbackException),
			ErrorValue.ClrException_System_Text_DecoderFallbackException
		},
		{
			typeof(EncoderFallbackException),
			ErrorValue.ClrException_System_Text_EncoderFallbackException
		},
		{
			typeof(RegexMatchTimeoutException),
			ErrorValue.ClrException_System_Text_RegularExpressions_RegexMatchTimeoutException
		},
		{
			typeof(AbandonedMutexException),
			ErrorValue.ClrException_System_Threading_AbandonedMutexException
		},
		{
			typeof(SemaphoreFullException),
			ErrorValue.ClrException_System_Threading_SemaphoreFullException
		},
		{
			typeof(SynchronizationLockException),
			ErrorValue.ClrException_System_Threading_SynchronizationLockException
		},
		{
			typeof(TaskCanceledException),
			ErrorValue.ClrException_System_Threading_Tasks_TaskCanceledException
		},
		{
			typeof(ThreadAbortException),
			ErrorValue.ClrException_System_Threading_ThreadAbortException
		},
		{
			typeof(ThreadInterruptedException),
			ErrorValue.ClrException_System_Threading_ThreadInterruptedException
		},
		{
			typeof(ThreadStartException),
			ErrorValue.ClrException_System_Threading_ThreadStartException
		},
		{
			typeof(ThreadStateException),
			ErrorValue.ClrException_System_Threading_ThreadStateException
		},
		{
			typeof(TimeoutException),
			ErrorValue.ClrException_System_TimeoutException
		},
		{
			typeof(TypeAccessException),
			ErrorValue.ClrException_System_TypeAccessException
		},
		{
			typeof(TypeInitializationException),
			ErrorValue.ClrException_System_TypeInitializationException
		},
		{
			typeof(TypeLoadException),
			ErrorValue.ClrException_System_TypeLoadException
		},
		{
			typeof(TypeUnloadedException),
			ErrorValue.ClrException_System_TypeUnloadedException
		},
		{
			typeof(UnauthorizedAccessException),
			ErrorValue.ClrException_System_UnauthorizedAccessException
		},
		{
			typeof(UriFormatException),
			ErrorValue.ClrException_System_UriFormatException
		},
		{
			typeof(UriTemplateMatchException),
			ErrorValue.ClrException_System_UriTemplateMatchException
		},
		{
			typeof(XmlSchemaException),
			ErrorValue.ClrException_System_Xml_Schema_XmlSchemaException
		},
		{
			typeof(XmlSchemaInferenceException),
			ErrorValue.ClrException_System_Xml_Schema_XmlSchemaInferenceException
		},
		{
			typeof(XmlSchemaValidationException),
			ErrorValue.ClrException_System_Xml_Schema_XmlSchemaValidationException
		},
		{
			typeof(XmlException),
			ErrorValue.ClrException_System_Xml_XmlException
		},
		{
			typeof(XPathException),
			ErrorValue.ClrException_System_Xml_XPath_XPathException
		},
		{
			typeof(XsltCompileException),
			ErrorValue.ClrException_System_Xml_Xsl_XsltCompileException
		},
		{
			typeof(XsltException),
			ErrorValue.ClrException_System_Xml_Xsl_XsltException
		}
	};

	public ErrorValue ErrorValue => _errorValue;

	public uint Tag => _tag;

	public ErrorBase ChainedError { get; set; }

	public int RawErrorValue => (int)_errorValue;

	[AutoRandomConstructor]
	public Error(ErrorValue errorValue, uint tag = 0u)
		: this(errorValue, null)
	{
		_tag = tag;
	}

	public Error(ErrorValue errorValue, string message, uint tag = 0u)
		: base(message)
	{
		_errorValue = errorValue;
		_tag = tag;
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
		return Equals((Error)right);
	}

	public override int GetHashCode()
	{
		return (int)_errorValue;
	}

	public object Clone()
	{
		return this;
	}

	public static bool operator ==(Error compare1, Error compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(Error compare1, Error compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if ((object)compare1 == null || (object)compare2 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public bool Equals(Error error)
	{
		if (error != null)
		{
			return _errorValue == error._errorValue;
		}
		return false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_errorValue);
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(" ({0})", ChainedError);
		}
		return stringBuilder.ToString();
	}

	public override string ToNumericalString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((uint)_errorValue);
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(" ({0})", ChainedError.ToNumericalString());
		}
		return stringBuilder.ToString();
	}

	public override string ToVerboseString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Value=");
		stringBuilder.Append(_errorValue);
		if (Tag != 0)
		{
			stringBuilder.Append(", Tag=0x");
			stringBuilder.Append(Tag.ToString("x8"));
		}
		if (!string.IsNullOrWhiteSpace(base.Message))
		{
			stringBuilder.Append(", Message=");
			stringBuilder.Append(base.Message);
		}
		if (ChainedError != null)
		{
			stringBuilder.AppendFormat(", Chained=({0})", ChainedError.ToVerboseString());
		}
		return stringBuilder.ToString();
	}

	public static Error Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		Error error = new Error(rootElement.ErrorValue, rootElement.Message, checked((uint)rootElement.Tag));
		if (rootElement.ChainedCobaltError != null)
		{
			error.ChainedError = rootElement.ChainedCobaltError;
		}
		else if (rootElement.ChainedSingleValueError != null)
		{
			error.ChainedError = rootElement.ChainedSingleValueError;
		}
		return error;
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new RootElement
		{
			ErrorValue = ErrorValue,
			Message = base.Message,
			Tag = Tag,
			ChainedCobaltError = ((ChainedError is Error) ? ((Error)ChainedError) : null),
			ChainedSingleValueError = ((ChainedError is SingleValueErrorBase) ? ((SingleValueErrorBase)ChainedError) : null)
		}, idOfRootElement);
	}

	public static Error FromException(Exception exception)
	{
		if (KillSwitch.IsActive(UnhandledExceptionKillSwitchId, "3/13/2018", "UnhandledExceptionKillSwitchId"))
		{
			exception = exception ?? new Exception("Unknown exception");
			if (exception is ErrorException ex)
			{
				return ex.Error;
			}
			Error error = new Error(ErrorValue.UnhandledException, $"Exception={exception.GetType().FullName}");
			error.ChainedError = new HResultError((uint)exception.HResult, exception.Message);
			return error;
		}
		if (exception is ErrorException ex2)
		{
			return ex2.Error;
		}
		ErrorValue errorValue = ((exception != null) ? MapExceptionToErrorValue(exception) : ErrorValue.InternalImplementationFailure48);
		Error error2 = new Error(errorValue, MapExceptionToMessage(exception, includeCallstack: true));
		if (exception != null)
		{
			error2.ChainedError = new HResultError((uint)exception.HResult, exception.Message);
		}
		return error2;
	}

	public static ErrorValue MapExceptionToErrorValue(Exception exception)
	{
		if (exception == null)
		{
			throw new ArgumentNullException("exception");
		}
		if (!ExceptionTypeToValue.TryGetValue(exception.GetType(), out var value))
		{
			return ErrorValue.ClrException_NotMapped;
		}
		return value;
	}

	public static string MapExceptionToMessage(Exception exception, bool includeCallstack)
	{
		if (exception != null)
		{
			string text = null;
			if (!KillSwitch.IsActive(StackKillSwitch, "3/13/2018", "StackKillSwitch") && includeCallstack)
			{
				text = exception.StackTrace;
			}
			return string.Format("Exception={0}, Message={1}{2}", exception.GetType().FullName, exception.Message, (text == null) ? "" : (", Stack=" + text));
		}
		return "FromException with null exception";
	}

	public void EnsureTagSet(uint tag)
	{
		if (_tag == 0)
		{
			_tag = tag;
		}
	}
}
