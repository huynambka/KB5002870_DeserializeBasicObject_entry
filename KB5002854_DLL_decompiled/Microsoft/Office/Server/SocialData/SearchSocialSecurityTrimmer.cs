using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.SocialData;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class SearchSocialSecurityTrimmer : ISocialSecurityTrimmer
{
	public SearchSocialSecurityTrimmer()
	{
	}

	public SearchSocialSecurityTrimmer(SPServiceContext serviceContext)
	{
	}

	public virtual List<Uri> Trim(List<Uri> target)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual void Initialize(NameValueCollection nv)
	{
	}
}
