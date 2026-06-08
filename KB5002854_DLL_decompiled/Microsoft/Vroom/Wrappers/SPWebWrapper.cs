using System;
using System.IO;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.OneDrive.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Vroom.Application.Logging;
using Microsoft.Vroom.Exceptions;
using Microsoft.Vroom.Extensions;
using Microsoft.Vroom.Helpers;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPWeb))]
internal class SPWebWrapper : SPWrapperBase<SPWeb>, ISPWeb, IDisposable
{
	private readonly ISelma selma;

	private readonly IVroomULS vroomULS;

	private readonly IFeatureHelper featureHelper;

	private static readonly Guid UseDynamicNameForUserWrapper = new Guid("E51AA1CB-6F7F-4477-9FB0-194CAE47FE8F");

	public bool AllowUnsafeUpdates
	{
		get
		{
			return Get<bool>(null, "AllowUnsafeUpdates");
		}
		set
		{
			Set(value, null, "AllowUnsafeUpdates");
		}
	}

	public DateTimeOffset? Created => Get((SPWeb web) => EnsureUtc(web.Created), "Created");

	public string Description => Get<string>(null, "Description");

	public Guid Id => Get((SPWeb web) => web.ID, "Id");

	public bool IncludeStorageMetrics
	{
		get
		{
			return Get<bool>(null, "IncludeStorageMetrics");
		}
		set
		{
			Set(value, null, "IncludeStorageMetrics");
		}
	}

	public bool IsPoundPercentLegalInStorePath => Get<bool>(null, "IsPoundPercentLegalInStorePath");

	public ISPListCollection Lists
	{
		get
		{
			ISPListCollection wrapper = GetWrapper<ISPListCollection, SPListCollection>(null, null, "Lists");
			wrapper.Web = this;
			return wrapper;
		}
	}

	public DateTimeOffset? Modified => GetExpensive((SPWeb web) => EnsureUtc(web.LastItemModifiedDate), 1, "Modified");

	public string Name => GetExpensive(delegate(SPWeb web)
	{
		string text = web.Name;
		if (string.IsNullOrEmpty(text))
		{
			text = web.ServerRelativeUrl;
		}
		int num = text.LastIndexOf('/');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		return text;
	}, 1, "Name");

	public ISPResourcePath Path => GetWrapper<ISPResourcePath, SPResourcePath>(null, null, "Path");

	public ISPSite Site
	{
		get
		{
			return GetWrapper<ISPSite, SPSite>(null, null, "Site");
		}
		set
		{
			SetWrapper<ISPSite, SPSite>(value, null, null, "Site");
		}
	}

	public string Title => Get<string>(null, "Title");

	[Obsolete("Use Path instead")]
	public string Url => Get<string>(null, "Url");

	public int WebTemplateId => Get<int>(null, "WebTemplateId");

	public SPWebWrapper(SPWeb underlying, ISelma selma, IVroomULS vroomULS, IFeatureHelper featureHelper)
		: base(underlying, selma)
	{
		ObjectExtensions.ThrowIfArgumentNull((object)selma, "selma");
		ObjectExtensions.ThrowIfArgumentNull((object)vroomULS, "vroomULS");
		ObjectExtensions.ThrowIfArgumentNull((object)featureHelper, "featureHelper");
		this.selma = selma;
		this.vroomULS = vroomULS;
		this.featureHelper = featureHelper;
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
	}

	protected virtual void Dispose(bool isDisposing)
	{
		base.Underlying.Dispose();
	}

