using System;
using System.Collections.Generic;
using Microsoft.Office.Audit.Schema.SharePoint;

namespace Microsoft.SharePoint
{
	// Token: 0x0200175B RID: 5979
	internal class SPLegacyToUnifiedAuditEventConvertor
	{
		// Token: 0x17004C92 RID: 19602
		// (get) Token: 0x0600F7CB RID: 63435 RVA: 0x0060B38B File Offset: 0x0060958B
		internal static SPLegacyToUnifiedAuditEventConvertor Instance
		{
			get
			{
				return SPLegacyToUnifiedAuditEventConvertor.instance.Value;
			}
		}

		// Token: 0x0600F7CC RID: 63436 RVA: 0x0060B398 File Offset: 0x00609598
		private void InitDerivedMap()
		{
			foreach (SPAuditEventType spauditEventType in SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap.Keys)
			{
				foreach (SharePointAuditOperation sharePointAuditOperation in SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap[spauditEventType])
				{
					if (!SPLegacyToUnifiedAuditEventConvertor.AuditOperationToAuditEvent.ContainsKey(sharePointAuditOperation.ToString()))
					{
						SPLegacyToUnifiedAuditEventConvertor.AuditOperationToAuditEvent[sharePointAuditOperation.ToString()] = spauditEventType;
					}
				}
			}
		}

		// Token: 0x0600F7CD RID: 63437 RVA: 0x0060B438 File Offset: 0x00609638
		internal SharePointAuditOperation[] GetSharePointAuditOperation(SPAuditEventType eventType)
		{
			if (SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap.ContainsKey(eventType))
			{
				return SPLegacyToUnifiedAuditEventConvertor.AuditEventToAuditOperationMap[eventType];
			}
			return new SharePointAuditOperation[0];
		}

		// Token: 0x0600F7CE RID: 63438 RVA: 0x0060B459 File Offset: 0x00609659
		internal SPAuditEventType GetSPAuditEventType(string operation)
		{
			if (SPLegacyToUnifiedAuditEventConvertor.AuditOperationToAuditEvent.ContainsKey(operation))
			{
				return SPLegacyToUnifiedAuditEventConvertor.AuditOperationToAuditEvent[operation];
			}
			throw new ArgumentException(string.Format("Invalid Arg.Operation:{0}", operation));
		}

		// Token: 0x0600F7CF RID: 63439 RVA: 0x0060B484 File Offset: 0x00609684
		internal SPAuditItemType GetSPAuditItemType(string unifiedItemType)
		{
			if (SPLegacyToUnifiedAuditEventConvertor.unifiedItemTypeToSPAuditItemTypeMap.ContainsKey(unifiedItemType))
			{
				return SPLegacyToUnifiedAuditEventConvertor.unifiedItemTypeToSPAuditItemTypeMap[unifiedItemType];
			}
			throw new ArgumentException(string.Format("Invalid Arg. AuditItemType:{0}", unifiedItemType));
		}

		// Token: 0x0600F7D0 RID: 63440 RVA: 0x0060B4AF File Offset: 0x006096AF
		private SPLegacyToUnifiedAuditEventConvertor()
		{
		}

		// Token: 0x040099E7 RID: 39399
		private static Lazy<SPLegacyToUnifiedAuditEventConvertor> instance = new Lazy<SPLegacyToUnifiedAuditEventConvertor>(() => new SPLegacyToUnifiedAuditEventConvertor());

		// Token: 0x040099E8 RID: 39400
		private static Dictionary<string, SPAuditEventType> AuditOperationToAuditEvent = new Dictionary<string, SPAuditEventType>();

