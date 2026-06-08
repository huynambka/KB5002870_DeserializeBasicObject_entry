using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AdministrationMetadataCatalog : IndividuallySecurableMetadataObject
{
	private Guid partitionId;

	private BdcServiceApplicationProxy bdcServiceApplicationProxy;

	internal override AdministrationMetadataCatalog MetadataCatalog => this;

	internal Guid PartitionId => partitionId;

	internal BdcServiceApplicationProxy ServiceApplicationProxy => bdcServiceApplicationProxy;

	private AdministrationMetadataCatalog()
		: base(1u, "testonly", isCached: true, 0, null)
	{
	}

	internal AdministrationMetadataCatalog(uint applicationRegistryId, Guid partitionId, BdcServiceApplicationProxy proxy)
		: base(applicationRegistryId, "ApplicationRegistry", isCached: true, 0, null)
	{
		this.partitionId = partitionId;
		bdcServiceApplicationProxy = proxy;
	}

	public Entity GetEntity(string @namespace, string name)
	{
		return GetEntityVersion(@namespace, name, null);
	}

	public Entity GetEntityVersion(string @namespace, string name, Version version)
	{
		return GetEntityVersion(@namespace, name, version, throwIfNotFound: true);
	}

	internal Entity GetEntityVersion(string @namespace, string name, Version version, bool throwIfNotFound)
	{
		if (@namespace == null)
		{
			throw new ArgumentNullException("namespace");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		EntityCollection entityCollection = new EntityCollection(@namespace, name, version, this);
		IEnumerator<Entity> enumerator = entityCollection.GetEnumerator();
		if (enumerator.MoveNext())
		{
			return enumerator.Current;
		}
		if (throwIfNotFound)
		{
			ULS.SendTraceTag(2471644u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The requested Entity was not found. Entity Namespace = '{0}', Name = '{1}', Version = '{2}'.", new object[3]
			{
				@namespace,
				name,
				(version != null) ? version.ToString() : string.Empty
			}));
			throw new MetadataObjectNotFoundException(typeof(Entity), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityNotFoundError"), new object[3]
			{
				@namespace,
				name,
				(version != null) ? version.ToString() : string.Empty
			}));
		}
		return null;
	}

	public EntityCollection GetEntities(string wildcardedNamespace, string wildcardedName, bool activeOnly)
	{
		if (wildcardedNamespace == null)
		{
			throw new ArgumentNullException("wildcardedNamespace");
		}
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		return new EntityCollection(wildcardedNamespace, wildcardedName, activeOnly, MetadataCatalog);
	}

	public LobSystem GetLobSystem(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		LobSystemCollection lobSystemCollection = new LobSystemCollection(name, wildcardedSearch: false, this);
		IEnumerator<LobSystem> enumerator = lobSystemCollection.GetEnumerator();
		if (enumerator.MoveNext())
		{
			return enumerator.Current;
		}
		ULS.SendTraceTag(2471645u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "The LobSystem '{0}' was not found.", new object[1] { name }));
		throw new MetadataObjectNotFoundException(typeof(LobSystem), string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_LobSystemNotFoundError"), new object[1] { name }));
	}

	public LobSystemCollection GetLobSystems(string wildcardedName)
	{
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		return new LobSystemCollection(wildcardedName, wildcardedSearch: true, this);
	}

	public Model GetModel(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		return Model.CreateFrom(ServiceApplicationProxy.GetModelByName(name, MetadataCatalog.PartitionId), MetadataCatalog);
	}

	public ModelCollection GetModels(string wildcardedName)
	{
		if (wildcardedName == null)
		{
			throw new ArgumentNullException("wildcardedName");
		}
		return new ModelCollection(wildcardedName, MetadataCatalog);
	}

	public double GetImportProgress(Guid jobId)
	{
		return ServiceApplicationProxy.GetImportProgress(jobId, PartitionId);
	}

	public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents)
	{
		return ImportPackage(xml, out errors, packageContents, null);
	}

	public Model ImportPackage(Stream stream, out string[] errors, Encoding encoding, PackageContents packageContents)
	{
		return ImportPackage(stream, out errors, encoding, packageContents, null);
	}

	public Model ImportPackage(Stream stream, out string[] errors, Encoding encoding, PackageContents packageContents, string settingId)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		string xml = null;
		try
		{
			using StreamReader streamReader = new StreamReader(stream, encoding);
			xml = streamReader.ReadToEnd();
		}
		finally
		{
			stream.Close();
		}
		return ImportPackage(xml, out errors, packageContents, settingId);
	}

	public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents, string settingId)
	{
		return ImportPackage(xml, out errors, packageContents, settingId, updateModel: false, Guid.NewGuid());
	}

	public Model ImportPackage(string xml, out string[] errors, PackageContents packageContents, string settingId, bool updateModel, Guid jobId)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		Model result = Model.CreateFrom(MetadataCatalog.ServiceApplicationProxy.ImportPackage(xml, out errors, packageContents, (AdministrationMetadataCatalogStruct)CreateStruct(), settingId, updateModel, jobId), MetadataCatalog);
		MetadataCatalog.ServiceApplicationProxy.InvalidateCacheNow();
		return result;
	}

	public string ExportPackage(string modelName, PackageContents packageContents)
	{
		return ExportPackage(modelName, packageContents, null);
	}

	public string ExportPackage(string modelName, PackageContents packageContents, string settingId)
	{
		if (string.IsNullOrEmpty(modelName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ModelNameNull"), "modelName");
		}
		if ((packageContents & PackageContents.InlineProxies) == PackageContents.InlineProxies && (packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_NoInlineProxiesWithoutModel"), "packageContents");
		}
		ModelStruct modelByName = MetadataCatalog.ServiceApplicationProxy.GetModelByName(modelName, MetadataCatalog.PartitionId);
		return MetadataCatalog.ServiceApplicationProxy.ExportPackage(modelByName, packageContents, settingId);
	}

	public void ExportPackage(string modelName, Stream stream, Encoding encoding, PackageContents packageContents)
	{
		ExportPackage(modelName, stream, encoding, packageContents, null);
	}

	public void ExportPackage(string modelName, Stream stream, Encoding encoding, PackageContents packageContents, string settingId)
	{
		if (string.IsNullOrEmpty(modelName))
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_AppRegistry_ModelNameNull"), "modelName");
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		string value = ExportPackage(modelName, packageContents, settingId);
		StreamWriter streamWriter = new StreamWriter(stream, encoding);
		streamWriter.Write(value);
		streamWriter.Flush();
	}

	internal static AdministrationMetadataCatalog Create(Guid partitionId, BdcServiceApplicationProxy bdcServiceApplicationProxy)
	{
		MetadataObjectStruct metadataObjectStruct = bdcServiceApplicationProxy.Create(new AdministrationMetadataCatalogStruct(0u, partitionId.ToString(), isCached: true, 0, partitionId), null);
		return new AdministrationMetadataCatalog(metadataObjectStruct.Id, partitionId, bdcServiceApplicationProxy);
	}

	internal override MetadataObjectStruct CreateStruct()
	{
		return new AdministrationMetadataCatalogStruct(this);
	}

	public override string WriteXml(PackageContents contents)
	{
		throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_WriteXmlUnsupported"));
	}

	public override string WriteXml(PackageContents contents, string settingId)
	{
		throw new NotSupportedException(Resources.ResourceManager.GetString("ApplicationRegistry_WriteXmlUnsupported"));
	}
}
