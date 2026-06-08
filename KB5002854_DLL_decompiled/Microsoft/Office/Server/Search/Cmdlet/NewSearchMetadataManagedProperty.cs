using System;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchMetadataManagedProperty", SupportsShouldProcess = true)]
internal sealed class NewSearchMetadataManagedProperty : SPNewCmdletBase<ManagedProperty>
{
	private SearchServiceApplication searchApp;

	private int type;

	private Guid m_Tenant;

	private Guid m_SiteCollection;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = true)]
	public int Type
	{
		get
		{
			return type;
		}
		set
		{
			if (value > 0 && value <= 7)
			{
				type = value;
				return;
			}
			throw new Exception(string.Format(StringResourceManager.GetString((LocStringId)2080), 1.ToString(), 7.ToString()));
		}
	}

	[Alias(new string[] { "d" })]
	[Parameter(Mandatory = false)]
	public string Description { get; set; }

	[Alias(new string[] { "f" })]
	[Parameter(Mandatory = false)]
	public bool? FullTextQueriable { get; set; }

	[Alias(new string[] { "r" })]
	[Parameter(Mandatory = false)]
	public bool? Retrievable { get; set; }

	[Alias(new string[] { "q" })]
	[Parameter(Mandatory = false)]
	public bool? Queryable { get; set; }

	[Alias(new string[] { "e" })]
	[Parameter(Mandatory = false)]
	public bool? EnabledForScoping { get; set; }

	[Alias(new string[] { "nn" })]
	[Parameter(Mandatory = false)]
	public bool? NameNormalized { get; set; }

	[Alias(new string[] { "rp" })]
	[Parameter(Mandatory = false)]
	public bool? RespectPriority { get; set; }

	[Alias(new string[] { "rd" })]
	[Parameter(Mandatory = false)]
	public bool? RemoveDuplicates { get; set; }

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

	[Alias(new string[] { "sfa" })]
	[Parameter(Mandatory = false)]
	public bool? SafeForAnonymous { get; set; }

	[Alias(new string[] { "eps" })]
	[Parameter(Mandatory = false)]
	public bool? ExpandSegments { get; set; }

	[Alias(new string[] { "lnw" })]
	[Parameter(Mandatory = false)]
	public bool? LanguageNeutralWordBreaker { get; set; }

	[Alias(new string[] { "ia" })]
	[Parameter(Mandatory = false)]
	public bool? IncludeInAlertSignature { get; set; }

	[Alias(new string[] { "nw" })]
	[Parameter(Mandatory = false)]
	public bool? NoWordBreaker { get; set; }

	[Alias(new string[] { "u" })]
	[Parameter(Mandatory = false)]
	public short? UserFlags { get; set; }

	[Alias(new string[] { "qir" })]
	[Parameter(Mandatory = false)]
	public bool? EnabledForQueryIndependentRank { get; set; }

	[Alias(new string[] { "def" })]
	[Parameter(Mandatory = false)]
	public uint? DefaultForQueryIndependentRank { get; set; }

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
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override ManagedProperty CreateDataObject()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		Schema val = new Schema(searchApp, m_Tenant, m_SiteCollection);
		ManagedProperty val2 = val.AllManagedProperties.Create(Name, (ManagedDataType)Type);
		bool flag = false;
		if (!string.IsNullOrEmpty(Description))
		{
			val2.Description = Description;
			flag = true;
		}
		if (FullTextQueriable.HasValue)
		{
			val2.FullTextQueriable = FullTextQueriable.Value;
			flag = true;
		}
		if (Retrievable.HasValue)
		{
			val2.Retrievable = Retrievable.Value;
			flag = true;
		}
		if (Queryable.HasValue)
		{
			val2.Queryable = Queryable.Value;
			flag = true;
		}
		if (EnabledForScoping.HasValue)
		{
			val2.EnabledForScoping = EnabledForScoping.Value;
			flag = true;
		}
		if (NameNormalized.HasValue)
		{
			val2.NameNormalized = NameNormalized.Value;
			flag = true;
		}
		if (RespectPriority.HasValue)
		{
			val2.RespectPriority = RespectPriority.Value;
			flag = true;
		}
		if (RemoveDuplicates.HasValue)
		{
			val2.RemoveDuplicates = RemoveDuplicates.Value;
			flag = true;
		}
		if (IncludeInAlertSignature.HasValue)
		{
			val2.IncludeInAlertSignature = IncludeInAlertSignature.Value;
			flag = true;
		}
		if (SafeForAnonymous.HasValue)
		{
			val2.SafeForAnonymous = SafeForAnonymous.Value;
			flag = true;
		}
		if (ExpandSegments.HasValue)
		{
			val2.ExpandSegments = ExpandSegments.Value;
			flag = true;
		}
		if (LanguageNeutralWordBreaker.HasValue)
		{
			val2.LanguageNeutralWordBreaker = LanguageNeutralWordBreaker.Value;
			flag = true;
		}
		if (NoWordBreaker.HasValue)
		{
			val2.NoWordBreaker = NoWordBreaker.Value;
			flag = true;
		}
		if (((int?)UserFlags).HasValue)
		{
			val2.UserFlags = UserFlags.Value;
			flag = true;
		}
		if (EnabledForQueryIndependentRank.HasValue)
		{
			val2.EnabledForQueryIndependentRank = EnabledForQueryIndependentRank.Value;
			flag = true;
		}
		if (DefaultForQueryIndependentRank.HasValue)
		{
			val2.DefaultForQueryIndependentRank = DefaultForQueryIndependentRank.Value;
			flag = true;
		}
		if (flag)
		{
			val2.Update();
		}
		return val2;
	}
}
