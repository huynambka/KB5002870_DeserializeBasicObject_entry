using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200073F RID: 1855
	internal class SPAppLanguagePrerequisite : SPAppPrerequisite
	{
		// Token: 0x06004869 RID: 18537 RVA: 0x002389D7 File Offset: 0x00236BD7
		internal SPAppLanguagePrerequisite(Version capabilityVersion, ReadOnlyCollection<int> supportedCultures)
			: base("SupportedLocales", capabilityVersion, AppPrerequisiteType.Language, false)
		{
			if (supportedCultures == null || supportedCultures.Count == 0)
			{
				throw new ArgumentException("supportedCultures should contain more than 0 items", "supportedCultures");
			}
			this.supportedLocales = supportedCultures;
		}

		// Token: 0x0600486A RID: 18538 RVA: 0x00238A09 File Offset: 0x00236C09
		internal override List<SPCapability> CheckMissingCapabilities(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
		{
			if (prerequisitesCheckingContext == null)
			{
				throw new ArgumentNullException("prerequisitesCheckingContext");
			}
			return this.RunLanguagePreRequisiteChecks(prerequisitesCheckingContext);
		}

		// Token: 0x0600486B RID: 18539 RVA: 0x00238A20 File Offset: 0x00236C20
		private List<SPCapability> RunLanguagePreRequisiteChecks(SPAppPrerequisitesCheckingContext prerequisitesCheckingContext)
		{
			if (prerequisitesCheckingContext == null)
			{
				throw new ArgumentNullException("prerequisitesCheckingContext");
			}
			List<SPCapability> list = new List<SPCapability>();
			using (new SPMonitoredScope("RunLanguagePreRequisiteChecks"))
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "LocaleCapabilityName", new object[0]);
				SPCapabilityStatus spcapabilityStatus = SPCapabilityStatus.Unavailable;
				foreach (int num in this.supportedLocales)
				{
					uint num2;
					if (SPLanguageSettings.TryDetermineLanguage(prerequisitesCheckingContext.InstalledLanguages.ToArray(), new uint[] { (uint)num }, LanguageDecisionOptions.NoFuzzyMatching, out num2))
					{
						spcapabilityStatus = SPCapabilityStatus.Enabled;
						break;
					}
				}
				if (spcapabilityStatus.Equals(SPCapabilityStatus.Unavailable))
				{
					list.Add(new SPCapability("SupportedLocales", @string, null, spcapabilityStatus, SPCapabilityType.Language));
				}
			}
			return list;
		}

		// Token: 0x04002D51 RID: 11601
		private ReadOnlyCollection<int> supportedLocales;
	}
}
