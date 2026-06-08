using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchQueryKeyword", SupportsShouldProcess = true)]
[Obsolete("Search Query Keywords are obsolete, use Query Rules instead")]
internal sealed class SetSearchQueryKeyword : SPSetCmdletBase<Keyword>
{
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public KeywordPipeBind Identity
	{
		get
		{
			return (KeywordPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = true)]
	public SPSitePipeBind Site
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			return (SPSitePipeBind)((SPCmdlet)this).Fields["Site"];
		}
		set
		{
			((SPCmdlet)this).Fields["Site"] = value;
		}
	}

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = false)]
	public string Term
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Term"];
		}
		set
		{
			((SPCmdlet)this).Fields["Term"] = value;
		}
	}

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public string Definition
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Definition"];
		}
		set
		{
			((SPCmdlet)this).Fields["Definition"] = value;
		}
	}

	[Alias(new string[] { "c" })]
	[Parameter(Mandatory = false)]
	public string Contact
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Contact"];
		}
		set
		{
			((SPCmdlet)this).Fields["Contact"] = value;
		}
	}

	[Alias(new string[] { "s" })]
	[Parameter(Mandatory = false)]
	public DateTime? StartDate
	{
		get
		{
			return (DateTime?)((SPCmdlet)this).Fields["StartDate"];
		}
		set
		{
			((SPCmdlet)this).Fields["StartDate"] = value;
		}
	}

	[Alias(new string[] { "e" })]
	[Parameter(Mandatory = false)]
	public DateTime? EndDate
	{
		get
		{
			return (DateTime?)((SPCmdlet)this).Fields["EndDate"];
		}
		set
		{
			((SPCmdlet)this).Fields["EndDate"] = value;
		}
	}

	[Alias(new string[] { "r" })]
	[Parameter(Mandatory = false)]
	public DateTime? ReviewDate
	{
		get
		{
			return (DateTime?)((SPCmdlet)this).Fields["ReviewDate"];
		}
		set
		{
			((SPCmdlet)this).Fields["ReviewDate"] = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(Site);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override void UpdateDataObject()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(Definition))
		{
			base.DataObject.Definition = Definition;
			flag = true;
		}
		if (!string.IsNullOrEmpty(Term))
		{
			base.DataObject.Term = Term;
			flag = true;
		}
		if (!string.IsNullOrEmpty(Contact))
		{
			base.DataObject.Contact = Contact;
			flag = true;
		}
		if (StartDate.HasValue)
		{
			base.DataObject.StartDate = StartDate.Value;
			flag = true;
		}
		if (EndDate.HasValue)
		{
			base.DataObject.EndDate = EndDate.Value;
			flag = true;
		}
		if (ReviewDate.HasValue)
		{
			base.DataObject.ReviewDate = ReviewDate.Value;
			flag = true;
		}
		if (flag)
		{
			base.DataObject.Update();
		}
	}
}
