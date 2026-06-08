using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities;

internal class SPActivityObject : ISPActivity
{
	internal class PropertyNames
	{
		internal const string AddComment = "AddComment";

		internal const string AddAtMention = "AddAtMention";

		internal const string Share = "Share";

		internal const string CommentText = "CommentText";

		internal const string ParentAuthor = "ParentAuthor";

		internal const string Participants = "Participants";

		internal const string IsReply = "IsReply";

		internal const string Mentionees = "Mentionees";

		internal const string ValidatedUsers = "ValidatedUsers";

		internal const string SharedWithPeople = "SharedWithPeople";

		internal const string SharedWithExternal = "SharedWithExternal";

		internal const string SharingType = "SharingType";

		internal const string Audience = "Audience";

		internal const string ShareId = "ShareId";

		internal const string AddCommentOnItem = "AddCommentOnItem";

		internal const string CommentId = "CommentId";

		internal const string CommentParentId = "CommentParentId";

		internal const string CommentItemAuthorLoginName = "CommentItemAuthorLoginName";

		internal const string CommentUri = "CommentUri";

		internal const string AddRevisionSet = "AddRevisionSet";

		internal const string OriginalJson = "OriginalJson";
	}

	internal Dictionary<string, object> m_properties;

	private ActivityResource m_resource;

	private ActivityResourceListItem m_resourceListItem;

	private DateTime? m_createdTime;

	public Dictionary<string, object> Properties => m_properties;

	public string RequestId { get; set; }

	public string Created { get; set; }

	public DateTime? CreatedTime
	{
		get
		{
			if (!m_createdTime.HasValue && Created != null)
			{
				try
				{
					m_createdTime = DateTimeOffset.Parse(Created).UtcDateTime;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(23627676u, ULSCat.msoulscat_WSS_General, ex, "Created {0} does not parse", Created);
				}
			}
			return m_createdTime;
		}
	}

	public string ContentId { get; set; }

	public string ContentAction { get; set; }

	public string NavigationId { get; set; }

	public SPFile File
	{
		get
		{
			if (Item != null)
			{
				return Item.File;
			}
			return null;
		}
	}

	public ActivityResource Resource => m_resource;

	public ActivityResourceListItem ResourceListItem => m_resourceListItem;

	public SPListItem Item
	{
		get
		{
			if (ResourceListItem != null)
			{
				return ResourceListItem.Item;
			}
			return null;
		}
	}

	public SPUser Actor { get; set; }

	public ISPActivityUser ActorActivityUser { get; set; }

	public bool IsSPActivityClientCommonPropsSet { get; set; }

	public bool IsNotified { get; set; }

	public bool UnkownType { get; set; }

	public bool IsClientActivityWithOldSchema => !Properties.ContainsKey("OriginalJson");

	public bool IsClientActivity
	{
		get
		{
			if (!m_properties.ContainsKey("AddComment") && !m_properties.ContainsKey("AddAtMention"))
			{
				return m_properties.ContainsKey("AddRevisionSet");
			}
			return true;
		}
	}

	public bool IsSPActivity
	{
		get
		{
			if (!m_properties.ContainsKey("AddComment") && !m_properties.ContainsKey("AddAtMention") && !m_properties.ContainsKey("Share"))
			{
				return m_properties.ContainsKey("AddCommentOnItem");
			}
			return true;
		}
	}

	public bool ShouldNotRecord { get; set; }

	public ActivityCreationAttributes ActivityCreationAttributes { get; set; }

	public List<SPActivityType> ActivityTypes
	{
		get
		{
			List<SPActivityType> list = new List<SPActivityType>();
			if (m_properties.ContainsKey("AddComment"))
			{
				list.Add(SPActivityType.AddComment);
			}
			if (m_properties.ContainsKey("AddAtMention"))
			{
				list.Add(SPActivityType.AddAtMention);
			}
			if (m_properties.ContainsKey("Share"))
			{
				list.Add(SPActivityType.Share);
			}
			if (m_properties.ContainsKey("AddCommentOnItem"))
			{
				list.Add(SPActivityType.AddCommentOnItem);
			}
			if (m_properties.ContainsKey("AddRevisionSet"))
			{
				list.Add(SPActivityType.AddRevisionSet);
			}
			return list;
		}
	}

