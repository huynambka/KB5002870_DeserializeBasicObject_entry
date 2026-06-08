using System;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("3EDEB818-A0ED-43f2-8CFC-C2330F1EB37E")]
public sealed class RelationalDataSource : DataSource
{
	private static readonly string[] SupportedProviders = new string[13]
	{
		"MICROSOFT.JET.OLEDB.4.0", "SQLOLEDB", "SNAC", "SQLNCLI", "MSDAORA", "DB2OLEDB", "TDOLEDB", "IFXOLEDBC", "SYBASE ASE OLE DB PROVIDER", "ASAPROV",
		"SYBASE OLEDB PROVIDER", "ASEOLEDB", "Microsoft SQL Server MPP OLE DB Provider"
	};

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new RelationalDataSource();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	public RelationalDataSource()
	{
	}

	public RelationalDataSource(string name, string id)
		: base(name, id)
	{
	}

	public RelationalDataSource CopyTo(RelationalDataSource obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override DataSource Clone()
	{
		return CopyTo(new RelationalDataSource());
	}

	internal override void Validate(ValidationResultCollection results, ValidationOptions flags, ServerEdition serverEdition, DismissedValidationRuleCollection dismissedRules, DismissedValidationResultCollection dismissedResults)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		((MajorObject)this).Validate(results, flags, serverEdition, dismissedRules, dismissedResults);
		if ((flags & 4) != 0)
		{
			if (string.Compare(base.ManagedProvider, "System.Data.SqlClient", StringComparison.OrdinalIgnoreCase) == 0)
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.DotNetSqlClientProvider, dismissedRules, dismissedResults, new string[0]);
			}
			if (HasUnsupportedOledbProvider())
			{
				results.AddIfAllowed((ModelComponent)(object)this, ValidationRule.UnsupportedOledbProvider, dismissedRules, dismissedResults, new string[0]);
			}
		}
	}

	private bool HasUnsupportedOledbProvider()
	{
		if (!string.IsNullOrEmpty(base.ManagedProvider))
		{
			return false;
		}
		string provider = GetProvider();
		if (provider == null)
		{
			return false;
		}
		for (int i = 0; i < SupportedProviders.Length; i++)
		{
			if (provider.IndexOf(SupportedProviders[i], StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return false;
			}
		}
		return true;
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, out error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, out error);
	}
}
