using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000261 RID: 609
	internal class SPActivityObject : ISPActivity
	{
		// Token: 0x06001F16 RID: 7958 RVA: 0x001D288E File Offset: 0x001D0A8E
		internal SPActivityObject(SPListItem spListItem, Guid requestId, string created, string contentId, string contentAction, string navigationId = "")
			: this(spListItem, false)
		{
			this.RequestId = requestId.ToString();
			this.Created = created;
			this.ContentId = contentId;
			this.ContentAction = contentAction;
			this.NavigationId = navigationId;
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x001D28CA File Offset: 0x001D0ACA
		internal SPActivityObject(SPListItem item, bool emptyExternalProps = true)
			: this(new ActivityResourceListItem(item), emptyExternalProps)
		{
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x001D28DC File Offset: 0x001D0ADC
		internal SPActivityObject(ActivityResource resource, bool emptyExternalProps = false)
		{
			if (this.m_properties == null)
			{
				this.m_properties = new Dictionary<string, object>();
			}
			this.m_resource = resource;
			this.m_resourceListItem = this.m_resource as ActivityResourceListItem;
			if (emptyExternalProps)
			{
				this.RequestId = string.Empty;
				this.Created = string.Empty;
				this.ContentId = string.Empty;
				this.ContentAction = string.Empty;
				this.NavigationId = string.Empty;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06001F19 RID: 7961 RVA: 0x001D2954 File Offset: 0x001D0B54
		public Dictionary<string, object> Properties
		{
			get
			{
				return this.m_properties;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001F1A RID: 7962 RVA: 0x001D295C File Offset: 0x001D0B5C
		// (set) Token: 0x06001F1B RID: 7963 RVA: 0x001D2964 File Offset: 0x001D0B64
		public string RequestId { get; set; }

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001F1C RID: 7964 RVA: 0x001D296D File Offset: 0x001D0B6D
		// (set) Token: 0x06001F1D RID: 7965 RVA: 0x001D2975 File Offset: 0x001D0B75
		public string Created { get; set; }

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001F1E RID: 7966 RVA: 0x001D2980 File Offset: 0x001D0B80
		public DateTime? CreatedTime
		{
			get
			{
				if (this.m_createdTime == null && this.Created != null)
				{
					try
					{
						this.m_createdTime = new DateTime?(DateTimeOffset.Parse(this.Created).UtcDateTime);
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(23627676U, ULSCat.msoulscat_WSS_General, ex, "Created {0} does not parse", new object[] { this.Created });
					}
				}
				return this.m_createdTime;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001F1F RID: 7967 RVA: 0x001D2A04 File Offset: 0x001D0C04
		// (set) Token: 0x06001F20 RID: 7968 RVA: 0x001D2A0C File Offset: 0x001D0C0C
		public string ContentId { get; set; }

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001F21 RID: 7969 RVA: 0x001D2A15 File Offset: 0x001D0C15
		// (set) Token: 0x06001F22 RID: 7970 RVA: 0x001D2A1D File Offset: 0x001D0C1D
		public string ContentAction { get; set; }

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001F23 RID: 7971 RVA: 0x001D2A26 File Offset: 0x001D0C26
		// (set) Token: 0x06001F24 RID: 7972 RVA: 0x001D2A2E File Offset: 0x001D0C2E
		public string NavigationId { get; set; }

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001F25 RID: 7973 RVA: 0x001D2A37 File Offset: 0x001D0C37
		public SPFile File
		{
			get
			{
				if (this.Item != null)
				{
					return this.Item.File;
				}
				return null;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001F26 RID: 7974 RVA: 0x001D2A4E File Offset: 0x001D0C4E
		public ActivityResource Resource
		{
			get
			{
				return this.m_resource;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001F27 RID: 7975 RVA: 0x001D2A56 File Offset: 0x001D0C56
		public ActivityResourceListItem ResourceListItem
		{
			get
			{
				return this.m_resourceListItem;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001F28 RID: 7976 RVA: 0x001D2A5E File Offset: 0x001D0C5E
		public SPListItem Item
		{
			get
			{
				if (this.ResourceListItem != null)
				{
					return this.ResourceListItem.Item;
				}
				return null;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x001D2A75 File Offset: 0x001D0C75
		// (set) Token: 0x06001F2A RID: 7978 RVA: 0x001D2A7D File Offset: 0x001D0C7D
		public SPUser Actor { get; set; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001F2B RID: 7979 RVA: 0x001D2A86 File Offset: 0x001D0C86
		// (set) Token: 0x06001F2C RID: 7980 RVA: 0x001D2A8E File Offset: 0x001D0C8E
		public ISPActivityUser ActorActivityUser { get; set; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001F2D RID: 7981 RVA: 0x001D2A97 File Offset: 0x001D0C97
		// (set) Token: 0x06001F2E RID: 7982 RVA: 0x001D2A9F File Offset: 0x001D0C9F
		public bool IsSPActivityClientCommonPropsSet { get; set; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06001F2F RID: 7983 RVA: 0x001D2AA8 File Offset: 0x001D0CA8
		// (set) Token: 0x06001F30 RID: 7984 RVA: 0x001D2AB0 File Offset: 0x001D0CB0
		public bool IsNotified { get; set; }

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06001F31 RID: 7985 RVA: 0x001D2AB9 File Offset: 0x001D0CB9
		// (set) Token: 0x06001F32 RID: 7986 RVA: 0x001D2AC1 File Offset: 0x001D0CC1
		public bool UnkownType { get; set; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001F33 RID: 7987 RVA: 0x001D2ACA File Offset: 0x001D0CCA
		public bool IsClientActivityWithOldSchema
		{
			get
			{
				return !this.Properties.ContainsKey("OriginalJson");
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x001D2ADF File Offset: 0x001D0CDF
		public bool IsClientActivity
		{
			get
			{
				return this.m_properties.ContainsKey("AddComment") || this.m_properties.ContainsKey("AddAtMention") || this.m_properties.ContainsKey("AddRevisionSet");
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001F35 RID: 7989 RVA: 0x001D2B18 File Offset: 0x001D0D18
		public bool IsSPActivity
		{
			get
			{
				return this.m_properties.ContainsKey("AddComment") || this.m_properties.ContainsKey("AddAtMention") || this.m_properties.ContainsKey("Share") || this.m_properties.ContainsKey("AddCommentOnItem");
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06001F36 RID: 7990 RVA: 0x001D2B6D File Offset: 0x001D0D6D
		// (set) Token: 0x06001F37 RID: 7991 RVA: 0x001D2B75 File Offset: 0x001D0D75
		public bool ShouldNotRecord { get; set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06001F38 RID: 7992 RVA: 0x001D2B7E File Offset: 0x001D0D7E
		// (set) Token: 0x06001F39 RID: 7993 RVA: 0x001D2B86 File Offset: 0x001D0D86
		public ActivityCreationAttributes ActivityCreationAttributes { get; set; }

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06001F3A RID: 7994 RVA: 0x001D2B90 File Offset: 0x001D0D90
		public List<SPActivityType> ActivityTypes
		{
			get
			{
				List<SPActivityType> list = new List<SPActivityType>();
				if (this.m_properties.ContainsKey("AddComment"))
				{
					list.Add(SPActivityType.AddComment);
				}
				if (this.m_properties.ContainsKey("AddAtMention"))
				{
					list.Add(SPActivityType.AddAtMention);
				}
				if (this.m_properties.ContainsKey("Share"))
				{
					list.Add(SPActivityType.Share);
				}
				if (this.m_properties.ContainsKey("AddCommentOnItem"))
				{
					list.Add(SPActivityType.AddCommentOnItem);
				}
				if (this.m_properties.ContainsKey("AddRevisionSet"))
				{
					list.Add(SPActivityType.AddRevisionSet);
				}
				return list;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06001F3B RID: 7995 RVA: 0x001D2C26 File Offset: 0x001D0E26
		string ISPActivity.ActivityId
		{
			get
			{
				return this.ActivityCreationAttributes.ActivityId;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06001F3C RID: 7996 RVA: 0x001D2C33 File Offset: 0x001D0E33
		IEnumerable<SPActivityType> ISPActivity.ActivityTypes
		{
			get
			{
				return this.ActivityTypes;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x001D2C3B File Offset: 0x001D0E3B
		DateTime ISPActivity.RecordedTime
		{
			get
			{
				return this.ActivityCreationAttributes.ActivityTime;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x001D2C48 File Offset: 0x001D0E48
		DateTime? ISPActivity.ObservedTime
		{
			get
			{
				return this.CreatedTime;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001F3F RID: 7999 RVA: 0x001D2C50 File Offset: 0x001D0E50
		bool ISPActivity.IsCoalesced
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x001D2C54 File Offset: 0x001D0E54
		DateTime? ISPActivity.LastRecordedTime
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06001F41 RID: 8001 RVA: 0x001D2C6A File Offset: 0x001D0E6A
		ISPActivityUser ISPActivity.ActorUser
		{
			get
			{
				return this.ActorActivityUser ?? new SPUserActivityUser(this.Actor);
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001F42 RID: 8002 RVA: 0x001D2C81 File Offset: 0x001D0E81
		bool ISPActivity.IsInDoc
		{
			get
			{
				return this.ContentId != null;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001F43 RID: 8003 RVA: 0x001D2C8F File Offset: 0x001D0E8F
		string ISPActivity.InDocContentId
		{
			get
			{
				return this.ContentId;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001F44 RID: 8004 RVA: 0x001D2C97 File Offset: 0x001D0E97
		string ISPActivity.InDocNavigationId
		{
			get
			{
				return this.NavigationId;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001F45 RID: 8005 RVA: 0x001D2CA0 File Offset: 0x001D0EA0
		public int? UIVersion
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x001D2CB8 File Offset: 0x001D0EB8
		string ISPActivity.UIVersionLabel
		{
			get
			{
				if (this.UIVersion == null)
				{
					return null;
				}
				return SPListItemVersion.VersionLabelFromId(this.UIVersion.Value);
			}
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x001D2D08 File Offset: 0x001D0F08
		OutputProperties ISPActivity.GetOutputProperties(SPActivityType type)
		{
			SPActivityProcessorBase processor = SPActivityController.GetProcessorForType(type);
			if (processor != null)
			{
				return (string key) => processor.GetOutputProperty(this, key);
			}
			return null;
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x001D2D4C File Offset: 0x001D0F4C
		internal static SPActivityObject CreateSPCommentActivityObject(SPListItem listItem, SPComment comment, SPUser actor, Uri commentUri)
		{
			ActivityResourceListItem activityResourceListItem = new ActivityResourceListItem(listItem);
			SPActivityObject spactivityObject = new SPActivityObject(activityResourceListItem, true);
			spactivityObject.Actor = actor;
			spactivityObject.m_properties.Add("AddCommentOnItem", SPActivityType.AddCommentOnItem);
			spactivityObject.m_properties.Add("CommentId", comment.Id);
			spactivityObject.m_properties.Add("IsReply", comment.IsReply);
			spactivityObject.m_properties.Add("CommentParentId", comment.ParentId);
			spactivityObject.m_properties.Add("CommentText", comment.Text);
			string text = null;
			if (comment.IsReply && comment.Parent != null && comment.Parent.OwnerInfo != null)
			{
				text = comment.Parent.OwnerInfo.LoginName;
			}
			spactivityObject.m_properties.Add("ParentAuthor", text);
			string text2 = null;
			if (listItem.ParentList.Fields.GetFieldById(SPBuiltInFieldId.Author, false) != null)
			{
				string text3 = listItem.GetValue(SPBuiltInFieldId.Author, false) as string;
				SPFieldUserValue spfieldUserValue = new SPFieldUserValue(listItem.Web, text3);
				if (!string.IsNullOrWhiteSpace(spfieldUserValue.LoginName))
				{
					text2 = spfieldUserValue.LoginName;
				}
				else if (spfieldUserValue.User != null)
				{
					text2 = spfieldUserValue.User.LoginName;
				}
			}
			spactivityObject.m_properties.Add("CommentItemAuthorLoginName", text2);
			spactivityObject.m_properties.Add("CommentUri", commentUri);
			return spactivityObject;
		}

		// Token: 0x04001558 RID: 5464
		internal Dictionary<string, object> m_properties;

		// Token: 0x04001559 RID: 5465
		private ActivityResource m_resource;

		// Token: 0x0400155A RID: 5466
		private ActivityResourceListItem m_resourceListItem;

		// Token: 0x0400155B RID: 5467
		private DateTime? m_createdTime;

		// Token: 0x02000262 RID: 610
		internal class PropertyNames
		{
			// Token: 0x04001568 RID: 5480
			internal const string AddComment = "AddComment";

			// Token: 0x04001569 RID: 5481
			internal const string AddAtMention = "AddAtMention";

			// Token: 0x0400156A RID: 5482
			internal const string Share = "Share";

			// Token: 0x0400156B RID: 5483
			internal const string CommentText = "CommentText";

			// Token: 0x0400156C RID: 5484
			internal const string ParentAuthor = "ParentAuthor";

			// Token: 0x0400156D RID: 5485
			internal const string Participants = "Participants";

			// Token: 0x0400156E RID: 5486
			internal const string IsReply = "IsReply";

			// Token: 0x0400156F RID: 5487
			internal const string Mentionees = "Mentionees";

			// Token: 0x04001570 RID: 5488
			internal const string ValidatedUsers = "ValidatedUsers";

			// Token: 0x04001571 RID: 5489
			internal const string SharedWithPeople = "SharedWithPeople";

			// Token: 0x04001572 RID: 5490
			internal const string SharedWithExternal = "SharedWithExternal";

			// Token: 0x04001573 RID: 5491
			internal const string SharingType = "SharingType";

			// Token: 0x04001574 RID: 5492
			internal const string Audience = "Audience";

			// Token: 0x04001575 RID: 5493
			internal const string ShareId = "ShareId";

			// Token: 0x04001576 RID: 5494
			internal const string AddCommentOnItem = "AddCommentOnItem";

			// Token: 0x04001577 RID: 5495
			internal const string CommentId = "CommentId";

			// Token: 0x04001578 RID: 5496
			internal const string CommentParentId = "CommentParentId";

			// Token: 0x04001579 RID: 5497
			internal const string CommentItemAuthorLoginName = "CommentItemAuthorLoginName";

			// Token: 0x0400157A RID: 5498
			internal const string CommentUri = "CommentUri";

			// Token: 0x0400157B RID: 5499
			internal const string AddRevisionSet = "AddRevisionSet";

			// Token: 0x0400157C RID: 5500
			internal const string OriginalJson = "OriginalJson";
		}
	}
}
