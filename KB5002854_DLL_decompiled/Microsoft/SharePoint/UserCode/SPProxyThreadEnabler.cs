using System;
using System.Runtime.Remoting.Messaging;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

internal static class SPProxyThreadEnabler
{
	[ThreadStatic]
	private static int s_ProxyCallCount;

	[ThreadStatic]
	private static Guid s_CorrelationId;

	internal static bool InProxyCall
	{
		get
		{
			if (SPUserCodeContext.Current.Role == SPUserCodeContextRole.WorkerProcessProxy)
			{
				return s_ProxyCallCount > 0;
			}
			return false;
		}
	}

	internal static void Enter(string fullyQualifiedClassName, string methodName)
	{
		if (s_ProxyCallCount != 0)
		{
			TryLogProxyCallCount(TaggingUtilities.ReserveTag(18720026u), s_ProxyCallCount);
		}
		s_ProxyCallCount++;
		TryStartCorrelationId(fullyQualifiedClassName, methodName);
		SPCallContextIdClone.Clone(SPCallContextId.Current, fullyQualifiedClassName, methodName);
	}

	internal static void Leave(string fullyQualifiedClassName, string methodName)
	{
		if (1 != s_ProxyCallCount)
		{
			TryLogProxyCallCount(TaggingUtilities.ReserveTag(18720027u), s_ProxyCallCount);
		}
		s_ProxyCallCount--;
		SPCallContextIdClone.Clear();
		TryEndCorrelationId(fullyQualifiedClassName, methodName);
	}

	internal static void TryStartCorrelationId(string fullyQualifiedClassName, string methodName)
	{
		try
		{
			StartCorrelationId();
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901970u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Entering sandbox proxy call to class and method,{0},{1}", fullyQualifiedClassName, methodName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6901971u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to set the call context correlation Id. Operation will continue. Exception: {0}", ex.ToString());
		}
	}

	private static void TryEndCorrelationId(string fullyQualifiedClassName, string methodName)
	{
		try
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901972u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Leaving sandbox proxy call to class and method,{0},{1}", fullyQualifiedClassName, methodName);
			}
			EndCorrelationId();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6901973u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to end the call context correlation Id. Operation will continue. Exception: {0}", ex.ToString());
		}
	}

	private static Guid TryGetCorrelationId()
	{
		Guid result = Guid.Empty;
		try
		{
			result = GetCorrelationId();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6901974u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler was unable to get the call context correlation Id. Operation will continue. Exception: {0}", ex.ToString());
		}
		return result;
	}

	private static void StartCorrelationId()
	{
		if (!s_CorrelationId.Equals(Guid.Empty))
		{
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid.Equals(s_CorrelationId))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901975u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler correlation Id ({0}) and current correlation Id are the same. Will not start a new correlation", s_CorrelationId);
				}
				return;
			}
			ULS.SendTraceTag(6901976u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Unexpected, "Sandbox proxy thread enabler correlation Id ({0}) and current correlation Id ({1}) are different. Previous correlation was not ended properly, so will start new correlation.", s_CorrelationId, guid);
			s_CorrelationId = Guid.Empty;
		}
		Guid guid2 = TryGetCorrelationId();
		if (!guid2.Equals(Guid.Empty))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901977u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler will set the correlation id to {0}. Current correlation Id is {1}", guid2, ULS.CorrelationGetVisibleID());
			}
			ULS.CorrelationCloseExistingAndStartNew(guid2);
			s_CorrelationId = guid2;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901978u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler sets correlation id to {0}.", guid2);
			}
		}
	}

	private static void EndCorrelationId()
	{
		if (!s_CorrelationId.Equals(Guid.Empty))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901979u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler will end the correlation id. Call context correlation Id is {0}. Current correlation Id is {1}", s_CorrelationId, ULS.CorrelationGetVisibleID());
			}
			s_CorrelationId = Guid.Empty;
			ULS.CorrelationEnd();
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6901980u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is not set. Did not attempt to end the correlation. Current correlation Id is {0}", ULS.CorrelationGetVisibleID());
		}
	}

	private static Guid GetCorrelationId()
	{
		if (CallContext.GetData("SP_USERCODE_CORRELATIONID_CONTEXT_ID") is SPUserCodeCorrelationIdContext { CorrelationId: var correlationId } sPUserCodeCorrelationIdContext)
		{
			if (!correlationId.Equals(Guid.Empty))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(6901981u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is {0}. Current correlation Id is {1}.", sPUserCodeCorrelationIdContext.CorrelationId, ULS.CorrelationGetVisibleID());
				}
				return sPUserCodeCorrelationIdContext.CorrelationId;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(6901982u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context correlation Id is the null GUID and will not be set. Current correlation Id is {0}.", ULS.CorrelationGetVisibleID());
			}
		}
		else if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(6901983u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Sandbox proxy thread enabler call context object does not exist. Current correlation Id is {0}.", ULS.CorrelationGetVisibleID());
		}
		return Guid.Empty;
	}

	private static void TryLogProxyCallCount(uint tag, int count)
	{
		try
		{
			ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Medium, "Proxy call count is: {0}", count);
		}
		catch
		{
		}
	}
}
