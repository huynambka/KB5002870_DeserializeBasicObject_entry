using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class MetadataObject
{
	private PropertyCollection propertyCollection;

	private LocalizedNameCollection localizedNameCollection;

	private uint id;

	private string name;

	private bool isCached;

	private int version;

	private AdministrationMetadataCatalog metadataCatalog;

	public uint Id => id;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "value");
			}
			name = value;
		}
	}

	public string DefaultDisplayName
	{
		get
		{
			foreach (LocalizedName item in localizedNameCollection)
			{
				if (item.Lcid == 0)
				{
					return item.Value;
				}
			}
			return Name;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "value");
			}
			localizedNameCollection.Add(0u, value);
		}
	}

	public string LocalizedDisplayName
	{
		get
		{
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
			}
			uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
			foreach (LocalizedName item in localizedNameCollection)
			{
				if (item.Lcid == num)
				{
					return item.Value;
				}
			}
			throw new InvalidMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_LocNameMissing"), new object[3] { num, Name, Id }));
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length == 0)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectName"), new object[1] { "MetadataObject" }), "value");
			}
			if (value.Length > 255)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Admin_BadMetadataObjectNameLength"), new object[1] { "MetadataObject" }), "value");
			}
			if (Thread.CurrentThread.CurrentUICulture == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObject_CannotDetermineCurrentUICulture")));
			}
			uint lcid = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
			localizedNameCollection.Add(lcid, value);
		}
	}

	public LocalizedNameCollection LocalizedDisplayNames => localizedNameCollection;

	public bool IsCached
	{
		get
		{
			return isCached;
		}
		set
		{
			isCached = value;
		}
	}

	internal int ObjectVersion => version;

	internal virtual AdministrationMetadataCatalog MetadataCatalog => metadataCatalog;

	public PropertyCollection Properties => propertyCollection;

	protected MetadataObject(uint id, string name, bool isCached, int version, AdministrationMetadataCatalog metadataCatalog)
	{
		this.id = id;
		if (this.id == 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
		this.version = version;
		Name = name;
		IsCached = isCached;
		this.metadataCatalog = metadataCatalog;
		propertyCollection = new PropertyCollection(this);
		localizedNameCollection = new LocalizedNameCollection(this);
	}

	public bool ContainsLocalizedDisplayName()
	{
		uint num = Convert.ToUInt32(Thread.CurrentThread.CurrentUICulture.LCID);
		foreach (LocalizedName item in localizedNameCollection)
		{
			if (item.Lcid == num)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void Read()
	{
	}

	public virtual void Update()
	{
		MetadataObjectStruct metadataObjectStruct = CreateStruct();
		metadataObjectStruct = MetadataCatalog.ServiceApplicationProxy.Update(metadataObjectStruct);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		ReadCommon(metadataObjectStruct);
	}

	public virtual void Delete()
	{
		MetadataCatalog.ServiceApplicationProxy.Delete(CreateStruct());
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
	}

	protected virtual void ReadCommon(MetadataObjectStruct metadataObjectStruct)
	{
		if (metadataObjectStruct == null)
		{
			throw new ArgumentNullException("metadataObjectStruct");
		}
		Name = metadataObjectStruct.Name;
		IsCached = metadataObjectStruct.IsCached;
		version = metadataObjectStruct.ObjectVersion;
	}

	public virtual string WriteXml(PackageContents packageContents)
	{
		return WriteXml(packageContents, null);
	}

	public virtual string WriteXml(PackageContents packageContents, string settingId)
	{
		return MetadataCatalog.ServiceApplicationProxy.WriteXml(CreateStruct(), packageContents, settingId);
	}

	public string WriteSlicedXml(PackageContents contents)
	{
		return MetadataCatalog.ServiceApplicationProxy.WriteSlicedXml(CreateStruct(), contents);
	}

	internal abstract MetadataObjectStruct CreateStruct();
}
