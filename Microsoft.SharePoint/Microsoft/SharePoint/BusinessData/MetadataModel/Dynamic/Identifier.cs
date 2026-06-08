using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Dynamic
{
	// Token: 0x0200368D RID: 13965
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class Identifier : MetadataObject, IIdentifier, IMetadataObject, IMetadataStruct, IIdentifierReference
	{
		// Token: 0x06020607 RID: 132615 RVA: 0x00B35444 File Offset: 0x00B33644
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
				this.identifierType = Type.GetType(typeName, false);
				if (!(this.identifierType == typeof(short)) && !(this.identifierType == typeof(int)) && !(this.identifierType == typeof(long)) && !(this.identifierType == typeof(ushort)) && !(this.identifierType == typeof(uint)) && !(this.identifierType == typeof(ulong)) && !(this.identifierType == typeof(string)) && !(this.identifierType == typeof(DateTime)) && !(this.identifierType == typeof(float)) && !(this.identifierType == typeof(double)) && !(this.identifierType == typeof(decimal)) && !(this.identifierType == typeof(char)) && !(this.identifierType == typeof(byte)) && !(this.identifierType == typeof(sbyte)) && !(this.identifierType == typeof(Guid)) && !(this.identifierType == typeof(TimeSpan)) && !(this.identifierType == typeof(bool)))
				{
					throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_PrimitivesOnly"), new object[] { typeName }), "typeName");
				}
			}
			catch (TypeLoadException ex)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeLoad"), "typeName", ex);
			}
			catch (FileNotFoundException ex2)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileNotFound"), "typeName", ex2);
			}
			catch (FileLoadException ex3)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_Identifier_TypeFileLoad"), "typeName", ex3);
			}
			this.entity = entity;
			this.ordinalNumber = Convert.ToByte(this.entity.GetIdentifierCount());
		}

		// Token: 0x1700A5A0 RID: 42400
		// (get) Token: 0x06020608 RID: 132616 RVA: 0x00B35724 File Offset: 0x00B33924
		public Type IdentifierType
		{
			get
			{
				return this.identifierType;
			}
		}

		// Token: 0x1700A5A1 RID: 42401
		// (get) Token: 0x06020609 RID: 132617 RVA: 0x00B3572C File Offset: 0x00B3392C
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
		}

		// Token: 0x0602060A RID: 132618 RVA: 0x00B35734 File Offset: 0x00B33934
		public IEntity GetEntity()
		{
			return this.entity;
		}

		// Token: 0x0602060B RID: 132619 RVA: 0x00B3578C File Offset: 0x00B3398C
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
			return IdentifierParser.ReadXml<Identifier>(xmlReader, parseContext, packageContents, delegate(string name, string displayName, bool isCached, string typeName)
			{
				Identifier identifier2 = new Identifier(name, null, typeName, entity);
				identifier2.SetDefaultDisplayName((displayName != null) ? displayName : name);
				return identifier2;
			}, delegate(Identifier identifier)
			{
				identifier.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x0602060C RID: 132620 RVA: 0x00B358E4 File Offset: 0x00B33AE4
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
			return IdentifierParser.MergeXml<Identifier>(xmlReader, parseContext, packageContents, delegate(string name)
			{
				foreach (IIdentifier identifier2 in entity.GetIdentifiers())
				{
					if (identifier2.Name.Equals(name))
					{
						return (Identifier)identifier2;
					}
				}
				return null;
			}, delegate(Identifier identifier)
			{
				identifier.ReadResources(xmlReader, parseContext, packageContents);
			});
		}

		// Token: 0x1700A5A2 RID: 42402
		// (get) Token: 0x0602060D RID: 132621 RVA: 0x00B359AF File Offset: 0x00B33BAF
		IEntityReference IIdentifierReference.Entity
		{
			get
			{
				return this.entity;
			}
		}

		// Token: 0x1700A5A3 RID: 42403
		// (get) Token: 0x0602060E RID: 132622 RVA: 0x00B359B7 File Offset: 0x00B33BB7
		string IIdentifierReference.Name
		{
			get
			{
				return base.Name;
			}
		}

		// Token: 0x0401A891 RID: 108689
		private Type identifierType;

		// Token: 0x0401A892 RID: 108690
		private byte ordinalNumber;

		// Token: 0x0401A893 RID: 108691
		private Entity entity;
	}
}
