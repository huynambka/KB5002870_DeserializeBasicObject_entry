using System;

namespace Microsoft.Office.Project.SvrDataEdit;

[Serializable]
internal class ProjDataAll
{
	public IProjData projData;

	public ITaskData[] taskData;

	public IRscData[] rscData;

	public ICalData[] calData;

	public IAssnData[] assnData;
}
