using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
public sealed class SuggestionPreProcessParams
{
	public string CorrelationId { get; set; }

	public EditSlideId SlideId { get; set; }

	public string Trigger { get; set; }

	public string LastShownCorrelationId { get; set; }
}
