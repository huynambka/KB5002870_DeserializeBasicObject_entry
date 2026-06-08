using System;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Extensions;

internal static class SPSiteExtensions
{
	public static void ThrowIfCurrentUserIsNotSiteOwner(this ISPSite site)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		SPUser user = null;
		if (SPContext.Current != null || SPContext.Current.Web != null)
		{
			user = SPContext.Current.Web.CurrentUser;
			if (user == null)
			{
				throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "User identity is null in the request.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(37524887u));
			}
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0011: Expected O, but got Unknown
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Expected O, but got Unknown
				SPSite val = new SPSite(site.Id);
				try
				{
					if (site.Owner != null && site.Owner.Name != ((SPPrincipal)user).Name)
					{
						throw FluentExtensions.ExposeMessageToPublic<AccessDeniedVroomException>(new AccessDeniedVroomException((ErrorType)0, "The current caller is not the drive owner.")).ID<AccessDeniedVroomException>(TaggingUtilities.ReserveTag(37524889u));
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			return;
		}
		throw FluentExtensions.ExposeMessageToPublic<InvalidRequestVroomException>(new InvalidRequestVroomException((ErrorType)0, "The request context isnt set.")).ID<InvalidRequestVroomException>(TaggingUtilities.ReserveTag(37524888u));
	}
}
