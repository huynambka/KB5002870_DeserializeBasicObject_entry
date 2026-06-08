using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Topology;

[Obsolete]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AdministrationCredentials : CredentialsBase
{
	internal override string UserName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			string result = null;
			SPGlobalAdmin val = null;
			ApplicationPool applicationPool = null;
			try
			{
				val = new SPGlobalAdmin();
				applicationPool = new ApplicationPool(val.AdminPortApplicationPoolId);
				if (applicationPool.Exists)
				{
					result = applicationPool.UserName;
				}
			}
			finally
			{
				applicationPool?.Dispose();
				if (val != null)
				{
					val.Close();
				}
			}
			return result;
		}
	}

	internal override void Validate(string username, string password)
	{
		throw new NotSupportedException();
	}

	internal override void Update(string username, string password)
	{
		throw new NotSupportedException();
	}
}
