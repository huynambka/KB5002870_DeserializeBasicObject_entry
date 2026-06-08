using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Services.Protocols;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020014AF RID: 5295
	internal static class SPGroupsUtility
	{
		// Token: 0x0600D6B9 RID: 54969 RVA: 0x0054DA14 File Offset: 0x0054BC14
		internal static bool GetMembershipStatus(string principalName, Guid groupId, out bool isMember, out bool isOwner)
		{
			isMember = false;
			isOwner = false;
			bool flag;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetMembershipStatus", TaggingUtilities.ReserveTag(8915035U), TaggingUtilities.ReserveTag(8915036U), TaggingUtilities.ReserveTag(8915037U), SPLogType.Engagement, null))
			{
				try
				{
					DirectorySession directorySession = new DirectorySession();
					UserRequestSchema userRequestSchema = new UserRequestSchema();
					userRequestSchema.Properties.Add(User.BuiltInSchema.Properties.Id);
					userRequestSchema.Links.Add(new LinkRequestSchema
					{
						Name = User.BuiltInSchema.Links.Membership
					});
					userRequestSchema.Links.Add(new LinkRequestSchema
					{
						Name = User.BuiltInSchema.Links.Ownership
					});
					KeyValuePair<string, object>[] array = new KeyValuePair<string, object>[]
					{
						new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, principalName)
					};
					IEnumerable<User> users = directorySession.GetUsers(array, MatchOption.Exact, userRequestSchema);
					if (users != null)
					{
						IEnumerator<User> enumerator = users.GetEnumerator();
						if (enumerator != null)
						{
							if (enumerator.MoveNext())
							{
								User user = enumerator.Current;
								if (user != null)
								{
									if (!enumerator.MoveNext())
									{
										if (user.Membership.Contains(groupId))
										{
											isMember = true;
										}
										if (user.Ownership.Contains(groupId))
										{
											isOwner = true;
										}
										spreliabilityMonitor.Success(null);
										return true;
									}
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915038U), "GetMembershipStatus:multiple users returned", null);
								}
								else
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915039U), "GetMembershipStatus:user null", null);
								}
							}
							else
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915040U), "GetMembershipStatus:usersEnumerable empty", null);
							}
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915041U), "GetMembershipStatus:usersEnumerable null", null);
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915042U), "GetMembershipStatus:usersEnumerator null", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915043U), ex, null);
					isMember = false;
					isOwner = false;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600D6BA RID: 54970 RVA: 0x0054DC48 File Offset: 0x0054BE48
		internal static SPGroupsUtility.AddToGroupResult TryAddToGroup(Guid groupId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TryAddToGroup", SPGroupsUtility.TryAddToGroupStartTag, SPGroupsUtility.TryAddToGroupSuccessTag, SPGroupsUtility.TryAddToGroupFailureTag, SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(8947223U, SPGroupsUtility.ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup called using current principal");
				if (SPContext.Current == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947224U), "SPContext.Current null", null);
				}
				else if (SPContext.Current.Web == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947225U), "TryAddToGroup:SPContext.Current.Web null", null);
				}
				else
				{
					if (SPContext.Current.Web.CurrentUser != null)
					{
						SPGroupsUtility.AddToGroupResult addToGroupResult = SPGroupsUtility.TryAddToGroup(SPContext.Current.Web.CurrentUser.LoginName, groupId, spreliabilityMonitor);
						return (addToGroupResult == SPGroupsUtility.AddToGroupResult.FAILURE_NO_MAILBOX) ? SPGroupsUtility.AddToGroupResult.FAILURE : addToGroupResult;
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947226U), "TryAddToGroup:SPContext.Current.Web.CurrentUser null", null);
				}
			}
			return SPGroupsUtility.AddToGroupResult.FAILURE;
		}

		// Token: 0x0600D6BB RID: 54971 RVA: 0x0054DD3C File Offset: 0x0054BF3C
		internal static SPGroupsUtility.AddToGroupResult TryAddToGroup(string principalName, Guid groupId)
		{
			SPGroupsUtility.AddToGroupResult addToGroupResult;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TryAddToGroup", SPGroupsUtility.TryAddToGroupStartTag, SPGroupsUtility.TryAddToGroupSuccessTag, SPGroupsUtility.TryAddToGroupFailureTag, SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(8947230U, SPGroupsUtility.ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup called using specified principal");
				addToGroupResult = SPGroupsUtility.TryAddToGroup(principalName, groupId, spreliabilityMonitor);
			}
			return addToGroupResult;
		}

		// Token: 0x0600D6BC RID: 54972 RVA: 0x0054DDA4 File Offset: 0x0054BFA4
		private static SPGroupsUtility.AddToGroupResult TryAddToGroup(string principalName, Guid groupId, SPReliabilityMonitor monitor)
		{
			try
			{
				if (!string.IsNullOrEmpty(principalName))
				{
					DirectorySession directorySession = new DirectorySession();
					Guid userId = directorySession.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, principalName);
					if (userId != Guid.Empty)
					{
						Group group = directorySession.GetGroup(groupId, new GroupRequestSchema
						{
							Properties = { Group.BuiltInSchema.Properties.IsPublic },
							Resources = { Group.BuiltInSchema.Resources.InboxUrl },
							Links = 
							{
								new LinkRequestSchema
								{
									Name = Group.BuiltInSchema.Links.Members,
									IncludeTotalCount = true
								},
								new LinkRequestSchema
								{
									Name = Group.BuiltInSchema.Links.MembershipRequests,
									IncludeTotalCount = true
								}
							}
						});
						if (group != null)
						{
							if (group.IsPublic)
							{
								ULS.SendTraceTag(8915075U, SPGroupsUtility.ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup:Adding to public group");
								if (group.Members.Contains(userId))
								{
									monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915076U), "TryAddToGroup:public group membership already exists", null);
									return SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER;
								}
								group.Members.Add(userId, DirectoryObjectType.User, 0);
								group.Commit();
								monitor.Success(null);
								return SPGroupsUtility.AddToGroupResult.SUCCESS;
							}
							else
							{
								ULS.SendTraceTag(8915077U, SPGroupsUtility.ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup:Adding to private group");
								if (group.Members.Contains(userId))
								{
									monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915078U), "TryAddToGroup:private group membership already exists", null);
									return SPGroupsUtility.AddToGroupResult.ALREADY_MEMBER;
								}
								group.MembershipRequests.Add(userId, DirectoryObjectType.User, 0);
								group.Commit();
								monitor.Success(null);
								return SPGroupsUtility.AddToGroupResult.SUCCESS;
							}
						}
						else
						{
							monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915079U), "TryAddToGroup:Could not retrieve group", null);
						}
					}
					else
					{
						monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915080U), "TryAddToGroup:Could not retrieve userId", null);
					}
				}
				else
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947231U), "TryAddToGroup:principalName null or empty", null);
				}
			}
			catch (SoapException ex)
			{
				monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17838797U), string.Format(CultureInfo.InvariantCulture, "TryAddToGroup:SoapException was thrown. HResult: {0}. Exception: {1}", new object[]
				{
					ex.HResult,
					ex.ToString()
				}), null);
				return SPGroupsUtility.AddToGroupResult.FAILURE_NO_MAILBOX;
			}
			catch (Exception ex2)
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915081U), ex2, null);
			}
			return SPGroupsUtility.AddToGroupResult.FAILURE;
		}

		// Token: 0x04008798 RID: 34712
		private static readonly ULSCat ULSCategoryID = ULSCat.msoulscat_WSS_General;

		// Token: 0x04008799 RID: 34713
		private static uint TryAddToGroupStartTag = TaggingUtilities.ReserveTag(8915072U);

		// Token: 0x0400879A RID: 34714
		private static uint TryAddToGroupSuccessTag = TaggingUtilities.ReserveTag(8915073U);

		// Token: 0x0400879B RID: 34715
		private static uint TryAddToGroupFailureTag = TaggingUtilities.ReserveTag(8915074U);

		// Token: 0x020014B0 RID: 5296
		internal enum AddToGroupResult
		{
			// Token: 0x0400879D RID: 34717
			SUCCESS,
			// Token: 0x0400879E RID: 34718
			FAILURE,
			// Token: 0x0400879F RID: 34719
			ALREADY_MEMBER,
			// Token: 0x040087A0 RID: 34720
			FAILURE_NO_MAILBOX
		}
	}
}
