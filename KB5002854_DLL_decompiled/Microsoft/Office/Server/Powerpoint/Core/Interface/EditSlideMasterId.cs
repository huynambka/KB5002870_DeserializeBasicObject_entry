using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public struct EditSlideMasterId
{
	public uint MainMasterId;

	public uint ContentMasterId;
}
