using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E2 RID: 13794
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class MethodCollection : IEnumerable<Method>, IEnumerable
	{
		// Token: 0x0602013F RID: 131391 RVA: 0x00B1C030 File Offset: 0x00B1A230
		internal MethodCollection(Entity entity, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.metadataCatalog = metadataCatalog;
			this.entity = entity;
			if (this.entity == null)
			{
				throw new ArgumentNullException("entity");
			}
		}

		// Token: 0x06020140 RID: 131392 RVA: 0x00B1C07E File Offset: 0x00B1A27E
		public IEnumerator<Method> GetEnumerator()
		{
			this.EnsureMethods();
			return this.methods.GetEnumerator();
		}

		// Token: 0x06020141 RID: 131393 RVA: 0x00B1C091 File Offset: 0x00B1A291
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Method>)this).GetEnumerator();
		}

		// Token: 0x06020142 RID: 131394 RVA: 0x00B1C099 File Offset: 0x00B1A299
		public Method Create(string name, bool isCached, bool isStatic, string lobName)
		{
			return Method.Create(name, isCached, isStatic, lobName, this.entity, this.metadataCatalog);
		}

		// Token: 0x06020143 RID: 131395 RVA: 0x00B1C0B4 File Offset: 0x00B1A2B4
		private void EnsureMethods()
		{
			this.methods.Clear();
			MethodStruct[] methodsForDataClass = this.metadataCatalog.ServiceApplicationProxy.GetMethodsForDataClass(this.entity.Id, this.entity.MetadataCatalog.PartitionId);
			foreach (MethodStruct methodStruct in methodsForDataClass)
			{
				this.methods.Add(new Method(methodStruct.Id, methodStruct.Name, methodStruct.IsCached, methodStruct.ObjectVersion, methodStruct.EntityId, methodStruct.IsStatic, methodStruct.LobName, this.metadataCatalog));
			}
		}

		// Token: 0x0401A43B RID: 107579
		private Entity entity;

		// Token: 0x0401A43C RID: 107580
		private IList<Method> methods = new List<Method>(5);

		// Token: 0x0401A43D RID: 107581
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
