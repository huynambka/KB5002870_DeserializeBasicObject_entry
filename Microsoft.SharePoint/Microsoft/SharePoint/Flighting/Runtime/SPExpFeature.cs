using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB8 RID: 6840
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPExpFeature
	{
		// Token: 0x170053D9 RID: 21465
		// (get) Token: 0x0601115B RID: 69979 RVA: 0x0069DB48 File Offset: 0x0069BD48
		// (set) Token: 0x0601115C RID: 69980 RVA: 0x0069DB50 File Offset: 0x0069BD50
		public string Name { get; private set; }

		// Token: 0x170053DA RID: 21466
		// (get) Token: 0x0601115D RID: 69981 RVA: 0x0069DB59 File Offset: 0x0069BD59
		// (set) Token: 0x0601115E RID: 69982 RVA: 0x0069DB61 File Offset: 0x0069BD61
		public string Configuration { get; private set; }

		// Token: 0x0601115F RID: 69983 RVA: 0x0069DB6A File Offset: 0x0069BD6A
		internal SPExpFeature(SPExpFeatureInternal expFeatureInternal)
		{
			this.Name = expFeatureInternal.Name;
			this.Configuration = expFeatureInternal.Configuration;
		}

		// Token: 0x170053DB RID: 21467
		// (get) Token: 0x06011160 RID: 69984 RVA: 0x0069DD08 File Offset: 0x0069BF08
		internal static IEnumerable<SPExpFeature> ExpFeatures
		{
			get
			{
				foreach (SPExpFeatureInternal f in ExpFeaturesLoader.ExpFeatures)
				{
					yield return new SPExpFeature(f);
				}
				yield break;
			}
		}

		// Token: 0x06011161 RID: 69985 RVA: 0x0069DD3C File Offset: 0x0069BF3C
		internal static SPExpFeature GetByName(string name)
		{
			SPExpFeatureInternal spexpFeatureInternal = ExpFeaturesLoader.ExpFeatures.FirstOrDefault<SPExpFeatureInternal>((SPExpFeatureInternal f) => f.Name == name);
			if (spexpFeatureInternal == null)
			{
				return null;
			}
			return new SPExpFeature(spexpFeatureInternal);
		}
	}
}
