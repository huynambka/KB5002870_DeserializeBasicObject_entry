using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.Preservation;

public class HoldSettings
{
	private const char HOLD_DELIMITER = ';';

	private const string EMPTY_HOLD_INFO = "<holdItems/>";

	private const string XP_SELECT_HOLD = "holdItems/holdItem[@holdId=\"{0}\" and @url=\"{1}\"]";

	internal const string HOLD_EVENT_DATA_TEMPLATE = "<data holdId='{0}' caseId='{1}' url='{2}' query='{3}' culture='{4}'></data>";

	private static Guid BypassQuotaCheckKillSwitch = new Guid("734DCF88-AE6A-4BAA-94E7-8D54BF3D60CB");

	private SPWeb rootWeb;

	private List<HoldInfo> holds;

	private List<HoldInfo> dirtyHolds;

	private XmlDocument holdXml;

	private SPFile holdDataFile;

	private XmlNamespaceManager nsMgr;

	private bool? siteUsesQBE = null;

	internal bool QueryBasedPreservationEnabled
	{
		get
		{
			if (!siteUsesQBE.HasValue)
			{
				siteUsesQBE = IsQueryBasedPreservationEnabled(rootWeb.Site);
			}
			return siteUsesQBE == true;
		}
	}

	internal XmlDocument HoldXml
	{
		get
		{
			if (holdXml == null)
			{
				RefreshDataFile();
			}
			return holdXml;
		}
		set
		{
			holdXml = value;
		}
	}

	private static bool ShouldBypassQuotaCheck()
	{
		return !SPKillSwitch.IsActivated(BypassQuotaCheckKillSwitch, "3/2/2018", "BypassQuotaCheck");
	}

	public HoldSettings(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		rootWeb = site.RootWeb;
		holds = new List<HoldInfo>();
		dirtyHolds = new List<HoldInfo>();
		Init();
	}

