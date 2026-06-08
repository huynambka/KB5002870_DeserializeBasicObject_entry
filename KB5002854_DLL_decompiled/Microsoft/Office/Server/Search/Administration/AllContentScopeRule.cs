using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class AllContentScopeRule : ScopeRule
{
	public override ScopeRuleFilterBehavior FilterBehavior
	{
		get
		{
			return filterBehavior;
		}
		set
		{
			string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString(LocStringId.ReadOnlyPropertyMessage), new object[1] { "FilterBehavior" });
			ULS.SendTraceTag(1684878433u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, base.LogPrefix + "{0}", text);
			throw new InvalidOperationException(text);
		}
	}

	public override int Count => -1;

	internal AllContentScopeRule(Scope parentScope)
		: base(parentScope, ScopeRuleFilterBehavior.Include, ScopeRuleType.AllContent, UrlScopeRuleType.Folder, null, string.Empty)
	{
	}
}
