using System;

namespace Microsoft.SharePoint.ApplicationServices;

internal static class SPLoopbackTokenConstants
{
	public const string ProofTokenHeader = "X-PROOF_TOKEN";

	public const string UserIdServerVariableName = "LoopbackUserId";

	public static readonly TimeSpan TimestampMaximumSkew = new TimeSpan(0, 20, 0);
}
