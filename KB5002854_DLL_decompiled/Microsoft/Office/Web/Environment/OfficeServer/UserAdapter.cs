using System;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.IdentityModel.Claims;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.Environment.Sharepoint;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class UserAdapter : UserAdapterBase
{
	public BaseUser GetBaseUser(SPUser user)
	{
		return GetBaseUser(user, HttpContext.Current);
	}

	public BaseUser GetBaseUser(SPUser user, HttpContext context)
	{
		return new SharepointUser(user, context);
	}

	public override BaseUser GetBaseUser(HttpContext context)
	{
		if (context == null)
		{
			return null;
		}
		SharepointUser sharepointUser = null;
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		if (contextWeb == null)
		{
			return null;
		}
		sharepointUser = ((contextWeb.CurrentUser == null) ? new SharepointUser(contextWeb.Site.UserToken, context) : new SharepointUser(contextWeb.CurrentUser, context));
		try
		{
			IIdentity identity = Thread.CurrentPrincipal.Identity;
			if (MossUserAdapterHelper.IsEditDisabled((IClaimsIdentity)(((object)((identity is IClaimsIdentity) ? identity : null)) ?? ((object)/*isinst with value type is only supported in some contexts*/))))
			{
				sharepointUser.EditingDisabled = true;
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(864731u, (LogCategory)414, Log.Level.Warning, "Exception examing claims at BaseUser creation: {0}", ex.ToString());
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
		}
		return sharepointUser;
	}

	public override BaseUser GetBaseUser()
	{
		return ((UserAdapterBase)this).GetBaseUser(HttpContext.Current);
	}

	public override BaseUser GetUserFromContext(HttpContext context)
	{
		return ((UserAdapterBase)this).GetBaseUser(context);
	}

	public override BaseUser DeserializeBaseUser(byte[] serializedBaseUser)
	{
		return SharepointUser.DeserializeBaseUser(serializedBaseUser);
	}
}
