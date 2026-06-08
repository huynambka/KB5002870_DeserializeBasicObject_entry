using System;

namespace Microsoft.Office.Access.Services.Design;

internal class TemplateState
{
	public bool Loaded { get; set; }

	public string FileName { get; set; }

	public Exception LastError { get; set; }

	public DateTime StartTime { get; set; }

	public TemplateState()
	{
		Loaded = false;
	}
}
