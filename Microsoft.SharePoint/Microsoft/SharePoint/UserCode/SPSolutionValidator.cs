using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F8C RID: 8076
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSolutionValidator : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
	{
		// Token: 0x06013EAE RID: 81582 RVA: 0x007B57FC File Offset: 0x007B39FC
		protected SPSolutionValidator()
		{
		}

		// Token: 0x06013EAF RID: 81583 RVA: 0x007B580F File Offset: 0x007B3A0F
		protected SPSolutionValidator(string name, SPUserCodeService userCodeService)
			: base(name, userCodeService)
		{
			Verify.ArgumentNotNullTag(1717908793U, ULSCat.msoulscat_WSS_UserCode, userCodeService, "Validator parent");
			this.userCodeService = userCodeService;
		}

		// Token: 0x06013EB0 RID: 81584 RVA: 0x007B5840 File Offset: 0x007B3A40
		public override void Update()
		{
			base.Update();
			this.UserCodeService.UpdateValidatorsHash();
		}

		// Token: 0x06013EB1 RID: 81585 RVA: 0x007B5853 File Offset: 0x007B3A53
		public override void Delete()
		{
			base.Delete();
			this.UserCodeService.UpdateValidatorsHash();
		}

		// Token: 0x17006029 RID: 24617
		// (get) Token: 0x06013EB2 RID: 81586 RVA: 0x007B5866 File Offset: 0x007B3A66
		// (set) Token: 0x06013EB3 RID: 81587 RVA: 0x007B586E File Offset: 0x007B3A6E
		public int Signature
		{
			get
			{
				return this.signature;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x1700602A RID: 24618
		// (get) Token: 0x06013EB4 RID: 81588 RVA: 0x007B5878 File Offset: 0x007B3A78
		internal byte[] SignatureBytes
		{
			get
			{
				int num = this.Signature;
				byte[] array = new byte[4];
				for (int i = array.Length - 1; i >= 0; i--)
				{
					array[i] = (byte)(num & 255);
					num >>= 8;
				}
				return array;
			}
		}

		// Token: 0x1700602B RID: 24619
		// (get) Token: 0x06013EB5 RID: 81589 RVA: 0x007B58B3 File Offset: 0x007B3AB3
		internal Guid ValidatorId
		{
			get
			{
				if (this.validatorId == Guid.Empty)
				{
					this.validatorId = base.GetType().GUID;
				}
				return this.validatorId;
			}
		}

		// Token: 0x1700602C RID: 24620
		// (get) Token: 0x06013EB6 RID: 81590 RVA: 0x007B58DE File Offset: 0x007B3ADE
		// (set) Token: 0x06013EB7 RID: 81591 RVA: 0x007B58E6 File Offset: 0x007B3AE6
		internal int SequenceNumber
		{
			get
			{
				return this.sequenceNumber;
			}
			set
			{
				this.sequenceNumber = value;
			}
		}

		// Token: 0x06013EB8 RID: 81592 RVA: 0x007B58EF File Offset: 0x007B3AEF
		public virtual void ValidateSolution(SPSolutionValidationProperties properties)
		{
		}

		// Token: 0x06013EB9 RID: 81593 RVA: 0x007B58F1 File Offset: 0x007B3AF1
		public virtual void ValidateAssembly(SPSolutionValidationProperties properties, SPSolutionFile assembly)
		{
		}

		// Token: 0x1700602D RID: 24621
		// (get) Token: 0x06013EBA RID: 81594 RVA: 0x007B58F3 File Offset: 0x007B3AF3
		private SPUserCodeService UserCodeService
		{
			get
			{
				if (this.userCodeService != null)
				{
					return this.userCodeService;
				}
				if (base.Parent is SPUserCodeService)
				{
					return (SPUserCodeService)base.Parent;
				}
				return SPUserCodeService.Local;
			}
		}

		// Token: 0x06013EBB RID: 81595 RVA: 0x007B5928 File Offset: 0x007B3B28
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			Verify.ArgumentNotNullTag(1717908833U, ULSCat.msoulscat_WSS_UserCode, info, "info");
			base.OnRestore(sender, info);
			SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
			if (service != null)
			{
				SPSolutionValidator spsolutionValidator = service.SolutionValidators.GetValue(base.GetType(), this.Name) as SPSolutionValidator;
				if (null == spsolutionValidator)
				{
					info.ChangePersistedObjectParentId(service.Id);
					this.Update();
				}
				else
				{
					info.MergeSPPersistedObjectState(spsolutionValidator);
					spsolutionValidator.Update();
				}
			}
			return true;
		}

		// Token: 0x1700602E RID: 24622
		// (get) Token: 0x06013EBC RID: 81596 RVA: 0x007B59B0 File Offset: 0x007B3BB0
		protected override bool CanSelectForBackupRestore
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06013EBD RID: 81597 RVA: 0x007B59B3 File Offset: 0x007B3BB3
		protected override void OnAddBackupObjects(SPBackupRestoreObject self)
		{
			Verify.ArgumentNotNullTag(1717908834U, ULSCat.msoulscat_WSS_UserCode, self, "self");
			self.Information.ObjectGroup = SPResource.GetString("SolutionValidatorsGroup", new object[0]);
			self.AddSPPersistedChildren();
		}

		// Token: 0x0400D10E RID: 53518
		private SPUserCodeService userCodeService;

		// Token: 0x0400D10F RID: 53519
		private Guid validatorId = Guid.Empty;

		// Token: 0x0400D110 RID: 53520
		[Persisted]
		private int signature;

		// Token: 0x0400D111 RID: 53521
		[Persisted]
		private int sequenceNumber;
	}
}
