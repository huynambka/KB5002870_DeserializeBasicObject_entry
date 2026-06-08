using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Obsolete("Rating usage collection is no longer necessary for the new analytics platform.")]
[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPRatingUsageEntry : SPUsageEntry, ISerializableUsageEntry
{
	private string m_BrowserSessionId;

	private object m_CustomData;

	private Guid? m_FeedbackAnswerId;

	private int? m_FeedbackAnswerNumericEquivalent;

	private string m_FeedbackAnswerText;

	private string m_FeedbackControlCulture;

	private Guid m_FeedbackIdentifier;

	private Guid m_FeedbackQuestionId;

	private string m_FeedbackQuestionText;

	private DateTime m_FeedbackTime;

	private bool? m_IsUserSatisfactionAnswer;

	private Guid? m_QueryId;

	private string m_RatedAssetId;

	private Guid m_RatedAssetWebId;

	private string m_RatedAssetTitle;

	private byte? m_SampleRate;

	private Guid m_SiteId;

	private string m_UserDepartment;

	private string m_UserId;

	private string m_UserTitle;

	private string m_UserVerbatim;

	public override Type ParentType => typeof(SPRatingUsageDefinition);

	public string BrowserSessionId
	{
		get
		{
			return m_BrowserSessionId;
		}
		set
		{
			m_BrowserSessionId = value;
		}
	}

	public object CustomData
	{
		get
		{
			return m_CustomData;
		}
		set
		{
			m_CustomData = value;
		}
	}

	public Guid? FeedbackAnswerId
	{
		get
		{
			return m_FeedbackAnswerId;
		}
		set
		{
			m_FeedbackAnswerId = value;
		}
	}

	public int? FeedbackAnswerNumericEquivalent
	{
		get
		{
			return m_FeedbackAnswerNumericEquivalent;
		}
		set
		{
			m_FeedbackAnswerNumericEquivalent = value;
		}
	}

	public string FeedbackAnswerText
	{
		get
		{
			return m_FeedbackAnswerText;
		}
		set
		{
			m_FeedbackAnswerText = value;
		}
	}

	public string FeedbackControlCulture
	{
		get
		{
			return m_FeedbackControlCulture;
		}
		set
		{
			m_FeedbackControlCulture = value;
		}
	}

	public Guid FeedbackIdentifier
	{
		get
		{
			return m_FeedbackIdentifier;
		}
		set
		{
			m_FeedbackIdentifier = value;
		}
	}

	public Guid FeedbackQuestionId
	{
		get
		{
			return m_FeedbackQuestionId;
		}
		set
		{
			m_FeedbackQuestionId = value;
		}
	}

	public string FeedbackQuestionText
	{
		get
		{
			return m_FeedbackQuestionText;
		}
		set
		{
			m_FeedbackQuestionText = value;
		}
	}

	public DateTime FeedbackTime
	{
		get
		{
			return m_FeedbackTime;
		}
		set
		{
			m_FeedbackTime = value;
		}
	}

	public bool? IsUserSatisfactionAnswer
	{
		get
		{
			return m_IsUserSatisfactionAnswer;
		}
		set
		{
			m_IsUserSatisfactionAnswer = value;
		}
	}

	public Guid? QueryId
	{
		get
		{
			return m_QueryId;
		}
		set
		{
			m_QueryId = value;
		}
	}

	public string RatedAssetId
	{
		get
		{
			return m_RatedAssetId;
		}
		set
		{
			m_RatedAssetId = value;
		}
	}

	public Guid RatedAssetWebId
	{
		get
		{
			return m_RatedAssetWebId;
		}
		set
		{
			m_RatedAssetWebId = value;
		}
	}

	public string RatedAssetTitle
	{
		get
		{
			return m_RatedAssetTitle;
		}
		set
		{
			m_RatedAssetTitle = value;
		}
	}

	public byte? SampleRate
	{
		get
		{
			return m_SampleRate;
		}
		set
		{
			m_SampleRate = value;
		}
	}

	public Guid SiteId
	{
		get
		{
			return m_SiteId;
		}
		set
		{
			m_SiteId = value;
		}
	}

	public string UserDepartment
	{
		get
		{
			return m_UserDepartment;
		}
		set
		{
			m_UserDepartment = value;
		}
	}

	public string UserId
	{
		get
		{
			return m_UserId;
		}
		set
		{
			m_UserId = value;
		}
	}

	public string UserTitle
	{
		get
		{
			return m_UserTitle;
		}
		set
		{
			m_UserTitle = value;
		}
	}

	public string UserVerbatim
	{
		get
		{
			return m_UserVerbatim;
		}
		set
		{
			m_UserVerbatim = value;
		}
	}

	public SPRatingUsageEntry()
	{
	}

	internal SPRatingUsageEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<string>("browserSessionId", out m_BrowserSessionId);
		info.TryGetValue<object>("customData", out m_CustomData);
		info.TryGetValue<Guid?>("feedbackAnswerId", out m_FeedbackAnswerId);
		info.TryGetValue<int?>("feedbackAnswerNumericEquivalent", out m_FeedbackAnswerNumericEquivalent);
		info.TryGetValue<string>("feedbackAnswerText", out m_FeedbackAnswerText);
		info.TryGetValue<string>("feedbackControlCulture", out m_FeedbackControlCulture);
		info.TryGetValue<Guid>("feedbackIdentifier", out m_FeedbackIdentifier);
		info.TryGetValue<Guid>("feedbackQuestionId", out m_FeedbackQuestionId);
		info.TryGetValue<string>("feedbackQuestionText", out m_FeedbackQuestionText);
		info.TryGetValue<DateTime>("feedbackTime", out m_FeedbackTime);
		info.TryGetValue<bool?>("isUserSatisfactionAnswer", out m_IsUserSatisfactionAnswer);
		info.TryGetValue<Guid?>("queryId", out m_QueryId);
		info.TryGetValue<string>("ratedAssetId", out m_RatedAssetId);
		info.TryGetValue<Guid>("ratedAssetWebId", out m_RatedAssetWebId);
		info.TryGetValue<string>("ratedAssetTitle", out m_RatedAssetTitle);
		info.TryGetValue<byte?>("sampleRate", out m_SampleRate);
		info.TryGetValue<Guid>("siteId", out m_SiteId);
		info.TryGetValue<string>("userDepartment", out m_UserDepartment);
		info.TryGetValue<string>("userId", out m_UserId);
		info.TryGetValue<string>("userTitle", out m_UserTitle);
		info.TryGetValue<string>("userVerbatim", out m_UserVerbatim);
	}

	public SPRatingUsageEntry(object[] value)
		: base(value)
	{
		m_BrowserSessionId = (string)value[SPUsageEntry.CommonColumnCount];
		m_CustomData = value[SPUsageEntry.CommonColumnCount + 1];
		m_FeedbackAnswerId = (Guid)value[SPUsageEntry.CommonColumnCount + 2];
		m_FeedbackAnswerNumericEquivalent = (int)value[SPUsageEntry.CommonColumnCount + 3];
		m_FeedbackAnswerText = (string)value[SPUsageEntry.CommonColumnCount + 4];
		m_FeedbackControlCulture = (string)value[SPUsageEntry.CommonColumnCount + 5];
		m_FeedbackIdentifier = (Guid)value[SPUsageEntry.CommonColumnCount + 6];
		m_FeedbackQuestionId = (Guid)value[SPUsageEntry.CommonColumnCount + 7];
		m_FeedbackQuestionText = (string)value[SPUsageEntry.CommonColumnCount + 8];
		m_FeedbackTime = (DateTime)value[SPUsageEntry.CommonColumnCount + 9];
		m_IsUserSatisfactionAnswer = (bool)value[SPUsageEntry.CommonColumnCount + 10];
		m_QueryId = (Guid)value[SPUsageEntry.CommonColumnCount + 11];
		m_RatedAssetId = (string)value[SPUsageEntry.CommonColumnCount + 12];
		m_RatedAssetWebId = (Guid)value[SPUsageEntry.CommonColumnCount + 13];
		m_RatedAssetTitle = (string)value[SPUsageEntry.CommonColumnCount + 14];
		m_SampleRate = (byte)value[SPUsageEntry.CommonColumnCount + 15];
		m_SiteId = (Guid)value[SPUsageEntry.CommonColumnCount + 16];
		m_UserDepartment = (string)value[SPUsageEntry.CommonColumnCount + 17];
		m_UserId = (string)value[SPUsageEntry.CommonColumnCount + 18];
		m_UserTitle = (string)value[SPUsageEntry.CommonColumnCount + 19];
		m_UserVerbatim = (string)value[SPUsageEntry.CommonColumnCount + 20];
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("browserSessionId", m_BrowserSessionId);
		info.AddValue("customData", m_CustomData);
		info.AddValue("feedbackAnswerId", m_FeedbackAnswerId);
		info.AddValue("feedbackAnswerNumericEquivalent", m_FeedbackAnswerNumericEquivalent);
		info.AddValue("feedbackAnswerText", m_FeedbackAnswerText);
		info.AddValue("feedbackControlCulture", m_FeedbackControlCulture);
		info.AddValue("feedbackIdentifier", m_FeedbackIdentifier);
		info.AddValue("feedbackQuestionId", m_FeedbackQuestionId);
		info.AddValue("feedbackQuestionText", m_FeedbackQuestionText);
		info.AddValue("feedbackTime", m_FeedbackTime);
		info.AddValue("isUserSatisfactionAnswer", m_IsUserSatisfactionAnswer);
		info.AddValue("queryId", m_QueryId);
		info.AddValue("ratedAssetId", m_RatedAssetId);
		info.AddValue("ratedAssetWebId", m_RatedAssetWebId);
		info.AddValue("ratedAssetTitle", m_RatedAssetTitle);
		info.AddValue("sampleRate", m_SampleRate);
		info.AddValue("siteId", m_SiteId);
		info.AddValue("userDepartment", m_UserDepartment);
		info.AddValue("userId", m_UserId);
		info.AddValue("userTitle", m_UserTitle);
		info.AddValue("userVerbatim", m_UserVerbatim);
	}
}