	string ISPActivity.ActivityId => ActivityCreationAttributes.ActivityId;

	IEnumerable<SPActivityType> ISPActivity.ActivityTypes => ActivityTypes;

	DateTime ISPActivity.RecordedTime => ActivityCreationAttributes.ActivityTime;

	DateTime? ISPActivity.ObservedTime => CreatedTime;

	bool ISPActivity.IsCoalesced => false;

	DateTime? ISPActivity.LastRecordedTime => null;

	ISPActivityUser ISPActivity.ActorUser => ActorActivityUser ?? new SPUserActivityUser(Actor);

	bool ISPActivity.IsInDoc => ContentId != null;

	string ISPActivity.InDocContentId => ContentId;

	string ISPActivity.InDocNavigationId => NavigationId;

	public int? UIVersion => null;

	string ISPActivity.UIVersionLabel
	{
		get
		{
			if (!UIVersion.HasValue)
			{
				return null;
			}
			return SPListItemVersion.VersionLabelFromId(UIVersion.Value);
		}
	}

	internal SPActivityObject(SPListItem spListItem, Guid requestId, string created, string contentId, string contentAction, string navigationId = "")
		: this(spListItem, emptyExternalProps: false)
	{
		RequestId = requestId.ToString();
		Created = created;
		ContentId = contentId;
		ContentAction = contentAction;
		NavigationId = navigationId;
	}

	internal SPActivityObject(SPListItem item, bool emptyExternalProps = true)
		: this(new ActivityResourceListItem(item), emptyExternalProps)
	{
	}

	internal SPActivityObject(ActivityResource resource, bool emptyExternalProps = false)
	{
		if (m_properties == null)
		{
			m_properties = new Dictionary<string, object>();
		}
		m_resource = resource;
		m_resourceListItem = m_resource as ActivityResourceListItem;
		if (emptyExternalProps)
		{
			RequestId = string.Empty;
			Created = string.Empty;
			ContentId = string.Empty;
			ContentAction = string.Empty;
			NavigationId = string.Empty;
		}
	}

	OutputProperties ISPActivity.GetOutputProperties(SPActivityType type)
	{
		SPActivityProcessorBase processor = SPActivityController.GetProcessorForType(type);
		if (processor != null)
		{
			return (string key) => processor.GetOutputProperty(this, key);
		}
		return null;
	}

	internal static SPActivityObject CreateSPCommentActivityObject(SPListItem listItem, SPComment comment, SPUser actor, Uri commentUri)
	{
		ActivityResourceListItem resource = new ActivityResourceListItem(listItem);
		SPActivityObject sPActivityObject = new SPActivityObject(resource, emptyExternalProps: true);
		sPActivityObject.Actor = actor;
		sPActivityObject.m_properties.Add("AddCommentOnItem", SPActivityType.AddCommentOnItem);
		sPActivityObject.m_properties.Add("CommentId", comment.Id);
		sPActivityObject.m_properties.Add("IsReply", comment.IsReply);
		sPActivityObject.m_properties.Add("CommentParentId", comment.ParentId);
		sPActivityObject.m_properties.Add("CommentText", comment.Text);
		string value = null;
		if (comment.IsReply && comment.Parent != null && comment.Parent.OwnerInfo != null)
		{
			value = comment.Parent.OwnerInfo.LoginName;
		}
		sPActivityObject.m_properties.Add("ParentAuthor", value);
		string value2 = null;
		if (listItem.ParentList.Fields.GetFieldById(SPBuiltInFieldId.Author, bThrowException: false) != null)
		{
			string fieldValue = listItem.GetValue(SPBuiltInFieldId.Author, bThrowException: false) as string;
			SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(listItem.Web, fieldValue);
			if (!string.IsNullOrWhiteSpace(sPFieldUserValue.LoginName))
			{
				value2 = sPFieldUserValue.LoginName;
			}
			else if (sPFieldUserValue.User != null)
			{
				value2 = sPFieldUserValue.User.LoginName;
			}
		}
		sPActivityObject.m_properties.Add("CommentItemAuthorLoginName", value2);
		sPActivityObject.m_properties.Add("CommentUri", commentUri);
		return sPActivityObject;
	}
}
