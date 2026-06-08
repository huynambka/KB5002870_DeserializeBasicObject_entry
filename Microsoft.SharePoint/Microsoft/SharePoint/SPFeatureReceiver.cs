using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000633 RID: 1587
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPFeatureReceiver
	{
		// Token: 0x06003EFB RID: 16123 RVA: 0x001FFB6E File Offset: 0x001FDD6E
		public SPFeatureReceiver()
		{
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x001FFB76 File Offset: 0x001FDD76
		internal static Assembly LoadAssembly(string assemblyName)
		{
			return Assembly.Load(assemblyName);
		}

		// Token: 0x06003EFD RID: 16125 RVA: 0x001FFB7E File Offset: 0x001FDD7E
		public virtual void FeatureActivated(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x001FFB80 File Offset: 0x001FDD80
		public virtual void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06003EFF RID: 16127 RVA: 0x001FFB82 File Offset: 0x001FDD82
		public virtual void FeatureInstalled(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x001FFB84 File Offset: 0x001FDD84
		public virtual void FeatureUninstalling(SPFeatureReceiverProperties properties)
		{
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x001FFB86 File Offset: 0x001FDD86
		public virtual void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
		}
	}
}
