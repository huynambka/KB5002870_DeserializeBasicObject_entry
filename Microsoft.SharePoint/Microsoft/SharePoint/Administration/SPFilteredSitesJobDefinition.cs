using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200080F RID: 2063
	[Guid("7CE1F687-34F4-4C3E-BB06-0127B3A56342")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPFilteredSitesJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x060054C6 RID: 21702
		protected abstract Guid FeatureId { get; }

		// Token: 0x060054C7 RID: 21703 RVA: 0x0028F135 File Offset: 0x0028D335
		protected SPFilteredSitesJobDefinition()
		{
		}

		// Token: 0x060054C8 RID: 21704 RVA: 0x0028F13D File Offset: 0x0028D33D
		protected SPFilteredSitesJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x060054C9 RID: 21705 RVA: 0x0028F148 File Offset: 0x0028D348
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
			if (contentDatabase == null)
			{
				throw new ArgumentException("contentDatabase");
			}
			if (jobState == null)
			{
				throw new ArgumentException("jobState");
			}
			int num = 0;
			object obj = jobState["LastFeatureQueryResultBatch"];
			if (obj != null)
			{
				num = (int)obj;
			}
			bool flag = false;
			bool flag2;
			do
			{
				using (SPFeatureQueryResultCollection spfeatureQueryResultCollection = this.QueryFeatures(contentDatabase, num))
				{
					int num2;
					if (this.ProcessFeatures(spfeatureQueryResultCollection, jobState, out num2))
					{
						jobState["LastFeatureQueryResultBatch"] = num;
						num++;
						flag = num2 != 500;
						flag2 = jobState.ShouldStop;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			while (!flag && !flag2);
			if (flag)
			{
				jobState.Remove("LastFeatureQueryResultBatch");
			}
		}

		// Token: 0x060054CA RID: 21706 RVA: 0x0028F20C File Offset: 0x0028D40C
		private bool ProcessFeatures(SPFeatureQueryResultCollection features, SPJobState jobState, out int featuresProcessed)
		{
			featuresProcessed = 0;
			foreach (SPFeature spfeature in features)
			{
				ULS.ShipAssertTag(4761299U, ULSCat.msoulscat_WSS_Timer, spfeature != null);
				if (spfeature != null)
				{
					try
					{
						using (new SPMonitoredScope(string.Format("{0} Job: Processing {1}", this.Name, spfeature.ParentName)))
						{
							ULS.ShipAssertTag(4761300U, ULSCat.msoulscat_WSS_Timer, spfeature.Scope == SPFeatureScope.Site || spfeature.Scope == SPFeatureScope.Web);
							ULS.ShipAssertTag(4761301U, ULSCat.msoulscat_WSS_Timer, spfeature.Parent != null);
							switch (spfeature.Scope)
							{
							case SPFeatureScope.Site:
								this.ProcessSite((SPSite)spfeature.Parent, jobState);
								break;
							case SPFeatureScope.Web:
								this.ProcessWeb((SPWeb)spfeature.Parent, jobState);
								break;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4761302U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Unexpected, "{0} Job: Error while processing {1}. {2}", new object[]
						{
							this.Name,
							spfeature.ParentName,
							ex.ToString()
						});
					}
				}
				featuresProcessed++;
				if (jobState.ShouldStop)
				{
					ULS.SendTraceTag(20268362U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Pausing job after processing {1} features.", new object[] { this.Name, featuresProcessed });
					return false;
				}
			}
			ULS.SendTraceTag(20268363U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Finished processing a batch of {1} features.", new object[] { this.Name, featuresProcessed });
			return true;
		}

		// Token: 0x060054CB RID: 21707 RVA: 0x0028F41C File Offset: 0x0028D61C
		protected virtual SPFeatureQueryResultCollection QueryFeatures(SPContentDatabase contentDatabase)
		{
			return this.QueryFeatures(contentDatabase, -1);
		}

		// Token: 0x060054CC RID: 21708 RVA: 0x0028F428 File Offset: 0x0028D628
		protected virtual SPFeatureQueryResultCollection QueryFeatures(SPContentDatabase contentDatabase, int pagingToken)
		{
			if (contentDatabase == null)
			{
				throw new ArgumentException("contentDatabase");
			}
			ULS.SendTraceTag(20268364U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "{0} Job: Fetching a batch of features to process. Paging token: {1}", new object[] { this.Name, pagingToken });
			return contentDatabase.QueryFeatures(this.FeatureId, (long)pagingToken);
		}

		// Token: 0x060054CD RID: 21709 RVA: 0x0028F487 File Offset: 0x0028D687
		public virtual void ProcessSite(SPSite site, SPJobState jobState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060054CE RID: 21710 RVA: 0x0028F48E File Offset: 0x0028D68E
		public virtual void ProcessWeb(SPWeb web, SPJobState jobState)
		{
			throw new NotImplementedException();
		}
	}
}
