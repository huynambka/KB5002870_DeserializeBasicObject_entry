using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint.Internal;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

[DataContract]
public class SPComplianceTag
{
	private AndCondition m_Condition;

	private OrCondition m_ApplyTagCondition;

	private int m_TagDuration;

	private string m_TagRetentionBasedOn;

	[DataMember]
	public Guid TagId { get; private set; }

	[DataMember]
	public string TagName { get; private set; }

	[DataMember]
	public bool BlockDelete { get; private set; }

	[DataMember]
	public int TagDuration
	{
		get
		{
			return m_TagDuration;
		}
		set
		{
			m_TagDuration = value;
			m_Condition = null;
		}
	}

	[DataMember]
	public string TagRetentionBasedOn
	{
		get
		{
			return m_TagRetentionBasedOn;
		}
		set
		{
			m_TagRetentionBasedOn = value;
			m_Condition = null;
			if (IsEventTag)
			{
				BlockDelete = true;
			}
		}
	}

	[DataMember]
	public bool BlockEdit { get; private set; }

	public bool IsEventTag => string.Equals(TagRetentionBasedOn, Microsoft.Office.CompliancePolicy.PolicyEvaluation.TagRetentionBasedOn.EventAgeInDays.ToString(), StringComparison.OrdinalIgnoreCase);

	[DataMember]
	public bool AutoDelete { get; private set; }

	[DataMember]
	public bool HasRetentionAction { get; internal set; }

	[DataMember]
	public string ReviewerEmail { get; internal set; }

	[DataMember]
	public string Notes { get; internal set; }

	[DataMember]
	public bool ContainsSiteLabel { get; set; }

	[DataMember]
	public string AllowAccessFromUnmanagedDevice { get; set; }

	[DataMember]
	public string SharingCapabilities { get; set; }

	[DataMember]
	public string AccessType { get; set; }

	[DataMember]
	public bool RequireSenderAuthenticationEnabled { get; set; }

	[DataMember]
	public bool AcceptMessagesOnlyFromSendersOrMembers { get; set; }

	[DataMember]
	public string DisplayName { get; internal set; }

	[DataMember]
	public string EncryptionRMSTemplateId { get; internal set; }

	public AndCondition Condition
	{
		get
		{
			if (m_Condition == null)
			{
				m_Condition = new AndCondition();
				m_Condition.SubConditions.Add(new EqualPredicate(new Property("Item.ComplianceTag", typeof(string)), new List<string>(1) { TagName }));
				string propertyName = "Item.TaggedAgeInDays";
				if (string.Compare(TagRetentionBasedOn, Microsoft.Office.CompliancePolicy.PolicyEvaluation.TagRetentionBasedOn.TaggedAgeInDays.ToString(), ignoreCase: true) == 0)
				{
					propertyName = "Item.TaggedAgeInDays";
				}
				else if (string.Compare(TagRetentionBasedOn, Microsoft.Office.CompliancePolicy.PolicyEvaluation.TagRetentionBasedOn.CreationAgeInDays.ToString(), ignoreCase: true) == 0)
				{
					propertyName = "Item.CreationAgeInDays";
				}
				else if (string.Compare(TagRetentionBasedOn, Microsoft.Office.CompliancePolicy.PolicyEvaluation.TagRetentionBasedOn.ModificationAgeInDays.ToString(), ignoreCase: true) == 0)
				{
					propertyName = "Item.ModificationAgeInDays";
				}
				else if (string.Compare(TagRetentionBasedOn, Microsoft.Office.CompliancePolicy.PolicyEvaluation.TagRetentionBasedOn.EventAgeInDays.ToString(), ignoreCase: true) == 0)
				{
					propertyName = (RetentionService.ShouldUseLabelEventDate() ? "Item.EventAgeInDays" : "Item.TaggedAgeInDays");
				}
				m_Condition.SubConditions.Add(new GreaterThanPredicate(new Property(propertyName, typeof(int)), new List<string>(1) { TagDuration.ToString(CultureInfo.InvariantCulture) }));
			}
			return m_Condition;
		}
	}

