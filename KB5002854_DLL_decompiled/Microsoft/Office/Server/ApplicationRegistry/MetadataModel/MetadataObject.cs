using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class MetadataObject
{
	internal const int NameFieldMaxLength = 250;

	internal const string IdFieldName = "id";

	internal const string NameFieldName = "name";

	internal const string IsCachedFieldName = "isCached";

	private static IPropertyMaterializer propertyMaterializer = MaterializerFactory.CreatePropertyMaterializer();

	private static ILocalizedNameMaterializer localizedNameMaterializer = MaterializerFactory.CreateLocalizedNameMaterializer();

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private uint id;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private string name;

	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private bool isCached;

	private object syncRoot;

	private NamedPropertyDictionary properties;

	private uint propertyCacheInvalidationStamp;

	private IDictionary localizedNameLcidDictionary;

	public uint Id => id;

	public string Name => name;

	public bool IsCached => isCached;

	internal MetadataObject()
	{
		Initialize();
	}

	public virtual NamedPropertyDictionary GetProperties()
	{
		if (properties == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
		{
			lock (syncRoot)
			{
				if (properties == null || propertyCacheInvalidationStamp != propertyMaterializer.CacheInvalidationStamp)
				{
					properties = propertyMaterializer.GetPropertiesForObject(Id);
					propertyCacheInvalidationStamp = propertyMaterializer.CacheInvalidationStamp;
				}
			}
		}
		return properties;
	}

	public virtual string GetDefaultDisplayName()
	{
		IDictionary localizedNames = GetLocalizedNames();
		if (localizedNames.Contains(0))
		{
			return (string)localizedNames[0];
		}
		return Name;
	}

	public virtual bool ContainsLocalizedDisplayName()
	{
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8721)));
		}
		IDictionary localizedNames = GetLocalizedNames();
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		return localizedNames.Contains(lCID);
	}

	public virtual string GetLocalizedDisplayName()
	{
		if (Thread.CurrentThread.CurrentUICulture == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8721)));
		}
		IDictionary localizedNames = GetLocalizedNames();
		string text = null;
		int lCID = Thread.CurrentThread.CurrentUICulture.LCID;
		if (localizedNames.Contains(lCID))
		{
			return (string)localizedNames[Thread.CurrentThread.CurrentUICulture.LCID];
		}
		throw new InvalidMetadataObjectException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8939), new object[2] { Id, lCID }), this, "LocalizedNames");
	}

	internal virtual IDictionary GetLocalizedNames()
	{
		if (localizedNameLcidDictionary == null)
		{
			lock (syncRoot)
			{
				if (localizedNameLcidDictionary == null)
				{
					localizedNameLcidDictionary = localizedNameMaterializer.GetLocalizedNamesForObject(Id);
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
