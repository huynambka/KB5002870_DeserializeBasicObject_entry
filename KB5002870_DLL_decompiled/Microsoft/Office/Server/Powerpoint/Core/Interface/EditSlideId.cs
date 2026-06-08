using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public struct EditSlideId
{
	public uint Sid;

	public uint Cid;
}
