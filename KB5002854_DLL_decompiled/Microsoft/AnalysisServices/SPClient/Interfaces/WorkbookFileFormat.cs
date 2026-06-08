using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.SPClient.Interfaces;

[ComVisible(true)]
public enum WorkbookFileFormat
{
	Unknown = 0,
	Excel2010 = 14,
	Excel2013 = 15,
	Excel2016 = 16
}
