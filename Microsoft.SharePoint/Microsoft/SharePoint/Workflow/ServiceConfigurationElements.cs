using System;
using System.Configuration;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024E5 RID: 9445
	internal sealed class ServiceConfigurationElements : ConfigurationElementCollection
	{
		// Token: 0x17006E85 RID: 28293
		public ServiceConfigurationElement this[int index]
		{
			get
			{
				return (ServiceConfigurationElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x17006E86 RID: 28294
		// (get) Token: 0x06017207 RID: 94727 RVA: 0x008D4895 File Offset: 0x008D2A95
		protected override string ElementName
		{
			get
			{
				return "WorkflowService";
			}
		}

		// Token: 0x17006E87 RID: 28295
		// (get) Token: 0x06017208 RID: 94728 RVA: 0x008D489C File Offset: 0x008D2A9C
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06017209 RID: 94729 RVA: 0x008D48A0 File Offset: 0x008D2AA0
		protected override object GetElementKey(ConfigurationElement element)
		{
			ServiceConfigurationElement serviceConfigurationElement = element as ServiceConfigurationElement;
			return serviceConfigurationElement.Class + serviceConfigurationElement.Assembly;
		}

		// Token: 0x0601720A RID: 94730 RVA: 0x008D48C5 File Offset: 0x008D2AC5
		protected override ConfigurationElement CreateNewElement()
		{
			return new ServiceConfigurationElement();
		}
	}
}
