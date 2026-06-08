using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200308A RID: 12426
	public class SPPendingUpgradeActionInfo
	{
		// Token: 0x0601E121 RID: 123169 RVA: 0x00A640EC File Offset: 0x00A622EC
		public SPPendingUpgradeActionInfo()
		{
			this.m_UpgradeActions = null;
			this.m_ObjectName = null;
			this.m_ObjectType = null;
			this.m_ParentName = null;
			this.m_ParentType = null;
			this.m_Level = -1;
			this.m_Status = SPPendingUpgradeStatus.Unknown;
		}

		// Token: 0x17009A9F RID: 39583
		// (get) Token: 0x0601E122 RID: 123170 RVA: 0x00A64125 File Offset: 0x00A62325
		// (set) Token: 0x0601E123 RID: 123171 RVA: 0x00A6412D File Offset: 0x00A6232D
		public IEnumerable<SPUpgradeActionInfo> UpgradeActions
		{
			get
			{
				return this.m_UpgradeActions;
			}
			set
			{
				this.m_UpgradeActions = value;
			}
		}

		// Token: 0x17009AA0 RID: 39584
		// (get) Token: 0x0601E124 RID: 123172 RVA: 0x00A64136 File Offset: 0x00A62336
		// (set) Token: 0x0601E125 RID: 123173 RVA: 0x00A6413E File Offset: 0x00A6233E
		public string ObjectName
		{
			get
			{
				return this.m_ObjectName;
			}
			set
			{
				this.m_ObjectName = value;
			}
		}

		// Token: 0x17009AA1 RID: 39585
		// (get) Token: 0x0601E126 RID: 123174 RVA: 0x00A64147 File Offset: 0x00A62347
		// (set) Token: 0x0601E127 RID: 123175 RVA: 0x00A6414F File Offset: 0x00A6234F
		public string ObjectType
		{
			get
			{
				return this.m_ObjectType;
			}
			set
			{
				this.m_ObjectType = value;
			}
		}

		// Token: 0x17009AA2 RID: 39586
		// (get) Token: 0x0601E128 RID: 123176 RVA: 0x00A64158 File Offset: 0x00A62358
		// (set) Token: 0x0601E129 RID: 123177 RVA: 0x00A64160 File Offset: 0x00A62360
		public string ParentName
		{
			get
			{
				return this.m_ParentName;
			}
			set
			{
				this.m_ParentName = value;
			}
		}

		// Token: 0x17009AA3 RID: 39587
		// (get) Token: 0x0601E12A RID: 123178 RVA: 0x00A64169 File Offset: 0x00A62369
		// (set) Token: 0x0601E12B RID: 123179 RVA: 0x00A64171 File Offset: 0x00A62371
		public string ParentType
		{
			get
			{
				return this.m_ParentType;
			}
			set
			{
				this.m_ParentType = value;
			}
		}

		// Token: 0x17009AA4 RID: 39588
		// (get) Token: 0x0601E12C RID: 123180 RVA: 0x00A6417A File Offset: 0x00A6237A
		// (set) Token: 0x0601E12D RID: 123181 RVA: 0x00A64182 File Offset: 0x00A62382
		public int Level
		{
			get
			{
				return this.m_Level;
			}
			set
			{
				this.m_Level = value;
			}
		}

		// Token: 0x17009AA5 RID: 39589
		// (get) Token: 0x0601E12E RID: 123182 RVA: 0x00A6418B File Offset: 0x00A6238B
		// (set) Token: 0x0601E12F RID: 123183 RVA: 0x00A64193 File Offset: 0x00A62393
		public SPPendingUpgradeStatus Status
		{
			get
			{
				return this.m_Status;
			}
			set
			{
				this.m_Status = value;
			}
		}

		// Token: 0x0601E130 RID: 123184 RVA: 0x00A6419C File Offset: 0x00A6239C
		internal static IEnumerable<SPPendingUpgradeActionInfo> ListPendingUpgradeActions(IUpgradable iupg, bool recursive)
		{
			SPChunkedArrayList<SPPendingUpgradeActionInfo> spchunkedArrayList = new SPChunkedArrayList<SPPendingUpgradeActionInfo>(100);
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			SPManager instance = SPManager.Instance;
			SPHierarchyManager hierarchyManager = SPManager.Instance.Session.HierarchyManager;
			try
			{
				if (local.IsBackwardsCompatible != TriState.True)
				{
					SPPendingUpgradeActionInfo.ProcessObject(ref spchunkedArrayList, instance, iupg, local, local, hierarchyManager);
				}
				else
				{
					SPTree<object> sptree = hierarchyManager.Lookup(iupg);
					if (!sptree.IsGrown)
					{
						try
						{
							hierarchyManager.ForceGrowBranches = true;
							hierarchyManager.Grow(sptree, recursive, SPManager.Instance.Session.DelegateManager);
						}
						finally
						{
							hierarchyManager.ForceGrowBranches = false;
						}
					}
					foreach (object obj in sptree.DepthFirstEnumeration)
					{
						IEnumerable enumerable = obj as IEnumerable;
						if (enumerable != null)
						{
							using (IEnumerator enumerator2 = enumerable.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									if (obj2 != null)
									{
										SPPendingUpgradeActionInfo.ProcessObject(ref spchunkedArrayList, instance, iupg, obj, obj2, hierarchyManager);
									}
								}
								continue;
							}
						}
						SPPendingUpgradeActionInfo.ProcessObject(ref spchunkedArrayList, instance, iupg, obj, obj, hierarchyManager);
					}
				}
			}
			finally
			{
				instance.Invalidate();
			}
			return spchunkedArrayList;
		}

		// Token: 0x0601E131 RID: 123185 RVA: 0x00A642F4 File Offset: 0x00A624F4
		private static string DisplayNameHelper(object obj)
		{
			string text = null;
			SPPersistedObject sppersistedObject = obj as SPPersistedObject;
			SPSite spsite = obj as SPSite;
			SPWebTemplate spwebTemplate = obj as SPWebTemplate;
			if (sppersistedObject != null)
			{
				text = sppersistedObject.DisplayName;
			}
			else if (spsite != null)
			{
				text = spsite.Url;
			}
			else if (spwebTemplate != null)
			{
				text = spwebTemplate.Name;
			}
			else if (obj != null)
			{
				text = obj.ToString();
			}
			return text;
		}

		// Token: 0x0601E132 RID: 123186 RVA: 0x00A64350 File Offset: 0x00A62550
		private static void ProcessObject(ref SPChunkedArrayList<SPPendingUpgradeActionInfo> pendingUpgradeActions, SPManager manager, IUpgradable root, object obj, object objInner, SPHierarchyManager hmngr)
		{
			SPTree<object> sptree = hmngr.Lookup(obj);
			object obj2 = hmngr.ParentObject(obj);
			int num = 0;
			while (sptree.Root != null && sptree.Value != root)
			{
				num++;
				sptree = sptree.Root;
			}
			string text = objInner.GetType().ToString();
			string text2 = ((obj2 == null) ? string.Empty : obj2.GetType().ToString());
			bool flag = manager.CanUpgrade(objInner);
			bool flag2 = manager.NeedsUpgrade(objInner, false);
			TriState triState = manager.IsBackwardsCompatible(objInner, false);
			SPPendingUpgradeStatus sppendingUpgradeStatus;
			if (!flag)
			{
				sppendingUpgradeStatus = SPPendingUpgradeStatus.CannotUpgrade;
			}
			else if (flag2)
			{
				if (triState == TriState.True)
				{
					sppendingUpgradeStatus = SPPendingUpgradeStatus.NeedsUpgradeBackwardsCompatible;
				}
				else
				{
					sppendingUpgradeStatus = SPPendingUpgradeStatus.NeedsUpgrade;
				}
			}
			else
			{
				sppendingUpgradeStatus = SPPendingUpgradeStatus.OK;
			}
			SPPendingUpgradeActionInfo sppendingUpgradeActionInfo = new SPPendingUpgradeActionInfo();
			sppendingUpgradeActionInfo.ObjectName = SPPendingUpgradeActionInfo.DisplayNameHelper(objInner);
			sppendingUpgradeActionInfo.ObjectType = text;
			sppendingUpgradeActionInfo.ParentName = SPPendingUpgradeActionInfo.DisplayNameHelper(obj2);
			sppendingUpgradeActionInfo.ParentType = text2;
			sppendingUpgradeActionInfo.Level = num;
			sppendingUpgradeActionInfo.Status = sppendingUpgradeStatus;
			if (flag2)
			{
				SPChunkedArrayList<SPUpgradeActionInfo> spchunkedArrayList = new SPChunkedArrayList<SPUpgradeActionInfo>(10);
				SPPendingUpgradeActionInfo.ListPendingSPActions(ref spchunkedArrayList, objInner);
				SPPendingUpgradeActionInfo.ListPendingTemplateUpgradeActions(ref spchunkedArrayList, objInner);
				SPPendingUpgradeActionInfo.ListPendingFeatureUpgradeActions(ref spchunkedArrayList, objInner);
				if (spchunkedArrayList.Length > 0)
				{
					sppendingUpgradeActionInfo.UpgradeActions = spchunkedArrayList;
				}
			}
			pendingUpgradeActions.Append(sppendingUpgradeActionInfo);
		}

		// Token: 0x0601E133 RID: 123187 RVA: 0x00A64478 File Offset: 0x00A62678
		private static void ProcessUpgrader(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, IUpgrader iuper)
		{
			SPSequence spsequence = iuper as SPSequence;
			SPActionSequence spactionSequence = iuper as SPActionSequence;
			if (spsequence != null && spsequence.NeedsUpgrade)
			{
				bool flag = spsequence is SPContentDatabaseSequence || spsequence is SPContentDatabaseSequence2;
				if (flag && spactionSequence != null && spactionSequence.RunnableActions.Count == 0)
				{
					return;
				}
				SPContentDatabaseSprocsSequence spcontentDatabaseSprocsSequence = spsequence as SPContentDatabaseSprocsSequence;
				if (spcontentDatabaseSprocsSequence != null && !spcontentDatabaseSprocsSequence.IsDatabaseSignatureChanged())
				{
					return;
				}
				SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromSPSequence(spsequence);
				upgradeActions.Append(spupgradeActionInfo);
				if (spactionSequence != null)
				{
					IDictionary<Version, SPAction> runnableActions = spactionSequence.RunnableActions;
					foreach (KeyValuePair<Version, SPAction> keyValuePair in runnableActions)
					{
						SPUpgradeActionInfo spupgradeActionInfo2 = SPUpgradeActionInfo.FillFromSPAction(spsequence, keyValuePair.Value);
						upgradeActions.Append(spupgradeActionInfo2);
					}
				}
			}
		}

		// Token: 0x0601E134 RID: 123188 RVA: 0x00A64550 File Offset: 0x00A62750
		private static void ListPendingSPActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
		{
			try
			{
				SPUpgradeSession spupgradeSession = new SPUpgradeSession();
				SPDelegateManager delegateManager = spupgradeSession.DelegateManager;
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = delegateManager.GetUpgraders(obj);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> sortedList in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> keyValuePair in sortedList)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> keyValuePair2 in keyValuePair.Value)
						{
							foreach (IUpgrader upgrader in keyValuePair2.Value)
							{
								SPPendingUpgradeActionInfo.ProcessUpgrader(ref upgradeActions, upgrader);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1979525U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error listing pending upgrade actions for object {0}: {1} ", new object[]
				{
					SPPendingUpgradeActionInfo.DisplayNameHelper(obj),
					ex.ToString()
				}));
			}
		}

		// Token: 0x0601E135 RID: 123189 RVA: 0x00A646BC File Offset: 0x00A628BC
		private static void ListPendingTemplateUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
		{
			SPWeb spweb = obj as SPWeb;
			if (spweb != null)
			{
				int num = 15;
				SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(num);
				List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
				SPWebTemplateSequence spwebTemplateSequence;
				if (spweb.IsRootWeb)
				{
					spwebTemplateSequence = new SPWebTemplateSequenceForSite();
					spwebTemplateSequence.Initialize(spweb.Site);
				}
				else
				{
					spwebTemplateSequence = new SPWebTemplateSequenceForWeb();
					spwebTemplateSequence.Initialize(spweb);
				}
				foreach (SPXmlConfiguration spxmlConfiguration in list)
				{
					List<SPXmlWebTemplateConfiguration> webTemplateConfigurations = spxmlConfiguration.GetWebTemplateConfigurations(spweb.WebTemplateId, (uint)spweb.Locale.LCID);
					foreach (SPXmlWebTemplateConfiguration spxmlWebTemplateConfiguration in webTemplateConfigurations)
					{
						if (spxmlWebTemplateConfiguration.IsApplicable(spwebTemplateSequence))
						{
							SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromTemplateAction(spxmlWebTemplateConfiguration, num);
							upgradeActions.Append(spupgradeActionInfo);
						}
					}
				}
			}
		}

		// Token: 0x0601E136 RID: 123190 RVA: 0x00A647C8 File Offset: 0x00A629C8
		private static void ListPendingFeatureUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
		{
			SPFarm spfarm = obj as SPFarm;
			SPWebApplication spwebApplication = obj as SPWebApplication;
			SPSite spsite = obj as SPSite;
			SPWeb spweb = obj as SPWeb;
			SPFeatureQueryResultCollection spfeatureQueryResultCollection = null;
			if (spfarm != null)
			{
				SPFeatureScope spfeatureScope = SPFeatureScope.Farm;
				spfeatureQueryResultCollection = SPWebService.QueryFeaturesInAllWebServices(spfeatureScope, true);
			}
			else if (spwebApplication != null)
			{
				SPFeatureScope spfeatureScope = SPFeatureScope.WebApplication;
				spfeatureQueryResultCollection = spwebApplication.QueryFeatures(spfeatureScope, true);
				spfarm = SPFarm.Local;
			}
			else if (spsite != null)
			{
				SPFeatureScope spfeatureScope = SPFeatureScope.Site;
				spfeatureQueryResultCollection = spsite.QueryFeatures(spfeatureScope, true);
				spwebApplication = spsite.WebApplication;
				spfarm = SPFarm.Local;
			}
			else if (spweb != null)
			{
				SPFeatureScope spfeatureScope = SPFeatureScope.Web;
				spsite = spweb.Site;
				spfeatureQueryResultCollection = spsite.QueryFeatures(spfeatureScope, true);
				spwebApplication = spsite.WebApplication;
				spfarm = SPFarm.Local;
			}
			if (spfeatureQueryResultCollection != null)
			{
				foreach (SPFeature spfeature in spfeatureQueryResultCollection)
				{
					SPFeatureDefinition definition = spfeature.Definition;
					int num = 0;
					foreach (SPFeatureUpgradeAction spfeatureUpgradeAction in definition.UpgradeActions)
					{
						if (SPVersionRange.InRange(spfeatureUpgradeAction.VersionRange, spfeature.Version))
						{
							num++;
							SPUpgradeActionInfo spupgradeActionInfo = SPUpgradeActionInfo.FillFromFeatureAction(spfeatureUpgradeAction);
							upgradeActions.Append(spupgradeActionInfo);
						}
					}
					if (num == 0)
					{
						SPUpgradeActionInfo spupgradeActionInfo2 = SPUpgradeActionInfo.FillFromFeatureDefinition(definition);
						upgradeActions.Append(spupgradeActionInfo2);
					}
				}
			}
		}

		// Token: 0x040191B9 RID: 102841
		private IEnumerable<SPUpgradeActionInfo> m_UpgradeActions;

		// Token: 0x040191BA RID: 102842
		private string m_ObjectName;

		// Token: 0x040191BB RID: 102843
		private string m_ObjectType;

		// Token: 0x040191BC RID: 102844
		private string m_ParentName;

		// Token: 0x040191BD RID: 102845
		private string m_ParentType;

		// Token: 0x040191BE RID: 102846
		private int m_Level;

		// Token: 0x040191BF RID: 102847
		private SPPendingUpgradeStatus m_Status;
	}
}