	public OrCondition ApplyTagCondition
	{
		get
		{
			return m_ApplyTagCondition;
		}
		set
		{
			m_ApplyTagCondition = value;
		}
	}

	public string ID => TagId.ToString();

	public string Name => TagName;

	public string Title => DisplayName;

	public string Description => Notes;

	public string RMSTemplateId => EncryptionRMSTemplateId;

	public SPComplianceTag(Guid tagId, string tagName, bool blockDelete, bool autoDelete, bool blockEdit)
		: this(tagId, tagName, blockDelete, autoDelete, blockEdit, hasRetentionAction: true, null, null, null)
	{
	}

	public SPComplianceTag(Guid tagId, string tagName, bool blockDelete, bool autoDelete, bool blockEdit, bool hasRetentionAction, string reviewerEmail, string notes, string displayName)
	{
		TagId = tagId;
		TagName = tagName;
		DisplayName = displayName;
		BlockDelete = blockDelete;
		AutoDelete = autoDelete;
		BlockEdit = blockEdit;
		HasRetentionAction = hasRetentionAction;
		ReviewerEmail = reviewerEmail;
		Notes = notes;
		m_Condition = null;
		EncryptionRMSTemplateId = null;
		ContainsSiteLabel = false;
		AllowAccessFromUnmanagedDevice = null;
		SharingCapabilities = null;
		AccessType = null;
		RequireSenderAuthenticationEnabled = false;
		AcceptMessagesOnlyFromSendersOrMembers = false;
	}

	public SPComplianceTag(Guid tagId, string tagName, bool containsSiteLabel, string allowAccessFromUnmanagedDevice, string sharingCapabilities, string accessType, bool requireSenderAuthenticationEnabled, bool acceptMessagesOnlyFromSendersOrMembers, string displayName, string rmsTemplateId)
	{
		TagId = tagId;
		TagName = tagName;
		DisplayName = displayName;
		BlockDelete = false;
		AutoDelete = false;
		BlockEdit = false;
		HasRetentionAction = false;
		ReviewerEmail = null;
		Notes = null;
		m_Condition = null;
		EncryptionRMSTemplateId = rmsTemplateId;
		ContainsSiteLabel = containsSiteLabel;
		AllowAccessFromUnmanagedDevice = allowAccessFromUnmanagedDevice;
		SharingCapabilities = sharingCapabilities;
		AccessType = accessType;
		RequireSenderAuthenticationEnabled = requireSenderAuthenticationEnabled;
		AcceptMessagesOnlyFromSendersOrMembers = acceptMessagesOnlyFromSendersOrMembers;
	}

	public SPComplianceTag(Guid tagId, string tagName, bool blockDelete, bool autoDelete, bool blockEdit, bool hasRetentionAction, string reviewerEmail, bool containsSiteLabel, string allowAccessFromUnmanagedDevice, string sharingCapabilities, string accessType, bool requireSenderAuthenticationEnabled, bool acceptMessagesOnlyFromSendersOrMembers, string rmsTemplateId)
	{
		TagId = tagId;
		TagName = tagName;
		BlockDelete = blockDelete;
		AutoDelete = autoDelete;
		BlockEdit = blockEdit;
		HasRetentionAction = hasRetentionAction;
		ReviewerEmail = reviewerEmail;
		m_Condition = null;
		ContainsSiteLabel = containsSiteLabel;
		AllowAccessFromUnmanagedDevice = allowAccessFromUnmanagedDevice;
		SharingCapabilities = sharingCapabilities;
		AccessType = accessType;
		RequireSenderAuthenticationEnabled = requireSenderAuthenticationEnabled;
		AcceptMessagesOnlyFromSendersOrMembers = acceptMessagesOnlyFromSendersOrMembers;
		EncryptionRMSTemplateId = rmsTemplateId;
	}
}
