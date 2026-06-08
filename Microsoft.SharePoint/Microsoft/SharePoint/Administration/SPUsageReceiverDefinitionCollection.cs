using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C31 RID: 3121
	[Guid("44dbc8af-56bb-4088-b5cd-0a28e332106b")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUsageReceiverDefinitionCollection : SPPersistedChildCollection<SPUsageReceiverDefinition>
	{
		// Token: 0x06008600 RID: 34304 RVA: 0x003BA7EC File Offset: 0x003B89EC
		internal SPUsageReceiverDefinitionCollection(SPUsageDefinition parentUsageDefinition)
			: base(parentUsageDefinition)
		{
		}

		// Token: 0x06008601 RID: 34305 RVA: 0x003BA7F8 File Offset: 0x003B89F8
		public override SPUsageReceiverDefinition Add(SPUsageReceiverDefinition receiverDefinition)
		{
			if (receiverDefinition == null)
			{
				throw new ArgumentNullException("receiverDefinition");
			}
			if (string.IsNullOrEmpty(receiverDefinition.ReceiverAssembly) || string.IsNullOrEmpty(receiverDefinition.ReceiverClass))
			{
				throw new ArgumentException("receiverDefinition");
			}
			receiverDefinition.Name = receiverDefinition.ReceiverClass;
			return base.Add(receiverDefinition);
		}

		// Token: 0x06008602 RID: 34306 RVA: 0x003BA851 File Offset: 0x003B8A51
		public SPUsageReceiverDefinition Add(Type receiverType)
		{
			if (receiverType == null)
			{
				throw new ArgumentNullException("receiverType");
			}
			return this.Add(receiverType.Assembly.FullName, receiverType.FullName);
		}

		// Token: 0x06008603 RID: 34307 RVA: 0x003BA880 File Offset: 0x003B8A80
		public SPUsageReceiverDefinition Add(string receiverAssembly, string receiverClass)
		{
			if (string.IsNullOrEmpty(receiverAssembly))
			{
				throw new ArgumentNullException("receiverAssembly");
			}
			if (string.IsNullOrEmpty(receiverClass))
			{
				throw new ArgumentNullException("receiverClass");
			}
			SPUsageReceiverDefinition spusageReceiverDefinition = new SPUsageReceiverDefinition((SPUsageDefinition)base.Parent, receiverAssembly, receiverClass);
			return this.Add(spusageReceiverDefinition);
		}

		// Token: 0x06008604 RID: 34308 RVA: 0x003BA8CF File Offset: 0x003B8ACF
		public void Remove(SPUsageReceiverDefinition receiverDefinition)
		{
			if (receiverDefinition == null)
			{
				return;
			}
			this.Remove(receiverDefinition.Id);
		}

		// Token: 0x06008605 RID: 34309 RVA: 0x003BA8E8 File Offset: 0x003B8AE8
		public void Remove(Type receiverType)
		{
			if (receiverType == null)
			{
				return;
			}
			SPUsageReceiverDefinition spusageReceiverDefinition = null;
			string receiverId = SPUsageReceiverDefinition.GetReceiverId(receiverType);
			foreach (SPUsageReceiverDefinition spusageReceiverDefinition2 in this)
			{
				if (receiverId.Equals(spusageReceiverDefinition2.ReveiverId, StringComparison.OrdinalIgnoreCase))
				{
					spusageReceiverDefinition = spusageReceiverDefinition2;
					break;
				}
			}
			if (spusageReceiverDefinition != null)
			{
				this.Remove(spusageReceiverDefinition);
			}
		}
	}
}
