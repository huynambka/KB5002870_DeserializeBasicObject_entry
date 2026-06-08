using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C6F RID: 3183
	internal sealed class SPIisModule
	{
		// Token: 0x060088B4 RID: 34996 RVA: 0x003C534C File Offset: 0x003C354C
		public SPIisModule(string name, string type, string precondition)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			this.m_Attributes = new Dictionary<string, string>();
			this.m_Attributes["name"] = name;
			if (type != null)
			{
				this.m_Attributes["type"] = type;
			}
			if (precondition != null)
			{
				this.m_Attributes["preCondition"] = precondition;
			}
		}

		// Token: 0x060088B5 RID: 34997 RVA: 0x003C53B6 File Offset: 0x003C35B6
		public IEnumerable<string> GetAttributeNames()
		{
			return this.m_Attributes.Keys;
		}

		// Token: 0x060088B6 RID: 34998 RVA: 0x003C53C3 File Offset: 0x003C35C3
		public string GetAttributeValue(string name)
		{
			return this.m_Attributes[name];
		}

		// Token: 0x060088B7 RID: 34999 RVA: 0x003C53D4 File Offset: 0x003C35D4
		internal SPIisModule(object marshaledForAdminService)
		{
			if (marshaledForAdminService == null)
			{
				throw new ArgumentNullException("marshaledForAdminService");
			}
			object[] array = (object[])marshaledForAdminService;
			if (array == null || array.Length != 1)
			{
				throw new ArgumentOutOfRangeException("marshaledForAdminService");
			}
			this.m_Attributes = (Dictionary<string, string>)array[0];
		}

		// Token: 0x060088B8 RID: 35000 RVA: 0x003C5420 File Offset: 0x003C3620
		internal static object MarshalForAdminService(SPIisModule toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			return new object[] { toMarshal.m_Attributes };
		}

		// Token: 0x04004CA6 RID: 19622
		private Dictionary<string, string> m_Attributes;

		// Token: 0x02000C70 RID: 3184
		private enum MarshalIndex
		{
			// Token: 0x04004CA8 RID: 19624
			Attributes,
			// Token: 0x04004CA9 RID: 19625
			Length
		}
	}
}
