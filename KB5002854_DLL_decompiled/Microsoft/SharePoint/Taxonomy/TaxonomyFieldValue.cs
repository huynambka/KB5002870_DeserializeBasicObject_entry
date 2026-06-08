using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "19E70ED0-4177-456b-8156-015E4D163FF8", ValueObject = true)]
[DataContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyFieldValue
{
	private string label;

	private string guid;

	private int wssId;

	private TaxonomyField field;

	[ClientCallable]
	public int WssId
	{
		get
		{
			return wssId;
		}
		set
		{
			wssId = value;
		}
	}

	[ClientCallable]
	[DataMember]
	public string Label
	{
		get
		{
			return label;
		}
		set
		{
			label = value;
		}
	}

	[ClientCallable]
	[DataMember(Name = "TermID")]
	public string TermGuid
	{
		get
		{
			if (string.IsNullOrEmpty(guid))
			{
				if (field == null)
				{
					throw new MemberAccessException("creatingField");
				}
				if (wssId != -1)
				{
					if (TaxonomyField.GetGuidOfWssId(((SPField)field).ParentList.ParentWeb.Site, field.SspId, wssId, out guid))
					{
						return guid;
					}
					return string.Empty;
				}
				return guid;
			}
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public string ValidatedString
	{
		get
		{
			if (field == null)
			{
				throw new MemberAccessException("creatingField");
			}
			return ((SPField)field).GetValidatedString((object)this);
		}
	}

	[ClientCallable]
	internal TaxonomyFieldValue()
	{
	}

	public TaxonomyFieldValue(SPField creatingField)
		: this(creatingField, throwException: true)
	{
	}

	internal TaxonomyFieldValue(SPField creatingField, bool throwException)
	{
		wssId = -1;
		label = string.Empty;
		guid = string.Empty;
		field = creatingField as TaxonomyField;
		if (throwException && field == null)
		{
			throw new ArgumentNullException("creatingField");
		}
	}

	public TaxonomyFieldValue(string value)
	{
		InitializeWithValue(value);
	}

	public TaxonomyFieldValue(string value, SPField creatingField)
	{
		InitializeTaxonomyField(value, "value", creatingField as TaxonomyField, doRequireField: true);
	}

	private void InitializeTaxonomyField(string fieldValue, string fieldValueParamName, TaxonomyField creatingField, bool doRequireField)
	{
		field = creatingField;
		if (doRequireField && field == null)
		{
			throw new ArgumentNullException("creatingField");
		}
		if (!string.IsNullOrEmpty(fieldValue))
		{
			InitializeWithValue(fieldValue);
			return;
		}
		if (field == null)
		{
			throw new ArgumentNullException(fieldValueParamName);
		}
		label = string.Empty;
		guid = string.Empty;
		wssId = -1;
	}

	internal TaxonomyFieldValue(string fieldValue, TaxonomyField creatingField)
	{
		InitializeTaxonomyField(fieldValue, "fieldValue", creatingField, doRequireField: false);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(label) || !string.IsNullOrEmpty(TermGuid))
		{
			stringBuilder.Append(label);
			stringBuilder.Append(TaxonomyField.TaxonomyGuidLabelDelimiter);
			stringBuilder.Append(TermGuid);
		}
		return stringBuilder.ToString();
	}

	public void PopulateFromLabelGuidPair(string text)
	{
		if (text != null)
		{
			string[] array = text.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
			if (array.Length >= 2)
			{
				label = array[0];
				guid = array[checked(array.Length - 1)];
			}
			else
			{
				label = string.Empty;
				guid = text;
			}
			return;
		}
		throw new ArgumentException(Resources.GetString("ErrorValueNotFormatted"));
	}

	public override bool Equals(object obj)
	{
		if (!(obj is TaxonomyFieldValue taxonomyFieldValue))
		{
			return false;
		}
		return TermGuid.Equals(taxonomyFieldValue.TermGuid);
	}

	public override int GetHashCode()
	{
		return TermGuid.GetHashCode();
	}

	private void InitializeWithValue(string value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldLookupValue val = new SPFieldLookupValue(value);
		wssId = val.LookupId;
		if (val.LookupValue != null && val.LookupValue.Contains(TaxonomyField.TaxonomyGuidLabelDelimiter.ToString()))
		{
			string[] array = val.LookupValue.Split(TaxonomyField.TaxonomyGuidLabelDelimiter);
			if (array.Length >= 2)
			{
				label = array[0];
				guid = array[checked(array.Length - 1)];
			}
		}
		else
		{
			label = val.LookupValue;
		}
	}
}
