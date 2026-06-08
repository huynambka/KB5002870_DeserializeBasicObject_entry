using System;
using System.Collections.Concurrent;
using System.Web;
using Microsoft.SharePoint;

namespace Microsoft.FileServices.StsomWrappers;

internal class SPUserWrapper : ISPUserWrapper
{
	private class SPUserWrapperCache
	{
		private const string SPUserWrapperCacheKeyName = "SPUserWrapperCacheKeyName";

		private readonly ConcurrentDictionary<Tuple<Guid, int>, SPUserWrapper> idToUser = new ConcurrentDictionary<Tuple<Guid, int>, SPUserWrapper>();

		private readonly ConcurrentDictionary<Tuple<Guid, string>, SPUserWrapper> loginNameToUser = new ConcurrentDictionary<Tuple<Guid, string>, SPUserWrapper>();

		public static SPUserWrapperCache Instance
		{
			get
			{
				object obj = HttpContext.Current.Items["SPUserWrapperCacheKeyName"];
				if (obj == null)
				{
					obj = new SPUserWrapperCache();
					HttpContext.Current.Items["SPUserWrapperCacheKeyName"] = obj;
				}
				return (SPUserWrapperCache)obj;
			}
		}

		public void EnsureCached(SPUser user, SPUserWrapper userWrapper)
		{
			idToUser.TryAdd(new Tuple<Guid, int>(user.SiteId, ((SPMember)user).ID), userWrapper);
			loginNameToUser.TryAdd(new Tuple<Guid, string>(user.SiteId, ((SPPrincipal)user).LoginName), userWrapper);
		}

		public SPUserWrapper Get(SPWeb web, int userId)
		{
			if (!idToUser.TryGetValue(new Tuple<Guid, int>(web.Site.ID, userId), out var value))
			{
				SPUser byIDNoThrow = web.SiteUsers.GetByIDNoThrow(userId);
				if (byIDNoThrow != null)
				{
					value = new SPUserWrapper(byIDNoThrow);
				}
				idToUser.TryAdd(new Tuple<Guid, int>(byIDNoThrow.SiteId, ((SPMember)byIDNoThrow).ID), value);
				loginNameToUser.TryAdd(new Tuple<Guid, string>(byIDNoThrow.SiteId, ((SPPrincipal)byIDNoThrow).LoginName), value);
			}
			return value;
		}

		public SPUserWrapper Get(SPWeb web, string loginName)
		{
			SPUserWrapper value = null;
			if (!loginNameToUser.TryGetValue(new Tuple<Guid, string>(web.Site.ID, loginName), out value))
			{
				SPUser byLoginNoThrow = web.SiteUsers.GetByLoginNoThrow(loginName);
				if (byLoginNoThrow != null)
				{
					value = new SPUserWrapper(byLoginNoThrow);
				}
				idToUser.TryAdd(new Tuple<Guid, int>(byLoginNoThrow.SiteId, ((SPMember)byLoginNoThrow).ID), value);
				loginNameToUser.TryAdd(new Tuple<Guid, string>(byLoginNoThrow.SiteId, ((SPPrincipal)byLoginNoThrow).LoginName), value);
			}
			return value;
		}

		public SPUserWrapper Get(SPUser user)
		{
			SPUserWrapper value = null;
			if (!idToUser.TryGetValue(new Tuple<Guid, int>(user.SiteId, ((SPMember)user).ID), out value))
			{
				value = new SPUserWrapper(user);
				idToUser.TryAdd(new Tuple<Guid, int>(user.SiteId, ((SPMember)user).ID), value);
				loginNameToUser.TryAdd(new Tuple<Guid, string>(user.SiteId, ((SPPrincipal)user).LoginName), value);
			}
			return value;
		}
	}

	public string DirectoryObjectId { get; private set; }

	public string Email { get; private set; }

	public string Id
	{
		get
		{
			if (!SPEnvironment.IsSpo)
			{
				return LoginName;
			}
			return DirectoryObjectId;
		}
	}

	public bool IsDomainGroup { get; private set; }

	public string LoginName { get; private set; }

	public string Name { get; private set; }

	public SPUserWrapper(SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		DirectoryObjectId = FileServiceHelper.GetDirectoryId(user);
		Email = user.EmailWithFallback;
		IsDomainGroup = user.IsDomainGroup;
		LoginName = ((SPPrincipal)user).LoginName;
		Name = ((SPPrincipal)user).Name;
	}

	public static void EnsureCached(SPUser user, SPUserWrapper userWrapper)
	{
		SPUserWrapperCache.Instance.EnsureCached(user, userWrapper);
	}

	public static SPUserWrapper Get(SPWeb web, int userId)
	{
		return SPUserWrapperCache.Instance.Get(web, userId);
	}

	public static SPUserWrapper Get(SPWeb web, string loginName)
	{
		return SPUserWrapperCache.Instance.Get(web, loginName);
	}

	public static SPUserWrapper Get(SPUser user)
	{
		return SPUserWrapperCache.Instance.Get(user);
	}
}
