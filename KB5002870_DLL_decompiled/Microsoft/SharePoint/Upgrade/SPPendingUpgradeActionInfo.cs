using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

public class SPPendingUpgradeActionInfo
{
	private IEnumerable<SPUpgradeActionInfo> m_UpgradeActions;

	private string m_ObjectName;

	private string m_ObjectType;

	private string m_ParentName;

	private string m_ParentType;

	private int m_Level;

	private SPPendingUpgradeStatus m_Status;

	public IEnumerable<SPUpgradeActionInfo> UpgradeActions
	{
		get
		{
			return m_UpgradeActions;
		}
		set
		{
			m_UpgradeActions = value;
		}
	}

	public string ObjectName
	{
		get
		{
			return m_ObjectName;
		}
		set
		{
			m_ObjectName = value;
		}
	}

	public string ObjectType
	{
		get
		{
			return m_ObjectType;
		}
		set
		{
			m_ObjectType = value;
		}
	}

	public string ParentName
	{
		get
		{
			return m_ParentName;
		}
		set
		{
			m_ParentName = value;
		}
	}

	public string ParentType
	{
		get
		{
			return m_ParentType;
		}
		set
		{
			m_ParentType = value;
		}
	}

	public int Level
	{
		get
		{
			return m_Level;
		}
		set
		{
			m_Level = value;
		}
	}

	public SPPendingUpgradeStatus Status
	{
		get
		{
			return m_Status;
		}
		set
		{
			m_Status = value;
		}
	}

	public SPPendingUpgradeActionInfo()
	{
		m_UpgradeActions = null;
		m_ObjectName = null;
		m_ObjectType = null;
		m_ParentName = null;
		m_ParentType = null;
		m_Level = -1;
		m_Status = SPPendingUpgradeStatus.Unknown;
	}

	internal static IEnumerable<SPPendingUpgradeActionInfo> ListPendingUpgradeActions(IUpgradable iupg, bool recursive)
	{
		SPChunkedArrayList<SPPendingUpgradeActionInfo> pendingUpgradeActions = new SPChunkedArrayList<SPPendingUpgradeActionInfo>(100);
		SPConfigurationDatabase local = SPConfigurationDatabase.Local;
		SPManager instance = SPManager.Instance;
		SPHierarchyManager hierarchyManager = SPManager.Instance.Session.HierarchyManager;
		try
		{
			if (local.IsBackwardsCompatible != TriState.True)
			{
				ProcessObject(ref pendingUpgradeActions, instance, iupg, local, local, hierarchyManager);
			}
			else
			{
				SPTree<object> sPTree = hierarchyManager.Lookup(iupg);
				if (!sPTree.IsGrown)
				{
					try
					{
						hierarchyManager.ForceGrowBranches = true;
						hierarchyManager.Grow(sPTree, recursive, SPManager.Instance.Session.DelegateManager);
					}
					finally
					{
						hierarchyManager.ForceGrowBranches = false;
					}
				}
				foreach (object item in sPTree.DepthFirstEnumeration)
				{
					if (item is IEnumerable enumerable)
					{
						foreach (object item2 in enumerable)
						{
							if (item2 != null)
							{
								ProcessObject(ref pendingUpgradeActions, instance, iupg, item, item2, hierarchyManager);
							}
						}
					}
					else
					{
						ProcessObject(ref pendingUpgradeActions, instance, iupg, item, item, hierarchyManager);
					}
				}
			}
		}
		finally
		{
			instance.Invalidate();
		}
		return pendingUpgradeActions;
	}

	private static string DisplayNameHelper(object obj)
	{
		string result = null;
		SPPersistedObject sPPersistedObject = obj as SPPersistedObject;
		SPSite sPSite = obj as SPSite;
		SPWebTemplate sPWebTemplate = obj as SPWebTemplate;
		if (sPPersistedObject != null)
		{
			result = sPPersistedObject.DisplayName;
		}
		else if (sPSite != null)
		{
			result = sPSite.Url;
		}
		else if (sPWebTemplate != null)
		{
			result = sPWebTemplate.Name;
		}
		else if (obj != null)
		{
			result = obj.ToString();
		}
		return result;
	}

