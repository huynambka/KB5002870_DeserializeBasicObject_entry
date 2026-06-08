using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Services.Protocols;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Directory;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal;

internal static class SPGroupsUtility
{
	internal enum AddToGroupResult
	{
		SUCCESS,
		FAILURE,
		ALREADY_MEMBER,
		FAILURE_NO_MAILBOX
	}

	private static readonly ULSCat ULSCategoryID = ULSCat.msoulscat_SPS_Group;

	private static uint TryAddToGroupStartTag = TaggingUtilities.ReserveTag(8915072u);

	private static uint TryAddToGroupSuccessTag = TaggingUtilities.ReserveTag(8915073u);

	private static uint TryAddToGroupFailureTag = TaggingUtilities.ReserveTag(8915074u);

	internal static bool GetMembershipStatus(string principalName, Guid groupId, out bool isMember, out bool isOwner)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		isMember = false;
		isOwner = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetMembershipStatus", TaggingUtilities.ReserveTag(8915035u), TaggingUtilities.ReserveTag(8915036u), TaggingUtilities.ReserveTag(8915037u), (SPLogType)0);
		try
		{
			DirectorySession val = new DirectorySession();
			UserRequestSchema val2 = new UserRequestSchema();
			((RequestSchema)val2).Properties.Add(((BuiltInProperties)User.BuiltInSchema.Properties).Id);
			ICollection<LinkRequestSchema> links = ((RequestSchema)val2).Links;
			LinkRequestSchema val3 = new LinkRequestSchema();
			val3.Name = User.BuiltInSchema.Links.Membership;
			links.Add(val3);
			ICollection<LinkRequestSchema> links2 = ((RequestSchema)val2).Links;
			LinkRequestSchema val4 = new LinkRequestSchema();
			val4.Name = User.BuiltInSchema.Links.Ownership;
			links2.Add(val4);
			KeyValuePair<string, object>[] array = new KeyValuePair<string, object>[1]
			{
				new KeyValuePair<string, object>(DirectoryObject.BuiltInSchema.Properties.PrincipalName, principalName)
			};
			IEnumerable<User> users = val.GetUsers((IEnumerable<KeyValuePair<string, object>>)array, (MatchOption)0, val2);
			if (users != null)
			{
				IEnumerator<User> enumerator = users.GetEnumerator();
				if (enumerator != null)
				{
					if (enumerator.MoveNext())
					{
						User current = enumerator.Current;
						if (current != null)
						{
							if (!enumerator.MoveNext())
							{
								if (current.Membership.Contains(groupId))
								{
									isMember = true;
								}
								if (current.Ownership.Contains(groupId))
								{
									isOwner = true;
								}
								sPReliabilityMonitor.Success();
								return true;
							}
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915038u), "GetMembershipStatus:multiple users returned");
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915039u), "GetMembershipStatus:user null");
						}
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915040u), "GetMembershipStatus:usersEnumerable empty");
					}
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915041u), "GetMembershipStatus:usersEnumerable null");
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915042u), "GetMembershipStatus:usersEnumerator null");
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915043u), ex);
			isMember = false;
			isOwner = false;
		}
		return false;
	}

	internal static AddToGroupResult TryAddToGroup(Guid groupId)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TryAddToGroup", TryAddToGroupStartTag, TryAddToGroupSuccessTag, TryAddToGroupFailureTag, (SPLogType)0))
		{
			ULS.SendTraceTag(8947223u, ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup called using current principal");
			if (SPContext.Current == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947224u), "SPContext.Current null");
			}
			else if (SPContext.Current.Web == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947225u), "TryAddToGroup:SPContext.Current.Web null");
			}
			else
			{
				if (SPContext.Current.Web.CurrentUser != null)
				{
					AddToGroupResult addToGroupResult = TryAddToGroup(((SPPrincipal)SPContext.Current.Web.CurrentUser).LoginName, groupId, sPReliabilityMonitor);
					return (addToGroupResult == AddToGroupResult.FAILURE_NO_MAILBOX) ? AddToGroupResult.FAILURE : addToGroupResult;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947226u), "TryAddToGroup:SPContext.Current.Web.CurrentUser null");
			}
		}
		return AddToGroupResult.FAILURE;
	}

	internal static AddToGroupResult TryAddToGroup(string principalName, Guid groupId)
	{
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("TryAddToGroup", TryAddToGroupStartTag, TryAddToGroupSuccessTag, TryAddToGroupFailureTag, (SPLogType)0);
		ULS.SendTraceTag(8947230u, ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup called using specified principal");
		return TryAddToGroup(principalName, groupId, monitor);
	}

	private static AddToGroupResult TryAddToGroup(string principalName, Guid groupId, SPReliabilityMonitor monitor)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		try
		{
			if (!string.IsNullOrEmpty(principalName))
			{
				DirectorySession val = new DirectorySession();
				Guid userId = val.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, (object)principalName);
				if (userId != Guid.Empty)
				{
					GroupRequestSchema val2 = new GroupRequestSchema();
					((RequestSchema)val2).Properties.Add(Group.BuiltInSchema.Properties.IsPublic);
					((RequestSchema)val2).Resources.Add(Group.BuiltInSchema.Resources.InboxUrl);
					ICollection<LinkRequestSchema> links = ((RequestSchema)val2).Links;
					LinkRequestSchema val3 = new LinkRequestSchema();
					val3.Name = Group.BuiltInSchema.Links.Members;
					val3.IncludeTotalCount = true;
					links.Add(val3);
					ICollection<LinkRequestSchema> links2 = ((RequestSchema)val2).Links;
					LinkRequestSchema val4 = new LinkRequestSchema();
					val4.Name = Group.BuiltInSchema.Links.MembershipRequests;
					val4.IncludeTotalCount = true;
					links2.Add(val4);
					Group val5 = val.GetGroup(groupId, val2);
					if (val5 != null)
					{
						if (val5.IsPublic)
						{
							ULS.SendTraceTag(8915075u, ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup:Adding to public group");
							if (val5.Members.Contains(userId))
							{
								monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915076u), "TryAddToGroup:public group membership already exists");
								return AddToGroupResult.ALREADY_MEMBER;
							}
							val5.Members.Add(userId, (DirectoryObjectType)1, 0);
							((DirectoryObject)val5).Commit();
							monitor.Success();
							return AddToGroupResult.SUCCESS;
						}
						ULS.SendTraceTag(8915077u, ULSCategoryID, ULSTraceLevel.Monitorable, "TryAddToGroup:Adding to private group");
						if (val5.Members.Contains(userId))
						{
							monitor.ExpectedFailure(TaggingUtilities.ReserveTag(8915078u), "TryAddToGroup:private group membership already exists");
							return AddToGroupResult.ALREADY_MEMBER;
						}
						val5.MembershipRequests.Add(userId, (DirectoryObjectType)1, 0);
						((DirectoryObject)val5).Commit();
						monitor.Success();
						return AddToGroupResult.SUCCESS;
					}
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915079u), "TryAddToGroup:Could not retrieve group");
				}
				else
				{
					monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915080u), "TryAddToGroup:Could not retrieve userId");
				}
			}
			else
			{
				monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8947231u), "TryAddToGroup:principalName null or empty");
			}
		}
		catch (SoapException ex)
		{
			monitor.ExpectedFailure(TaggingUtilities.ReserveTag(17838797u), string.Format(CultureInfo.InvariantCulture, "TryAddToGroup:SoapException was thrown. HResult: {0}. Exception: {1}", new object[2]
			{
				ex.HResult,
				ex.ToString()
			}));
			return AddToGroupResult.FAILURE_NO_MAILBOX;
		}
		catch (Exception ex2)
		{
			monitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8915081u), ex2);
		}
		return AddToGroupResult.FAILURE;
	}
}
