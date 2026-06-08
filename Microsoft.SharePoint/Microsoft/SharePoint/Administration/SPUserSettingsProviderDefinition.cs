using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A4D RID: 2637
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserSettingsProviderDefinition : SPAutoSerializingObject
	{
		// Token: 0x06006E0D RID: 28173 RVA: 0x0033869D File Offset: 0x0033689D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPUserSettingsProviderDefinition()
		{
		}

		// Token: 0x06006E0E RID: 28174 RVA: 0x003386A5 File Offset: 0x003368A5
		internal SPUserSettingsProviderDefinition(string displayName, string assemblyName, string typeName)
		{
			this.m_displayName = displayName;
			this.m_assemblyName = assemblyName;
			this.m_typeName = typeName;
		}

		// Token: 0x17001F29 RID: 7977
		// (get) Token: 0x06006E0F RID: 28175 RVA: 0x003386C2 File Offset: 0x003368C2
		public string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x17001F2A RID: 7978
		// (get) Token: 0x06006E10 RID: 28176 RVA: 0x003386CC File Offset: 0x003368CC
		public Type UserSettingsProviderType
		{
			get
			{
				Type type = null;
				try
				{
					Assembly assembly = Assembly.Load(this.m_assemblyName);
					type = assembly.GetType(this.m_typeName, true, true);
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendTraceTag(820609U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Error loading User Settings Provider assembly '{0}' with type {1}.", new object[] { this.m_assemblyName, this.m_typeName, ex });
				}
				if (null != type && !type.IsSubclassOf(typeof(SPUserSettingsProvider)))
				{
					throw new NotSupportedException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderExceptionNotAUserSettingsProvider", new object[0]));
				}
				return type;
			}
		}

		// Token: 0x0400406A RID: 16490
		[Persisted]
		private string m_displayName;

		// Token: 0x0400406B RID: 16491
		[Persisted]
		private string m_assemblyName;

		// Token: 0x0400406C RID: 16492
		[Persisted]
		private string m_typeName;
	}
}
