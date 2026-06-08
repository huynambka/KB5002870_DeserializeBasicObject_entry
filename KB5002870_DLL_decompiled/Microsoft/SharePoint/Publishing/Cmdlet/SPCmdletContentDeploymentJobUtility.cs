using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletContentDeploymentJobUtility
{
	internal static List<SPExportObject> validateScope(string sourceSiteUrl, SPWebPipeBind[] scope)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		List<SPExportObject> list = new List<SPExportObject>();
		SPSite val = new SPSite(sourceSiteUrl);
		try
		{
			string url = val.Url;
			for (int i = 0; i < scope.Length; i = checked(i + 1))
			{
				SPWeb val2 = ((SPCmdletPipeBind<SPWeb>)(object)scope[i]).Read();
				try
				{
					CommonUtilities.ConfirmNotNull(val2, "SPWeb");
					string url2 = val2.Url;
					if (url2.StartsWith(url, StringComparison.OrdinalIgnoreCase))
					{
						SPExportObject val3 = new SPExportObject();
						((SPDeploymentObject)val3).Type = (SPDeploymentObjectType)1;
						((SPDeploymentObject)val3).Id = val2.ID;
						val3.IncludeDescendants = (SPIncludeDescendants)2;
						val3.Url = url2;
						list.Add(val3);
						continue;
					}
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.GetString("CmdletParameterScopeErrorMessage"), new object[2] { url2, url }));
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
