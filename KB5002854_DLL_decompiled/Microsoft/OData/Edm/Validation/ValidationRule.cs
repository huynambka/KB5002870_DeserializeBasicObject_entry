using System;

namespace Microsoft.OData.Edm.Validation;

public abstract class ValidationRule
{
	internal abstract Type ValidatedType { get; }

	internal abstract void Evaluate(ValidationContext context, object item);
}
public sealed class ValidationRule<TItem> : ValidationRule where TItem : IEdmElement
{
	private readonly Action<ValidationContext, TItem> validate;

	internal override Type ValidatedType => typeof(TItem);

	public ValidationRule(Action<ValidationContext, TItem> validate)
	{
		this.validate = validate;
	}

	internal override void Evaluate(ValidationContext context, object item)
	{
		TItem arg = (TItem)item;
		validate(context, arg);
	}
}
