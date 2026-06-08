using System;
using System.ComponentModel;
using System.Management.Automation;

namespace Microsoft.Office.Access.Services.PowerShell;

[CLSCompliant(false)]
[RunInstaller(true)]
public class SnapIn : PSSnapIn
{
	public override string Name => "Microsoft.Office.Access.Services.PowerShell";

	public override string Vendor => "Microsoft";

	public override string Description => "";
}
