using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035E8 RID: 13800
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public sealed class ParameterCollection : IEnumerable<Parameter>, IEnumerable
	{
		// Token: 0x06020177 RID: 131447 RVA: 0x00B1D0E8 File Offset: 0x00B1B2E8
		internal ParameterCollection(Method method, AdministrationMetadataCatalog metadataCatalog)
		{
			if (metadataCatalog == null)
			{
				throw new ArgumentNullException("metadataCatalog");
			}
			this.metadataCatalog = metadataCatalog;
			this.method = method;
			if (this.method == null)
			{
				throw new ArgumentNullException("method");
			}
		}

		// Token: 0x06020178 RID: 131448 RVA: 0x00B1D136 File Offset: 0x00B1B336
		public IEnumerator<Parameter> GetEnumerator()
		{
			this.EnsureParameters();
			return this.parameters.GetEnumerator();
		}

		// Token: 0x06020179 RID: 131449 RVA: 0x00B1D149 File Offset: 0x00B1B349
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Parameter>)this).GetEnumerator();
		}

		// Token: 0x0602017A RID: 131450 RVA: 0x00B1D151 File Offset: 0x00B1B351
		public Parameter Create(string name, bool isCached, DirectionType direction)
		{
			return Parameter.Create(name, isCached, direction, this.method, this.metadataCatalog);
		}

		// Token: 0x0602017B RID: 131451 RVA: 0x00B1D168 File Offset: 0x00B1B368
		private void EnsureParameters()
		{
			this.parameters.Clear();
			ParameterStruct[] parametersForMethod = this.metadataCatalog.ServiceApplicationProxy.GetParametersForMethod(this.method.Id, this.metadataCatalog.PartitionId);
			foreach (ParameterStruct parameterStruct in parametersForMethod)
			{
				this.parameters.Add(new Parameter(parameterStruct.Id, parameterStruct.Name, parameterStruct.IsCached, parameterStruct.ObjectVersion, parameterStruct.MethodId, parameterStruct.OrdinalNumber, parameterStruct.Direction, this.metadataCatalog));
			}
		}

		// Token: 0x0401A44F RID: 107599
		private Method method;

		// Token: 0x0401A450 RID: 107600
		private IList<Parameter> parameters = new List<Parameter>(5);

		// Token: 0x0401A451 RID: 107601
		private AdministrationMetadataCatalog metadataCatalog;
	}
}
