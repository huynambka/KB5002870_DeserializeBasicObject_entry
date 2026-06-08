using System;
using System.Collections.Generic;
using Microsoft.Office.Audit.Schema.SharePoint;

namespace Microsoft.SharePoint;

internal class SPLegacyToUnifiedAuditEventConvertor
{
	private static Lazy<SPLegacyToUnifiedAuditEventConvertor> instance = new Lazy<SPLegacyToUnifiedAuditEventConvertor>(() => new SPLegacyToUnifiedAuditEventConvertor());

	private static Dictionary<string, SPAuditEventType> AuditOperationToAuditEvent = new Dictionary<string, SPAuditEventType>();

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
			new SharePointAuditOperation[2]
			{
				SharePointAuditOperation.AuditPolicyRemoved,
				SharePointAuditOperation.AuditPolicyUpdate
			}
		},
		{
			SPAuditEventType.CheckIn,
			new SharePointAuditOperation[1] { SharePointAuditOperation.FileCheckedIn }
		},
		{
			SPAuditEventType.CheckOut,
			new SharePointAuditOperation[2]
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
			new SharePointAuditOperation[2]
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
			new SharePointAuditOperation[7]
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
			new SharePointAuditOperation[2]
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
			new SharePointAuditOperation[3]
			{
				SharePointAuditOperation.MaxQuotaModified,
				SharePointAuditOperation.MaxResourceUsageModified,
				SharePointAuditOperation.SharingPolicyChanged
			}
		},
		{
			SPAuditEventType.Search,
			new SharePointAuditOperation[2]
			{
				SharePointAuditOperation.SearchQueryPerformed,
				SharePointAuditOperation.SearchResultReturned
			}
		},
		{
			SPAuditEventType.SecGroupCreate,
			new SharePointAuditOperation[1] { SharePointAuditOperation.GroupAdded }
		},
		{
			SPAuditEventType.SecGroupDelete,
			new SharePointAuditOperation[1] { SharePointAuditOperation.GroupRemoved }
		},
		{
			SPAuditEventType.SecGroupMemberAdd,
			new SharePointAuditOperation[3]
			{
				SharePointAuditOperation.AddedToGroup,
				SharePointAuditOperation.AddedToSiteCollection,
				SharePointAuditOperation.GroupUpdated
			}
		},
		{
			SPAuditEventType.SecGroupMemberDel,
			new SharePointAuditOperation[2]
			{
				SharePointAuditOperation.RemovedFromGroup,
				SharePointAuditOperation.SiteCollectionAdminRemoved
			}
		},
		{
			SPAuditEventType.SecRoleBindBreakInherit,
			new SharePointAuditOperation[1] { SharePointAuditOperation.SharingInheritanceBroken }
		},
		{
			SPAuditEventType.SecRoleBindInherit,
			new SharePointAuditOperation[1] { SharePointAuditOperation.SharingInheritanceReset }
		},
		{
			SPAuditEventType.SecRoleBindUpdate,
			new SharePointAuditOperation[1] { SharePointAuditOperation.SharingSet }
		},
		{
			SPAuditEventType.SecRoleDefBreakInherit,
			new SharePointAuditOperation[1] { SharePointAuditOperation.PermissionLevelInheritanceBroken }
		},
		{
			SPAuditEventType.SecRoleDefCreate,
			new SharePointAuditOperation[1] { SharePointAuditOperation.PermissionLevelAdded }
		},
		{
			SPAuditEventType.SecRoleDefDelete,
			new SharePointAuditOperation[1] { SharePointAuditOperation.PermissionLevelRemoved }
		},
		{
			SPAuditEventType.SecRoleDefModify,
			new SharePointAuditOperation[3]
			{
				SharePointAuditOperation.PermissionLevelModified,
				SharePointAuditOperation.WebMembersCanShareModified,
				SharePointAuditOperation.WebRequestAccessModified
			}
		},
		{
			SPAuditEventType.Undelete,
			new SharePointAuditOperation[2]
			{
				SharePointAuditOperation.FileRestored,
				SharePointAuditOperation.FolderRestored
			}
		},
		{
			SPAuditEventType.Update,
			new SharePointAuditOperation[13]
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
			new SharePointAuditOperation[2]
			{
				SharePointAuditOperation.FileAccessed,
				SharePointAuditOperation.PageViewed
			}
		},
		{
			SPAuditEventType.Workflow,
			new SharePointAuditOperation[1] { SharePointAuditOperation.LegacyWorkflowEnabledSet }
		}
	};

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

	internal static SPLegacyToUnifiedAuditEventConvertor Instance => instance.Value;

	private void InitDerivedMap()
	{
		foreach (SPAuditEventType key in AuditEventToAuditOperationMap.Keys)
		{
			SharePointAuditOperation[] array = AuditEventToAuditOperationMap[key];
			foreach (SharePointAuditOperation sharePointAuditOperation in array)
			{
				if (!AuditOperationToAuditEvent.ContainsKey(sharePointAuditOperation.ToString()))
				{
					AuditOperationToAuditEvent[sharePointAuditOperation.ToString()] = key;
				}
			}
		}
	}

	internal SharePointAuditOperation[] GetSharePointAuditOperation(SPAuditEventType eventType)
	{
		if (AuditEventToAuditOperationMap.ContainsKey(eventType))
		{
			return AuditEventToAuditOperationMap[eventType];
		}
		return new SharePointAuditOperation[0];
	}

	internal SPAuditEventType GetSPAuditEventType(string operation)
	{
		if (AuditOperationToAuditEvent.ContainsKey(operation))
		{
			return AuditOperationToAuditEvent[operation];
		}
		throw new ArgumentException($"Invalid Arg.Operation:{operation}");
	}

	internal SPAuditItemType GetSPAuditItemType(string unifiedItemType)
	{
		if (unifiedItemTypeToSPAuditItemTypeMap.ContainsKey(unifiedItemType))
		{
			return unifiedItemTypeToSPAuditItemTypeMap[unifiedItemType];
		}
		throw new ArgumentException($"Invalid Arg. AuditItemType:{unifiedItemType}");
	}

	private SPLegacyToUnifiedAuditEventConvertor()
	{
	}
}
