using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

internal class SPS2SAppExecutionContext : Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase
{
	internal SPSite Site
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPWeb Web
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected SPS2SAppExecutionContext(bool appOnly = false)
	{
	}

	protected SPS2SAppExecutionContext(SPServiceContext serviceContext, SPUserToken userToken, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(bool state, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(bool state, SPServiceContext serviceContext, SPUserToken userToken, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(Uri url, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(Uri url, SPServiceContext serviceContext, SPUserToken userToken, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(UserProfile profile, SPWeb web = null, bool appOnly = false)
	{
	}

	public SPS2SAppExecutionContext(UserProfile profile, SPWeb web, SPServiceContext serviceContext, SPUserToken userToken, bool appOnly = false)
	{
	}

	public override void EnsureInitialized()
	{
	}

	public override void Dispose()
	{
	}
}
