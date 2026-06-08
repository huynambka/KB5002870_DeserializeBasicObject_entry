using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009A7 RID: 2471
	internal sealed class ClientResources
	{
		// Token: 0x17001CF1 RID: 7409
		// (get) Token: 0x06006614 RID: 26132 RVA: 0x00303057 File Offset: 0x00301257
		// (set) Token: 0x06006615 RID: 26133 RVA: 0x0030305F File Offset: 0x0030125F
		public IEnumerable<ScriptResource> Scripts { get; set; }

		// Token: 0x17001CF2 RID: 7410
		// (get) Token: 0x06006616 RID: 26134 RVA: 0x00303068 File Offset: 0x00301268
		// (set) Token: 0x06006617 RID: 26135 RVA: 0x00303070 File Offset: 0x00301270
		public IDictionary<string, string[]> Bundles { get; set; }

		// Token: 0x17001CF3 RID: 7411
		// (get) Token: 0x06006618 RID: 26136 RVA: 0x00303079 File Offset: 0x00301279
		// (set) Token: 0x06006619 RID: 26137 RVA: 0x00303081 File Offset: 0x00301281
		public object Shim { get; set; }

		// Token: 0x17001CF4 RID: 7412
		// (get) Token: 0x0600661A RID: 26138 RVA: 0x0030308A File Offset: 0x0030128A
		// (set) Token: 0x0600661B RID: 26139 RVA: 0x00303092 File Offset: 0x00301292
		public IDictionary<string, string[]> Scenarios { get; set; }

		// Token: 0x17001CF5 RID: 7413
		// (get) Token: 0x0600661C RID: 26140 RVA: 0x0030309B File Offset: 0x0030129B
		// (set) Token: 0x0600661D RID: 26141 RVA: 0x003030A3 File Offset: 0x003012A3
		public ScenarioV2[] ScenariosV2 { get; set; }

		// Token: 0x17001CF6 RID: 7414
		// (get) Token: 0x0600661E RID: 26142 RVA: 0x003030AC File Offset: 0x003012AC
		// (set) Token: 0x0600661F RID: 26143 RVA: 0x003030B4 File Offset: 0x003012B4
		public Dictionary<string, string> ModuleNameMapping { get; set; }

		// Token: 0x17001CF7 RID: 7415
		// (get) Token: 0x06006620 RID: 26144 RVA: 0x003030BD File Offset: 0x003012BD
		// (set) Token: 0x06006621 RID: 26145 RVA: 0x003030C5 File Offset: 0x003012C5
		public string[] Cultures { get; set; }

		// Token: 0x17001CF8 RID: 7416
		// (get) Token: 0x06006622 RID: 26146 RVA: 0x003030CE File Offset: 0x003012CE
		// (set) Token: 0x06006623 RID: 26147 RVA: 0x003030D6 File Offset: 0x003012D6
		public string BootScript { get; set; }

		// Token: 0x06006624 RID: 26148 RVA: 0x00303100 File Offset: 0x00301300
		public ScenarioV2[] GetFilteredScenariosV2()
		{
			if (SPKillSwitch.IsActivated(Microsoft.SharePoint.WebControls.ModuleLink.KILLSWITCH_FILTERED_SCHEMA_V2, "6/28/2016", "Use filtered schema V2 of scenarios (resources.scenariosV2)"))
			{
				ULS.SendTraceTag(19505238U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: killswitch is activated, return the original raw this.ScenariosV2 without running through flight filtering");
				return this.ScenariosV2;
			}
			if (this._filteredScenariosV2 != null)
			{
				return this._filteredScenariosV2;
			}
			if (this.ScenariosV2 == null || this.ScenariosV2.Length == 0)
			{
				ULS.SendTraceTag(19505239U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: resources.ScenariosV2 is either missing from the manifest or empty");
				this._filteredScenariosV2 = new ScenarioV2[0];
				return this._filteredScenariosV2;
			}
			ULS.SendTraceTag(19505240U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: using resources.ScenariosV2");
			List<ScenarioV2> list = new List<ScenarioV2>();
			ScenarioV2[] scenariosV = this.ScenariosV2;
			int i = 0;
			while (i < scenariosV.Length)
			{
				ScenarioV2 sV2 = scenariosV[i];
				if (SPKillSwitch.IsActivated(new Guid("F90088A6-302F-4325-9E42-C8AFB3A9A910"), "7/22/2016", "Special case: if redering custom list, always use React flavor of the SPList scenario"))
				{
					goto IL_0205;
				}
				ULS.SendTraceTag(19695703U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: killswitch is activated. If redering custom list, always use React flavor of the SPList scenario");
				bool flag = SPContext.Current != null && SPContext.Current.ListTemplate == SPListTemplateType.GenericList;
				if (!flag || !sV2.Name.Equals("SPList", StringComparison.OrdinalIgnoreCase) || ((sV2.IncludedFlights == null || sV2.IncludedFlights.Count<string>() <= 0) && (sV2.ExcludedFlights == null || sV2.ExcludedFlights.Count<string>() <= 0)))
				{
					goto IL_0205;
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseReactDetailsList))
				{
					if (sV2.IncludedFlights != null && sV2.IncludedFlights.Contains("UseReactDetailsLibrary"))
					{
						list.Add(sV2);
					}
				}
				else if (sV2.ExcludedFlights != null && sV2.ExcludedFlights.Contains("UseReactDetailsLibrary"))
				{
					list.Add(sV2);
				}
				IL_041A:
				i++;
				continue;
				IL_0205:
				bool flag2 = true;
				if (sV2.IncludedFlights != null && sV2.IncludedFlights.Count<string>() > 0)
				{
					ULS.SendTraceTag(19505241U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: includedFlights=[{0}]", new object[] { string.Join(",", sV2.IncludedFlights) });
					foreach (string text in sV2.IncludedFlights)
					{
						ExpFeatureId expFeatureId;
						if (!Enum.TryParse<ExpFeatureId>(text, out expFeatureId) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId))
						{
							flag2 = false;
							break;
						}
					}
				}
				bool flag3 = true;
				if (sV2.ExcludedFlights != null && sV2.ExcludedFlights.Count<string>() > 0)
				{
					ULS.SendTraceTag(19505242U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: excludedFlights[{0}]", new object[] { string.Join(",", sV2.ExcludedFlights) });
					foreach (string text2 in sV2.ExcludedFlights)
					{
						ExpFeatureId expFeatureId2;
						if (Enum.TryParse<ExpFeatureId>(text2, out expFeatureId2) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId2))
						{
							flag3 = false;
							break;
						}
					}
				}
				bool flag4 = flag2 && flag3;
				ULS.SendTraceTag(19505243U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "ClientResources.GetFilteredScenariosV2: scenario [{0}] is enabled: {1}", new object[] { sV2.Name, flag4 });
				if (!flag4)
				{
					goto IL_041A;
				}
				if (list.Find((ScenarioV2 existingSV2) => string.Equals(existingSV2.Name, sV2.Name, StringComparison.OrdinalIgnoreCase)) == null)
				{
					list.Add(sV2);
					goto IL_041A;
				}
				ULS.SendTraceTag(19505244U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "ClientResources.GetFilteredScenariosV2: duplicate scenarios of name [{0}] found. Pick up the first and ignore the rest.", new object[] { sV2.Name });
				goto IL_041A;
			}
			this._filteredScenariosV2 = list.ToArray();
			return this._filteredScenariosV2;
		}

		// Token: 0x06006625 RID: 26149 RVA: 0x00303568 File Offset: 0x00301768
		public bool HasCulture(string culture)
		{
			if (this.Cultures == null)
			{
				return false;
			}
			bool flag2;
			lock (this.lockObject)
			{
				if (this.sortedCultures == null)
				{
					this.sortedCultures = new SortedSet<string>();
					int i = 0;
					int num = this.Cultures.Length;
					while (i < num)
					{
						this.sortedCultures.Add(this.Cultures[i]);
						i++;
					}
				}
				flag2 = this.sortedCultures.Contains(culture);
			}
			return flag2;
		}

		// Token: 0x04003CEA RID: 15594
		private SortedSet<string> sortedCultures;

		// Token: 0x04003CEB RID: 15595
		private object lockObject = new object();

		// Token: 0x04003CEC RID: 15596
		private ScenarioV2[] _filteredScenariosV2;
	}
}
