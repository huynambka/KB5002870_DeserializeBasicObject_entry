using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal abstract class MetadataObject : IMetadataObject, IMetadataStruct
{
	internal const int NameFieldMaxLength = 250;

	internal const string IdFieldName = "id";

	internal const string NameFieldName = "name";

	internal const string IsCachedFieldName = "isCached";

	internal const string MetadataCatalogFieldName = "databaseBackedMetadataCatalog";

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint id;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string name;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isCached;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog;

	private object syncRoot;

	private INamedPropertyDictionary properties;

	private uint propertyCacheInvalidationStamp;

	private ILocalizedNameDictionary localizedNameLcidDictionary;

	protected MaterializerFactory MaterializerFactory => databaseBackedMetadataCatalog.MaterializerFactory;

	internal DatabaseBackedMetadataCatalog MetadataCatalog => databaseBackedMetadataCatalog;

	public long Id => id;

	public string Name => name;

	public bool IsCached => isCached;

	internal MetadataObject(DatabaseBackedMetadataCatalog metadataCatalog)
	{
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		Initialize();
		databaseBackedMetadataCatalog = metadataCatalog;
	}

	public virtual INamedPropertyDictionary GetProperties()
	{
		IPropertyMaterializer propertyMaterializer = MaterializerFactory.CreatePropertyMaterializer();
		if (properties == null || propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
		{
			lock (syncRoot)
			{
				if (properties == null || propertyCacheInvalidationStamp != propertyMaterializer.RelationshipCacheInvalidationStamp)
				{
					properties = (INamedPropertyDictionary)(object)propertyMaterializer.GetPropertiesForObject((uint)Id);
					propertyCacheInvalidationStamp = propertyMaterializer.RelationshipCacheInvalidationStamp;
				}
			}
		}
		return properties;
	}

	public virtual string GetDefaultDisplayName()
	{
		ILocalizedNameDictionary localizedNames = GetLocalizedNames();
		if (((IReadOnlyDictionary<int, string>)(object)localizedNames).ContainsKey(0))
		{
			return ((IReadOnlyDictionary<int, string>)(object)localizedNames)[0];
		}
		return Name;
	}

	public virtual bool ContainsLocalizedDisplayName()
	{
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
		}
		ILocalizedNameDictionary localizedNames = GetLocalizedNames();
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		return ((IReadOnlyDictionary<int, string>)(object)localizedNames).ContainsKey(lCID);
	}

	public virtual string GetLocalizedDisplayName()
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
		}
		ILocalizedNameDictionary localizedNames = GetLocalizedNames();
		string text = null;
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		if (((IReadOnlyDictionary<int, string>)(object)localizedNames).ContainsKey(lCID))
		{
			return ((IReadOnlyDictionary<int, string>)(object)localizedNames)[Thread.CurrentThread.CurrentUICulture.LCID];
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_MetadataObject_cs0"), new object[3] { Name, Id, lCID }), (IMetadataObject)(object)this, "LocalizedNames", ExceptionHelper.Instance);
	}

	public virtual ILocalizedNameDictionary GetLocalizedNames()
	{
		ILocalizedNameMaterializer localizedNameMaterializer = MaterializerFactory.CreateLocalizedNameMaterializer();
		if (localizedNameLcidDictionary == null)
		{
			lock (syncRoot)
			{
				if (localizedNameLcidDictionary == null)
				{
					localizedNameLcidDictionary = localizedNameMaterializer.GetLocalizedNamesForObject((uint)Id);
				}
			}
		}
		return localizedNameLcidDictionary;
	}

	protected void Initialize()
	{
		id = 0u;
		name = "";
		isCached = true;
		syncRoot = new object();
		properties = null;
		propertyCacheInvalidationStamp = 2147483647u;
		localizedNameLcidDictionary = null;
	}
}
