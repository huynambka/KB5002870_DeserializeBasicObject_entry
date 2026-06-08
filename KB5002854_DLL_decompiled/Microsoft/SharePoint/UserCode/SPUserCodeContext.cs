using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPUserCodeContext
{
	internal const string CALL_CONTEXT_USERCODETOKEN_KEY = "SPUSERCODETOKEN_KEY";

	internal const string CALL_CONTEXT_REQUESTMETHOD_KEY = "REQUESTMETHOD_KEY";

	internal const string CALL_CONTEXT_FORMDIGEST_KEY = "FORMDIGEST_KEY";

	internal const string CALL_CONTEXT_REQUESTFLAGS_KEY = "REQUESTFLAGS_KEY";

	internal const string CALL_CONTEXT_ID_KEY = "USERCODE_CALL_CONTEXT_ID_KEY";

	private static SPUserCodeContext Context = new SPUserCodeContext();

	private SPUserCodeContextRole role;

	private byte[] proxyOperationToken;

	private byte[] salt;

	private bool alwaysRecycleAppDomains;

	public static SPUserCodeContext Current => Context;

	public SPUserCodeContextRole Role
	{
		get
		{
			return role;
		}
		set
		{
			if (value == SPUserCodeContextRole.Client)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908593u, ULSCat.msoulscat_WSS_UserCode, new ArgumentException(SPResource.GetString("WrongValue", "Role", "SPUserCodeContextRole.Client")), null);
			}
			if (role != SPUserCodeContextRole.Client)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908594u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("PropertyCanBeSetOnlyOnceException", "Role")), null);
			}
			SPUserCodeTracing.SendTraceTag(1680896625u, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "The SPUserCodeContext.Role property was set to the following value: {0}", value);
			role = value;
		}
	}

	internal byte[] ProxyOperationToken
	{
		get
		{
			return proxyOperationToken;
		}
		set
		{
			proxyOperationToken = value;
		}
	}

	internal byte[] Salt
	{
		get
		{
			return salt;
		}
		set
		{
			salt = value;
		}
	}

	internal bool AlwaysRecycleAppDomains
	{
		get
		{
			return alwaysRecycleAppDomains;
		}
		set
		{
			alwaysRecycleAppDomains = value;
		}
	}

	internal static void ResetSingleton()
	{
		Context = new SPUserCodeContext();
	}

	private SPUserCodeContext()
	{
	}
}
