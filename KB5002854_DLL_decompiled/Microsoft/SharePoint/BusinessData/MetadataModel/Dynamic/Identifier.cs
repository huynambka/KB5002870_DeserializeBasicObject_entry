using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class Identifier : MetadataObject, IIdentifier, IMetadataObject, IMetadataStruct, IIdentifierReference
{
	private Type identifierType;

	private byte ordinalNumber;

	private Entity entity;

	public Type IdentifierType => identifierType;

	public byte OrdinalNumber => ordinalNumber;

	IEntityReference IIdentifierReference.Entity => (IEntityReference)(object)entity;

	string IIdentifierReference.Name => base.Name;

	internal Identifier(string name, IDynamicMetadataProvider provider, string typeName, Entity entity)
		: base(name, provider)
	{
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (typeName == null)
		{
			throw new ArgumentNullException("identifierType");
		}
		try
		{
			identifierType = Type.GetType(typeName, throwOnError: false);
			if (!(identifierType == typeof(short)) && !(identifierType == typeof(int)) && !(identifierType == typeof(long)) && !(identifierType == typeof(ushort)) && !(identifierType == typeof(uint)) && !(identifierType == typeof(ulong)) && !(identifierType == typeof(string)) && !(identifierType == typeof(DateTime)) && !(identifierType == typeof(float)) && !(identifierType == typeof(double)) && !(identifierType == typeof(decimal)) && !(identifierType == typeof(char)) && !(identifierType == typeof(byte)) && !(identifierType == typeof(sbyte)) && !(identifierType == typeof(Guid)) && !(identifierType == typeof(TimeSpan)) && !(identifierType == typeof(bool)))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[1] { typeName }), "typeName");
			}
		}
		catch (TypeLoadException innerException)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeLoad"), "typeName", innerException);
		}
		catch (FileNotFoundException innerException2)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileNotFound"), "typeName", innerException2);
		}
		catch (FileLoadException innerException3)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileLoad"), "typeName", innerException3);
		}
		this.entity = entity;
		ordinalNumber = Convert.ToByte(this.entity.GetIdentifierCount());
	}

	public IEntity GetEntity()
	{
		return (IEntity)(object)entity;
	}

	internal static Identifier ReadXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) != PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_ReadXml_NeedsModel"), "packageContents");
		}
		return IdentifierParser.ReadXml(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string typeName)
		{
			Identifier identifier = new Identifier(name, null, typeName, entity);
			identifier.SetDefaultDisplayName((displayName != null) ? displayName : name);
			return identifier;
		}, delegate(Identifier identifier)
		{
			identifier.ReadResources(xmlReader, parseContext, packageContents);
		});
	}

	internal static Identifier MergeXml(XmlReader xmlReader, ParseContext parseContext, Entity entity, PackageContents packageContents, IMetadataCatalog metadataCatalog)
	{
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		if (entity == null)
		{
			throw new ArgumentNullException("entity");
		}
		if (parseContext == null)
		{
			throw new ArgumentNullException("parseContext");
		}
		if (metadataCatalog == null)
		{
			throw new ArgumentNullException("metadataCatalog");
		}
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_MergeXml_CannotHaveModel"), "packageContents");
		}
		return IdentifierParser.MergeXml(xmlReader, parseContext, packageContents, delegate(string name)
		{
			foreach (IIdentifier item in (IEnumerable<IIdentifier>)entity.GetIdentifiers())
			{
				if (((IMetadataStruct)item).Name.Equals(name))
				{
					return (Identifier)(object)item;
				}
			}
			return (Identifier)null;
		}, delegate(Identifier identifier)
		{
			identifier.ReadResources(xmlReader, parseContext, packageContents);
		});
	}
}
