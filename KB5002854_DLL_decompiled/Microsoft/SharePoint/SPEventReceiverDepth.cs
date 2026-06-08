using System;
using System.Runtime.Remoting.Messaging;

namespace Microsoft.SharePoint;

[Serializable]
internal class SPEventReceiverDepth : ILogicalThreadAffinative
{
	internal int Depth { get; set; }
}
