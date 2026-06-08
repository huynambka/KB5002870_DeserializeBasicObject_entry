using System;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200379F RID: 14239
	internal class ODataTypeReflector : DotNetTypeReflector
	{
		// Token: 0x06020FA6 RID: 135078 RVA: 0x00B6D271 File Offset: 0x00B6B471
		protected ODataTypeReflector()
		{
		}

		// Token: 0x1700A799 RID: 42905
		// (get) Token: 0x06020FA7 RID: 135079 RVA: 0x00B6D279 File Offset: 0x00B6B479
		public new static ITypeReflector Instance
		{
			get
			{
				return ODataTypeReflector.instance.Value;
			}
		}

		// Token: 0x06020FA8 RID: 135080 RVA: 0x00B6D288 File Offset: 0x00B6B488
		public override Type ResolveDotNetType(string abstractTypeName, ILobSystemStruct lobSystemStruct)
		{
			bool flag = ODataConnectionHelper.IsAppScopedRequest(lobSystemStruct);
			Type type = null;
			if (!flag)
			{
				type = ProxyAssemblyCache.Value.GetProxyAssembly(lobSystemStruct).GetType(abstractTypeName);
			}
			if (type == null)
			{
				type = base.ResolveDotNetType(abstractTypeName, lobSystemStruct);
			}
			return type;
		}

		// Token: 0x0401ABDC RID: 109532
		private static Lazy<ODataTypeReflector> instance = new Lazy<ODataTypeReflector>(() => new ODataTypeReflector());
	}
}
