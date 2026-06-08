using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls;

[Serializable]
internal class EntityPickerExtendedData : ISerializable
{
	[NonSerialized]
	public IList<BdcAccessor.Validator> Validators = new List<BdcAccessor.Validator>();

	public EntityPickerExtendedData()
	{
	}

	protected EntityPickerExtendedData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			return;
		}
		Validators = new List<BdcAccessor.Validator>();
		string[] array = ((string)info.GetValue("value", typeof(string))).Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text.Equals("ValidateEntitySecurity"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateEntitySecurity);
				continue;
			}
			if (text.Equals("ValidateFinderExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateFinderExistence);
				continue;
			}
			if (text.Equals("ValidateFindSpecificExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificExistence);
				continue;
			}
			if (text.Equals("ValidateFindSpecificOrFindFilteredExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificOrFindFilteredExistence);
				continue;
			}
			if (text.Equals("ValidateDestinationAssociationExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateDestinationAssociationExistence);
				continue;
			}
			if (text.Equals("ValidateSingleIdentifierExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateSingleIdentifierExistence);
				continue;
			}
			if (text.Equals("ValidateDefaultFindSpecificWithFinderExistence"))
			{
				Validators.Add(BdcAccessor.BdcAccessorMatchValidators.ValidateDefaultFindSpecificWithFinderExistence);
				continue;
			}
			throw new NotImplementedException("Serializing a Validator that EntityPickerExtendedData doesn't know about");
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			return;
		}
		string text = "";
		foreach (BdcAccessor.Validator validator in Validators)
		{
			text = text + validator.Method.Name + ":";
		}
		info.AddValue("value", text);
	}
}
