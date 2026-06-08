using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F8D RID: 8077
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSolutionValidatorCollection : SPPersistedChildCollection<SPSolutionValidator>
	{
		// Token: 0x06013EBE RID: 81598 RVA: 0x007B59EB File Offset: 0x007B3BEB
		internal SPSolutionValidatorCollection(SPPersistedObject parent)
			: base(parent, new Comparison<SPSolutionValidator>(SPSolutionValidatorCollection.CompareSolutionValidators))
		{
			this.parentUserCodeService = parent as SPUserCodeService;
		}

		// Token: 0x06013EBF RID: 81599 RVA: 0x007B5A0C File Offset: 0x007B3C0C
		private SPSolutionValidator Find(Guid validatorId)
		{
			foreach (SPSolutionValidator spsolutionValidator in this)
			{
				if (spsolutionValidator != null && spsolutionValidator.ValidatorId == validatorId)
				{
					return spsolutionValidator;
				}
			}
			return null;
		}

		// Token: 0x06013EC0 RID: 81600 RVA: 0x007B5A6C File Offset: 0x007B3C6C
		private void ResetSequenceNumbers(int index)
		{
			int num = 0;
			foreach (SPSolutionValidator spsolutionValidator in this)
			{
				if (num == index)
				{
					num++;
				}
				spsolutionValidator.SequenceNumber = num++;
			}
		}

		// Token: 0x06013EC1 RID: 81601 RVA: 0x007B5AC4 File Offset: 0x007B3CC4
		internal string ComputeHash()
		{
			byte[] array = null;
			SHA256Managed sha256Managed = new SHA256Managed();
			foreach (SPSolutionValidator spsolutionValidator in this)
			{
				array = spsolutionValidator.SignatureBytes;
				sha256Managed.TransformBlock(array, 0, array.Length, array, 0);
			}
			if (array == null)
			{
				array = new byte[0];
			}
			sha256Managed.TransformFinalBlock(array, 0, 0);
			string text = SPUtility.ToString(sha256Managed.Hash);
			Verify.IsTrueTag(1717908835U, ULSCat.msoulscat_WSS_UserCode, text.Length == 64, "Incorrect validators hash length", new object[0]);
			return text;
		}

		// Token: 0x06013EC2 RID: 81602 RVA: 0x007B5B6C File Offset: 0x007B3D6C
		public override SPSolutionValidator Add(SPSolutionValidator validator)
		{
			this.Insert(validator, base.Count);
			return validator;
		}

		// Token: 0x06013EC3 RID: 81603 RVA: 0x007B5B7C File Offset: 0x007B3D7C
		public void Insert(SPSolutionValidator validator, int index)
		{
			Verify.ArgumentNotNullTag(1717908836U, ULSCat.msoulscat_WSS_UserCode, validator, "Null Validator");
			Type type = validator.GetType();
			if (type.GetCustomAttributes(typeof(GuidAttribute), false).Length == 0)
			{
				throw new SPException(SPResource.GetString("SolutionValidatorNoGuid", new object[] { type.ToString() }));
			}
			SPSolutionValidator spsolutionValidator = this.Find(validator.ValidatorId);
			if (spsolutionValidator == null)
			{
				if (index < 0 || index > base.Count)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.ResetSequenceNumbers(index);
				validator.SequenceNumber = index;
				base.Add(validator);
				if (this.parentUserCodeService != null)
				{
					this.parentUserCodeService.SolutionValidatorsHash = this.ComputeHash();
				}
			}
		}

		// Token: 0x06013EC4 RID: 81604 RVA: 0x007B5C3E File Offset: 0x007B3E3E
		public override SPSolutionValidator Ensure(SPSolutionValidator validator)
		{
			this.Insert(validator, base.Count);
			return validator;
		}

		// Token: 0x06013EC5 RID: 81605 RVA: 0x007B5C50 File Offset: 0x007B3E50
		public override void Remove(Guid validatorId)
		{
			SPSolutionValidator spsolutionValidator = this.Find(validatorId);
			if (spsolutionValidator != null)
			{
				spsolutionValidator.Delete();
			}
		}

		// Token: 0x06013EC6 RID: 81606 RVA: 0x007B5C74 File Offset: 0x007B3E74
		private static int CompareSolutionValidators(SPSolutionValidator x, SPSolutionValidator y)
		{
			return x.SequenceNumber.CompareTo(y.SequenceNumber);
		}

		// Token: 0x0400D112 RID: 53522
		internal const int validatorsHashSize = 64;

		// Token: 0x0400D113 RID: 53523
		private SPUserCodeService parentUserCodeService;
	}
}
