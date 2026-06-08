using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Tabular;

internal static class ValidationUtil
{
	internal static ValidationResult ValidateObject(MetadataObject metadataObject, bool throwOnError)
	{
		ValidationResult result = new ValidationResult();
		IEnumerable<IObjectLink> enumerable = metadataObject.GetSelfAndAllDescendants().SelectMany((MetadataObject obj) => from link in obj.GetLinks()
			where link.LinkType == LinkType.CrossLink
			select link);
		foreach (IObjectLink item in enumerable)
		{
			ValidateCrossLink(item, result, throwOnError);
		}
		return result;
	}

	internal static void ValidateLink(MetadataObject linkOwner, string linkPropName, MetadataObject targetObj, ObjectPath targetPath, ValidationResult result, bool throwOnError)
	{
		Utils.Verify(result != null || throwOnError);
		if (targetObj == null && targetPath != null)
		{
			ValidationError validationError = new ValidationError();
			validationError.Message = TomSR.Validation_UnresolvedLink(linkPropName, linkOwner.GetFormattedObjectPath());
			validationError.Source = linkOwner;
			ValidationError error = validationError;
			if (throwOnError)
			{
				throw new TomValidationException(error);
			}
			result.AddError(error);
		}
		if (!linkOwner.IsRemoved && targetObj != null && targetObj.IsRemoved)
		{
			ValidationError validationError2 = new ValidationError();
			validationError2.Message = TomSR.Validation_LinkToRemovedObject(linkPropName, linkOwner.GetFormattedObjectPath());
			validationError2.Source = linkOwner;
			ValidationError error2 = validationError2;
			if (throwOnError)
			{
				throw new TomValidationException(error2);
			}
			result.AddError(error2);
		}
		if (linkOwner.Model != null && targetObj != null && linkOwner.Model != targetObj.Model)
		{
			ValidationError validationError3 = new ValidationError();
			validationError3.Message = TomSR.Validation_LinkToAnotherModel(linkPropName, linkOwner.GetFormattedObjectPath());
			validationError3.Source = linkOwner;
			ValidationError error3 = validationError3;
			if (throwOnError)
			{
				throw new TomValidationException(error3);
			}
			result.AddError(error3);
		}
	}

	internal static void ValidateCrossLink(IObjectLink crossLink, ValidationResult result, bool throwOnError)
	{
		Utils.Verify(crossLink.LinkType == LinkType.CrossLink, "Wrong link was passed into ValidateCrossLink");
		Utils.Verify(result != null || throwOnError);
		if (!crossLink.IsResolved)
		{
			crossLink.TryResolveByPath();
		}
		ValidateLink(crossLink.Owner, crossLink.PropertyName, crossLink.Object, crossLink.Path, result, throwOnError);
	}

	internal static void ValidatePropertyChange(PropertyChangeEntry entry)
	{
		if (entry.PropertyType == typeof(MetadataObject) || entry.PropertyType.IsSubclassOf(typeof(MetadataObject)))
		{
			ValidateLink(entry.Object, entry.PropertyName, entry.NewValue as MetadataObject, entry.NewPath, null, throwOnError: true);
		}
	}
}
