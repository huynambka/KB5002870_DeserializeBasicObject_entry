using AngleSharp.Attributes;

namespace AngleSharp.Dom.Html;

[DomNoInterfaceObject]
public interface IValidation
{
	[DomName("willValidate")]
	bool WillValidate { get; }

	[DomName("validity")]
	IValidityState Validity { get; }

	[DomName("validationMessage")]
	string ValidationMessage { get; }

	[DomName("checkValidity")]
	bool CheckValidity();

	[DomName("setCustomValidity")]
	void SetCustomValidity(string error);
}
