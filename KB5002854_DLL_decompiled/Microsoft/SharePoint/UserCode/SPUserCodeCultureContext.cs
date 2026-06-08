using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint.UserCode;

[Serializable]
internal class SPUserCodeCultureContext : ILogicalThreadAffinative
{
	internal const string UserCodeCultureContextKey = "SP_USERCODE_CULTURE_CONTEXT_ID";

	internal string CurrentCulture { get; set; }

	internal string CurrentUICulture { get; set; }

	internal SPUserCodeCultureContext(string currentCulture, string currentUICulture)
	{
		CurrentCulture = currentCulture;
		CurrentUICulture = currentUICulture;
	}
}
