using System;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal static class EventReceiverUtilities
{
	public const int HighPrioritySequenceNumber = 0;

	public const int MediumPrioritySequenceNumber = 32767;

	public const int LowPrioritySequenceNumber = 65535;

	internal static void AttachReceiver(SPList list, SPEventReceiverType receiverType, Type receiverClass)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachReceiver(list, receiverType, receiverClass, -1);
	}

	internal static void AttachReceiver(SPList list, SPEventReceiverType receiverType, Type receiverClass, int sequenceNumber)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		string fullName = receiverClass.FullName;
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Class == fullName && val.Type == receiverType)
			{
				return;
			}
		}
		SPEventReceiverDefinition val2 = eventReceivers.Add();
		val2.Synchronization = (SPEventReceiverSynchronization)1;
		val2.Assembly = receiverClass.Assembly.FullName;
		val2.Class = fullName;
		val2.Type = receiverType;
		if (0 <= sequenceNumber)
		{
			val2.SequenceNumber = sequenceNumber;
		}
		val2.Update();
	}

	internal static void DetachAllReceivers(SPList list, Type receiverClass)
	{
		string fullName = receiverClass.FullName;
		SPEventReceiverDefinitionCollection eventReceivers = list.EventReceivers;
		for (int num = ((SPBaseCollection)eventReceivers).Count - 1; num >= 0; num--)
		{
			SPEventReceiverDefinition val = eventReceivers[num];
			if (val.Class == fullName)
			{
				val.Delete();
			}
		}
	}
}
