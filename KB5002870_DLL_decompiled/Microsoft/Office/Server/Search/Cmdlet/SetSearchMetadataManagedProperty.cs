using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Set", "SPEnterpriseSearchMetadataManagedProperty", SupportsShouldProcess = true)]
internal sealed class SetSearchMetadataManagedProperty : SPSetCmdletBase<ManagedProperty>
{
	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public ManagedPropertyPipeBind Identity
	{
		get
		{
			return (ManagedPropertyPipeBind)((SPCmdlet)this).Fields["Identity"];
		}
		set
		{
			((SPCmdlet)this).Fields["Identity"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SearchServiceApplicationPipeBind SearchApplication
	{
		get
		{
			return (SearchServiceApplicationPipeBind)((SPCmdlet)this).Fields["SearchApplication"];
		}
		set
		{
			((SPCmdlet)this).Fields["SearchApplication"] = value;
		}
	}

	[Alias(new string[] { "n" })]
	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Name"];
		}
		set
		{
			((SPCmdlet)this).Fields["Name"] = value;
		}
	}

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return (string)((SPCmdlet)this).Fields["Description"];
		}
		set
		{
			((SPCmdlet)this).Fields["Description"] = value;
		}
	}

	[Alias(new string[] { "f" })]
	[Parameter(Mandatory = false)]
	public bool? FullTextQueriable
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["FullTextQueriable"];
		}
		set
		{
			((SPCmdlet)this).Fields["FullTextQueriable"] = value;
		}
	}

	[Alias(new string[] { "r" })]
	[Parameter(Mandatory = false)]
	public bool? Retrievable
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["Retrievable"];
		}
		set
		{
			((SPCmdlet)this).Fields["Retrievable"] = value;
		}
	}

	[Alias(new string[] { "e" })]
	[Parameter(Mandatory = false)]
	public bool? EnabledForScoping
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["EnabledForScoping"];
		}
		set
		{
			((SPCmdlet)this).Fields["EnabledForScoping"] = value;
		}
	}

	[Alias(new string[] { "nn" })]
	[Parameter(Mandatory = false)]
	public bool? NameNormalized
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["NameNormalized"];
		}
		set
		{
			((SPCmdlet)this).Fields["NameNormalized"] = value;
		}
	}

	[Alias(new string[] { "rp" })]
	[Parameter(Mandatory = false)]
	public bool? RespectPriority
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["RespectPriority"];
		}
		set
		{
			((SPCmdlet)this).Fields["RespectPriority"] = value;
		}
	}

	[Alias(new string[] { "rd" })]
	[Parameter(Mandatory = false)]
	public bool? RemoveDuplicates
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["RemoveDuplicates"];
		}
		set
		{
			((SPCmdlet)this).Fields["RemoveDuplicates"] = value;
		}
	}

	[Alias(new string[] { "im5" })]
	[Obsolete("This property is replaced by IncludeInAlertSignature.")]
	[Parameter(Mandatory = false)]
	public bool? IncludeInMd5
	{
		get
		{
			return IncludeInAlertSignature;
		}
		set
		{
			IncludeInAlertSignature = value;
		}
	}

	[Alias(new string[] { "ia" })]
	[Parameter(Mandatory = false)]
	public bool? IncludeInAlertSignature
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["IncludeInAlertSignature"];
		}
		set
		{
			((SPCmdlet)this).Fields["IncludeInAlertSignature"] = value;
		}
	}

	[Alias(new string[] { "sfa" })]
	[Parameter(Mandatory = false)]
	public bool? SafeForAnonymous
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["SafeForAnonymous"];
		}
		set
		{
			((SPCmdlet)this).Fields["SafeForAnonymous"] = value;
		}
	}

	[Alias(new string[] { "eps" })]
	[Parameter(Mandatory = false)]
	public bool? ExpandSegments
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["ExpandSegments"];
		}
		set
		{
			((SPCmdlet)this).Fields["ExpandSegments"] = value;
		}
	}

	[Alias(new string[] { "lnw" })]
	[Parameter(Mandatory = false)]
	public bool? LanguageNeutralWordBreaker
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["LanguageNeutralWordBreaker"];
		}
		set
		{
			((SPCmdlet)this).Fields["LanguageNeutralWordBreaker"] = value;
		}
	}

	[Alias(new string[] { "nw" })]
	[Parameter(Mandatory = false)]
	public bool? NoWordBreaker
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["NoWordBreaker"];
		}
		set
		{
			((SPCmdlet)this).Fields["NoWordBreaker"] = value;
		}
	}

	[Alias(new string[] { "u" })]
	[Parameter(Mandatory = false)]
	public short? UserFlags
	{
		get
		{
			return (short?)((SPCmdlet)this).Fields["UserFlags"];
		}
		set
		{
			((SPCmdlet)this).Fields["UserFlags"] = value;
		}
	}

	[Alias(new string[] { "qir" })]
	[Parameter(Mandatory = false)]
	public bool? EnabledForQueryIndependentRank
	{
		get
		{
			return (bool?)((SPCmdlet)this).Fields["EnabledForQueryIndependentRank"];
		}
		set
		{
			((SPCmdlet)this).Fields["EnabledForQueryIndependentRank"] = value;
		}
	}

	[Alias(new string[] { "def" })]
	[Parameter(Mandatory = false)]
	public uint? DefaultForQueryIndependentRank
	{
		get
		{
			return (uint?)((SPCmdlet)this).Fields["DefaultForQueryIndependentRank"];
		}
		set
		{
			((SPCmdlet)this).Fields["DefaultForQueryIndependentRank"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid Tenant
	{
		get
		{
			return m_Tenant;
		}
		set
		{
			m_Tenant = value;
		}
	}

	[Parameter(Mandatory = false)]
	public Guid SiteCollection
	{
		get
		{
			return m_SiteCollection;
		}
		set
		{
			m_SiteCollection = value;
		}
	}

	protected override void InternalValidate()
	{
		base.DataObject = Identity.Read(SearchApplication, m_Tenant, m_SiteCollection);
		if (base.DataObject == null)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		if (SearchApplication != null)
		{
			SearchApplication.CheckIgnored((SPCmdlet)(object)this);
		}
	}

	protected override void UpdateDataObject()
	{
		bool flag = false;
		if (!string.IsNullOrEmpty(Description))
		{
			base.DataObject.Description = Description;
			flag = true;
		}
		if (!string.IsNullOrEmpty(Name))
		{
			base.DataObject.Name = Name;
			flag = true;
		}
		if (FullTextQueriable.HasValue)
		{
			base.DataObject.FullTextQueriable = FullTextQueriable.Value;
			flag = true;
		}
		if (Retrievable.HasValue)
		{
			base.DataObject.Retrievable = Retrievable.Value;
			flag = true;
		}
		if (EnabledForScoping.HasValue)
		{
			base.DataObject.EnabledForScoping = EnabledForScoping.Value;
			flag = true;
		}
		if (NameNormalized.HasValue)
		{
			base.DataObject.NameNormalized = NameNormalized.Value;
			flag = true;
		}
		if (RespectPriority.HasValue)
		{
			base.DataObject.RespectPriority = RespectPriority.Value;
			flag = true;
		}
		if (RemoveDuplicates.HasValue)
		{
			base.DataObject.RemoveDuplicates = RemoveDuplicates.Value;
			flag = true;
		}
		if (IncludeInAlertSignature.HasValue)
		{
			base.DataObject.IncludeInAlertSignature = IncludeInAlertSignature.Value;
			flag = true;
		}
		if (SafeForAnonymous.HasValue)
		{
			base.DataObject.SafeForAnonymous = SafeForAnonymous.Value;
			flag = true;
		}
		if (ExpandSegments.HasValue)
		{
			base.DataObject.ExpandSegments = ExpandSegments.Value;
			flag = true;
		}
		if (LanguageNeutralWordBreaker.HasValue)
		{
			base.DataObject.LanguageNeutralWordBreaker = LanguageNeutralWordBreaker.Value;
			flag = true;
		}
		if (NoWordBreaker.HasValue)
		{
			base.DataObject.NoWordBreaker = NoWordBreaker.Value;
			flag = true;
		}
		if (((int?)UserFlags).HasValue)
		{
			base.DataObject.UserFlags = UserFlags.Value;
			flag = true;
		}
		if (EnabledForQueryIndependentRank.HasValue)
		{
			base.DataObject.EnabledForQueryIndependentRank = EnabledForQueryIndependentRank.Value;
			flag = true;
		}
		if (DefaultForQueryIndependentRank.HasValue)
		{
			base.DataObject.DefaultForQueryIndependentRank = DefaultForQueryIndependentRank.Value;
			flag = true;
		}
		if (flag)
		{
			base.DataObject.Update();
		}
	}
}
