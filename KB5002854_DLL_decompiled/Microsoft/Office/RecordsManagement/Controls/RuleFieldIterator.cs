using System.Collections;
using System.Globalization;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Controls;

public class RuleFieldIterator : ListFieldIterator
{
	internal const string ExcludedField = "Excluded";

	private Hashtable controlFields;

	private Hashtable allFields;

	private Hashtable titleToInternal;

	private Hashtable fieldMappings;

	internal Hashtable ControlFields
	{
		get
		{
			if (controlFields == null)
			{
				PopulateHashTables();
			}
			return controlFields;
		}
	}

	internal Hashtable TitleToInternal
	{
		get
		{
			if (titleToInternal == null)
			{
				PopulateHashTables();
			}
			return titleToInternal;
		}
	}

	internal Hashtable AllFields
	{
		get
		{
			if (allFields == null)
			{
				PopulateHashTables();
			}
			return allFields;
		}
	}

	internal Hashtable FieldMappings
	{
		get
		{
			if (fieldMappings == null)
			{
				PopulateHashTables();
			}
			return fieldMappings;
		}
	}

	private void PopulateHashTables()
	{
		controlFields = new Hashtable();
		titleToInternal = new Hashtable();
		allFields = new Hashtable();
		fieldMappings = new Hashtable();
		int num = 0;
		for (int i = 0; i < ((SPBaseCollection)((FormComponent)this).Fields).Count; i++)
		{
			SPField val = ((FormComponent)this).Fields[i];
			RoutableField routableField = new RoutableField(val);
			if (!controlFields.ContainsKey(routableField.Guid))
			{
				if (!titleToInternal.ContainsKey(routableField.Title))
				{
					titleToInternal.Add(routableField.Title, routableField.Guid);
				}
				if (((ListFieldIterator)this).IsFieldExcluded(val))
				{
					controlFields.Add(routableField.Guid, "Excluded");
				}
				else
				{
					controlFields.Add(routableField.Guid, num.ToString(CultureInfo.InvariantCulture));
					fieldMappings.Add(num.ToString(CultureInfo.InvariantCulture), i.ToString(CultureInfo.InvariantCulture));
					num++;
				}
				allFields.Add(routableField.Guid, i.ToString(CultureInfo.InvariantCulture));
			}
		}
	}
}