	private static void ProcessObject(ref SPChunkedArrayList<SPPendingUpgradeActionInfo> pendingUpgradeActions, SPManager manager, IUpgradable root, object obj, object objInner, SPHierarchyManager hmngr)
	{
		SPTree<object> sPTree = hmngr.Lookup(obj);
		object obj2 = hmngr.ParentObject(obj);
		int num = 0;
		while (sPTree.Root != null && sPTree.Value != root)
		{
			num++;
			sPTree = sPTree.Root;
		}
		string objectType = objInner.GetType().ToString();
		string parentType = ((obj2 == null) ? string.Empty : obj2.GetType().ToString());
		bool flag = manager.CanUpgrade(objInner);
		bool flag2 = manager.NeedsUpgrade(objInner, bRecurse: false);
		TriState triState = manager.IsBackwardsCompatible(objInner, bRecurse: false);
		SPPendingUpgradeStatus status = ((!flag) ? SPPendingUpgradeStatus.CannotUpgrade : (flag2 ? ((triState == TriState.True) ? SPPendingUpgradeStatus.NeedsUpgradeBackwardsCompatible : SPPendingUpgradeStatus.NeedsUpgrade) : SPPendingUpgradeStatus.OK));
		SPPendingUpgradeActionInfo sPPendingUpgradeActionInfo = new SPPendingUpgradeActionInfo();
		sPPendingUpgradeActionInfo.ObjectName = DisplayNameHelper(objInner);
		sPPendingUpgradeActionInfo.ObjectType = objectType;
		sPPendingUpgradeActionInfo.ParentName = DisplayNameHelper(obj2);
		sPPendingUpgradeActionInfo.ParentType = parentType;
		sPPendingUpgradeActionInfo.Level = num;
		sPPendingUpgradeActionInfo.Status = status;
		if (flag2)
		{
			SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions = new SPChunkedArrayList<SPUpgradeActionInfo>(10);
			ListPendingSPActions(ref upgradeActions, objInner);
			ListPendingTemplateUpgradeActions(ref upgradeActions, objInner);
			ListPendingFeatureUpgradeActions(ref upgradeActions, objInner);
			if (upgradeActions.Length > 0)
			{
				sPPendingUpgradeActionInfo.UpgradeActions = upgradeActions;
			}
		}
		pendingUpgradeActions.Append(sPPendingUpgradeActionInfo);
	}

	private static void ProcessUpgrader(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, IUpgrader iuper)
	{
		SPSequence sPSequence = iuper as SPSequence;
		SPActionSequence sPActionSequence = iuper as SPActionSequence;
		if (sPSequence == null || !sPSequence.NeedsUpgrade || ((sPSequence is SPContentDatabaseSequence || sPSequence is SPContentDatabaseSequence2) && sPActionSequence != null && sPActionSequence.RunnableActions.Count == 0) || (sPSequence is SPContentDatabaseSprocsSequence sPContentDatabaseSprocsSequence && !sPContentDatabaseSprocsSequence.IsDatabaseSignatureChanged()))
		{
			return;
		}
		SPUpgradeActionInfo value = SPUpgradeActionInfo.FillFromSPSequence(sPSequence);
		upgradeActions.Append(value);
		if (sPActionSequence == null)
		{
			return;
		}
		IDictionary<Version, SPAction> runnableActions = sPActionSequence.RunnableActions;
		foreach (KeyValuePair<Version, SPAction> item in runnableActions)
		{
			SPUpgradeActionInfo value2 = SPUpgradeActionInfo.FillFromSPAction(sPSequence, item.Value);
			upgradeActions.Append(value2);
		}
	}

