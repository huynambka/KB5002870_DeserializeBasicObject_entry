using System;
using System.Configuration;
using System.Globalization;
using System.Reflection;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E6 RID: 9446
	internal sealed class ServiceConfigurationElement : ConfigurationElement
	{
		// Token: 0x17006E88 RID: 28296
		// (get) Token: 0x0601720C RID: 94732 RVA: 0x008D48D4 File Offset: 0x008D2AD4
		// (set) Token: 0x0601720D RID: 94733 RVA: 0x008D48E6 File Offset: 0x008D2AE6
		[ConfigurationProperty("Class", IsRequired = true)]
		public string Class
		{
			get
			{
				return (string)base["Class"];
			}
			set
			{
				base["Class"] = value;
			}
		}

		// Token: 0x17006E89 RID: 28297
		// (get) Token: 0x0601720E RID: 94734 RVA: 0x008D48F4 File Offset: 0x008D2AF4
		// (set) Token: 0x0601720F RID: 94735 RVA: 0x008D4906 File Offset: 0x008D2B06
		[ConfigurationProperty("Assembly", IsRequired = true)]
		public string Assembly
		{
			get
			{
				return (string)base["Assembly"];
			}
			set
			{
				base["Assembly"] = value;
			}
		}

		// Token: 0x17006E8A RID: 28298
		// (get) Token: 0x06017210 RID: 94736 RVA: 0x008D4914 File Offset: 0x008D2B14
		internal Type ClassType
		{
			get
			{
				if (this.m_classType == null)
				{
					if (this.m_class != null)
					{
						this.m_classType = this.ClassObject.GetType();
					}
					else
					{
						this.m_classType = this.AssemblyObject.GetType(this.Class);
					}
				}
				return this.m_classType;
			}
		}

		// Token: 0x17006E8B RID: 28299
		// (get) Token: 0x06017211 RID: 94737 RVA: 0x008D4968 File Offset: 0x008D2B68
		// (set) Token: 0x06017212 RID: 94738 RVA: 0x008D49A9 File Offset: 0x008D2BA9
		internal SPWorkflowExternalDataExchangeService ClassObject
		{
			get
			{
				if (this.m_class == null)
				{
					this.m_class = this.AssemblyObject.CreateInstance(this.Class, false, BindingFlags.Default, null, null, CultureInfo.CurrentCulture, null);
				}
				return this.m_class as SPWorkflowExternalDataExchangeService;
			}
			set
			{
				this.m_class = value;
			}
		}

		// Token: 0x17006E8C RID: 28300
		// (get) Token: 0x06017213 RID: 94739 RVA: 0x008D49B2 File Offset: 0x008D2BB2
		internal Assembly AssemblyObject
		{
			get
			{
				if (this.m_assembly == null)
				{
					this.m_assembly = global::System.Reflection.Assembly.Load(this.Assembly);
				}
				return this.m_assembly;
			}
		}

		// Token: 0x0400EFB5 RID: 61365
		private Type m_classType;

		// Token: 0x0400EFB6 RID: 61366
		private object m_class;

		// Token: 0x0400EFB7 RID: 61367
		private Assembly m_assembly;
	}
}