	public ISPList GetDefaultDocumentLibrary()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		ISPList wrapperExpensive = GetWrapperExpensive<ISPList, SPList>((SPWeb web) => web.DefaultDocumentLibrary(), null, 6, "GetDefaultDocumentLibrary");
		if (wrapperExpensive == null)
		{
			throw FluentExtensions.ExposeMessageToPublic<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, "The document library could not be found")).ID<ItemNotFoundVroomException>(TaggingUtilities.ReserveTag(36444189u));
		}
		wrapperExpensive.Web = this;
		return wrapperExpensive;
	}

	public ISPFile GetFile(string serverRelativeUrl)
	{
		SPFile file = base.Underlying.GetFileByUrl(serverRelativeUrl);
		return selma.Get<ISPFile>((object)new
		{
			underlying = Selma.F<SPFile>((Func<SPFile>)(() => file))
		});
	}

	public ISPFile GetFile(Guid id)
	{
		SPFile file = base.Underlying.GetFile(id);
		return selma.Get<ISPFile>((object)new
		{
			underlying = Selma.F<SPFile>((Func<SPFile>)(() => file))
		});
	}

	public ISPFileOrFolder GetFileOrFolder(string serverRelativeUrl)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		object fileOrFolderObject;
		try
		{
			fileOrFolderObject = base.Underlying.GetFileOrFolderObject(SPResourcePath.FromDecodedUrl(serverRelativeUrl));
		}
		catch (FileNotFoundException ex)
		{
			throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (Exception)ex, (string)null), TaggingUtilities.ReserveTag(36794643u));
		}
		SPFile file = (SPFile)((fileOrFolderObject is SPFile) ? fileOrFolderObject : null);
		if (file != null)
		{
			return selma.Get<ISPFile>((object)new
			{
				underlying = Selma.F<SPFile>((Func<SPFile>)(() => file))
			});
		}
		SPFolder folder = (SPFolder)((fileOrFolderObject is SPFolder) ? fileOrFolderObject : null);
		if (folder != null)
		{
			return selma.Get<ISPFolder>((object)new
			{
				underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => folder))
			});
		}
		throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36794644u));
	}

	public ISPFolder GetFolder(SPResourcePath serverRelativePath)
	{
		SPFolder folder = base.Underlying.GetFolder(serverRelativePath);
		return selma.Get<ISPFolder>((object)new
		{
			underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => folder))
		});
	}

	public ISPFolder GetFolder(Guid id)
	{
		SPFolder folder = base.Underlying.GetFolder(id);
		return selma.Get<ISPFolder>((object)new
		{
			underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => folder))
		});
	}

	public string GetFullUrlFromUrl(string url)
	{
		return base.Underlying.GetFullUrlFromUrl(url).OriginalString;
	}

	public ISPListItem GetListItem(Guid id)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		try
		{
			ISPFile file = GetFile(id);
			if (file != null)
			{
				try
				{
					return selma.Get<ISPListItem>((object)new
					{
						underlying = Selma.F<SPListItem>((Func<SPListItem>)(() => base.Underlying.GetItem(SPWrapperBase<SPResourcePath>.Unwrap(file.ServerRelativePath), true, false, true, new string[0])))
					});
				}
				catch (SPException)
				{
					if (file.ServerRelativePath == null)
					{
						throw;
					}
					return new RootFolderListItem(selma.Get<ISPFolder>((object)new
					{
						underlying = Selma.F<SPFolder>((Func<SPFolder>)(() => new SPFolder(base.Underlying, SPWrapperBase<SPResourcePath>.Unwrap(file.ServerRelativePath), true, id)))
					}), featureHelper);
				}
			}
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		throw ExceptionExtensions.ID<ItemNotFoundVroomException>(new ItemNotFoundVroomException((ErrorType)0, (string)null), TaggingUtilities.ReserveTag(36227023u));
	}

	public ISPListCollection GetListsOfType(SPBaseType baseType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ISPListCollection iSPListCollection = selma.Get<ISPListCollection>((object)new
		{
			underlying = Selma.F<SPListCollection>((Func<SPListCollection>)(() => base.Underlying.GetListsOfType(baseType)))
		});
		iSPListCollection.Web = this;
		return iSPListCollection;
	}

	public string GetServerRelativeUrlFromUniqueId(Guid id)
	{
		return base.Underlying.GetServerRelativeUrlFromUniqueId(id);
	}

	public ISPUser GetUserFromLoginName(string loginName)
	{
		return GetUserFromCacheOrResolve(string.Concat(Id, ".", loginName), () => base.Underlying.SiteUsers.GetByLoginNoThrow(loginName));
	}

	public ISPUser GetUserFromLookupFieldValue(string fieldValue)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		if (string.IsNullOrEmpty(fieldValue))
		{
			return null;
		}
		SPFieldUserValue val = new SPFieldUserValue(base.Underlying, fieldValue);
		return GetUserFromLookupId(((SPFieldLookupValue)val).LookupId);
	}

	public ISPUser GetUserFromLookupId(int lookupId)
	{
		return GetUserFromCacheOrResolve(string.Concat(Id, ".", lookupId), () => base.Underlying.SiteUsers.GetByIDNoThrow(lookupId));
	}

	private static DateTime EnsureUtc(DateTime dateTime)
	{
		return dateTime.Kind switch
		{
			DateTimeKind.Utc => dateTime, 
			DateTimeKind.Unspecified => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc), 
			_ => dateTime.ToUniversalTime(), 
		};
	}

	private ISPUser GetUserFromCacheOrResolve(string lookupIdOrLoginNameKey, Func<SPUser> resolve)
	{
		if (!featureHelper.IsKilled(UseDynamicNameForUserWrapper, "03/15/2018", "UseDynamicNameForUserWrapper"))
		{
			bool needToCache = false;
			ISPUser iSPUser = null;
			try
			{
				iSPUser = selma.Get<ISPUser>(lookupIdOrLoginNameKey, (object)new
				{
					underlying = Selma.F<SPUser>((Func<SPUser>)delegate
					{
						needToCache = true;
						return resolve();
					})
				});
			}
			catch (Exception ex)
			{
				vroomULS.SendTraceTag($"Failed to resolve user with key '{lookupIdOrLoginNameKey}' to an ISPUser (Exception = {ex.GetType().Name})\r\n{ex.Message}").ID(TaggingUtilities.ReserveTag(36751509u));
			}
			if (needToCache && iSPUser != null)
			{
				selma.Silent.Set<ISPUser>(iSPUser, string.Concat(Id, ".", iSPUser.Id));
				selma.Silent.Set<ISPUser>(iSPUser, string.Concat(Id, ".", iSPUser.LoginName));
			}
			return iSPUser;
		}
		ISPUser iSPUser2 = selma.Silent.Get<ISPUser>(lookupIdOrLoginNameKey);
		if (iSPUser2 != null)
		{
			return iSPUser2;
		}
		try
		{
			SPUser underlying = resolve();
			ISPUser iSPUser3 = selma.Get<ISPUser>((object)new { underlying });
			selma.Set<ISPUser>(iSPUser3, string.Concat(Id, ".", iSPUser3.Id));
			selma.Set<ISPUser>(iSPUser3, string.Concat(Id, ".", iSPUser3.LoginName));
			return iSPUser3;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(35394018u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to resolve user with key '{0}' to an ISPUser (Exception = {1})\r\n{2}", new object[3]
			{
				lookupIdOrLoginNameKey,
				ex2.GetType().Name,
				ex2.Message
			});
			return null;
		}
	}
}
