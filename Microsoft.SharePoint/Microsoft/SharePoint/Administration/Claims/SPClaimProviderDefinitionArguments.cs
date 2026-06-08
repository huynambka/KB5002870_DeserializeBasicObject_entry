using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B34 RID: 6964
	public class SPClaimProviderDefinitionArguments
	{
		// Token: 0x060114D9 RID: 70873 RVA: 0x006BB118 File Offset: 0x006B9318
		public SPClaimProviderDefinitionArguments(string displayName, string description, string assemblyName, string typeName)
		{
			if (displayName == null)
			{
				throw new ArgumentNullException("displayName");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "displayName");
			}
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			if (string.IsNullOrEmpty(description))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "description");
			}
			if (assemblyName == null)
			{
				throw new ArgumentNullException("assemblyName");
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "assemblyName");
			}
			if (typeName == null)
			{
				throw new ArgumentNullException("typeName");
			}
			if (string.IsNullOrEmpty(typeName))
			{
				throw new ArgumentException(SPResource.GetString("ArgumentIsEmptyString", new object[0]), "typeName");
			}
			this.m_DisplayName = displayName;
			this.m_Description = description;
			this.m_AssemblyName = assemblyName;
			this.m_TypeName = typeName;
		}

		// Token: 0x17005480 RID: 21632
		// (get) Token: 0x060114DA RID: 70874 RVA: 0x006BB20E File Offset: 0x006B940E
		public string DisplayName
		{
			get
			{
				return this.m_DisplayName;
			}
		}

		// Token: 0x17005481 RID: 21633
		// (get) Token: 0x060114DB RID: 70875 RVA: 0x006BB216 File Offset: 0x006B9416
		public string Description
		{
			get
			{
				return this.m_Description;
			}
		}

		// Token: 0x17005482 RID: 21634
		// (get) Token: 0x060114DC RID: 70876 RVA: 0x006BB21E File Offset: 0x006B941E
		public string AssemblyName
		{
			get
			{
				return this.m_AssemblyName;
			}
		}

		// Token: 0x17005483 RID: 21635
		// (get) Token: 0x060114DD RID: 70877 RVA: 0x006BB226 File Offset: 0x006B9426
		public string TypeName
		{
			get
			{
				return this.m_TypeName;
			}
		}

		// Token: 0x0400B71A RID: 46874
		private string m_DisplayName;

		// Token: 0x0400B71B RID: 46875
		private string m_Description;

		// Token: 0x0400B71C RID: 46876
		private string m_AssemblyName;

		// Token: 0x0400B71D RID: 46877
		private string m_TypeName;
	}
}
