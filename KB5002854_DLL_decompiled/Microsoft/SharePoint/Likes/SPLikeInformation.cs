using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes;

internal class SPLikeInformation
{
	internal SPPrincipalInfo User { get; set; }

	internal DateTime DateTime { get; set; }

	internal SPLikeInformation(SPPrincipalInfo user, DateTime dateTime)
	{
		User = user;
		DateTime = dateTime;
	}
}
