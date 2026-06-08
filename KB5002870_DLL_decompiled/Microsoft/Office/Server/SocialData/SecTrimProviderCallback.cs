using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.SocialData;

public class SecTrimProviderCallback
{
	internal delegate List<Uri> SecurityTrimProvider(List<Uri> LookupURIs, out bool bWasThrottled);

	internal void RegisterSecurityTrimProvider(SecurityTrimProvider securityTrimProvider)
	{
	}

	internal List<Uri> CallSecTrimProvider(List<Uri> LookupURIs, out bool bWasThrottled)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
