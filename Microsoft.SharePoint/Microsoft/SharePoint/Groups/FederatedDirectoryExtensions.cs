using System;
using System.Globalization;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Groups
{
	// Token: 0x02001AC9 RID: 6857
	internal static class FederatedDirectoryExtensions
	{
		// Token: 0x060111C7 RID: 70087 RVA: 0x006A0B9D File Offset: 0x0069ED9D
		internal static User FindUser(this DirectorySession session, SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentException(null, "user");
			}
			return session.FindUser(user.LoginName);
		}

		// Token: 0x060111C8 RID: 70088 RVA: 0x006A0BBC File Offset: 0x0069EDBC
		internal static User FindUser(this DirectorySession session, string userQuery)
		{
			if (userQuery == null)
			{
				throw new ArgumentException(null, "userQuery");
			}
			User user = null;
			Guid guid = Guid.Empty;
			try
			{
				using (new SPMonitoredScope("Calling DirectorySession.GetUserId", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					guid = session.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, userQuery);
				}
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(6169800U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Federated Directory User not found for supplied PrincipalName. PrincipalName: '{0}'", new object[] { userQuery });
					return null;
				}
				using (new SPMonitoredScope("Calling DirectorySession.GetUser", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					user = session.GetUser(guid, FederatedDirectoryUtilities.GetUserRequestSchema());
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetUser. User ID: '{0}'. Query string: '{1}'. Exception: '{2}'", new object[]
				{
					guid,
					userQuery,
					ex.ToString()
				});
				if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex))
				{
					ULS.SendMappedEventTag(6169801U, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, new object[] { FederatedDirectoryUtilities.AppendCorrelationId(text) });
				}
				else
				{
					ULS.SendTraceTag(6169802U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text);
				}
			}
			if (user == null)
			{
				ULS.SendTraceTag(6169803U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Federated Directory User not found for supplied query. Query string: '{0}'", new object[] { userQuery });
			}
			return user;
		}

		// Token: 0x060111C9 RID: 70089 RVA: 0x006A0D50 File Offset: 0x0069EF50
		internal static Group FindGroup(this DirectorySession session, string groupQuery)
		{
			Guid empty = Guid.Empty;
			if (Guid.TryParse(groupQuery, out empty))
			{
				ULS.SendTraceTag(6169804U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Group query is a Guid. Attempting lookup by Group ID. Group query string: '{0}'", new object[] { groupQuery });
				Group groupById = session.GetGroupById(empty);
				if (groupById != null)
				{
					ULS.SendTraceTag(6169805U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Found group by ID. Group query string: '{0}'", new object[] { groupQuery });
					return groupById;
				}
			}
			Guid guid = Guid.Empty;
			string[] array = new string[]
			{
				DirectoryObject.BuiltInSchema.Properties.DisplayName,
				DirectoryObject.BuiltInSchema.Properties.Alias
			};
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text = array2[i];
				try
				{
					using (new SPMonitoredScope("Calling DirectorySession.GetGroupId", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						guid = session.GetGroupId(text, groupQuery);
					}
					if (guid == Guid.Empty)
					{
						ULS.SendTraceTag(6169806U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "No Group ID found by property lookup. Property name: '{0}'. Group query string: '{1}'", new object[] { text, groupQuery });
						goto IL_02AE;
					}
				}
				catch (NotImplementedException)
				{
					ULS.SendTraceTag(6169807U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Lookup by property not implemented. Property name: '{0}'. Group query string: '{1}' ", new object[] { text, groupQuery });
					goto IL_02AE;
				}
				catch (NotSupportedException)
				{
					ULS.SendTraceTag(6169808U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Lookup by property not supported. Property name: '{0}'. Group query string: '{1}' ", new object[] { text, groupQuery });
					goto IL_02AE;
				}
				catch (Exception ex)
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetGroup. Property name: '{0}'. Group query string: '{1}'. Exception: {2}", new object[]
					{
						text,
						groupQuery,
						ex.ToString()
					});
					if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex))
					{
						ULS.SendMappedEventTag(6169809U, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, new object[] { FederatedDirectoryUtilities.AppendCorrelationId(text2) });
					}
					else
					{
						ULS.SendTraceTag(6169810U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text2);
					}
					goto IL_02AE;
				}
				goto IL_01FA;
				IL_02AE:
				i++;
				continue;
				IL_01FA:
				ULS.SendTraceTag(6169811U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Found a Group ID by property lookup. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", new object[] { text, groupQuery, guid });
				Group groupById2 = session.GetGroupById(guid);
				if (groupById2 == null)
				{
					ULS.SendTraceTag(6169812U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Got a Group ID by property lookup, but DirectorySession.GetGroup returned null. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", new object[] { text, groupQuery, guid });
				}
				else
				{
					ULS.SendTraceTag(6169813U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Got a Group object by property lookup. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", new object[] { text, groupQuery, guid });
				}
				return groupById2;
			}
			ULS.SendTraceTag(6169814U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "No Group found by property lookup. Group query string: '{0}'", new object[] { groupQuery });
			return null;
		}

		// Token: 0x060111CA RID: 70090 RVA: 0x006A107C File Offset: 0x0069F27C
		private static Group GetGroupById(this DirectorySession session, Guid groupId)
		{
			Group group = null;
			try
			{
				using (new SPMonitoredScope("Calling DirectorySession.GetGroup", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					group = session.GetGroup(groupId, FederatedDirectoryUtilities.GetGroupRequestSchema());
				}
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetGroup. GroupId: '{0}'. Exception: '{1}'", new object[]
				{
					groupId,
					ex.ToString()
				});
				if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex))
				{
					ULS.SendMappedEventTag(6169827U, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, new object[] { FederatedDirectoryUtilities.AppendCorrelationId(text) });
				}
				else
				{
					ULS.SendTraceTag(6169856U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text);
				}
			}
			if (group == null)
			{
				ULS.SendTraceTag(6169857U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "DirectorySession.GetGroup returned null. Group ID: '{0}'.", new object[] { groupId });
			}
			else
			{
				ULS.SendTraceTag(6169858U, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Got a Group object by ID. Group ID: '{0}'", new object[] { groupId });
			}
			return group;
		}
	}
}
