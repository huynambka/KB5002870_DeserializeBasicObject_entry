using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSolutionValidatorCollection : SPPersistedChildCollection<SPSolutionValidator>
{
	internal const int validatorsHashSize = 64;

	private SPUserCodeService parentUserCodeService;

	internal SPSolutionValidatorCollection(SPPersistedObject parent)
		: base(parent, (Comparison<SPSolutionValidator>)CompareSolutionValidators)
	{
		parentUserCodeService = parent as SPUserCodeService;
	}

	private SPSolutionValidator Find(Guid validatorId)
	{
		using (IEnumerator<SPSolutionValidator> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPSolutionValidator current = enumerator.Current;
				if (current != null && current.ValidatorId == validatorId)
				{
					return current;
				}
			}
		}
		return null;
	}

	private void ResetSequenceNumbers(int index)
	{
		int num = 0;
		using IEnumerator<SPSolutionValidator> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPSolutionValidator current = enumerator.Current;
			if (num == index)
			{
				num++;
			}
			current.SequenceNumber = num++;
		}
	}

	internal string ComputeHash()
	{
		byte[] array = null;
		SHA256Managed sHA256Managed = new SHA256Managed();
		using (IEnumerator<SPSolutionValidator> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPSolutionValidator current = enumerator.Current;
				array = current.SignatureBytes;
				sHA256Managed.TransformBlock(array, 0, array.Length, array, 0);
			}
		}
		if (array == null)
		{
			array = new byte[0];
		}
		sHA256Managed.TransformFinalBlock(array, 0, 0);
		string text = SPUtility.ToString(sHA256Managed.Hash);
		Verify.IsTrueTag(1717908835u, ULSCat.msoulscat_WSS_UserCode, text.Length == 64, "Incorrect validators hash length");
		return text;
	}

	public override SPSolutionValidator Add(SPSolutionValidator validator)
	{
		Insert(validator, base.Count);
		return validator;
	}

	public void Insert(SPSolutionValidator validator, int index)
	{
		Verify.ArgumentNotNullTag(1717908836u, ULSCat.msoulscat_WSS_UserCode, validator, "Null Validator");
		Type type = validator.GetType();
		if (type.GetCustomAttributes(typeof(GuidAttribute), inherit: false).Length == 0)
		{
			throw new SPException(SPResource.GetString("SolutionValidatorNoGuid", type.ToString()));
		}
		SPSolutionValidator sPSolutionValidator = Find(validator.ValidatorId);
		if (sPSolutionValidator == null)
		{
			if (index < 0 || index > base.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			ResetSequenceNumbers(index);
			validator.SequenceNumber = index;
			base.Add(validator);
			if (parentUserCodeService != null)
			{
				parentUserCodeService.SolutionValidatorsHash = ComputeHash();
			}
		}
	}

	public override SPSolutionValidator Ensure(SPSolutionValidator validator)
	{
		Insert(validator, base.Count);
		return validator;
	}

	public override void Remove(Guid validatorId)
	{
		SPSolutionValidator sPSolutionValidator = Find(validatorId);
		if (sPSolutionValidator != null)
		{
			sPSolutionValidator.Delete();
		}
	}

	private static int CompareSolutionValidators(SPSolutionValidator x, SPSolutionValidator y)
	{
		return x.SequenceNumber.CompareTo(y.SequenceNumber);
	}
}
