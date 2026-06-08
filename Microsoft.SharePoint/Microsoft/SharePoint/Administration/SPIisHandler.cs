using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C6D RID: 3181
	internal sealed class SPIisHandler
	{
		// Token: 0x060088AF RID: 34991 RVA: 0x003C5208 File Offset: 0x003C3408
		public SPIisHandler(string name, string path, string verb, string type, string precondition)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentNullException("path");
			}
			if (string.IsNullOrEmpty(verb))
			{
				throw new ArgumentNullException("verb");
			}
			this.m_Attributes = new Dictionary<string, string>();
			this.m_Attributes["name"] = name;
			this.m_Attributes["path"] = path;
			this.m_Attributes["verb"] = verb;
			if (type != null)
			{
				this.m_Attributes["type"] = type;
			}
			if (precondition != null)
			{
				this.m_Attributes["preCondition"] = precondition;
			}
		}

		// Token: 0x060088B0 RID: 34992 RVA: 0x003C52BE File Offset: 0x003C34BE
		public IEnumerable<string> GetAttributeNames()
		{
			return this.m_Attributes.Keys;
		}

		// Token: 0x060088B1 RID: 34993 RVA: 0x003C52CB File Offset: 0x003C34CB
		public string GetAttributeValue(string name)
		{
			return this.m_Attributes[name];
		}

		// Token: 0x060088B2 RID: 34994 RVA: 0x003C52DC File Offset: 0x003C34DC
		internal SPIisHandler(object marshaledForAdminService)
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

		// Token: 0x060088B3 RID: 34995 RVA: 0x003C5328 File Offset: 0x003C3528
		internal static object MarshalForAdminService(SPIisHandler toMarshal)
		{
			if (toMarshal == null)
			{
				return null;
			}
			return new object[] { toMarshal.m_Attributes };
		}

		// Token: 0x04004CA2 RID: 19618
		private Dictionary<string, string> m_Attributes;

		// Token: 0x02000C6E RID: 3182
		private enum MarshalIndex
		{
			// Token: 0x04004CA4 RID: 19620
			Attributes,
			// Token: 0x04004CA5 RID: 19621
			Length
		}
	}
}
