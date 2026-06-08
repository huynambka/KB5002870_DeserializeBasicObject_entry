using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.OData.Query;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Providers;

internal class UserProfileProvider : IUserProfileProvider
{
	private readonly ICamlFieldMapper camlFieldMapper;

	private readonly IDictionary<string, ICollection<ISPUser>> usersByLoginName = new Dictionary<string, ICollection<ISPUser>>();

	public UserProfileProvider(ICamlFieldMapper camlFieldMapper)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)camlFieldMapper, "camlFieldMapper");
		this.camlFieldMapper = camlFieldMapper;
	}

	public void RegisterForDirectoryIdResolution(ISPUser user)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)user, "user");
		if (!usersByLoginName.TryGetValue(user.LoginName, out var value))
		{
			value = new List<ISPUser>();
			usersByLoginName.Add(user.LoginName, value);
		}
		value.Add(user);
	}

	public void RegisterForDirectoryIdResolution(ISPList list, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)list, "list");
		if (list.Creator != null)
		{
			RegisterForDirectoryIdResolution(list.Creator);
		}
		if (list.Modifier != null)
		{
			RegisterForDirectoryIdResolution(list.Modifier);
		}
	}

	public void RegisterForDirectoryIdResolution(ISPListItem listItem, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)listItem, "listItem");
		ISet<string> requestedFieldNames = camlFieldMapper.GetRequestedFieldNames(queryOptions);
		if (requestedFieldNames.Contains("Author") && listItem.CreatedBy != null)
		{
			RegisterForDirectoryIdResolution(listItem.CreatedBy);
		}
		if (requestedFieldNames.Contains("Editor") && listItem.LastModifiedBy != null)
		{
			RegisterForDirectoryIdResolution(listItem.LastModifiedBy);
		}
	}

	public void RegisterForDirectoryIdResolution(ISPSite site, ODataQueryOptions queryOptions)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)site, "site");
		if (site.Owner != null)
		{
			RegisterForDirectoryIdResolution(site.Owner);
		}
	}

	public void ResolveDirectoryIds()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("[Vroom] UserProfileProvider.ResolveDirectoryIdsAsync");
		try
		{
			IDictionary<string, Guid?> dictionary = LookupUserDirectoryIds(usersByLoginName.Keys.ToList());
			foreach (string key in usersByLoginName.Keys)
			{
				string text;
				if (!dictionary.TryGetValue(key, out var value) || !value.HasValue)
				{
					text = null;
					ULS.SendTraceTag(24498451u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "[Vroom] User directory ID not found for user '{0}'.", new object[1] { key });
				}
				else if (value.Value == Guid.Empty)
				{
					text = null;
					ULS.SendTraceTag(24498452u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "[Vroom] User directory ID is empty for user '{0}'.", new object[1] { key });
				}
				else
				{
					text = value.Value.ToString();
					ULS.SendTraceTag(24498453u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)100, "[Vroom] User directory ID found for user '{0}': {1}.", new object[2] { key, text });
				}
				foreach (ISPUser item in usersByLoginName[key])
				{
					item.DirectoryObjectId = text;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static IDictionary<string, Guid?> LookupUserDirectoryIds(IList<string> loginNames)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		try
		{
			using (SPSecurity.CreateAppPrincipalSuppressionScope())
			{
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
				if (profileLoader == null)
				{
					ULS.SendTraceTag(24498454u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "[Vroom] Cannot get the profile loader!");
					throw ExceptionExtensions.ID<AssertionFailedVroomException>(new AssertionFailedVroomException((ErrorType)1, "[Vroom] Cannot get the profile loader!"), TaggingUtilities.ReserveTag(24498455u));
				}
				UserProfileManager userProfileManager = profileLoader.GetUserProfileManager();
				return userProfileManager.GetUserDirectoryIds(loginNames);
			}
		}
		catch (Exception ex)
		{
			if (SPUtility.FIsFatalException(ex))
			{
				ULS.SendTraceTag(24498456u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "[Vroom] UserProfileManager threw a fatal exception: {0}", new object[1] { ex.ToString() });
				throw;
			}
			ULS.SendTraceTag(24498457u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "[Vroom] UserProfileManager threw an exception: {0}", new object[1] { ex.ToString() });
			return new Dictionary<string, Guid?>(0);
		}
	}
}
