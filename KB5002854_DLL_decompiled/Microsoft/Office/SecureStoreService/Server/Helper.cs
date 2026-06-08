using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.ServiceModel;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.SecureStoreService.Server;

internal static class Helper
{
	private static readonly Type[] expectedTypes = new Type[17]
	{
		typeof(SecureStoreTicket),
		typeof(SecureStoreDbCredentials),
		typeof(SecureStoreDbCertificateCredential),
		typeof(SecureStoreCredentialsNotFoundException),
		typeof(SecureStoreServiceCredentialsNotFoundException),
		typeof(SecureStoreServiceClaim),
		typeof(List<SecureStoreServiceClaim>),
		typeof(SerializableSecureStoreCredential),
		typeof(SerializableSecureStoreCredentialCollection),
		typeof(SecureStoreCredentialType),
		typeof(SecureStoreDbCredentialType),
		typeof(Guid),
		typeof(Uri),
		typeof(string),
		typeof(bool),
		typeof(int),
		typeof(byte[])
	};

	internal static Version CurrentContextProxyVersion
	{
		get
		{
			Version result = new Version("14.0.0.0");
			if (OperationContext.Current != null && OperationContext.Current.IncomingMessageHeaders.FindHeader("ProxyVersion", "SecureStore") != -1)
			{
				string header = OperationContext.Current.IncomingMessageHeaders.GetHeader<string>("ProxyVersion", "SecureStore");
				result = new Version(header);
			}
			return result;
		}
	}

