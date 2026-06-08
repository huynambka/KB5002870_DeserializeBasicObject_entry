using System;
using System.Collections;

namespace Microsoft.AnalysisServices;

public sealed class ValidationResultCollection : ICollection, IEnumerable
{
	private ArrayList items = new ArrayList();

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	public ValidationResult this[int index] => (ValidationResult)items[index];

	public int Count => items.Count;

	void ICollection.CopyTo(Array array, int index)
	{
		items.CopyTo(array, index);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return items.GetEnumerator();
	}

	internal void Add(ModelComponent source, ValidationRule rule, params string[] parameters)
	{
		items.Add(new ValidationResult(source, rule, parameters));
	}

	internal void AddError(ModelComponent source, string description)
	{
		items.Add(new ValidationResult(source, description, ValidationRule.ErrorHigh));
	}

	internal void AddErrorMedium(ModelComponent source, string description)
	{
		items.Add(new ValidationResult(source, description, ValidationRule.ErrorMedium));
	}

	internal void AddIfAllowed(ModelComponent source, ValidationRule rule, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults, params string[] parameters)
	{
		if ((dismissedRules == null || !dismissedRules.Contains(rule)) && (dismissedResults == null || !dismissedResults.Contains(source, rule, parameters)))
		{
			Add(source, rule, parameters);
		}
	}

	public void Clear()
	{
		items.Clear();
	}
}
