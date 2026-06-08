using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003560 RID: 13664
	[Serializable]
	internal class EntityPickerExtendedData : ISerializable
	{
		// Token: 0x0601FCBC RID: 130236 RVA: 0x00B031B9 File Offset: 0x00B013B9
		public EntityPickerExtendedData()
		{
		}

		// Token: 0x0601FCBD RID: 130237 RVA: 0x00B031CC File Offset: 0x00B013CC
		protected EntityPickerExtendedData(SerializationInfo info, StreamingContext context)
		{
			if (info != null)
			{
				this.Validators = new List<BdcAccessor.Validator>();
				string[] array = ((string)info.GetValue("value", typeof(string))).Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					if (text.Equals("ValidateEntitySecurity"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateEntitySecurity));
					}
					else if (text.Equals("ValidateFinderExistence"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateFinderExistence));
					}
					else if (text.Equals("ValidateFindSpecificExistence"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificExistence));
					}
					else if (text.Equals("ValidateFindSpecificOrFindFilteredExistence"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateFindSpecificOrFindFilteredExistence));
					}
					else if (text.Equals("ValidateDestinationAssociationExistence"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateDestinationAssociationExistence));
					}
					else if (text.Equals("ValidateSingleIdentifierExistence"))
					{
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateSingleIdentifierExistence));
					}
					else
					{
						if (!text.Equals("ValidateDefaultFindSpecificWithFinderExistence"))
						{
							throw new NotImplementedException("Serializing a Validator that EntityPickerExtendedData doesn't know about");
						}
						this.Validators.Add(new BdcAccessor.Validator(BdcAccessor.BdcAccessorMatchValidators.ValidateDefaultFindSpecificWithFinderExistence));
					}
				}
			}
		}

		// Token: 0x0601FCBE RID: 130238 RVA: 0x00B03368 File Offset: 0x00B01568
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info != null)
			{
				string text = "";
				foreach (BdcAccessor.Validator validator in this.Validators)
				{
					text = text + validator.Method.Name + ":";
				}
				info.AddValue("value", text);
			}
		}

		// Token: 0x04019F6E RID: 106350
		[NonSerialized]
		public IList<BdcAccessor.Validator> Validators = new List<BdcAccessor.Validator>();
	}
}
