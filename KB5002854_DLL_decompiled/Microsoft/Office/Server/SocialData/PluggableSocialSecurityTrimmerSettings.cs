using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.SocialData;

internal sealed class PluggableSocialSecurityTrimmerSettings
{
	internal bool TrimmerCustomized
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool TrimmerDisabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<Uri> UrlsToAllow
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal List<Uri> UrlsToTrim
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static Microsoft.Office.Server.SocialData.PluggableSocialSecurityTrimmerSettings GetSettings(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool UrlShouldBeTrimmed(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void UpdateSettings(bool? trimmerEnabled, List<Uri> urlsToTrim, List<Uri> urlsToAllow)
	{
	}
}
