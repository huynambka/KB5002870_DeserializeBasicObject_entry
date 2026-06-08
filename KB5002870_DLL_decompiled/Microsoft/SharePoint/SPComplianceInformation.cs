using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListItemComplianceInfo", ServerTypeId = "{10B4BDBF-7199-4371-A35F-63CBB4A0C7CE}", ValueObject = true, IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPComplianceInformation
{
	internal const string strComplianceTag = "_ComplianceTag";

	internal const string strComplianceFlags = "_ComplianceFlags";

	internal const string strComplianceTagWrittenTime = "_ComplianceTagWrittenTime";

	internal const string strComplianceTagUserId = "_ComplianceTagUserId";

	private SPListItem m_Item;

	private string m_ComplianceTag;

	private bool m_ComplianceInformationSet;

	private bool m_ComplianceTagSet;

	private bool m_ComplianceInformationDirty;

	private DateTime m_ComplianceTagWrittenTime = DateTime.MinValue;

	private bool m_ComplianceTagWrittenTimeSet;

	private int m_ComplianceTagUserId;

	private bool m_ComplianceTagUserIdSet;

	private SPListItem.ComplianceFlags m_ComplianceFlags;

	private int m_ComplianceFlagsToSet;

	private int m_ComplianceFlagsToClear;

	internal SPListItem.ComplianceFlags ComplianceFlags
	{
		get
		{
			if (m_ComplianceInformationDirty)
			{
				InitProperties();
			}
			return m_ComplianceFlags;
		}
	}

	public string ComplianceTag
	{
		get
		{
			if (m_ComplianceInformationDirty)
			{
				InitProperties();
			}
			return m_ComplianceTag;
		}
		set
		{
			m_ComplianceTag = value;
			m_ComplianceInformationSet = true;
			m_ComplianceTagSet = true;
		}
	}

	public bool TagPolicyHold
	{
		get
		{
			return IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyHold);
		}
		set
		{
			SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyHold);
		}
	}

	internal bool TagPolicyExplicit
	{
		get
		{
			return IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyExplicit);
		}
		private set
		{
			SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyExplicit);
		}
	}

	[Obsolete("This functionality is never implemented, we will reuse the bit")]
	public bool DlpRuntimeFlag
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool TagPolicyRecord
	{
		get
		{
			return IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyRecord);
		}
		set
		{
			SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyRecord);
		}
	}

	public bool TagPolicyReviewing
	{
		get
		{
			return IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyReviewing);
		}
		set
		{
			SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyReviewing);
		}
	}

	public bool TagPolicyReviewed
	{
		get
		{
			return IsComplianceFlagsBitOn(SPListItem.ComplianceFlags.TagPolicyReviewed);
		}
		set
		{
			SwitchComplianceFlagsBit(value, SPListItem.ComplianceFlags.TagPolicyReviewed);
		}
	}

	[Obsolete("This functionality is never implemented, we will reuse the bit")]
	public bool TagPolicyEventBased
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	internal int ComplianceTagUserId
	{
		get
		{
			return m_ComplianceTagUserId;
		}
		set
		{
			m_ComplianceTagUserId = value;
			m_ComplianceTagUserIdSet = true;
		}
	}

	internal DateTime ComplianceTagWrittenTime
	{
		get
		{
			return m_ComplianceTagWrittenTime;
		}
		set
		{
			m_ComplianceTagWrittenTime = value;
			m_ComplianceTagWrittenTimeSet = true;
		}
	}

	public SPComplianceInformation(SPListItem item)
	{
		m_Item = item;
		InitProperties();
	}

	private void InitProperties()
	{
		try
		{
			m_ComplianceTag = (string)m_Item["_ComplianceTag"];
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(22388936u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Failed to get the tag value. Site: {0}, Web: {1}, List: {2}, ListItem: {3}. Error: {4}", m_Item.Web.Site.ID, m_Item.Web.ID, m_Item.ParentList.ID, m_Item.ID, ex.ToString()));
			m_ComplianceTag = null;
			m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
			m_ComplianceInformationSet = false;
			return;
		}
		m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
		m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
		m_ComplianceInformationSet = false;
		m_ComplianceTagSet = false;
		string text = (string)m_Item["_ComplianceFlags"];
		if (!string.IsNullOrWhiteSpace(text))
		{
			if (!Enum.TryParse<SPListItem.ComplianceFlags>(text, out m_ComplianceFlags))
			{
				ULS.SendTraceTag(18940306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceFlags[{1}]", new object[2] { m_Item.UniqueId, text }));
				m_ComplianceFlags = SPListItem.ComplianceFlags.TagPolicyNone;
			}
		}
		else
		{
			ULS.SendTraceTag(18940307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceFlags values.", new object[1] { m_Item.UniqueId }));
		}
		m_ComplianceTagWrittenTimeSet = false;
		string text2 = (string)m_Item["_ComplianceTagWrittenTime"];
		if (!string.IsNullOrWhiteSpace(text2))
		{
			if (!DateTime.TryParse(text2, out m_ComplianceTagWrittenTime))
			{
				ULS.SendTraceTag(23953418u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceTagWrittenTime[{1}]", new object[2] { m_Item.UniqueId, text2 }));
				m_ComplianceTagWrittenTime = DateTime.MinValue;
			}
		}
		else
		{
			ULS.SendTraceTag(23953419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceTagWrittenTime values.", new object[1] { m_Item.UniqueId }));
		}
		m_ComplianceTagUserIdSet = false;
		string text3 = (string)m_Item["_ComplianceTagUserId"];
		if (!string.IsNullOrWhiteSpace(text3))
		{
			if (!int.TryParse(text3, out m_ComplianceTagUserId))
			{
				ULS.SendTraceTag(23953420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain valid ComplianceTagUserId[{1}]", new object[2] { m_Item.UniqueId, text3 }));
				m_ComplianceTagUserId = 0;
			}
		}
		else
		{
			ULS.SendTraceTag(23953421u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Item[{0}] does not contain ComplianceTagUserId values.", new object[1] { m_Item.UniqueId }));
		}
		m_ComplianceFlagsToSet = 0;
		m_ComplianceFlagsToClear = 0;
		m_ComplianceInformationDirty = false;
	}

	public void Update()
	{
		if (m_ComplianceInformationSet)
		{
			DateTime? complianceTagWrittenTime = null;
			if (m_ComplianceTagWrittenTimeSet)
			{
				complianceTagWrittenTime = ComplianceTagWrittenTime;
			}
			int complianceTagUserId = 0;
			if (m_ComplianceTagUserIdSet)
			{
				complianceTagUserId = m_ComplianceTagUserId;
			}
			m_Item.SetListItemComplianceTag(m_ComplianceTag, m_ComplianceFlagsToSet, m_ComplianceFlagsToClear, complianceTagWrittenTime, complianceTagUserId, !m_ComplianceTagSet);
		}
	}

	internal bool IsComplianceFlagsBitOn(SPListItem.ComplianceFlags bitFlag)
	{
		if (((uint)m_ComplianceFlagsToSet & (uint)bitFlag) == (uint)bitFlag)
		{
			return true;
		}
		if (((uint)m_ComplianceFlagsToClear & (uint)bitFlag) == (uint)bitFlag)
		{
			return false;
		}
		return (ComplianceFlags & bitFlag) == bitFlag;
	}

	internal void Dirty()
	{
		m_ComplianceInformationDirty = true;
		m_ComplianceInformationSet = false;
		m_ComplianceTagSet = false;
		m_ComplianceTagWrittenTimeSet = false;
		m_ComplianceTagUserIdSet = false;
		m_ComplianceFlagsToSet = 0;
		m_ComplianceFlagsToClear = 0;
	}

	internal void SwitchComplianceFlagsBit(bool setBit, SPListItem.ComplianceFlags bitFlag)
	{
		if (setBit)
		{
			m_ComplianceFlagsToSet |= (int)bitFlag;
			m_ComplianceFlagsToClear &= (int)(~bitFlag);
			m_ComplianceFlags |= bitFlag;
		}
		else
		{
			m_ComplianceFlagsToSet &= (int)(~bitFlag);
			m_ComplianceFlagsToClear |= (int)bitFlag;
			m_ComplianceFlags &= ~bitFlag;
		}
		m_ComplianceInformationSet = true;
	}
}
