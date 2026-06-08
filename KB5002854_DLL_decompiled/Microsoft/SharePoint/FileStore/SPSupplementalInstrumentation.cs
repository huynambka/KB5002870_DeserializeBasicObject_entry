using System;
using System.Web;
using Cobalt;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileStore;

internal class SPSupplementalInstrumentation
{
	public ConciseFileStateInfo TargetFile { get; private set; }

	public long CurrentTargetFileLength
	{
		get
		{
			try
			{
				return (TargetFile != null && TargetFile.Exists) ? TargetFile.ContentLength : 0;
			}
			catch (Exception ex)
			{
				Log.WriteTag(17364383u, ComponentId.SharePoint, Log.Level.Error, "Exception in CurrentLength: {0}", ex.ToString());
				return 0L;
			}
		}
	}

	public long TargetFileLengthBeforeExecute { get; private set; }

	public UserAgent UserAgent { get; private set; }

	public SPFileLevel? LevelOverride { get; private set; }

	public SPSupplementalInstrumentation(ConciseFileStateInfo targetFile, UserAgent userAgent, SPFileLevel? levelOverride)
	{
		if (targetFile == null)
		{
			throw new ArgumentNullException();
		}
		TargetFile = targetFile;
		UserAgent = (userAgent ?? PushUserAgent.PushedUserAgent) ?? UserAgent.NotSpecified;
		LevelOverride = levelOverride;
		TargetFileLengthBeforeExecute = CurrentTargetFileLength;
		SPInstrumentationScopeShared.LogTargetFile(targetFile);
	}

	public SPSupplementalInstrumentation(SPFile targetFile, UserAgent userAgent, SPFileLevel? levelOverride)
		: this(new ConciseFileInfoFromSPFile(targetFile).GetConciseFileStateInfo(PartitionDefinition.Content), userAgent, levelOverride)
	{
	}

	public static UserAgent GetCurrentUserAgent()
	{
		if (PushUserAgent.PushedUserAgent != null)
		{
			return PushUserAgent.PushedUserAgent;
		}
		string appTitle = null;
		SPAppRequestContext sPAppRequestContext = SPAppRequestContext.PeekCurrent();
		if (sPAppRequestContext != null && SPServiceContext.Current != null)
		{
			appTitle = sPAppRequestContext.GetAppPrincipalInfo(SPServiceContext.Current).Title;
		}
		string httpUserAgent = null;
		if (HttpContext.Current != null)
		{
			httpUserAgent = HttpContext.Current.Request.UserAgent;
		}
		return UserAgent.CreateFromHttpUserAgent(httpUserAgent, appTitle);
	}
}
