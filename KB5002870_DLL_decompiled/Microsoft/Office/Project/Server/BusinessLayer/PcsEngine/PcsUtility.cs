using System;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

internal static class PcsUtility
{
	private static uint _defaultChunkSize = 8192u;

	internal static void ValidateArgument(object argument, string argumentName)
	{
		if (argument == null)
		{
			throw new ArgumentNullException(argumentName);
		}
	}

	internal static void ValidateStringArgument(string argument, string argumentName)
	{
		if (string.IsNullOrEmpty(argument))
		{
			throw new ArgumentNullException(argumentName);
		}
	}

	internal static void CopyStream(Stream source, Stream dest)
	{
		CopyStream(source, dest, fResetSource: true, _defaultChunkSize);
	}

	internal static void CopyStream(Stream source, Stream dest, bool fResetSource)
	{
		CopyStream(source, dest, fResetSource, _defaultChunkSize);
	}

	internal static void CopyStream(Stream source, Stream dest, bool fResetSource, uint chunkSize)
	{
		ValidateArgument(source, "source");
		ValidateArgument(dest, "dest");
		byte[] array = new byte[chunkSize];
		int num = 0;
		if (fResetSource)
		{
			source.Seek(0L, SeekOrigin.Begin);
		}
		while ((num = source.Read(array, 0, array.Length)) > 0)
		{
			dest.Write(array, 0, num);
		}
	}

	internal static IPlatformContext GetPlatformContextFromOperationContext()
	{
		string value = null;
		if (TryGetMessageHeaderValue<string>("ContextInfoWithClaimsHeader", "http://Microsoft.Office.Project.Server", OperationContext.Current.IncomingMessageHeaders, out value))
		{
			ContextInfoWithClaimsHeader contextInfoWithClaimsHeader = ContextInfoWithClaimsHeader.DeserializeFromString(value);
			if (contextInfoWithClaimsHeader == null)
			{
				throw new PcsManagerException("no valid headers found to extract context info with claims from");
			}
			try
			{
				IPlatformContext result = ContextFactory.CreatePlatformContextFromHeader(contextInfoWithClaimsHeader);
				ULS.SendTraceTag(2446107u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Verbose, "successfully created platform context from headers");
				return result;
			}
			catch (Exception ex)
			{
				if (ex is SqlException || ex.InnerException is SqlException)
				{
					SqlException ex2 = ex as SqlException;
					string text = ((ex2 == null || !ex2.IsReadOnlyException()) ? string.Format(CultureInfo.InvariantCulture, "CalcServiceManager : SQLException thrown while trying to get IPlatformContext") : string.Format(CultureInfo.InvariantCulture, "CalcServiceManager : SQLException - DB is in read only mode."));
					throw new FaultException<CalcServiceFault>(new CalcServiceFault(CalcServiceFaultType.SqlException, text + ex2.ToString()), text);
				}
				throw;
			}
		}
		throw new PcsManagerException("no headers found to extract platform context from");
	}

	private static bool TryGetMessageHeaderValue<T>(string headerName, string headerNamespace, MessageHeaders messageHeaders, out T value)
	{
		value = default(T);
		int num = messageHeaders.FindHeader(headerName, headerNamespace);
		if (num == -1)
		{
			return false;
		}
		try
		{
			value = messageHeaders.GetHeader<T>(num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2446108u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception when retreiving message header value. Ignored, considering the header does not have a value! ex = {0}", ex);
			return false;
		}
		return true;
	}

	internal static bool GetSiteInactive(Guid siteId)
	{
		return QueueUtils.IsSiteInactive(siteId);
	}

	internal static void RunActionWithIgnoreExceptionPredicate(Action action, Predicate<Exception> ignoreExceptionPredicate)
	{
		QueueUtils.RunActionWithIgnoreExceptionPredicate(action, ignoreExceptionPredicate);
	}
}
