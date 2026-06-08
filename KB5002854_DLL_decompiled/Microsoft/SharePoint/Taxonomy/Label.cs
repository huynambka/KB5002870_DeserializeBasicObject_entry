using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "81503AE1-8747-4684-A172-163C7E009EF9", FactoryType = typeof(TaxonomyClientObjectFactory), ObjectIdentityPropertyName = "CanonicalId", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Label
{
	private bool isDefault;

	private int lcid;

	private Term term;

	private string labelValue;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsDefaultForLanguage => isDefault;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public int Language
	{
		get
		{
			return lcid;
		}
		set
		{
			term.EnsureNotPinned();
			term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			Term.TermStore.ValidateLanguage(value);
			if (isDefault)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotChangeDefaultLabelLanguage"));
			}
			term.SharedTerm.SetLabelLanguage(lcid, labelValue, value);
			lcid = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Term Term => term;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Value
	{
		get
		{
			return labelValue;
		}
		set
		{
			term.EnsureNotPinned();
			Term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
			value = TaxonomyItem.NormalizeName(value);
			CommonValidator.ValidateLabel(value, "Value");
			term.ValidateName(value, "Value");
			string newLabel = value.Trim();
			SharedTerm sharedTerm = Term.SharedTerm;
			sharedTerm.EditLabel(lcid, isDefault, labelValue, newLabel);
			if (isDefault)
			{
				Term.ClearCachedSortOrder(lcid);
			}
			labelValue = newLabel;
		}
	}

	internal string CanonicalId => TaxonomyClientObjectFactory.GetCanonicalId(this);

	internal Label(Term term, int lcid, string value, bool isDefaultLabel)
	{
		this.lcid = lcid;
		labelValue = value;
		isDefault = isDefaultLabel;
		this.term = term;
	}

	private Label()
	{
	}

	[ClientCallable(Name = "DeleteObject", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Delete()
	{
		term.EnsureNotPinned();
		term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
		if (IsDefaultForLanguage)
		{
			if (Language == Term.TermStore.DefaultLanguage)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteDefaultLabel"));
			}
			if (Term.GetAllLabels(lcid).Count > 1)
			{
				throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteNonLastDefaultLabel"));
			}
		}
		if (Term.Labels.Count <= 1)
		{
			throw new TermStoreOperationException(Resources.GetString("ErrorCannotDeleteLastLabel"));
		}
		term.SharedTerm.DeleteLabel(labelValue, lcid, isDefault);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetAsDefaultForLanguage()
	{
		term.EnsureNotPinned();
		term.BeginUpdate(TaxonomyRights.EditTerm, checkPermissionsOnSourceTerm: true);
		term.SharedTerm.SetDefaultLabelForLanguage(lcid, labelValue, isDefault);
		isDefault = true;
		term.ClearCachedSortOrder(lcid);
	}

	internal void ReplaceValue(string newValue)
	{
		labelValue = newValue;
	}
}
