using System.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DebuggerDisplay("Port={Id}")]
internal class PcsPort
{
	public const int INVALIDPORT = 65535;

	public int Id { get; set; }

	public bool IsValid => Id != 65535;

	public PcsPort(int portId)
	{
		Id = portId;
	}
}
