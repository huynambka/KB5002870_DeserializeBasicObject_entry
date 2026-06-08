using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class SPS2SMonitoredAppExecutionContext : Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContext
{
	public SPS2SMonitoredAppExecutionContext(string name)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, SPServiceContext serviceContext, SPUserToken userToken)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, Uri url)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, Uri url, SPServiceContext serviceContext, SPUserToken userToken)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, UserProfile profile)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, UserProfile profile, SPServiceContext serviceContext, SPUserToken userToken)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, UserProfile profile, SPWeb web)
	{
	}

	public SPS2SMonitoredAppExecutionContext(string name, UserProfile profile, SPWeb web, SPServiceContext serviceContext, SPUserToken userToken)
	{
	}

	protected void Initialize(string name)
	{
	}

	public override string GetExceptionLogText(Exception e, string errorDescription, params object[] arguments)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override void Dispose()
	{
	}
}
