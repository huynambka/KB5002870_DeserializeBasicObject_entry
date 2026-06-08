using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015CE RID: 5582
	[ClientCallableType(IsBeta = true, ServerTypeId = "{C971BEDB-702E-47AE-9A24-41137291A744}", CollectionChildItemType = typeof(ScriptSafeDomain), CollectionIndexerMethodClientName = "GetByDomainName", CollectionCreateEntityMethodClientName = "Create")]
	[Guid("49A32BD4-891E-42C3-9BE4-A1751AFCCC1C")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPScriptSafeDomainsCollection : SPScriptSafeCollection
	{
		// Token: 0x0600E3D3 RID: 58323 RVA: 0x00598BF4 File Offset: 0x00596DF4
		internal SPScriptSafeDomainsCollection(SPSite site, ScriptSafeRecordTypes type = ScriptSafeRecordTypes.ExternalDomain)
			: base(site, type)
		{
		}

		// Token: 0x0600E3D4 RID: 58324 RVA: 0x00598C00 File Offset: 0x00596E00
		[ClientCallableMethod(Name = "Create")]
		public ScriptSafeDomain Create([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] ScriptSafeDomainEntityData parameters)
		{
			if (SPKillSwitch.IsActivated(SPScriptSafeDomainsCollection.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!this.m_site.RootWeb.CurrentUser.IsSiteAdmin || !this.m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				throw new UnauthorizedAccessException();
			}
			string text = this.ValidateAndNormalizeValue(parameters.DomainName);
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new ArgumentException("DomainName");
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				this.m_site.ScriptSafeDomains.Add(text);
			}
			return new ScriptSafeDomain(text, this.m_site);
		}

		// Token: 0x0600E3D5 RID: 58325 RVA: 0x00598CC4 File Offset: 0x00596EC4
		[ClientCallableMethod(OperationType = OperationType.Read)]
		public ScriptSafeDomain GetByDomainName([ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)] string domainName)
		{
			if (SPKillSwitch.IsActivated(SPScriptSafeDomainsCollection.SettingScriptSafeDomainKillSwitch, "02/06/2018", "SettingScriptSafeDomainKillSwitch"))
			{
				throw new SPExperimentalFeatureException();
			}
			if (!this.m_site.RootWeb.CurrentUser.IsSiteAdmin || !this.m_site.RootWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
			{
				throw new UnauthorizedAccessException();
			}
			string text = this.ValidateAndNormalizeValue(domainName);
			foreach (object obj in this.m_site.CustomScriptSafeDomains)
			{
				string text2 = (string)obj;
				if (text2.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					return new ScriptSafeDomain(text, this.m_site);
				}
			}
			throw new ResourceNotFoundException();
		}

		// Token: 0x0600E3D6 RID: 58326 RVA: 0x00598D98 File Offset: 0x00596F98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(string domain)
		{
			base.InternalAdd(domain);
		}

		// Token: 0x0600E3D7 RID: 58327 RVA: 0x00598DA1 File Offset: 0x00596FA1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Remove(string domain)
		{
			base.InternalRemove(domain);
		}

		// Token: 0x0600E3D8 RID: 58328 RVA: 0x00598DAC File Offset: 0x00596FAC
		protected internal override string ValidateAndNormalizeValue(string item)
		{
			ULS.SendTraceTag(70923U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Validating domain {0} as a valid domain", new object[] { item });
			int num = item.IndexOf("://", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				item = item.Substring(num + 3);
			}
			item = item.TrimEnd(new char[] { '/' }).ToLower(CultureInfo.CurrentCulture);
			if (item.Length == 0)
			{
				ULS.SendTraceTag(70924U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Domain validation for {0} failed. Value is emtpy.", new object[] { item });
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidDomain", new object[0]), "item");
			}
			try
			{
				SPUtility.ValidateHostName(item);
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(131362U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Domain validation for {0} failed. Details {1}", new object[]
				{
					item,
					ex.ToString()
				});
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentCulture, "ScriptSafe_InvalidDomain", new object[0]), "item", ex);
			}
			return item;
		}

		// Token: 0x04008F5C RID: 36700
		internal static readonly Guid SettingScriptSafeDomainKillSwitch = new Guid("5E72C8C9-6D56-4D84-AFA0-E0AB8DF37844");
	}
}
