using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserCode;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSolutionValidator : SPUserCodeProvider, IBackupRestoreConfiguration, IBackupRestore
{
	private SPUserCodeService userCodeService;

	private Guid validatorId = Guid.Empty;

	[Persisted]
	private int signature;

	[Persisted]
	private int sequenceNumber;

	public int Signature
	{
		get
		{
			return signature;
		}
		set
		{
			signature = value;
		}
	}

	internal byte[] SignatureBytes
	{
		get
		{
			int num = Signature;
			byte[] array = new byte[4];
			for (int num2 = array.Length - 1; num2 >= 0; num2--)
			{
				array[num2] = (byte)(num & 0xFF);
				num >>= 8;
			}
			return array;
		}
	}

	internal Guid ValidatorId
	{
		get
		{
			if (validatorId == Guid.Empty)
			{
				validatorId = GetType().GUID;
			}
			return validatorId;
		}
	}

	internal int SequenceNumber
	{
		get
		{
			return sequenceNumber;
		}
		set
		{
			sequenceNumber = value;
		}
	}

	private SPUserCodeService UserCodeService
	{
		get
		{
			if (userCodeService != null)
			{
				return userCodeService;
			}
			if (base.Parent is SPUserCodeService)
			{
				return (SPUserCodeService)base.Parent;
			}
			return SPUserCodeService.Local;
		}
	}

	protected override bool CanSelectForBackupRestore => false;

	protected SPSolutionValidator()
	{
	}

	protected SPSolutionValidator(string name, SPUserCodeService userCodeService)
		: base(name, userCodeService)
	{
		Verify.ArgumentNotNullTag(1717908793u, ULSCat.msoulscat_WSS_UserCode, userCodeService, "Validator parent");
		this.userCodeService = userCodeService;
	}

	public override void Update()
	{
		base.Update();
		UserCodeService.UpdateValidatorsHash();
	}

	public override void Delete()
	{
		base.Delete();
		UserCodeService.UpdateValidatorsHash();
	}

	public virtual void ValidateSolution(SPSolutionValidationProperties properties)
	{
	}

	public virtual void ValidateAssembly(SPSolutionValidationProperties properties, SPSolutionFile assembly)
	{
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		Verify.ArgumentNotNullTag(1717908833u, ULSCat.msoulscat_WSS_UserCode, info, "info");
		base.OnRestore(sender, info);
		SPUserCodeService service = SPUserCodeService.GetService(base.Farm);
		if (service != null)
		{
			SPSolutionValidator sPSolutionValidator = service.SolutionValidators.GetValue(GetType(), Name) as SPSolutionValidator;
			if (null == sPSolutionValidator)
			{
				info.ChangePersistedObjectParentId(service.Id);
				Update();
			}
			else
			{
				info.MergeSPPersistedObjectState(sPSolutionValidator);
				sPSolutionValidator.Update();
			}
		}
		return true;
	}

	protected override void OnAddBackupObjects(SPBackupRestoreObject self)
	{
		Verify.ArgumentNotNullTag(1717908834u, ULSCat.msoulscat_WSS_UserCode, self, "self");
		self.Information.ObjectGroup = SPResource.GetString("SolutionValidatorsGroup");
		self.AddSPPersistedChildren();
	}
}
