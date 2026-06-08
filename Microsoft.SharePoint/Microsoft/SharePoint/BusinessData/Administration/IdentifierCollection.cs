using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035D3 RID: 13779
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class IdentifierCollection : IEnumerable<Identifier>, IEnumerable
	{
		// Token: 0x0602009C RID: 131228 RVA: 0x00B1933C File Offset: 0x00B1753C
		internal IdentifierCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			this.entity = entity;
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.metadataCatalog = metadataCatalog;
		}

		// Token: 0x0602009D RID: 131229 RVA: 0x00B1937A File Offset: 0x00B1757A
		public IEnumerator<Identifier> GetEnumerator()
		{
			this.EnsureIdentifiers();
			return this.identifiers.GetEnumerator();
		}

		// Token: 0x0602009E RID: 131230 RVA: 0x00B1938D File Offset: 0x00B1758D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Identifier>)this).GetEnumerator();
		}

		// Token: 0x0602009F RID: 131231 RVA: 0x00B19395 File Offset: 0x00B17595
		public Identifier Create(string name, bool isCached, string typeName)
		{
			return Identifier.Create(name, isCached, this.entity, typeName, this.metadataCatalog);
		}

		// Token: 0x060200A0 RID: 131232 RVA: 0x00B193AC File Offset: 0x00B175AC
		internal void EnsureIdentifiers()
		{
			this.identifiers.Clear();
			IdentifierStruct[] identifiersForEntity = this.metadataCatalog.ServiceApplicationProxy.GetIdentifiersForEntity(this.entity.Id, this.entity.MetadataCatalog.PartitionId);
			foreach (IdentifierStruct identifierStruct in identifiersForEntity)
			{
				this.identifiers.Add(new Identifier(identifierStruct.Id, identifierStruct.Name, identifierStruct.IsCached, identifierStruct.ObjectVersion, Type.GetType(identifierStruct.TypeName, true), identifierStruct.EntityId, identifierStruct.OrdinalNumber, this.metadataCatalog));
			}
		}

		// Token: 0x0401A40F RID: 107535
		private Entity entity;

		// Token: 0x0401A410 RID: 107536
		private IList<Identifier> identifiers = new List<Identifier>(5);

		// Token: 0x0401A411 RID: 107537
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
