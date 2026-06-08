using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static
{
	// Token: 0x0200384A RID: 14410
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class Identifier : MetadataObject, IIdentifier, IMetadataObject, IMetadataStruct
	{
		// Token: 0x060213DA RID: 136154 RVA: 0x00B87334 File Offset: 0x00B85534
		internal Identifier(DatabaseBackedMetadataCatalog metadataCatalog)
			: base(metadataCatalog)
		{
			this.Initialize();
		}

		// Token: 0x060213DB RID: 136155 RVA: 0x00B87350 File Offset: 0x00B85550
		internal static Identifier GetById(uint metadataObjectId, MaterializerFactory materializerFactory)
		{
			return (Identifier)materializerFactory.CreateIdentifierMaterializer().GetById(metadataObjectId);
		}

		// Token: 0x1700A826 RID: 43046
		// (get) Token: 0x060213DC RID: 136156 RVA: 0x00B87370 File Offset: 0x00B85570
		public Type IdentifierType
		{
			get
			{
				return this.identifierType;
			}
		}

		// Token: 0x1700A827 RID: 43047
		// (get) Token: 0x060213DD RID: 136157 RVA: 0x00B87378 File Offset: 0x00B85578
		public byte OrdinalNumber
		{
			get
			{
				return this.ordinalNumber;
			}
		}

		// Token: 0x060213DE RID: 136158 RVA: 0x00B87380 File Offset: 0x00B85580
		public IEntity GetEntity()
		{
			IEntityMaterializer entityMaterializer = base.MaterializerFactory.CreateEntityMaterializer();
			if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
			{
				lock (this.syncRoot1)
				{
					if (this.entityObjectCacheInvalidationStamp != entityMaterializer.ObjectCacheInvalidationStamp)
					{
						this.entity = (Entity)entityMaterializer.GetById(Convert.ToUInt32(this.entity.Id, CultureInfo.InvariantCulture));
						this.entityObjectCacheInvalidationStamp = entityMaterializer.ObjectCacheInvalidationStamp;
					}
				}
			}
			return this.entity;
		}

		// Token: 0x060213DF RID: 136159 RVA: 0x00B87420 File Offset: 0x00B85620
		protected new void Initialize()
		{
			this.entity = null;
			this.entityObjectCacheInvalidationStamp = uint.MaxValue;
			this.identifierType = null;
			this.ordinalNumber = 0;
		}

		// Token: 0x0401AF0E RID: 110350
		internal const string EntityFieldName = "entity";

		// Token: 0x0401AF0F RID: 110351
		internal const string IdentifierTypeFieldName = "identifierType";

		// Token: 0x0401AF10 RID: 110352
		internal const string OrdinalNumberFieldName = "ordinalNumber";

		// Token: 0x0401AF11 RID: 110353
		private object syncRoot1 = new object();

		// Token: 0x0401AF12 RID: 110354
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Type identifierType;

		// Token: 0x0401AF13 RID: 110355
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private byte ordinalNumber;

		// Token: 0x0401AF14 RID: 110356
		[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
		private Entity entity;

		// Token: 0x0401AF15 RID: 110357
		private uint entityObjectCacheInvalidationStamp;
	}
}
