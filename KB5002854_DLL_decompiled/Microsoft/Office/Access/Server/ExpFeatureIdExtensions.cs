using System;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Access.Server;

internal static class ExpFeatureIdExtensions
{
	public static ExpFeatureId ToExpFeatureId(this AccessFeatureId value)
	{
		if (value == AccessFeatureId.Access14AdsHealthCheck)
		{
			return ExpFeatureId.Access14AdsHealthCheck;
		}
		ULS.SendTraceTag(5273374u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "ExpFeatureIdExtensions: AccessExpFeatureId: {0} not found", value.ToString());
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "'{0}' is not a member of the SPO ExpFeatureId enum.", new object[1] { value }));
	}
}
