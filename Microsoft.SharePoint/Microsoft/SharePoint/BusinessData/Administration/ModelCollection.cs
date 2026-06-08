using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E5 RID: 13797
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ModelCollection : IEnumerable<Model>, IEnumerable
	{
		// Token: 0x0602015E RID: 131422 RVA: 0x00B1C8CC File Offset: 0x00B1AACC
		internal ModelCollection(string nameSearch, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			if (nameSearch == null)
			{
				throw new ArgumentNullException("nameSearch");
			}
			if (nameSearch != null && nameSearch.Length > 255)
			{
				throw new ArgumentException(Resources.ResourceManager.GetString("ApplicationRegistry_CollectionAdmin_QueryTooLong"));
			}
			this.metadataCatalog = metadataCatalog;
			this.name = nameSearch;
			this.searchMode = ModelCollection.Mode.NameSearch;
		}

		// Token: 0x0602015F RID: 131423 RVA: 0x00B1C941 File Offset: 0x00B1AB41
		internal ModelCollection(Entity child)
		{
			this.metadataCatalog = child.MetadataCatalog;
			this.childEntity = child;
			this.searchMode = ModelCollection.Mode.ChildEntitySearch;
		}

		// Token: 0x06020160 RID: 131424 RVA: 0x00B1C96F File Offset: 0x00B1AB6F
		public IEnumerator<Model> GetEnumerator()
		{
			this.EnsureModels();
			return this.models.GetEnumerator();
		}

		// Token: 0x06020161 RID: 131425 RVA: 0x00B1C982 File Offset: 0x00B1AB82
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06020162 RID: 131426 RVA: 0x00B1C98A File Offset: 0x00B1AB8A
		public Model Create(string modelName, bool isCached)
		{
			return Model.Create(modelName, isCached, this.metadataCatalog);
		}

		// Token: 0x06020163 RID: 131427 RVA: 0x00B1C99C File Offset: 0x00B1AB9C
		internal void EnsureModels()
		{
			this.models.Clear();
			switch (this.searchMode)
			{
			case ModelCollection.Mode.NameSearch:
			{
				ModelStruct[] array = this.metadataCatalog.ServiceApplicationProxy.GetModelsByName(this.name, CultureInfo.CurrentUICulture.LCID, this.metadataCatalog.PartitionId);
				foreach (ModelStruct modelStruct in array)
				{
					this.models.Add(new Model(modelStruct.Id, modelStruct.Name, modelStruct.IsCached, modelStruct.ObjectVersion, this.metadataCatalog));
				}
				return;
			}
			case ModelCollection.Mode.ChildEntitySearch:
			{
				ModelStruct[] array = this.metadataCatalog.ServiceApplicationProxy.GetModelsByEntityId(this.childEntity.Id, this.metadataCatalog.PartitionId);
				foreach (ModelStruct modelStruct2 in array)
				{
					this.models.Add(new Model(modelStruct2.Id, modelStruct2.Name, modelStruct2.IsCached, modelStruct2.ObjectVersion, this.metadataCatalog));
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x0401A443 RID: 107587
		private string name;

		// Token: 0x0401A444 RID: 107588
		private IList<Model> models = new List<Model>(5);

		// Token: 0x0401A445 RID: 107589
		private AdministrationMetadataCatalog metadataCatalog;

		// Token: 0x0401A446 RID: 107590
		private ModelCollection.Mode searchMode;

		// Token: 0x0401A447 RID: 107591
		private Entity childEntity;

		// Token: 0x020035E6 RID: 13798
		private enum Mode
		{
			// Token: 0x0401A449 RID: 107593
			NameSearch,
			// Token: 0x0401A44A RID: 107594
			ChildEntitySearch
		}
	}
}