	private void Init()
	{
		string allHoldsProperty = GetAllHoldsProperty();
		bool isUrlValidationDisabled = false;
		if (rootWeb != null && !string.IsNullOrWhiteSpace(rootWeb.WebTemplate) && rootWeb.WebTemplate.Equals(SPComplianceConstants.MySiteTemplate, StringComparison.InvariantCultureIgnoreCase))
		{
			isUrlValidationDisabled = true;
		}
		if (string.IsNullOrEmpty(allHoldsProperty))
		{
			return;
		}
		string[] array = allHoldsProperty.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			HoldInfo holdInfo = HoldInfo.Parse(array[i]);
			if (holdInfo != null)
			{
				holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(GetSiteSubscription()).Days;
				if (!holdInfo.IsHoldReleasePeriodExpired())
				{
					holdInfo.IsUrlValidationDisabled = isUrlValidationDisabled;
					holds.Add(holdInfo);
				}
			}
		}
	}

	internal string GetAllHoldsProperty()
	{
		return ((StringDictionary)(object)rootWeb.Properties)["AllWebHolds"];
	}

	internal void SetAllHoldsProperty(string property)
	{
		if (ShouldBypassQuotaCheck())
		{
			if (!rootWeb.AllProperties.ContainsKey("AllWebHolds".ToLower()))
			{
				rootWeb.AllProperties.Add("AllWebHolds".ToLower(), property);
			}
			else
			{
				rootWeb.AllProperties["AllWebHolds".ToLower()] = property;
			}
		}
		else if (!((StringDictionary)(object)rootWeb.Properties).ContainsKey("AllWebHolds"))
		{
			((StringDictionary)(object)rootWeb.Properties).Add("AllWebHolds", property);
		}
		else
		{
			((StringDictionary)(object)rootWeb.Properties)["AllWebHolds"] = property;
		}
	}

	public SPSiteSubscription GetSiteSubscription()
	{
		return rootWeb.Site.SiteSubscription;
	}

	public List<HoldInfo> GetAllHolds()
	{
		return holds;
	}

	public List<HoldInfo> GetAllValidHolds()
	{
		return holds.Where((HoldInfo h) => !h.IsExcluded).ToList();
	}

	public List<HoldInfo> GetExcludedHolds()
	{
		return holds.Where((HoldInfo h) => h.IsExcluded).ToList();
	}

	internal HoldInfo GetHold(HoldInfo predicate)
	{
		HoldInfo result = null;
		foreach (HoldInfo hold in holds)
		{
			if (hold.Equals(predicate))
			{
				result = hold;
				break;
			}
		}
		return result;
	}

	internal HoldInfo GetPolicyHold(Guid policyId)
	{
		HoldInfo result = null;
		foreach (HoldInfo hold in holds)
		{
			if (hold.Origin == HoldOrigin.Policy && hold.HoldId.Equals(policyId))
			{
				result = hold;
				break;
			}
		}
		return result;
	}

	internal List<HoldInfo> GetPolicyHolds(Guid policyId)
	{
		List<HoldInfo> list = new List<HoldInfo>();
		foreach (HoldInfo hold in holds)
		{
			if (hold.Origin == HoldOrigin.Policy && hold.HoldId.Equals(policyId))
			{
				list.Add(hold);
			}
		}
		return list;
	}

	internal static bool IsQueryBasedPreservationEnabled(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		try
		{
			return site.Features[DlcFeatureIds.QueryBasedPreservation] != null;
		}
		catch (ArgumentException)
		{
		}
		return false;
	}

	public bool IsOnHold(string serverRelativeUrl)
	{
		return IsOnHold(serverRelativeUrl, DateTime.MaxValue, DateTime.MaxValue);
	}

	public bool IsOnQBEHold(string serverRelativeUrl)
	{
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			serverRelativeUrl += '/';
		}
		IEnumerable<HoldInfo> enumerable = holds.Where((HoldInfo h) => h.ItemHoldPeriod == 0);
		foreach (HoldInfo item in enumerable)
		{
			if (item.ServerRelativeUrl.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsOnHold(string serverRelativeUrl, out DateTime lastHoldAddedDate)
	{
		return IsOnHold(serverRelativeUrl, DateTime.MaxValue, DateTime.MaxValue, out lastHoldAddedDate);
	}

	public bool IsOnHold(string serverRelativeUrl, out DateTime lastHoldAddedDate, out IList<HoldInfo> applicableHolds)
	{
		return IsOnHold(serverRelativeUrl, DateTime.MaxValue, DateTime.MaxValue, out lastHoldAddedDate, out applicableHolds);
	}

	internal bool IsOnHold(string serverRelativeUrl, out IList<HoldInfo> applicableHolds, out bool usesQBE, out bool timeBasedOnly)
	{
		return IsOnHold(serverRelativeUrl, DateTime.MaxValue, DateTime.MaxValue, out applicableHolds, out usesQBE, out timeBasedOnly);
	}

	public bool IsOnHold(string serverRelativeUrl, bool populateQuery, out DateTime lastHoldAddedDate, out IList<HoldInfo> applicableHolds, out DateTime lastHoldUpdatedDate)
	{
		return IsOnHold(serverRelativeUrl, populateQuery, DateTime.MaxValue, DateTime.MaxValue, out lastHoldAddedDate, out applicableHolds, out lastHoldUpdatedDate);
	}

	public bool IsOnHold(string serverRelativeUrl, DateTime createdDate, DateTime modifiedDate)
	{
		DateTime lastHoldAddedDate;
		return IsOnHold(serverRelativeUrl, createdDate, modifiedDate, out lastHoldAddedDate);
	}

	public bool IsOnHold(string serverRelativeUrl, DateTime createdDate, DateTime modifiedDate, out DateTime lastHoldAddedDate)
	{
		IList<HoldInfo> applicableHolds;
		return IsOnHold(serverRelativeUrl, createdDate, modifiedDate, out lastHoldAddedDate, out applicableHolds);
	}

	public bool IsOnHold(SPResourcePath serverRelativePath, DateTime createdDate, DateTime modifiedDate, out DateTime lastHoldAddedDate)
	{
		return IsOnHold(SPResourcePath.GetDecodedUrlOrDefault(serverRelativePath), createdDate, modifiedDate, out lastHoldAddedDate);
	}

	public bool IsOnHold(string serverRelativeUrl, DateTime createdDate, DateTime modifiedDate, out DateTime lastHoldAddedDate, out IList<HoldInfo> applicableHolds)
	{
		DateTime lastHoldUpdatedDate;
		return IsOnHold(serverRelativeUrl, populateQuery: false, createdDate, modifiedDate, out lastHoldAddedDate, out applicableHolds, out lastHoldUpdatedDate);
	}

	internal bool IsOnHold(string serverRelativeUrl, DateTime createdDate, DateTime modifiedDate, out IList<HoldInfo> applicableHolds, out bool usesQBE, out bool timeBasedOnly)
	{
		usesQBE = false;
		timeBasedOnly = false;
		DateTime lastHoldAddedDate;
		DateTime lastHoldUpdatedDate;
		bool flag = IsOnHold(serverRelativeUrl, populateQuery: true, createdDate, modifiedDate, out lastHoldAddedDate, out applicableHolds, out lastHoldUpdatedDate);
		if (flag)
		{
			usesQBE = QueryBasedPreservationEnabled;
			timeBasedOnly = true;
			bool flag2 = false;
			foreach (HoldInfo applicableHold in applicableHolds)
			{
				if (applicableHold.ItemHoldPeriod == 0)
				{
					timeBasedOnly = false;
					if (!usesQBE)
					{
						break;
					}
					if (string.IsNullOrEmpty(applicableHold.Query))
					{
						usesQBE = false;
						break;
					}
				}
				if (!flag2 && !string.IsNullOrEmpty(applicableHold.Query))
				{
					flag2 = true;
				}
			}
			if (usesQBE && timeBasedOnly && !flag2)
			{
				usesQBE = false;
			}
		}
		return flag;
	}

	public bool IsOnHold(string serverRelativeUrl, bool populateQuery, DateTime createdDate, DateTime modifiedDate, out DateTime lastHoldAddedDate, out IList<HoldInfo> applicableHolds, out DateTime lastHoldUpdatedDate)
	{
		if (string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		lastHoldAddedDate = DateTime.MinValue;
		lastHoldUpdatedDate = DateTime.MinValue;
		applicableHolds = new List<HoldInfo>();
		bool result = false;
		foreach (HoldInfo hold in holds)
		{
			if (hold.IsApplicableHold(serverRelativeUrl, createdDate, modifiedDate))
			{
				result = true;
				applicableHolds.Add(hold);
				if (hold.HoldAddedDate > lastHoldAddedDate)
				{
					lastHoldAddedDate = hold.HoldAddedDate;
				}
			}
		}
		if (populateQuery)
		{
			PopulateHoldQueryInfo(applicableHolds, out lastHoldUpdatedDate);
		}
		return result;
	}

	public bool IsAnySubwebOnHold(string serverRelativeUrl)
	{
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			serverRelativeUrl += '/';
		}
		foreach (HoldInfo hold in holds)
		{
			if (!hold.IsExcluded && hold.ServerRelativeUrl.StartsWith(serverRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAnyParentOnHold(string serverRelativeUrl)
	{
		if (serverRelativeUrl == null)
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		if (!serverRelativeUrl.EndsWith("/", StringComparison.Ordinal))
		{
			serverRelativeUrl += '/';
		}
		foreach (HoldInfo hold in holds)
		{
			if (!hold.IsExcluded && serverRelativeUrl.StartsWith(hold.ServerRelativeUrl, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private SPResourcePath GetHoldFilePath()
	{
		SPResourcePath serverRelativePath = EcmCommonUrls.GetServerRelativePath(rootWeb, EcmCommonUrls.Id.EDiscoveryRootWebHoldList);
		return SPUrlUtility.CombineUrl(serverRelativePath, SPResourcePath.FromDecodedUrl("HoldInfo.Xml"));
	}

	private SPList EnsureHoldsList()
	{
		if (!EcmCommonUrls.TryGetList(rootWeb, EcmCommonUrls.Id.EDiscoveryRootWebHoldList, out var list))
		{
			SPListCollection lists = rootWeb.Lists;
			string localizedString = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPreservationHoldsListTitle;", (string)null, rootWeb.Language);
			string localizedString2 = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryPreservationHoldsListDescription;", (string)null, rootWeb.Language);
			string url = EcmCommonUrls.GetUrl(rootWeb, EcmCommonUrls.Id.EDiscoveryRootWebHoldList);
			Guid customList = WssFeatureIds.CustomList;
			Guid guid = lists.Add(localizedString, localizedString2, url, customList.ToString(), 100, (string)null);
			list = rootWeb.Lists[guid];
			((SPSecurableObject)list).BreakRoleInheritance(false);
			list.Hidden = true;
			list.RootWebOnly = true;
			list.AllowDeletion = false;
			list.Update();
		}
		return list;
	}

	private void RefreshDataFile()
	{
		holdDataFile = rootWeb.GetFile(GetHoldFilePath());
		if (holdDataFile != null && holdDataFile.Exists)
		{
			UTF8Encoding uTF8Encoding = new UTF8Encoding();
			string strXml = uTF8Encoding.GetString(holdDataFile.OpenBinary());
			holdXml = new XmlDocument();
			CommonUtility.LoadXmlString(holdXml, strXml);
		}
		if (holdXml == null)
		{
			holdXml = new XmlDocument();
			CommonUtility.LoadXmlString(holdXml, "<holdItems/>");
		}
		nsMgr = new XmlNamespaceManager(holdXml.NameTable);
	}

	public void Update()
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Invalid comparison between Unknown and I4
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected I4, but got Unknown
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected O, but got Unknown
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		if (dirtyHolds.Count <= 0)
		{
			return;
		}
		if (holds.Count((HoldInfo h) => !h.IsExcluded) > 0)
		{
			EnsureFeatureActivated(rootWeb.Site.Features, DlcFeatureIds.RecordResources);
			EnsureFeatureActivated(rootWeb.Site.Features, DlcFeatureIds.Preservation);
			if (string.Equals(rootWeb.WebTemplate, "OFFILE", StringComparison.OrdinalIgnoreCase) || string.Equals(rootWeb.WebTemplate, "BDR", StringComparison.OrdinalIgnoreCase))
			{
				EnsureFeatureActivated(rootWeb.Site.Features, DlcFeatureIds.QueryBasedPreservation);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (HoldInfo hold in holds)
		{
			stringBuilder.Append(hold.ToString());
			stringBuilder.Append(';');
		}
		SetAllHoldsProperty(stringBuilder.ToString());
		if (ShouldBypassQuotaCheck())
		{
			SPWebUpdateParameters val = new SPWebUpdateParameters();
			val.PropertyBagUpdateFlags = (SPWebPropertyBagUpdateFlags)1;
			rootWeb.Update(val);
		}
		else
		{
			rootWeb.Properties.Update();
		}
		RefreshDataFile();
		foreach (HoldInfo dirtyHold in dirtyHolds)
		{
			XmlNode queryInfoNode = GetQueryInfoNode(dirtyHold);
			if ((int)dirtyHold.Action != 2)
			{
				if (queryInfoNode == null)
				{
					queryInfoNode = CreateQueryInfoNode(dirtyHold);
					HoldXml.DocumentElement.AppendChild(queryInfoNode);
				}
				else
				{
					UpdateQueryInfoNode(queryInfoNode, dirtyHold);
				}
			}
			else
			{
				if (queryInfoNode != null)
				{
					if (dirtyHold.GracePeriodInDays != 0)
					{
						UpdateQueryInfoNode(queryInfoNode, dirtyHold);
					}
					else
					{
						HoldXml.DocumentElement.RemoveChild(queryInfoNode);
					}
				}
				IList<HoldInfo> applicableHolds = null;
				if (IsOnHold(dirtyHold.ServerRelativeUrl, populateQuery: false, out var _, out applicableHolds, out var _))
				{
					HoldInfo holdInfo = applicableHolds[0];
					PopulateHoldQueryInfo(holdInfo);
					holdInfo.HoldUpdatedDate = DateTime.UtcNow;
					queryInfoNode = GetQueryInfoNode(holdInfo);
					if (queryInfoNode == null)
					{
						queryInfoNode = CreateQueryInfoNode(holdInfo);
						HoldXml.DocumentElement.AppendChild(queryInfoNode);
					}
					else
					{
						UpdateQueryInfoNode(queryInfoNode, holdInfo);
					}
				}
			}
			string text = string.Empty;
			DiscoveryActionType action = dirtyHold.Action;
			PolicyResourceManager.Ids eventName;
			switch (action - 1)
			{
			case 0:
				eventName = PolicyResourceManager.Ids.AuditEvent_HoldUpdated;
				break;
			case 1:
				eventName = PolicyResourceManager.Ids.AuditEvent_HoldRelease;
				text = ((object)(SharePointAuditOperation)82).ToString();
				break;
			default:
				eventName = PolicyResourceManager.Ids.AuditEvent_HoldAdded;
				text = ((object)(SharePointAuditOperation)81).ToString();
				break;
			}
			if (SPAuditLog.Enabled && !string.IsNullOrEmpty(text))
			{
				SharePointAuditRecord val2 = new SharePointAuditRecord();
				((BaseAuditRecord)val2).Operation = text;
				((AuditRecord)val2).ObjectId = rootWeb.Url + dirtyHold.ServerRelativeUrl;
				((SharePointBaseAuditRecord)val2).ItemType = ((object)(ItemType)6).ToString();
				SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val2);
			}
			Utility.WriteAuditEvent(rootWeb.Site.Audit, eventName, PolicyResourceManager.Ids.AuditSource_Hold, string.Format(CultureInfo.InvariantCulture, "<data holdId='{0}' caseId='{1}' url='{2}' query='{3}' culture='{4}'></data>", dirtyHold.HoldId.ToString(), dirtyHold.CaseId.ToString(), dirtyHold.ServerRelativeUrl.ToString(), dirtyHold.Query, dirtyHold.Culture));
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(HoldXml.OuterXml);
		if (holdDataFile == null || !holdDataFile.Exists)
		{
			SPList val3 = EnsureHoldsList();
			if (val3 == null)
			{
				ULS.SendTraceTag(1078672u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Could not find preservation hold list");
				throw new SPException("Preservation holds list not found.");
			}
			SPFileCollectionAddParameters val4 = new SPFileCollectionAddParameters();
			using MemoryStream memoryStream = new MemoryStream(bytes);
			holdDataFile = val3.RootFolder.Files.Add(SPResourcePath.FromDecodedUrl("HoldInfo.Xml"), (Stream)memoryStream, val4);
		}
		else
		{
			holdDataFile.SaveBinary(bytes);
		}
		if (holds.Count((HoldInfo h) => !h.IsExcluded) > 0)
		{
			EnsurePreservationEventReceivers(rootWeb.Site);
		}
		else
		{
			UnregisterPreservationEventReceivers(rootWeb.Site);
		}
		dirtyHolds.Clear();
	}

	internal void PopulateHoldQueryInfo(HoldInfo hold)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		XmlNode queryInfoNode = GetQueryInfoNode(hold);
		if (queryInfoNode == null)
		{
			return;
		}
		XmlNode xmlNode = queryInfoNode.SelectSingleNode("query", nsMgr);
		if (xmlNode != null)
		{
			hold.Query = xmlNode.InnerText;
		}
		XmlAttribute xmlAttribute = queryInfoNode.Attributes["dateUpdated"];
		if (xmlAttribute != null)
		{
			hold.HoldUpdatedDate = HoldInfo.ParseDate(xmlAttribute.Value);
		}
		XmlAttribute xmlAttribute2 = queryInfoNode.Attributes["itemHoldPeriod"];
		if (xmlAttribute2 != null)
		{
			hold.ItemHoldPeriod = HoldInfo.ParseInt(xmlAttribute2.Value);
		}
		XmlAttribute xmlAttribute3 = queryInfoNode.Attributes["itemHoldPeriodType"];
		if (xmlAttribute3 != null)
		{
			if (!Enum.TryParse<HoldPeriodType>(xmlAttribute3.Value, out var result))
			{
				ULS.SendTraceTag(3543202u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to parse string \"{0}\" for ItemHoldPeriodType while creating new HoldInfo object", xmlAttribute3.Value);
				result = HoldPeriodType.Day;
			}
			hold.ItemHoldPeriodType = result;
		}
		XmlAttribute xmlAttribute4 = queryInfoNode.Attributes["itemHoldPeriodUseCreated"];
		if (xmlAttribute4 != null)
		{
			if (!Enum.TryParse<HoldPeriodSourceColumn>(xmlAttribute4.Value, out var result2))
			{
				ULS.SendTraceTag(3543203u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to parse string \"{0}\" for ItemHoldPeriodUseCreated while creating new HoldInfo object", xmlAttribute4.Value);
				result2 = HoldPeriodSourceColumn.Created;
			}
			hold.ItemHoldPeriodSourceColumn = result2;
		}
	}

	public void PopulateHoldQueryInfo(IList<HoldInfo> applicableHolds, out DateTime lastHoldUpdatedDate)
	{
		lastHoldUpdatedDate = DateTime.MinValue;
		foreach (HoldInfo applicableHold in applicableHolds)
		{
			PopulateHoldQueryInfo(applicableHold);
			if (applicableHold.HoldUpdatedDate > lastHoldUpdatedDate)
			{
				lastHoldUpdatedDate = applicableHold.HoldUpdatedDate;
			}
		}
	}

	internal HoldStatus AddHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		if (!holds.Contains(hold))
		{
			hold.HoldAddedDate = DateTime.UtcNow;
			hold.HoldUpdatedDate = DateTime.MinValue;
			holds.Add(hold);
			hold.Action = (DiscoveryActionType)0;
			dirtyHolds.Add(hold);
			result = HoldStatus.Success;
		}
		else
		{
			int num = HoldInfo.FindUnexpiredHold(holds, hold);
			if (num != -1)
			{
				holds[num].HoldAddedDate = DateTime.UtcNow;
				holds[num].HoldUpdatedDate = DateTime.MinValue;
				holds[num].HoldReleasedDate = DateTime.MaxValue;
				holds[num].Action = (DiscoveryActionType)0;
				dirtyHolds.Add(holds[num]);
				result = HoldStatus.Success;
				holds[num].Culture = hold.Culture;
				holds[num].ItemHoldPeriod = hold.ItemHoldPeriod;
				holds[num].ItemHoldPeriodType = hold.ItemHoldPeriodType;
				holds[num].ItemHoldPeriodSourceColumn = hold.ItemHoldPeriodSourceColumn;
				holds[num].Origin = HoldOrigin.Policy;
				holds[num].GracePeriodInDays = hold.GracePeriodInDays;
			}
			else
			{
				errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_AddHoldFailedErrorMsg);
			}
		}
		return result;
	}

	internal HoldStatus ReleaseHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		HoldInfo hold2 = GetHold(hold);
		if (hold2.GracePeriodInDays != 0)
		{
			if (hold2 != null && !hold2.IsHoldReleased())
			{
				hold2.HoldReleasedDate = DateTime.UtcNow;
				hold.HoldReleasedDate = hold2.HoldReleasedDate;
				hold.Action = (DiscoveryActionType)2;
				dirtyHolds.Add(hold);
				result = HoldStatus.Success;
			}
			else
			{
				errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_ReleaseHoldFailedErrorMsg);
			}
		}
		else if (holds.Remove(hold2))
		{
			hold.Action = (DiscoveryActionType)2;
			dirtyHolds.Add(hold);
			result = HoldStatus.Success;
		}
		else
		{
			errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_ReleaseHoldFailedErrorMsg);
		}
		return result;
	}

	internal HoldStatus UpdateHold(HoldInfo hold, out string errorMessage)
	{
		if (hold == null)
		{
			throw new ArgumentNullException("hold");
		}
		HoldStatus result = HoldStatus.Failure;
		errorMessage = string.Empty;
		HoldInfo hold2 = GetHold(hold);
		if (hold2 != null && !hold2.IsHoldReleased())
		{
			hold2.Query = hold.Query;
			hold2.Culture = hold.Culture;
			hold2.ItemHoldPeriod = hold.ItemHoldPeriod;
			hold2.ItemHoldPeriodType = hold.ItemHoldPeriodType;
			hold2.ItemHoldPeriodSourceColumn = hold.ItemHoldPeriodSourceColumn;
			hold2.HoldUpdatedDate = DateTime.UtcNow;
			hold2.Action = (DiscoveryActionType)1;
			dirtyHolds.Add(hold2);
			hold.CaseId = hold2.CaseId;
			hold.HoldUpdatedDate = hold2.HoldUpdatedDate;
			result = HoldStatus.Success;
		}
		else
		{
			errorMessage = Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_UpdateHoldFailedErrorMsg);
		}
		return result;
	}

	public HoldStatus AddToHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, out HoldInfo hold, out string errorMessage)
	{
		if (string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		hold = FillInHoldInfo(caseId, holdId, serverRelativeUrl, query, culture, itemHoldPeriod, itemHoldPeriodType, itemHoldPeriodSourceType, HoldWorkLoad.SharePoint, isExcluded: false, validateWeb: true);
		return AddHold(hold, out errorMessage);
	}

	public HoldStatus AddToHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, HoldWorkLoad holdWorkLoad, bool isExcluded, HoldInfo hold, out string errorMessage)
	{
		if (string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		hold = FillInHoldInfo(caseId, holdId, serverRelativeUrl, query, culture, itemHoldPeriod, itemHoldPeriodType, itemHoldPeriodSourceType, holdWorkLoad, isExcluded, validateWeb: true);
		return AddHold(hold, out errorMessage);
	}

	public HoldStatus AddToHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, out HoldInfo hold, out string errorMessage)
	{
		return AddToHold(caseId, holdId, serverRelativeUrl, query, culture, 0, HoldPeriodType.Day, HoldPeriodSourceColumn.Created, out hold, out errorMessage);
	}

	public HoldStatus ReleaseFromHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, out string errorMessage)
	{
		if (string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		HoldInfo hold = FillInHoldInfo(caseId, holdId, serverRelativeUrl, query, null, 0, HoldPeriodType.Day, HoldPeriodSourceColumn.Created, HoldWorkLoad.SharePoint, isExcluded: false, validateWeb: false);
		return ReleaseHold(hold, out errorMessage);
	}

	public HoldStatus UpdateHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, out HoldInfo hold, out string errorMessage)
	{
		return UpdateHold(caseId, holdId, serverRelativeUrl, query, culture, 0, HoldPeriodType.Day, HoldPeriodSourceColumn.Created, out hold, out errorMessage);
	}

	public HoldStatus UpdateHold(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, out HoldInfo hold, out string errorMessage)
	{
		if (string.IsNullOrEmpty(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl");
		}
		hold = FillInHoldInfo(caseId, holdId, serverRelativeUrl, query, culture, itemHoldPeriod, itemHoldPeriodType, itemHoldPeriodSourceType, HoldWorkLoad.SharePoint, isExcluded: false, validateWeb: true);
		return UpdateHold(hold, out errorMessage);
	}

	private HoldInfo FillInHoldInfo(Guid caseId, Guid holdId, string serverRelativeUrl, string query, CultureInfo culture, int itemHoldPeriod, HoldPeriodType itemHoldPeriodType, HoldPeriodSourceColumn itemHoldPeriodSourceType, HoldWorkLoad holdWorkLoad, bool isExcluded, bool validateWeb)
	{
		HoldInfo holdInfo = new HoldInfo();
		if (validateWeb)
		{
			SPWeb val = rootWeb.Site.OpenWeb(serverRelativeUrl, true);
			try
			{
				holdInfo.ServerRelativeUrl = val.ServerRelativeUrl;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		else
		{
			holdInfo.ServerRelativeUrl = serverRelativeUrl;
		}
		holdInfo.CaseId = caseId;
		holdInfo.HoldId = holdId;
		holdInfo.Query = ((query == null) ? string.Empty : query);
		holdInfo.Culture = culture;
		holdInfo.ItemHoldPeriod = itemHoldPeriod;
		holdInfo.ItemHoldPeriodType = itemHoldPeriodType;
		holdInfo.ItemHoldPeriodSourceColumn = itemHoldPeriodSourceType;
		holdInfo.WorkLoad = holdWorkLoad;
		holdInfo.IsExcluded = isExcluded;
		holdInfo.GracePeriodInDays = HoldInfo.GetGracePeriodInDays(GetSiteSubscription()).Days;
		return holdInfo;
	}

	private XmlNode GetQueryInfoNode(HoldInfo hold)
	{
		return HoldXml.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "holdItems/holdItem[@holdId=\"{0}\" and @url=\"{1}\"]", new object[2]
		{
			hold.HoldId.ToString(),
			hold.ServerRelativeUrl
		}), nsMgr);
	}

	private XmlNode CreateQueryInfoNode(HoldInfo hold)
	{
		XmlNode xmlNode = HoldXml.CreateNode(XmlNodeType.Element, "holdItem", nsMgr.DefaultNamespace);
		XmlAttribute xmlAttribute = HoldXml.CreateAttribute("holdId");
		xmlNode.Attributes.Append(xmlAttribute);
		xmlAttribute.Value = hold.HoldId.ToString();
		XmlAttribute xmlAttribute2 = HoldXml.CreateAttribute("url");
		xmlNode.Attributes.Append(xmlAttribute2);
		xmlAttribute2.Value = hold.ServerRelativeUrl;
		XmlAttribute xmlAttribute3 = HoldXml.CreateAttribute("dateUpdated");
		xmlNode.Attributes.Append(xmlAttribute3);
		xmlAttribute3.Value = HoldInfo.DateAsString(hold.HoldUpdatedDate);
		XmlAttribute xmlAttribute4 = HoldXml.CreateAttribute("itemHoldPeriod");
		xmlNode.Attributes.Append(xmlAttribute4);
		xmlAttribute4.Value = HoldInfo.IntAsString(hold.ItemHoldPeriod);
		XmlAttribute xmlAttribute5 = HoldXml.CreateAttribute("itemHoldPeriodType");
		xmlNode.Attributes.Append(xmlAttribute5);
		xmlAttribute5.Value = hold.ItemHoldPeriodType.ToString();
		XmlAttribute xmlAttribute6 = HoldXml.CreateAttribute("itemHoldPeriodUseCreated");
		xmlNode.Attributes.Append(xmlAttribute6);
		xmlAttribute6.Value = hold.ItemHoldPeriodSourceColumn.ToString();
		XmlAttribute xmlAttribute7 = HoldXml.CreateAttribute("itemHoldReleasedDate");
		xmlNode.Attributes.Append(xmlAttribute7);
		xmlAttribute7.Value = HoldInfo.DateAsString(hold.HoldReleasedDate);
		XmlNode xmlNode2 = HoldXml.CreateNode(XmlNodeType.Element, "query", nsMgr.DefaultNamespace);
		xmlNode.AppendChild(xmlNode2);
		xmlNode2.InnerText = hold.Query;
		return xmlNode;
	}

	private void UpdateQueryInfoNode(XmlNode node, HoldInfo hold)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		XmlAttribute xmlAttribute = node.Attributes["holdId"];
		if (xmlAttribute == null)
		{
			xmlAttribute = HoldXml.CreateAttribute("holdId");
			node.Attributes.Append(xmlAttribute);
		}
		xmlAttribute.Value = hold.HoldId.ToString();
		XmlAttribute xmlAttribute2 = node.Attributes["url"];
		if (xmlAttribute2 == null)
		{
			xmlAttribute2 = HoldXml.CreateAttribute("url");
			node.Attributes.Append(xmlAttribute2);
		}
		xmlAttribute2.Value = hold.ServerRelativeUrl;
		XmlAttribute xmlAttribute3 = node.Attributes["dateUpdated"];
		if (xmlAttribute3 == null)
		{
			xmlAttribute3 = HoldXml.CreateAttribute("dateUpdated");
			node.Attributes.Append(xmlAttribute3);
		}
		xmlAttribute3.Value = HoldInfo.DateAsString(hold.HoldUpdatedDate);
		XmlAttribute xmlAttribute4 = node.Attributes["itemHoldPeriod"];
		if (xmlAttribute4 == null)
		{
			xmlAttribute4 = holdXml.CreateAttribute("itemHoldPeriod");
			node.Attributes.Append(xmlAttribute4);
		}
		xmlAttribute4.Value = HoldInfo.IntAsString(hold.ItemHoldPeriod);
		XmlAttribute xmlAttribute5 = node.Attributes["itemHoldPeriodType"];
		if (xmlAttribute5 == null)
		{
			xmlAttribute5 = holdXml.CreateAttribute("itemHoldPeriodType");
			node.Attributes.Append(xmlAttribute5);
		}
		xmlAttribute5.Value = hold.ItemHoldPeriodType.ToString();
		XmlAttribute xmlAttribute6 = node.Attributes["itemHoldPeriodUseCreated"];
		if (xmlAttribute6 == null)
		{
			xmlAttribute6 = holdXml.CreateAttribute("itemHoldPeriodUseCreated");
			node.Attributes.Append(xmlAttribute6);
		}
		xmlAttribute6.Value = hold.ItemHoldPeriodSourceColumn.ToString();
		XmlAttribute xmlAttribute7 = node.Attributes["itemHoldReleasedDate"];
		if (xmlAttribute7 == null)
		{
			xmlAttribute7 = holdXml.CreateAttribute("itemHoldReleasedDate");
			node.Attributes.Append(xmlAttribute7);
		}
		xmlAttribute7.Value = HoldInfo.DateAsString(hold.HoldReleasedDate);
		XmlNode xmlNode = node.SelectSingleNode("query", nsMgr);
		if (xmlNode == null)
		{
			xmlNode = HoldXml.CreateNode(XmlNodeType.Element, "query", nsMgr.DefaultNamespace);
			node.AppendChild(xmlNode);
		}
		xmlNode.InnerText = hold.Query;
	}

	internal static void EnsureFeatureActivated(SPFeatureCollection features, Guid featureId)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFeature val = features[featureId];
			if (val == null)
			{
				val = features.Add(featureId);
				if (val == null)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "Feature activation failed for {0}", new object[1] { featureId });
					ULS.SendTraceTag(525391u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, text);
					throw new SPException(text);
				}
				ULS.SendTraceTag(525390u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Verbose, "Feature activation succeeded for {0}", featureId);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(525392u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Feature activation failed for {0} with exception: {1}", featureId, ex.Message);
			throw;
		}
	}

	internal static void EnsurePreservationEventReceivers(SPSite site)
	{
		EnsurePreservationEventReceivers(site, force: false);
	}

	internal static void EnsurePreservationEventReceivers(SPSite site, bool force)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool flag = false;
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		if (!force)
		{
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Name == "PreservationSiteEventReceiver")
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag || force)
		{
			CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)1, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)3, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)2, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)11, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationSiteEventReceiver", typeof(PreservationSiteEventReceiver), (SPEventReceiverType)8, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationListEventReceiver", typeof(PreservationListEventReceiver), (SPEventReceiverType)105, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationWebEventReceiver", typeof(PreservationWebEventReceiver), (SPEventReceiverType)202, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationWebEventReceiver", typeof(PreservationWebEventReceiver), (SPEventReceiverType)203, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationWebEventReceiver", typeof(PreservationWebEventReceiver), (SPEventReceiverType)201, 1000);
			CommonUtility.AddEventHandler(eventReceivers, "PreservationWebEventReceiver", typeof(PreservationWebEventReceiver), (SPEventReceiverType)206, 1000);
		}
	}

	internal static void UnregisterPreservationEventReceivers(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPEventReceiverDefinitionCollection eventReceivers = site.EventReceivers;
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationSiteEventReceiver", (SPEventReceiverType)1);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationSiteEventReceiver", (SPEventReceiverType)3);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationSiteEventReceiver", (SPEventReceiverType)2);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationSiteEventReceiver", (SPEventReceiverType)11);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationSiteEventReceiver", (SPEventReceiverType)8);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationListEventReceiver", (SPEventReceiverType)105);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationWebEventReceiver", (SPEventReceiverType)202);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationWebEventReceiver", (SPEventReceiverType)203);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationWebEventReceiver", (SPEventReceiverType)201);
		CommonUtility.RemoveEventHandler(eventReceivers, "PreservationWebEventReceiver", (SPEventReceiverType)206);
	}
}
