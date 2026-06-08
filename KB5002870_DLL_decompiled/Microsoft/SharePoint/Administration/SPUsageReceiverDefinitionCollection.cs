using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("44dbc8af-56bb-4088-b5cd-0a28e332106b")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageReceiverDefinitionCollection : SPPersistedChildCollection<SPUsageReceiverDefinition>
{
	internal SPUsageReceiverDefinitionCollection(SPUsageDefinition parentUsageDefinition)
		: base((SPPersistedObject)parentUsageDefinition)
	{
	}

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
		((SPPersistedObject)receiverDefinition).Name = receiverDefinition.ReceiverClass;
		return base.Add(receiverDefinition);
	}

	public SPUsageReceiverDefinition Add(Type receiverType)
	{
		if (receiverType == null)
		{
			throw new ArgumentNullException("receiverType");
		}
		return Add(receiverType.Assembly.FullName, receiverType.FullName);
	}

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
		SPUsageReceiverDefinition newObj = new SPUsageReceiverDefinition((SPUsageDefinition)base.Parent, receiverAssembly, receiverClass);
		return Add(newObj);
	}

	public void Remove(SPUsageReceiverDefinition receiverDefinition)
	{
		if (!(receiverDefinition == null))
		{
			Remove(receiverDefinition.Id);
		}
	}

	public void Remove(Type receiverType)
	{
		if (receiverType == null)
		{
			return;
		}
		SPUsageReceiverDefinition sPUsageReceiverDefinition = null;
		string receiverId = SPUsageReceiverDefinition.GetReceiverId(receiverType);
		using (IEnumerator<SPUsageReceiverDefinition> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPUsageReceiverDefinition current = enumerator.Current;
				if (receiverId.Equals(current.ReveiverId, StringComparison.OrdinalIgnoreCase))
				{
					sPUsageReceiverDefinition = current;
					break;
				}
			}
		}
		if (sPUsageReceiverDefinition != null)
		{
			Remove(sPUsageReceiverDefinition);
		}
	}
}
