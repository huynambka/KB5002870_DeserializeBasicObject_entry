using System.Collections.Generic;

namespace Microsoft.Office.Access.Server.Template;

internal sealed class UpdateListCaml
{
	private LinkedList<string> m_newFields;

	private LinkedList<string> m_newLookupFields;

	private LinkedList<FieldUpdate> m_updateFields;

	private LinkedList<FieldUpdate> m_updateLookupFields;

	private string m_title;

	private string m_description;

	private string m_direction;

	private string m_validationFormula;

	private string m_validationMessage;

	private bool? m_enableAttachments;

	private bool? m_enableVersioning;

	private bool? m_enforceDataValidation;

	private bool? m_preserveEmptyValues;

	private bool? m_strictTypeCoercion;

	internal IEnumerable<string> NewFields => m_newFields;

	internal IEnumerable<string> NewLookupFields => m_newLookupFields;

	internal IEnumerable<FieldUpdate> UpdateFields => m_updateFields;

	internal IEnumerable<FieldUpdate> UpdateLookupFields => m_updateLookupFields;

	internal string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	internal string Description
	{
		get
		{
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	internal string Direction
	{
		get
		{
			return m_direction;
		}
		set
		{
			m_direction = value;
		}
	}

	internal string ValidationFormula
	{
		get
		{
			return m_validationFormula;
		}
		set
		{
			m_validationFormula = value;
		}
	}

	internal string ValidationMessage
	{
		get
		{
			return m_validationMessage;
		}
		set
		{
			m_validationMessage = value;
		}
	}

	internal bool? EnableAttachments
	{
		get
		{
			return m_enableAttachments;
		}
		set
		{
			m_enableAttachments = value;
		}
	}

	internal bool? EnableVersioning
	{
		get
		{
			return m_enableVersioning;
		}
		set
		{
			m_enableVersioning = value;
		}
	}

	internal bool? EnforceDataValidation
	{
		get
		{
			return m_enforceDataValidation;
		}
		set
		{
			m_enforceDataValidation = value;
		}
	}

	internal bool? PreserveEmptyValues
	{
		get
		{
			return m_preserveEmptyValues;
		}
		set
		{
			m_preserveEmptyValues = value;
		}
	}

	internal bool? StrictTypeCoercion
	{
		get
		{
			return m_strictTypeCoercion;
		}
		set
		{
			m_strictTypeCoercion = value;
		}
	}

	internal UpdateListCaml()
	{
		m_newFields = new LinkedList<string>();
		m_newLookupFields = new LinkedList<string>();
		m_updateFields = new LinkedList<FieldUpdate>();
		m_updateLookupFields = new LinkedList<FieldUpdate>();
	}

	internal void AddNewField(string caml, bool isLookup)
	{
		if (isLookup)
		{
			m_newLookupFields.AddLast(caml);
		}
		else
		{
			m_newFields.AddLast(caml);
		}
	}

	internal void AddFieldUpdate(FieldUpdate update, bool isLookup)
	{
		if (isLookup)
		{
			m_updateLookupFields.AddLast(update);
		}
		else
		{
			m_updateFields.AddLast(update);
		}
	}
}