	private static void ListPendingSPActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
	{
		try
		{
			SPUpgradeSession sPUpgradeSession = new SPUpgradeSession();
			SPDelegateManager delegateManager = sPUpgradeSession.DelegateManager;
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = delegateManager.GetUpgraders(obj);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							ProcessUpgrader(ref upgradeActions, item4);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979525u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error listing pending upgrade actions for object {0}: {1} ", new object[2]
			{
				DisplayNameHelper(obj),
				ex.ToString()
			}));
		}
	}

	private static void ListPendingTemplateUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
	{
		if (!(obj is SPWeb sPWeb))
		{
			return;
		}
		int num = 15;
		SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(num);
		List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
		SPWebTemplateSequence sPWebTemplateSequence;
		if (sPWeb.IsRootWeb)
		{
			sPWebTemplateSequence = new SPWebTemplateSequenceForSite();
			sPWebTemplateSequence.Initialize(sPWeb.Site);
		}
		else
		{
			sPWebTemplateSequence = new SPWebTemplateSequenceForWeb();
			sPWebTemplateSequence.Initialize(sPWeb);
		}
		foreach (SPXmlConfiguration item in list)
		{
			List<SPXmlWebTemplateConfiguration> webTemplateConfigurations = item.GetWebTemplateConfigurations(sPWeb.WebTemplateId, (uint)sPWeb.Locale.LCID);
			foreach (SPXmlWebTemplateConfiguration item2 in webTemplateConfigurations)
			{
				if (item2.IsApplicable(sPWebTemplateSequence))
				{
					SPUpgradeActionInfo value = SPUpgradeActionInfo.FillFromTemplateAction(item2, num);
					upgradeActions.Append(value);
				}
			}
		}
	}

	private static void ListPendingFeatureUpgradeActions(ref SPChunkedArrayList<SPUpgradeActionInfo> upgradeActions, object obj)
	{
		SPFarm sPFarm = obj as SPFarm;
		SPWebApplication sPWebApplication = obj as SPWebApplication;
		SPSite sPSite = obj as SPSite;
		SPWeb sPWeb = obj as SPWeb;
		SPFeatureQueryResultCollection sPFeatureQueryResultCollection = null;
		if (sPFarm != null)
		{
			SPFeatureScope scope = SPFeatureScope.Farm;
			sPFeatureQueryResultCollection = SPWebService.QueryFeaturesInAllWebServices(scope, needsUpgrade: true);
		}
		else if (sPWebApplication != null)
		{
			SPFeatureScope scope = SPFeatureScope.WebApplication;
			sPFeatureQueryResultCollection = sPWebApplication.QueryFeatures(scope, needsUpgrade: true);
			sPFarm = SPFarm.Local;
		}
		else if (sPSite != null)
		{
			SPFeatureScope scope = SPFeatureScope.Site;
			sPFeatureQueryResultCollection = sPSite.QueryFeatures(scope, needsUpgrade: true);
			sPWebApplication = sPSite.WebApplication;
			sPFarm = SPFarm.Local;
		}
		else if (sPWeb != null)
		{
			SPFeatureScope scope = SPFeatureScope.Web;
			sPSite = sPWeb.Site;
			sPFeatureQueryResultCollection = sPSite.QueryFeatures(scope, needsUpgrade: true);
			sPWebApplication = sPSite.WebApplication;
			sPFarm = SPFarm.Local;
		}
		if (sPFeatureQueryResultCollection == null)
		{
			return;
		}
		foreach (SPFeature item in sPFeatureQueryResultCollection)
		{
			SPFeatureDefinition definition = item.Definition;
			int num = 0;
			foreach (SPFeatureUpgradeAction upgradeAction in definition.UpgradeActions)
			{
				if (SPVersionRange.InRange(upgradeAction.VersionRange, item.Version))
				{
					num++;
					SPUpgradeActionInfo value = SPUpgradeActionInfo.FillFromFeatureAction(upgradeAction);
					upgradeActions.Append(value);
				}
			}
			if (num == 0)
			{
				SPUpgradeActionInfo value2 = SPUpgradeActionInfo.FillFromFeatureDefinition(definition);
				upgradeActions.Append(value2);
			}
		}
	}
}
