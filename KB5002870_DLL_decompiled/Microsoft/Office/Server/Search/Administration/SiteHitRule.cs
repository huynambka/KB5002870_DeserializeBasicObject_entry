using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("BFEE3BC8-94EA-47CB-BE44-5A9ED7660535")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteHitRule
{
	private bool bDeleted;

	private string site;

	private int hitRate;

	private SiteHitRulesCollection parent;

	private SiteHitRuleBehavior behavior;

	public string Site => site;

	public int HitRate
	{
		get
		{
			return hitRate;
		}
		set
		{
			ValidateState();
			DataVerification.ThrowIfOutOfRange(value, "HitRate", 1, int.MaxValue);
			hitRate = value;
		}
	}

	public SiteHitRuleBehavior Behavior
	{
		get
		{
			return behavior;
		}
		set
		{
			if (!Enum.IsDefined(typeof(SiteHitRuleBehavior), value))
			{
				throw new InvalidEnumArgumentException("Behavior", (int)value, typeof(SiteHitRuleBehavior));
			}
			ValidateState();
			behavior = value;
		}
	}

	internal SiteHitRule(string site, int hitRate, SiteHitRuleBehavior behavior, SiteHitRulesCollection parent)
	{
		if (!Enum.IsDefined(typeof(SiteHitRuleBehavior), behavior))
		{
			throw new InvalidEnumArgumentException("behavior", (int)behavior, typeof(SiteHitRuleBehavior));
		}
		this.site = site;
		this.hitRate = hitRate;
		this.parent = parent;
		this.behavior = behavior;
		bDeleted = false;
	}

	private void ValidateState()
	{
		if (bDeleted)
		{
			ULS.SendTraceTag(1684760888u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Site hit rule {0} already deleted.", site);
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectDeletedExceptionMessage), new object[1] { site }));
		}
	}

	public void Delete()
	{
		ValidateState();
		parent.Remove(this);
		bDeleted = true;
	}

	public void Update()
	{
		ValidateState();
		parent.UpdateConfigDb();
		ULS.SendMappedEventTag(1718052145u, ULSEvent.eventAdminAudit_SiteHitRuleModified, site, SearchApi.GetCurrentUserForAudit());
	}
}