		// Token: 0x040099E9 RID: 39401
		internal static readonly Dictionary<SPAuditEventType, SharePointAuditOperation[]> AuditEventToAuditOperationMap = new Dictionary<SPAuditEventType, SharePointAuditOperation[]>
		{
			{
				SPAuditEventType.AppPermissionDelete,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.AppPermissionGrant,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.AuditMaskChange,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.AuditPolicyRemoved,
					SharePointAuditOperation.AuditPolicyUpdate
				}
			},
			{
				SPAuditEventType.CheckIn,
				new SharePointAuditOperation[] { SharePointAuditOperation.FileCheckedIn }
			},
			{
				SPAuditEventType.CheckOut,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileCheckedOut,
					SharePointAuditOperation.FileCheckOutDiscarded
				}
			},
			{
				SPAuditEventType.ChildDelete,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.ChildMove,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.Copy,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileCopied,
					SharePointAuditOperation.FileDownloaded
				}
			},
			{
				SPAuditEventType.Custom,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.Delete,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileDeleted,
					SharePointAuditOperation.FolderDeleted,
					SharePointAuditOperation.SecureLinkDeleted,
					SharePointAuditOperation.RemovedFromSiteCollection,
					SharePointAuditOperation.SiteDeleted,
					SharePointAuditOperation.SharingRevoked,
					SharePointAuditOperation.CommentDeleted
				}
			},
			{
				SPAuditEventType.EventsDeleted,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.FileFragmentWrite,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.Move,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileMoved,
					SharePointAuditOperation.FolderMoved
				}
			},
			{
				SPAuditEventType.ProfileChange,
				new SharePointAuditOperation[0]
			},
			{
				SPAuditEventType.SchemaChange,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.MaxQuotaModified,
					SharePointAuditOperation.MaxResourceUsageModified,
					SharePointAuditOperation.SharingPolicyChanged
				}
			},
			{
				SPAuditEventType.Search,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.SearchQueryPerformed,
					SharePointAuditOperation.SearchResultReturned
				}
			},
			{
				SPAuditEventType.SecGroupCreate,
				new SharePointAuditOperation[] { SharePointAuditOperation.GroupAdded }
			},
			{
				SPAuditEventType.SecGroupDelete,
				new SharePointAuditOperation[] { SharePointAuditOperation.GroupRemoved }
			},
			{
				SPAuditEventType.SecGroupMemberAdd,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.AddedToGroup,
					SharePointAuditOperation.AddedToSiteCollection,
					SharePointAuditOperation.GroupUpdated
				}
			},
			{
				SPAuditEventType.SecGroupMemberDel,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.RemovedFromGroup,
					SharePointAuditOperation.SiteCollectionAdminRemoved
				}
			},
			{
				SPAuditEventType.SecRoleBindBreakInherit,
				new SharePointAuditOperation[] { SharePointAuditOperation.SharingInheritanceBroken }
			},
			{
				SPAuditEventType.SecRoleBindInherit,
				new SharePointAuditOperation[] { SharePointAuditOperation.SharingInheritanceReset }
			},
			{
				SPAuditEventType.SecRoleBindUpdate,
				new SharePointAuditOperation[] { SharePointAuditOperation.SharingSet }
			},
			{
				SPAuditEventType.SecRoleDefBreakInherit,
				new SharePointAuditOperation[] { SharePointAuditOperation.PermissionLevelInheritanceBroken }
			},
			{
				SPAuditEventType.SecRoleDefCreate,
				new SharePointAuditOperation[] { SharePointAuditOperation.PermissionLevelAdded }
			},
			{
				SPAuditEventType.SecRoleDefDelete,
				new SharePointAuditOperation[] { SharePointAuditOperation.PermissionLevelRemoved }
			},
			{
				SPAuditEventType.SecRoleDefModify,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.PermissionLevelModified,
					SharePointAuditOperation.WebMembersCanShareModified,
					SharePointAuditOperation.WebRequestAccessModified
				}
			},
			{
				SPAuditEventType.Undelete,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileRestored,
					SharePointAuditOperation.FolderRestored
				}
			},
			{
				SPAuditEventType.Update,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileModified,
					SharePointAuditOperation.FileRenamed,
					SharePointAuditOperation.FileUploaded,
					SharePointAuditOperation.FolderCreated,
					SharePointAuditOperation.FolderModified,
					SharePointAuditOperation.FolderRenamed,
					SharePointAuditOperation.SiteCollectionCreated,
					SharePointAuditOperation.SiteCreated,
					SharePointAuditOperation.SiteRenamed,
					SharePointAuditOperation.SharingInvitationAccepted,
					SharePointAuditOperation.SharingInvitationExpired,
					SharePointAuditOperation.SharingInvitationRevoked,
					SharePointAuditOperation.CommentCreated
				}
			},
			{
				SPAuditEventType.View,
				new SharePointAuditOperation[]
				{
					SharePointAuditOperation.FileAccessed,
					SharePointAuditOperation.PageViewed
				}
			},
			{
				SPAuditEventType.Workflow,
				new SharePointAuditOperation[] { SharePointAuditOperation.LegacyWorkflowEnabledSet }
			}
		};

		// Token: 0x040099EA RID: 39402
		private static readonly Dictionary<string, SPAuditItemType> unifiedItemTypeToSPAuditItemTypeMap = new Dictionary<string, SPAuditItemType>
		{
			{
				ItemType.Invalid.ToString(),
				SPAuditItemType.List
			},
			{
				ItemType.File.ToString(),
				SPAuditItemType.Document
			},
			{
				ItemType.Folder.ToString(),
				SPAuditItemType.Folder
			},
			{
				ItemType.Web.ToString(),
				SPAuditItemType.Web
			},
			{
				ItemType.Site.ToString(),
				SPAuditItemType.Site
			},
			{
				ItemType.Tenant.ToString(),
				SPAuditItemType.Site
			},
			{
				ItemType.DocumentLibrary.ToString(),
				SPAuditItemType.Document
			},
			{
				ItemType.List.ToString(),
				SPAuditItemType.List
			},
			{
				ItemType.Page.ToString(),
				SPAuditItemType.Web
			}
		};
	}
}
