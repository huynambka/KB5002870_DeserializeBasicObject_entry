using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FieldRatingScaleQuestionAnswer", ServerTypeId = "9b88fe8e-47cd-4ddc-9d66-0d12d70dde28", ValueObject = true)]
internal class SPFieldRatingScaleQuestionAnswer
{
	[ClientCallable]
	public string Question { get; set; }

	[ClientCallable]
	public int Answer { get; set; }
}