	internal static void ValidateString(string validationStr, int maxLength, string locStringId, bool doNullCheck, string parameterName)
	{
		if (doNullCheck && string.IsNullOrEmpty(validationStr))
		{
			throw new ArgumentNullException(parameterName);
		}
		if (validationStr.Length > maxLength)
		{
			string message = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString(locStringId), new object[2] { validationStr.Length, maxLength });
			throw new ArgumentException(message, parameterName);
		}
	}

	internal static byte[] GetBinarySerializedValue(object value)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using MemoryStream memoryStream = new MemoryStream(512);
		binaryFormatter.Serialize(memoryStream, value);
		return memoryStream.ToArray();
	}

	internal static T DeserializeBinaryIntoObject<T>(byte[] serializedValue, bool useDefaultIfNull)
	{
		if (serializedValue == null)
		{
			throw new ArgumentNullException("serializedValue");
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(expectedTypes), allowAllEnums: true, null);
		using MemoryStream serializationStream = new MemoryStream(serializedValue);
		try
		{
			object obj = binaryFormatter.Deserialize(serializationStream);
			if (useDefaultIfNull && obj == null)
			{
				return default(T);
			}
			return (T)obj;
		}
		catch (SerializationException ex)
		{
			ULS.SendTraceTag(1701604658u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to deserialize object : " + ex.ToString());
			throw;
		}
		catch (InvalidCastException ex2)
		{
			ULS.SendTraceTag(1701604659u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Unable to deserialize object : " + ex2.ToString());
			throw new SerializationException(ex2.Message, ex2);
		}
	}

	internal static void ValidateSqlReturnValue(SqlCommand command, SqlParameter paramReturn, SqlParameter paramCredentialManagementUrl, string applicationId)
	{
		if (paramReturn.Value == null || (int)paramReturn.Value == 0)
		{
			return;
		}
		string errorMessage = DbErrorCode.GetErrorMessage((int)paramReturn.Value, applicationId);
		ULS.SendTraceTag(1701604660u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SQL command failed: Sproc name: {0}, Application Id: {1}, Error code: {2:X}, Error message: {3}", command.CommandText, applicationId ?? string.Empty, (int)paramReturn.Value, errorMessage));
		if ((int)paramReturn.Value == -2140995583)
		{
			Uri url = null;
			if (paramCredentialManagementUrl != null)
			{
				string text = paramCredentialManagementUrl.Value as string;
				if (!string.IsNullOrEmpty(text))
				{
					try
					{
						url = new Uri(text, UriKind.RelativeOrAbsolute);
					}
					catch (UriFormatException ex)
					{
						ULS.SendTraceTag(1701604661u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, ex.ToString());
					}
				}
			}
			throw new SecureStoreServiceCredentialsNotFoundException(errorMessage, applicationId, url).GetFaultException();
		}
		if ((int)paramReturn.Value == -2140994416)
		{
			throw new SecureStoreServiceTargetApplicationNotFoundException(errorMessage, applicationId).GetFaultException();
		}
		throw new SecureStoreServiceException(errorMessage).GetFaultException();
	}

	internal static void ValidateConnectionSettingsSqlReturnValue(SqlCommand command, SqlParameter paramReturn, string connectionSettingsName, string applicationId = null, SqlParameter paramCredentialManagementUrl = null)
	{
		if (paramReturn.Value == null || (int)paramReturn.Value == 0)
		{
			return;
		}
		int num = (int)paramReturn.Value;
		if (applicationId != null && num != -2140987392 && num != -2140987391)
		{
			ValidateSqlReturnValue(command, paramReturn, paramCredentialManagementUrl, applicationId);
			return;
		}
		string errorMessage = DbErrorCode.GetErrorMessage((int)paramReturn.Value, connectionSettingsName);
		ULS.SendTraceTag(804621u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SQL command failed: Sproc name: {0}, ConnectionSettings Name: {1}, Error code: {2:X}, Error message: {3}", command.CommandText, connectionSettingsName ?? string.Empty, (int)paramReturn.Value, errorMessage));
		switch (num)
		{
		case -2140987391:
			throw new ConnectionSettingsNotFoundException(errorMessage).GetFaultException();
		case -2140987392:
			throw new SecureStoreServiceConnectionSettingsAlreadyExistException(errorMessage).GetFaultException();
		default:
			throw new SecureStoreServiceException(errorMessage).GetFaultException();
		}
	}

	internal static void ValidateEncryptionStatusReturnValue(SPSqlCommand command, string currentOperation)
	{
		if (command.ReturnValueParam != null && command.ReturnValue == -2140991483)
		{
			ULS.SendTraceTag(2451089u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Medium, "Unable to perform operation, key change is in progress.");
			throw new SecureStoreServiceException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("Sss_ReEncryptionInProgress"), new object[1] { currentOperation })).GetFaultException();
		}
	}

	internal static void ThrowSecureStoreServiceExceptionFromSqlException(SqlException e, Guid partitionId, string applicationId)
	{
		ULS.SendTraceTag(1701604662u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SqlException for :" + partitionId.ToString() + ":" + applicationId + Environment.NewLine + e.ToString());
		string message = Resources.ResourceManager.GetString("Sss_SqlError_New");
		throw new SecureStoreServiceException(message).GetFaultException();
	}

	internal static void ThrowSecureStoreServiceExceptionFromSqlException(SqlException e)
	{
		ULS.SendTraceTag(1701604663u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, e.ToString());
		string message = Resources.ResourceManager.GetString("Sss_SqlError_New");
		throw new SecureStoreServiceException(message).GetFaultException();
	}

	[Conditional("DEBUG")]
	internal static void Enter(object item, string method)
	{
		string output = "Entering " + item.GetType().Name + "." + method;
		ULS.SendTraceTag(1701604664u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, output);
	}

	[Conditional("DEBUG")]
	internal static void Leave(object item, string method)
	{
		string output = "Leaving " + item.GetType().Name + "." + method;
		ULS.SendTraceTag(1701604665u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, output);
	}

	internal static bool EqualsByteArray(byte[] a, byte[] b)
	{
		if (a == null && b == null)
		{
			return true;
		}
		if (a != null && b != null && a.Length == b.Length)
		{
			return EqualsByteArray(a, b, a.Length);
		}
		return false;
	}

	internal static bool EqualsByteArray(byte[] a, byte[] b, int length)
	{
		if ((a == null && b != null) || (a != null && b == null))
		{
			return false;
		}
		if (Math.Min(a.Length, b.Length) != length)
		{
			return false;
		}
		for (int i = 0; i < length; i++)
		{
			if (a[i] != b[i])
			{
				return false;
			}
		}
		return true;
	}
}
