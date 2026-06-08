using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008BE RID: 2238
	public sealed class SPFeatureActivationContext
	{
		// Token: 0x06005C60 RID: 23648 RVA: 0x002C25BF File Offset: 0x002C07BF
		public SPFeatureActivationContext()
		{
			this.id = Guid.NewGuid();
			this.ActivationPhase = SPFeatureActivationPhase.None;
			this.FeaturesToActivateOnCopy = new SPFeatureActivationInfoCollection();
			this.FeaturesToActivateAsync = new SPFeatureActivationInfoCollection();
		}

		// Token: 0x170019D0 RID: 6608
		// (get) Token: 0x06005C61 RID: 23649 RVA: 0x002C2600 File Offset: 0x002C0800
		public static SPFeatureActivationContext Current
		{
			get
			{
				SPFeatureActivationContext spfeatureActivationContext = SPThreadContext.Get<SPFeatureActivationContext>();
				ULS.SendTraceWithCallStackTag(4579617U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.VerboseEx, "Returning activation context {0} with phase {1}", new object[] { spfeatureActivationContext.id, spfeatureActivationContext.ActivationPhase });
				return spfeatureActivationContext;
			}
		}

		// Token: 0x170019D1 RID: 6609
		// (get) Token: 0x06005C62 RID: 23650 RVA: 0x002C2651 File Offset: 0x002C0851
		// (set) Token: 0x06005C63 RID: 23651 RVA: 0x002C2659 File Offset: 0x002C0859
		internal SPFeatureActivationPhase ActivationPhase { get; set; }

		// Token: 0x170019D2 RID: 6610
		// (get) Token: 0x06005C64 RID: 23652 RVA: 0x002C2662 File Offset: 0x002C0862
		// (set) Token: 0x06005C65 RID: 23653 RVA: 0x002C266A File Offset: 0x002C086A
		internal bool IsAsynchronousFeatureActivationPhase { get; set; }

		// Token: 0x170019D3 RID: 6611
		// (get) Token: 0x06005C66 RID: 23654 RVA: 0x002C2673 File Offset: 0x002C0873
		// (set) Token: 0x06005C67 RID: 23655 RVA: 0x002C267B File Offset: 0x002C087B
		internal bool DelayActivateCTypesFeature { get; set; }

		// Token: 0x170019D4 RID: 6612
		// (get) Token: 0x06005C68 RID: 23656 RVA: 0x002C2684 File Offset: 0x002C0884
		// (set) Token: 0x06005C69 RID: 23657 RVA: 0x002C268C File Offset: 0x002C088C
		internal string WebTemplate { get; set; }

		// Token: 0x06005C6A RID: 23658 RVA: 0x002C2698 File Offset: 0x002C0898
		internal void Clear()
		{
			ULS.SendTraceTag(4579618U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Clearing feature activation context. Current phase = {0}, Features to activate on copy = {1}, Features to activate asynchronously = {2}", new object[]
			{
				this.ActivationPhase,
				this.FeaturesToActivateOnCopy.Count,
				this.FeaturesToActivateAsync.Count
			});
			this.ActivationPhase = SPFeatureActivationPhase.None;
			this.FeaturesToActivateOnCopy.Clear();
			this.FeaturesToActivateAsync.Clear();
			this.IsAsynchronousFeatureActivationPhase = false;
			this.DelayActivateCTypesFeature = false;
			this.WebTemplate = "INVALID";
		}

		// Token: 0x170019D5 RID: 6613
		// (get) Token: 0x06005C6B RID: 23659 RVA: 0x002C272D File Offset: 0x002C092D
		// (set) Token: 0x06005C6C RID: 23660 RVA: 0x002C2735 File Offset: 0x002C0935
		internal SPFeatureActivationInfoCollection FeaturesToActivateOnCopy { get; set; }

		// Token: 0x170019D6 RID: 6614
		// (get) Token: 0x06005C6D RID: 23661 RVA: 0x002C273E File Offset: 0x002C093E
		// (set) Token: 0x06005C6E RID: 23662 RVA: 0x002C2746 File Offset: 0x002C0946
		internal SPFeatureActivationInfoCollection FeaturesToActivateAsync { get; set; }

		// Token: 0x170019D7 RID: 6615
		// (get) Token: 0x06005C6F RID: 23663 RVA: 0x002C274F File Offset: 0x002C094F
		// (set) Token: 0x06005C70 RID: 23664 RVA: 0x002C2757 File Offset: 0x002C0957
		internal Guid SiteMasterId { get; set; }

		// Token: 0x06005C71 RID: 23665 RVA: 0x002C2760 File Offset: 0x002C0960
		public SPFeatureActivationPhase GetEffectiveFeatureActivationPhase(Guid featureId)
		{
			if (this.ActivationPhase != SPFeatureActivationPhase.CopyingSiteFromSiteMaster)
			{
				return this.ActivationPhase;
			}
			if (!this.IsTwoPhaseFeatureActivationEnabled(featureId))
			{
				return SPFeatureActivationPhase.None;
			}
			foreach (SPFeatureActivationInfo spfeatureActivationInfo in this.FeaturesToActivateOnCopy)
			{
				if (spfeatureActivationInfo.FeatureId == featureId)
				{
					return this.ActivationPhase;
				}
			}
			return SPFeatureActivationPhase.None;
		}

		// Token: 0x06005C72 RID: 23666 RVA: 0x002C27E4 File Offset: 0x002C09E4
		public bool IsTwoPhaseFeatureActivationEnabled(Guid featureId)
		{
			bool flag = false;
			DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.TwoPhaseFeatureActivationCallOut, null, Guid.Empty, out flag);
			if (flag && featureId == this.taxonomyFieldAddedFeatureId)
			{
				DarkDeploymentUtility.TryGetIsFeatureEnabled(ExpFeatureId.TwoPhaseFeatureActivationCallOutTaxonomy, null, Guid.Empty, out flag);
			}
			return flag;
		}

		// Token: 0x06005C73 RID: 23667 RVA: 0x002C282C File Offset: 0x002C0A2C
		internal bool IsAsyncFeatureActivationEnabled(string template)
		{
			if (template != null)
			{
				if (template == "SPSPERS")
				{
					return true;
				}
				if (template == "GROUP")
				{
					return true;
				}
				if (template == "STS")
				{
					return true;
				}
				if (template == "SITEPAGEPUBLISHING")
				{
					return true;
				}
			}
			ULS.SendTraceTag(17367695U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Async Feature is not enabled for Template {0}", new object[] { template });
			return false;
		}

		// Token: 0x040037B6 RID: 14262
		private readonly Guid id;

		// Token: 0x040037B7 RID: 14263
		private readonly Guid taxonomyFieldAddedFeatureId = new Guid("73EF14B1-13A9-416b-A9B5-ECECA2B0604C");
	}
}
