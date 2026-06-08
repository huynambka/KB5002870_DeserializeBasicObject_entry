using System.ComponentModel;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

[DefaultValue(0)]
internal enum DLPEnvironment
{
	Unknown,
	Prod,
	EDog,
	MSIT,
	Test
}
