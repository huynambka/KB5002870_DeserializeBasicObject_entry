using System;
using System.Globalization;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Groups;

internal static class FederatedDirectoryExtensions
{
	internal static User FindUser(this DirectorySession session, SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentException(null, "user");
		}
		return session.FindUser(user.LoginName);
	}

	internal static User FindUser(this DirectorySession session, string userQuery)
	{
		if (userQuery == null)
		{
			throw new ArgumentException(null, "userQuery");
		}
		User val = null;
		Guid guid = Guid.Empty;
		try
		{
			using (new SPMonitoredScope("Calling DirectorySession.GetUserId", TraceSeverity.Medium))
			{
				guid = session.GetUserId(DirectoryObject.BuiltInSchema.Properties.PrincipalName, (object)userQuery);
			}
			if (guid == Guid.Empty)
			{
				ULS.SendTraceTag(6169800u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Federated Directory User not found for supplied PrincipalName. PrincipalName: '{0}'", userQuery);
				return null;
			}
			using (new SPMonitoredScope("Calling DirectorySession.GetUser", TraceSeverity.Medium))
			{
				val = session.GetUser(guid, FederatedDirectoryUtilities.GetUserRequestSchema());
			}
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetUser. User ID: '{0}'. Query string: '{1}'. Exception: '{2}'", new object[3]
			{
				guid,
				userQuery,
				ex.ToString()
			});
			if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex))
			{
				ULS.SendMappedEventTag(6169801u, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, FederatedDirectoryUtilities.AppendCorrelationId(text));
			}
			else
			{
				ULS.SendTraceTag(6169802u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text);
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(6169803u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Medium, "Federated Directory User not found for supplied query. Query string: '{0}'", userQuery);
		}
		return val;
	}

	internal static Group FindGroup(this DirectorySession session, string groupQuery)
	{
		Guid result = Guid.Empty;
		if (Guid.TryParse(groupQuery, out result))
		{
			ULS.SendTraceTag(6169804u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Group query is a Guid. Attempting lookup by Group ID. Group query string: '{0}'", groupQuery);
			Group groupById = session.GetGroupById(result);
			if (groupById != null)
			{
				ULS.SendTraceTag(6169805u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Found group by ID. Group query string: '{0}'", groupQuery);
				return groupById;
			}
		}
		Guid guid = Guid.Empty;
		string[] array = new string[2]
		{
			DirectoryObject.BuiltInSchema.Properties.DisplayName,
			DirectoryObject.BuiltInSchema.Properties.Alias
		};
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				using (new SPMonitoredScope("Calling DirectorySession.GetGroupId", TraceSeverity.Medium))
				{
					guid = session.GetGroupId(text, (object)groupQuery);
				}
				if (guid == Guid.Empty)
				{
					ULS.SendTraceTag(6169806u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "No Group ID found by property lookup. Property name: '{0}'. Group query string: '{1}'", text, groupQuery);
					continue;
				}
			}
			catch (NotImplementedException)
			{
				ULS.SendTraceTag(6169807u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Lookup by property not implemented. Property name: '{0}'. Group query string: '{1}' ", text, groupQuery);
				continue;
			}
			catch (NotSupportedException)
			{
				ULS.SendTraceTag(6169808u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Lookup by property not supported. Property name: '{0}'. Group query string: '{1}' ", text, groupQuery);
				continue;
			}
			catch (Exception ex3)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetGroup. Property name: '{0}'. Group query string: '{1}'. Exception: {2}", new object[3]
				{
					text,
					groupQuery,
					ex3.ToString()
				});
				if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex3))
				{
					ULS.SendMappedEventTag(6169809u, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, FederatedDirectoryUtilities.AppendCorrelationId(text2));
				}
				else
				{
					ULS.SendTraceTag(6169810u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text2);
				}
				continue;
			}
			ULS.SendTraceTag(6169811u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Found a Group ID by property lookup. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", text, groupQuery, guid);
			Group groupById2 = session.GetGroupById(guid);
			if (groupById2 == null)
			{
				ULS.SendTraceTag(6169812u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "Got a Group ID by property lookup, but DirectorySession.GetGroup returned null. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", text, groupQuery, guid);
			}
			else
			{
				ULS.SendTraceTag(6169813u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Got a Group object by property lookup. Property name: '{0}'. Group query string: '{1}' Group ID: '{2}'", text, groupQuery, guid);
			}
			return groupById2;
		}
		ULS.SendTraceTag(6169814u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "No Group found by property lookup. Group query string: '{0}'", groupQuery);
		return null;
	}

	private static Group GetGroupById(this DirectorySession session, Guid groupId)
	{
		Group val = null;
		try
		{
			using (new SPMonitoredScope("Calling DirectorySession.GetGroup", TraceSeverity.Medium))
			{
				val = session.GetGroup(groupId, FederatedDirectoryUtilities.GetGroupRequestSchema());
			}
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Federated directory failed in DirectorySession.GetGroup. GroupId: '{0}'. Exception: '{1}'", new object[2]
			{
				groupId,
				ex.ToString()
			});
			if (FederatedDirectoryUtilities.ErrorHandling.ShouldExceptionCauseEvent(ex))
			{
				ULS.SendMappedEventTag(6169827u, ULSEvent.eventAuthentication_FederatedDirectoryOperationFailed, FederatedDirectoryUtilities.AppendCorrelationId(text));
			}
			else
			{
				ULS.SendTraceTag(6169856u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Monitorable, text);
			}
		}
		if (val == null)
		{
			ULS.SendTraceTag(6169857u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Unexpected, "DirectorySession.GetGroup returned null. Group ID: '{0}'.", groupId);
		}
		else
		{
			ULS.SendTraceTag(6169858u, ULSCat.msoulscat_WSS_SPFederatedDirectory, ULSTraceLevel.Verbose, "Got a Group object by ID. Group ID: '{0}'", groupId);
		}
		return val;
	}
}
