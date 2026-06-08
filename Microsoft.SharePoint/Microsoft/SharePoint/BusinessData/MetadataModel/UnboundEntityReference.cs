using System;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel
{
	// Token: 0x02003643 RID: 13891
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal class UnboundEntityReference : MarshalByRefObject, IEntityReference
	{
		// Token: 0x06020415 RID: 132117 RVA: 0x00B2D962 File Offset: 0x00B2BB62
		public UnboundEntityReference(string @namespace, string name)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("namespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.name = name;
			this.@namespace = @namespace;
		}

		// Token: 0x06020416 RID: 132118 RVA: 0x00B2D994 File Offset: 0x00B2BB94
		internal UnboundEntityReference(IEntity entity)
		{
			if (entity == null)
			{
				throw new ArgumentNullException("entity");
			}
			this.name = entity.Name;
			this.@namespace = entity.Namespace;
		}

		// Token: 0x06020417 RID: 132119 RVA: 0x00B2D9C2 File Offset: 0x00B2BBC2
		public IEntity Bind(IMetadataCatalog metadataCatalog)
		{
			return metadataCatalog.GetEntity(this.@namespace, this.name);
		}

		// Token: 0x06020418 RID: 132120 RVA: 0x00B2D9D8 File Offset: 0x00B2BBD8
		public bool TryBind(IMetadataCatalog metadataCatalog, out IEntity entity)
		{
			INamedEntityDictionary entities = metadataCatalog.GetEntities(this.@namespace, this.name.Replace("\\", "\\\\").Replace("*", "\\*"));
			if (entities.Count == 1)
			{
				entity = entities[0].Value;
				return true;
			}
			entity = null;
			return false;
		}

		// Token: 0x1700A515 RID: 42261
		// (get) Token: 0x06020419 RID: 132121 RVA: 0x00B2DA36 File Offset: 0x00B2BC36
		public string Namespace
		{
			get
			{
				return this.@namespace;
			}
		}

		// Token: 0x1700A516 RID: 42262
		// (get) Token: 0x0602041A RID: 132122 RVA: 0x00B2DA3E File Offset: 0x00B2BC3E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0401A57B RID: 107899
		private string name;

		// Token: 0x0401A57C RID: 107900
		private string @namespace;
	}
}
